using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace 氏族
{
	public static class 图标
	{
		public const string 前缀 = "shiclan/icon/";

		public static readonly string[] 全部名 = new string[5] { "页签", "钮_立族", "钮_续辈", "钮_下一族", "钮_还原" };

		public static int 命中数;

		public static string 最近读数 = "还没注入";

		private static readonly List<string> 缺 = new List<string>();

		private static readonly FieldInfo 缓存字段 = typeof(SpriteTextureLoader).GetField("_cached_sprites", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

		private static void 移键(string 键)
		{
			try
			{
				if (!(缓存字段 == null))
				{
					Dictionary<string, Sprite> 表 = 缓存字段.GetValue(null) as Dictionary<string, Sprite>;
					if (表 != null)
					{
						表.Remove(键);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public static void 注入(string 模组目录)
		{
			if (string.IsNullOrEmpty(模组目录))
			{
				最近读数 = "模组目录为空，读不到 图标\\*.png";
				return;
			}
			string 目录 = Path.Combine(模组目录, "图标");
			命中数 = 0;
			缺.Clear();
			for (int i = 0; i < 全部名.Length; i++)
			{
				string 名 = 全部名[i];
				string 文件 = Path.Combine(目录, 名 + ".png");
				try
				{
					if (!File.Exists(文件))
					{
						缺.Add(名 + "(文件不在)");
						continue;
					}
					byte[] 字节 = File.ReadAllBytes(文件);
					移键("shiclan/icon/" + 名);
					SpriteTextureLoader.addSprite("shiclan/icon/" + 名, 字节);
					if ((object)(object)取(名) != (object)null)
					{
						命中数++;
					}
					else
					{
						缺.Add(名 + "(注入后读不到)");
					}
				}
				catch (Exception e)
				{
					缺.Add(名 + "(" + e.GetType().Name + ")");
				}
			}
			最近读数 = "自研图标：" + 命中数 + "/" + 全部名.Length + " 张" + ((缺.Count > 0) ? (" ｜ 没成：" + string.Join("、", 缺.ToArray())) : "，全部回读命中") + " ｜ 来源 " + 目录;
		}

		public static Sprite 取(string 名)
		{
			try
			{
				return SpriteTextureLoader.getSprite("shiclan/icon/" + 名);
			}
			catch (Exception)
			{
				return null;
			}
		}
	}
}
