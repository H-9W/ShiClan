using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
    // 圆角贴图工厂：运行时画一张白色圆角矩形，做成九宫格 Sprite。
    // 为什么不用游戏自带的贴图：游戏那几张都是带描边的暗色框图，做不出 ColorOS 那种
    // 大圆角、无描边、靠明度分层的卡片。自己画一张白的，颜色由 Image.color 决定，
    // 一套贴图能染出底、卡、条、胶囊四种。
    public static class 圆角
    {
        private static readonly Dictionary<int, Sprite> 池 = new Dictionary<int, Sprite>();

        public static Sprite 取(int 半径)
        {
            if (半径 < 2)
            {
                半径 = 2;
            }
            Sprite 有 = null;
            if (池.TryGetValue(半径, out 有) && 有 != null)
            {
                return 有;
            }
            int 边 = 半径 * 2 + 8;
            Texture2D 图 = new Texture2D(边, 边, TextureFormat.ARGB32, false);
            图.filterMode = FilterMode.Bilinear;
            图.wrapMode = TextureWrapMode.Clamp;
            float 角 = 半径;
            for (int y = 0; y < 边; y++)
            {
                for (int x = 0; x < 边; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float dx = 0f;
                    float dy = 0f;
                    if (px < 角)
                    {
                        dx = 角 - px;
                    }
                    else if (px > 边 - 角)
                    {
                        dx = px - (边 - 角);
                    }
                    if (py < 角)
                    {
                        dy = 角 - py;
                    }
                    else if (py > 边 - 角)
                    {
                        dy = py - (边 - 角);
                    }
                    float 距 = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(角 + 0.5f - 距);
                    图.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            图.Apply();
            Vector4 九宫 = new Vector4(角, 角, 角, 角);
            有 = Sprite.Create(图, new Rect(0f, 0f, 边, 边), new Vector2(0.5f, 0.5f), 100f, 0,
                 SpriteMeshType.FullRect, 九宫);
            有.name = "shiclan_round_" + 半径;
            池[半径] = 有;
            return 有;
        }

        // 胶囊：半径跟着高度走，做出来的两端就是半圆。
        public static Sprite 胶囊(float 高)
        {
            int 半径 = Mathf.RoundToInt(高 / 2f);
            return 取(半径);
        }
    }
}
