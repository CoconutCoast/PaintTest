using CW.Common;
using UnityEngine;

namespace PaintIn2D.ColoringBook
{
	/// <summary>This component aligns and scales the current GameObject to match the specified UI RectTransform.</summary>
	[ExecuteInEditMode]
	public class ColoringBook : MonoBehaviour
	{
		/// <summary>Deprecated. You can now add child SpriteRenderers with the ColoringBookOutline component to make outlines.</summary>
		public Sprite Outline { set { outline = value; } get { return outline; } } [SerializeField] private Sprite outline;

		/// <summary>The width & height of the paint canvas.</summary>
		public Vector2Int OutlineSize { set { size = value; } get { return size; } } [SerializeField] [UnityEngine.Serialization.FormerlySerializedAs("outlineSize")] private Vector2Int size = new Vector2Int(1024, 768);

		/// <summary>The coloring book sprite will be aligned to match this UI <b>RectTransform</b>.</summary>
		public RectTransform Shape { set { shape = value; } get { return shape; } } [SerializeField] private RectTransform shape;

		/// <summary>The Camera used to render this object.
		/// None = Camera.main.</summary>
		public Camera WorldCamera { set { worldCamera = value; } get { return worldCamera; } } [SerializeField] private Camera worldCamera;

		public SpriteRenderer PaintableRenderer { set { paintableRenderer = value; } get { return paintableRenderer; } } [SerializeField] private SpriteRenderer paintableRenderer;

		/// <summary>This is used by the <b>GetCopyOfCurrentPaintedTextureWithOutline</b> function to create the composite texture.</summary>
		public Material CompositeMaterial { set { compositeMaterial = value; } get { return compositeMaterial; } } [SerializeField] private Material compositeMaterial;

		[System.NonSerialized]
		private Texture2D outlineTexture;

		private static Vector3[] corners = new Vector3[4];

		public Texture2D OutlineTexture
		{
			get
			{
				if (outlineTexture == null)
				{
					BuildOutlineTexture();
				}

				return outlineTexture;
			}
		}

		private void BuildOutlineTexture()
		{
			DestroyImmediate(outlineTexture);

			outlineTexture = new Texture2D(size.x, size.y, TextureFormat.Alpha8, false);

			var outlines = GetComponentsInChildren<ColoringBookOutline>();
			var pixels   = new Color[size.x * size.y];
			var pixel    = new Color(0.0f, 0.0f, 0.0f, 0.0f);

			for (var i = size.x * size.y - 1; i >= 0; i--)
			{
				pixels[i] = pixel;
			}

			foreach (var outline in outlines)
			{
				outline.Apply(paintableRenderer, pixels, size);
			}

			outlineTexture.SetPixels(pixels);

			outlineTexture.Apply();
		}

		[ContextMenu("Clear Paint")]
		public void ClearPaint()
		{
			if (paintableRenderer != null)
			{
				var pst = paintableRenderer.GetComponent<CwPaintableSpriteTexture>();

				if (pst != null)
				{
					pst.Clear();
				}
			}
		}

		/// <summary>This function will return a new Texture2D of the current texture the user has painted.</summary>
		public Texture2D GetCopyOfCurrentPaintedTexture()
		{
			if (paintableRenderer != null)
			{
				var pst = paintableRenderer.GetComponent<CwPaintableSpriteTexture>();

				if (pst != null)
				{
					return pst.GetReadableCopy();
				}
			}

			return null;
		}

		/// <summary>This function will return a new Texture2D of the current texture the user has painted with the outline on top.</summary>
		public Texture2D GetCopyOfCurrentPaintedTextureWithOutline()
		{
			if (paintableRenderer != null)
			{
				var pst = paintableRenderer.GetComponent<CwPaintableSpriteTexture>();

				if (pst != null)
				{
					if (outlineTexture == null)
					{
						BuildOutlineTexture();
					}

					var oldActive = RenderTexture.active;
					var composite = new RenderTexture(pst.Current.descriptor);

					Graphics.Blit(pst.Current, composite);
					Graphics.Blit(outlineTexture, composite, compositeMaterial);

					RenderTexture.active = oldActive;

					var copy = PaintCore.CwCommon.GetReadableCopy(composite);

					DestroyImmediate(composite);

					return copy;
				}
			}

			return null;
		}

