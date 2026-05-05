using PaintIn3D;
using System.Collections.Generic;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class CwPaintDecalFrameReader : MonoBehaviour
{
    public CwPaintDecal cwPaintDecal;

    public Texture2D shapeFrame;
    public List<Texture2D> shapeS;
    public int frameWide;
    public float frameSpeed;
    public float frameInterval;
    public float frameTime;
    public int frameIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        frameInterval = 1 / frameSpeed;

        shapeS = new List<Texture2D>();



        int tileWidth = shapeFrame.width / frameWide;
        int tileHeight = shapeFrame.height / frameWide;

        for (int y = frameWide-1; y >= 0; y--)
        {
            for (int x = 0; x < frameWide; x++)
            {
                // 计算当前小块的像素起始坐标
                int startX = x * tileWidth;
                int startY = y * tileHeight;

                Color[] pixels = shapeFrame.GetPixels(startX, startY, tileWidth, tileHeight);

                // 创建新Texture2D，与原纹理格式一致（若格式特殊可改为ARGB32）
                Texture2D tile = new Texture2D(tileWidth, tileHeight, TextureFormat.RGBA32, false);
                tile.SetPixels(pixels);
                tile.Apply();

                // 命名便于调试
                tile.name = $"Tile_{x}_{y}";

                shapeS.Add(tile);
            }
        }
        cwPaintDecal.Shape = shapeS[frameIndex];

    }

    // Update is called once per frame
    void Update()
    {
        frameTime += Time.deltaTime;
        if (frameTime>= frameInterval)
        {
            frameTime -= frameInterval;
            if (frameIndex< frameWide* frameWide-1)
            {
                frameIndex++;
            }
        }
        cwPaintDecal.Shape = shapeS[frameIndex];
    }


}
