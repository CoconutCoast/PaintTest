using UnityEngine;
using PaintCore;
using System.Collections.Generic;
using UnityEngine.UI;
using CW.Common;

namespace PaintIn2D.ColoringBook
{
	/// <summary>This component marks the current SpriteRenderer as being an outline. This means it will be used with the coloring book and mask out paint.</summary>
	[RequireComponent(typeof(SpriteRenderer))]
	public class ColoringBookOutline : MonoBehaviour
	{
		public void Apply(SpriteRenderer target, Color[] pixels, Vector2Int size)
		{
			var spriteRenderer = GetComponent<SpriteRenderer>();

			if (spriteRenderer != null && spriteRenderer.sprite != null)
			{
				var targetBounds  = target.localBounds;
				var targetCorner  = target.transform.TransformPoint(targetBounds.min);
				var targetStrideX = target.transform.TransformPoint(targetBounds.min + new Vector3(targetBounds.size.x, 0.0f, 0.0f)) - targetCorner;
				var targetStrideY = target.transform.TransformPoint(targetBounds.min + new Vector3(0.0f, targetBounds.size.y, 0.0f)) - targetCorner;
				var targetStepX   = targetStrideX / size.x;
				var targetStepY   = targetStrideY / size.y;

			
				var matrix         = transform.worldToLocalMatrix;
				var bounds         = spriteRenderer.localBounds;
				var bcorner        = bounds.min;
				var bsize          = bounds.size;
				var bscaleX        = 1.0f / bsize.x;
				var bscaleY        = 1.0f / bsize.y;

				var otexture = spriteRenderer.sprite.texture;
				var osize    = new Vector2Int(otexture.width, otexture.height);

				if (otexture.isReadable == false)
				{
					otexture = CwHelper.GetReadableCopy(otexture);
				}

				for (var y = 0; y < size.y; y++)
				{
					for (var x = 0; x < size.x; x++)
					{
						var index = x + y * size.x;
						var coord = matrix.MultiplyPoint(targetCorner + targetStepX * x + targetStepY * y) - bcorner;

						coord.x *= bscaleX;
						coord.y *= bscaleY;

						if (coord.x >= 0.0f && coord.y >= 0.0f && coord.x < 1.0f && coord.y < 1.0f)
						{
							var pixel  = pixels[index];
							var opixel = otexture.GetPixelBilinear(coord.x, coord.y);

							pixel.a = 1.0f - ((1.0f - pixel.a) * (1.0f - opixel.a));

							pixels[index] = pixel;
						}
					}
				}

				if (otexture != spriteRenderer.sprite.texture)
				{
					Object.DestroyImmediate(otexture);
				}
			}
		}
	}
}