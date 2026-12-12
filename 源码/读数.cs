using System;
using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
	public static class 读数
	{
		public static readonly List<族行> 族表 = new List<族行>();

		public static long 选中ID;

		public static int 族数;

		public static int 总人;

		public static string 最近 = "还没采";

		public static string 最近谱 = "";

		private static int 报过;

		public static void 采集()
		{
			MapBox box = MapBox.instance;
			族表.Clear();
			if ((object)(object)box == (object)null)
			{
				族数 = 0;
				总人 = 0;
				最近 = "世界未加载";
				return;
			}
			容器.开局();
			命名.校齐();
			List<Clan> 册 = 容器.世族(box);
			族数 = 册.Count;
			总人 = 0;
			for (int i = 0; i < 册.Count; i++)
			{
				Clan c = 册[i];
				if (c != null)
				{
					族行 行 = new 族行();
					行.族 = c;
					try
					{
						行.名 = 命名.氏族名(c);
						行.人数 = ((MetaObject<ClanData>)(object)c).countUnits();
						Actor 长 = (c.hasChief() ? c.getChief() : null);
						行.族长 = ((长 == null) ? "无族长" : (string.IsNullOrEmpty(((NanoObject)长).name) ? "无名" : ((NanoObject)长).name));
						总人 += 行.人数;
					}
					catch (Exception e)
					{
						行.名 = "（读不到：" + e.GetType().Name + "）";
					}
					族表.Add(行);
				}
			}
			族表.Sort((族行 a, 族行 b) => b.人数 - a.人数);
			校准选中();
			采族谱();
			最近 = "氏族 " + 族数 + " 族 ｜ 在册 " + 总人 + " 人" + ((容器.坏读数().Length > 0) ? (" ｜ 读不到：" + 容器.坏读数()) : "");
			报一次(box);
		}

		private static void 报一次(MapBox box)
		{
			if (报过 > 0)
			{
				return;
			}
			List<Clan> 众 = 容器.世族(box);
			List<Family> 家 = 容器.家族(box);
			if (众.Count == 0 && 家.Count == 0)
			{
				return;
			}
			报过 = 1;
			ModEntry.说("姓账：族 " + 众.Count + " 个，家 " + 家.Count + " 个");
			for (int j = 0; j < 众.Count && j < 6; j++)
			{
				Clan c = 众[j];
				if (c != null)
				{
					Actor 长2 = null;
					string 长名2 = "无族长";
					try
					{
						长2 = (c.hasChief() ? c.getChief() : null);
						长名2 = ((长2 == null) ? "无族长" : ((NanoObject)长2).name);
					}
					catch (Exception)
					{
					}
					string 档姓 = "";
					try
					{
						档姓 = 命名.取族档(c).姓;
					}
					catch (Exception)
					{
					}
					try
					{
						ModEntry.说("姓账·族：" + ((NanoObject)c).name + " ｜ 族长 " + 长名2 + " ｜ 主姓 " + 命名.族主姓(c) + " ｜ 档姓 " + 档姓 + " ｜ 定名 " + 命名.取族档(c).自定名);
					}
					catch (Exception)
					{
					}
				}
			}
			for (int i = 0; i < 家.Count && i < 4; i++)
			{
				Family f = 家[i];
				if (f != null)
				{
					Actor 长 = null;
					string 长名 = "无家长";
					try
					{
						长 = f.getAlpha();
						长名 = ((长 == null) ? "无家长" : ((NanoObject)长).name);
					}
					catch (Exception)
					{
					}
					try
					{
						ModEntry.说("姓账·家：" + ((NanoObject)f).name + " ｜ 家长 " + 长名 + " ｜ 主姓 " + 命名.家主姓(f, 长) + " ｜ 档姓 " + 命名.取家档(f, 长).姓);
					}
					catch (Exception)
					{
					}
				}
			}
		}

		private static void 校准选中()
		{
			if (族表.Count == 0)
			{
				选中ID = 0L;
				return;
			}
			for (int i = 0; i < 族表.Count; i++)
			{
				if (族表[i].族 != null && ((NanoObject)族表[i].族).id == 选中ID)
				{
					return;
				}
			}
			选中ID = ((NanoObject)族表[0].族).id;
		}

		public static 族行 选中()
		{
			for (int i = 0; i < 族表.Count; i++)
			{
				if (族表[i].族 != null && ((NanoObject)族表[i].族).id == 选中ID)
				{
					return 族表[i];
				}
			}
			return (族表.Count > 0) ? 族表[0] : null;
		}

		public static string 下一族()
		{
			if (族表.Count == 0)
			{
				采集();
			}
			if (族表.Count == 0)
			{
				return "场上还没有氏族：先按「立族」";
			}
			int 位 = 0;
			for (int i = 0; i < 族表.Count; i++)
			{
				if (族表[i].族 != null && ((NanoObject)族表[i].族).id == 选中ID)
				{
					位 = i;
					break;
				}
			}
			位 = (位 + 1) % 族表.Count;
			选中ID = ((NanoObject)族表[位].族).id;
			采族谱();
			族行 行 = 族表[位];
			return "选中：" + 行.名 + "（" + 行.人数 + " 人，族长 " + 行.族长 + "）";
		}

		public static void 采族谱()
		{
			族行 行 = 选中();
			if (行 == null || 行.族 == null)
			{
				最近谱 = "没有选中的氏族";
				return;
			}
			for (int i = 0; i < 行.代分布.Length; i++)
			{
				行.代分布[i] = 0;
			}
			行.各代代表.Clear();
			for (int j = 0; j < 行.代分布.Length; j++)
			{
				行.各代代表.Add("");
			}
			行.最高代 = 0;
			int 总 = 0;
			try
			{
				族档 档0 = 命名.取族档(行.族);
				行.字辈 = 档0.字辈;
				行.格数 = ((档0.格数 == 18) ? 18 : 19);
				foreach (Actor a in ((MetaObject<ClanData>)(object)行.族).getUnits())
				{
					if (a != null)
					{
						int 代 = 世代.代(a, 档0);
						int 格 = ((代 >= 行.代分布.Length) ? (行.代分布.Length - 1) : 代);
						行.代分布[格]++;
						总++;
						if (代 > 行.最高代)
						{
							行.最高代 = 代;
						}
						if (格 < 行.各代代表.Count && string.IsNullOrEmpty(行.各代代表[格]))
						{
							行.各代代表[格] = (string.IsNullOrEmpty(((NanoObject)a).name) ? "无名" : ((NanoObject)a).name);
						}
					}
				}
				行.已用辈 = 档0.已用代;
			}
			catch (Exception e)
			{
				最近谱 = "算族谱抛了：" + e.GetType().Name + " " + e.Message;
				return;
			}
			最近谱 = "族谱：" + 行.名 + " ｜ 在册 " + 总 + " 人 ｜ 最高第 " + 行.最高代 + " 代";
		}

		public static string 总览()
		{
			return 最近;
		}
	}
}