		public void UpdateAlignment()
		{
			var camera = worldCamera != null ? worldCamera : Camera.main;

			var bounds = (Vector2)size;

			if (shape != null && camera != null)
			{
				shape.GetWorldCorners(corners);

				var size   = camera.ScreenToWorldPoint(corners[2] - corners[0]) - camera.ScreenToWorldPoint(Vector3.zero);
				var scale  = CwHelper.Reciprocal(bounds.y) * size.y;
				var aspect = bounds.x / bounds.y;

				if (aspect > 0.0f)
				{
					var ratio = CwHelper.Divide(size.x, size.y);

					if (ratio < aspect)
					{
						scale *= ratio / aspect;
					}
				}

				transform.position   = camera.ScreenToWorldPoint((corners[0] + corners[2]) * 0.5f);
				transform.rotation   = camera.transform.rotation;
				transform.localScale = new Vector3(scale, scale, 1.0f);

				var px = CwHelper.Divide(bounds.x, paintableRenderer.sprite.bounds.size.x);
				var py = CwHelper.Divide(bounds.y, paintableRenderer.sprite.bounds.size.y);

				paintableRenderer.transform.localScale = new Vector3(px, py, 1.0f);
			}
		}

		protected virtual void Update()
		{
			if (outline != null)
			{
				size = new Vector2Int(outline.texture.width, outline.texture.height);
			}

			UpdateAlignment();
		}
	}
}

#if UNITY_EDITOR
namespace PaintIn2D.ColoringBook
{
	using UnityEditor;
	using TARGET = ColoringBook;

	[CanEditMultipleObjects]
	[CustomEditor(typeof(TARGET))]
	public class AlignToCanvas_Editor : CwEditor
	{
		protected override void OnInspector()
		{
			TARGET tgt; TARGET[] tgts; GetTargets(out tgt, out tgts);

			//Draw("outline", "The current outline sprite you will paint.");
			Draw("size", "The width & height of the paint canvas.\r\n\t\t/// NOTE: If you have a <b>Outline</b> sprite set, then this will be overridden.");

			Separator();

			if (tgts.Length == 1)
			{
				EditorGUILayout.LabelField("Outlines", EditorStyles.boldLabel);

				var outlines = tgt.GetComponentsInChildren<ColoringBookOutline>();

				if (outlines.Length == 0)
				{
					Warning("This coloring book has no outlines.");
				}
				else
				{
					BeginDisabled();
						foreach (var outline in outlines)
						{
							EditorGUILayout.ObjectField(outline, typeof(ColoringBookOutline), true);
						}
					EndDisabled();
				}
			}

			if (Button("Add Outline") == true)
			{
				Each(tgts, AddOutline, true, true);
			}

			Separator();

			BeginError(Any(tgts, t => t.Shape == null));
				Draw("shape", "The coloring book sprite will be aligned to match this UI <b>RectTransform</b>.");
			EndError();
			Draw("worldCamera", "The Camera used to render this object.\n\nNone = Camera.main.");
			Draw("paintableRenderer");
			Draw("compositeMaterial", "This is used by the <b>GetCopyOfCurrentPaintedTextureWithOutline</b> function to create the composite texture.");
		}

		private void AddOutline(ColoringBook cb)
		{
			var childGO = new GameObject("ColoringBookOutline");

			childGO.transform.SetParent(cb.PaintableRenderer.transform, false);
			childGO.transform.localScale = new Vector3(100.0f, 100.0f, 1.0f);

			var childSR = childGO.AddComponent<SpriteRenderer>();

			childSR.sortingOrder = 2;
			childSR.sprite       = cb.Outline;

			cb.Outline = null;

			var childCBO = childGO.AddComponent<ColoringBookOutline>();

			CwHelper.SelectAndPing(childCBO);
		}
	}
}
#endif