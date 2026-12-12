using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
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
			if (池.TryGetValue(半径, out 有) && (object)(object)有 != (object)null)
			{
				return 有;
			}
			int 边 = 半径 * 2 + 8;
			Texture2D 图 = new Texture2D(边, 边, (TextureFormat)5, false);
			((Texture)图).filterMode = (FilterMode)1;
			((Texture)图).wrapMode = (TextureWrapMode)1;
			float 角 = 半径;
			for (int y = 0; y < 边; y++)
			{
				for (int x = 0; x < 边; x++)
				{
					float px = (float)x + 0.5f;
					float py = (float)y + 0.5f;
					float dx = 0f;
					float dy = 0f;
					if (px < 角)
					{
						dx = 角 - px;
					}
					else if (px > (float)边 - 角)
					{
						dx = px - ((float)边 - 角);
					}
					if (py < 角)
					{
						dy = 角 - py;
					}
					else if (py > (float)边 - 角)
					{
						dy = py - ((float)边 - 角);
					}
					float 距 = Mathf.Sqrt(dx * dx + dy * dy);
					float a = Mathf.Clamp01(角 + 0.5f - 距);
					图.SetPixel(x, y, new Color(1f, 1f, 1f, a));
				}
			}
			图.Apply();
			Vector4 九宫 = default(Vector4);
			九宫 = new Vector4(角, 角, 角, 角);
			有 = Sprite.Create(图, new Rect(0f, 0f, (float)边, (float)边), new Vector2(0.5f, 0.5f), 100f, 0u, (SpriteMeshType)0, 九宫);
			有.name = "shiclan_round_" + 半径;
			池[半径] = 有;
			return 有;
		}

		public static Sprite 胶囊(float 高)
		{
			int 半径 = Mathf.RoundToInt(高 / 2f);
			return 取(半径);
		}
	}
}
