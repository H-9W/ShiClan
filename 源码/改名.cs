using System;
using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
	public static class 改名
	{
		public delegate string 名法<T>(T 个, int 盐);

		private static readonly Dictionary<string, NanoObject> 改过 = new Dictionary<string, NanoObject>();

		private static readonly Dictionary<string, string> 旧名 = new Dictionary<string, string>();

		public static int 扫;

		public static int 改;

		public static int 重;

		public static int 未;

		public static string 最近回执 = "还没动过";

		public static bool 名字已改;

		private static int 轮;

		public const int 人物限额 = 400;

		public static int 记着数
		{
			get
			{
				return 改过.Count;
			}
		}

		public static void 一跳()
		{
			if (!Settings.启用 || !Settings.接管名牌)
			{
				return;
			}
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null)
			{
				最近回执 = "世界还没加载（MapBox.instance 为 null），本轮没动";
				return;
			}
			容器.开局();
			扫 = 0;
			改 = 0;
			重 = 0;
			未 = 0;
			一册<Clan>(容器.世族(box), "世族", (名法<Clan>)((Clan c, int 盐) => 命名.氏族名(c)), true);
			一册<Family>(容器.家族(box), "家族", (名法<Family>)((Family f, int 盐) => 命名.家族名(f, f.getAlpha())), true);
			一册<Kingdom>(容器.王国(box), "王国", (名法<Kingdom>)((Kingdom k, int 盐) => 命名.王国名(k, 盐)), true);
			一册<City>(容器.城市(box), "城市", (名法<City>)((City c, int 盐) => 命名.城市名(c, 盐)), true);
			一册<Culture>(容器.文明(box), "文明", (名法<Culture>)((Culture c, int 盐) => 命名.文明名(c, 盐)), true);
			一册<Language>(容器.语言(box), "语言", (名法<Language>)((Language l, int 盐) => 命名.语言名(l, 盐)), true);
			一册<Religion>(容器.宗教(box), "宗教", (名法<Religion>)((Religion r, int 盐) => 命名.宗教名(r, 盐)), true);
			一册<Alliance>(容器.联盟(box), "联盟", (名法<Alliance>)((Alliance al, int 盐) => 命名.联盟名(al, 盐)), true);
			一册<Subspecies>(容器.亚种(box), "亚种", (名法<Subspecies>)((Subspecies s, int 盐) => 命名.亚种名(s, 盐)), true);
			人物册(box);
			齐人物(box);
			如果改过();
		}

		private static void 如果改过()
		{
			名字已改 = 名字已改 || 改 > 0;
			最近回执 = "名牌层：扫 " + 扫 + "｜改 " + 改 + "｜重 " + 重 + "｜翻不动 " + 未 + ((容器.坏读数().Length > 0) ? ("｜" + 容器.坏读数()) : "");
		}

		private static int 一册<T>(List<T> 册, string 类, 名法<T> 造, bool 分册回执 = true) where T : NanoObject
		{
			HashSet<string> 用过 = new HashSet<string>();
			for (int i = 0; i < 册.Count; i++)
			{
				if (册[i] == null)
				{
					continue;
				}
				string 现 = ((NanoObject)册[i]).name;
				if (!string.IsNullOrEmpty(现))
				{
					用过.Add(现);
					if (有中文(现))
					{
						占位(类, (NanoObject)(object)册[i], 现);
					}
				}
			}
			int 本册改 = 0;
			int 本册重 = 0;
			int 本册未 = 0;
			for (int j = 0; j < 册.Count; j++)
			{
				T 个 = 册[j];
				if (个 == null)
				{
					continue;
				}
				扫++;
				string 旧 = ((NanoObject)个).name;
				if (有中文(旧))
				{
					continue;
				}
				string 新 = null;
				for (int 试 = 0; 试 < 12; 试++)
				{
					string 候;
					try
					{
						候 = 造(个, 试);
					}
					catch (Exception)
					{
						候 = null;
					}
					if (!string.IsNullOrEmpty(候))
					{
						新 = 候;
						if (!用过.Contains(候))
						{
							break;
						}
						if (试 == 11)
						{
							本册重++;
						}
					}
				}
				if (string.IsNullOrEmpty(新))
				{
					本册未++;
					continue;
				}
				用过.Add(新);
				string 键 = 类 + "#" + ((NanoObject)个).id;
				try
				{
					((NanoObject)个).setName(新, false);
					改过[键] = (NanoObject)(object)个;
					旧名[键] = ((旧 == null) ? "" : 旧);
					本册改++;
				}
				catch (Exception)
				{
					本册未++;
					改过.Remove(键);
					旧名.Remove(键);
				}
			}
			改 += 本册改;
			重 += 本册重;
			未 += 本册未;
			if (分册回执 && (本册改 > 0 || 本册未 > 0))
			{
				ModEntry.说("名牌·" + 类 + "：扫 " + 册.Count + "｜改 " + 本册改 + "｜重 " + 本册重 + "｜翻不动 " + 本册未);
			}
			return 本册改;
		}

		private static int 人物册(MapBox box)
		{
			List<Actor> 册 = 容器.人物(box);
			if (册 == null)
			{
				return 0;
			}
			HashSet<string> 用过 = new HashSet<string>();
			for (int i = 0; i < 册.Count; i++)
			{
				Actor a = 册[i];
				if (a != null)
				{
					string 现 = ((NanoObject)a).name;
					if (!string.IsNullOrEmpty(现))
					{
						用过.Add(现);
					}
				}
			}
			int 本册改 = 0;
			int 本册重 = 0;
			int 本册未 = 0;
			for (int j = 0; j < 册.Count; j++)
			{
				Actor a2 = 册[j];
				if (a2 == null)
				{
					continue;
				}
				扫++;
				if (!a2.isSapient())
				{
					continue;
				}
				string 旧 = ((NanoObject)a2).name;
				if (有中文(旧) || 本册改 >= 400)
				{
					continue;
				}
				string 新 = null;
				for (int 试 = 0; 试 < 12; 试++)
				{
					string 候 = null;
					try
					{
						候 = 命名.人名(a2);
					}
					catch (Exception)
					{
						候 = null;
					}
					if (!string.IsNullOrEmpty(候))
					{
						新 = 候;
						if (!用过.Contains(候))
						{
							break;
						}
						if (试 == 11)
						{
							本册重++;
						}
					}
				}
				if (string.IsNullOrEmpty(新))
				{
					本册未++;
					continue;
				}
				用过.Add(新);
				string 键 = "人物#" + ((NanoObject)a2).id;
				try
				{
					((NanoObject)a2).setName(新, false);
					改过[键] = (NanoObject)(object)a2;
					旧名[键] = ((旧 == null) ? "" : 旧);
					本册改++;
				}
				catch (Exception)
				{
					本册未++;
					改过.Remove(键);
					旧名.Remove(键);
				}
			}
			改 += 本册改;
			重 += 本册重;
			未 += 本册未;
			if (本册改 > 0 || 本册未 > 0)
			{
				ModEntry.说("名牌·人物：扫 " + 册.Count + "｜改 " + 本册改 + "｜重 " + 本册重 + "｜翻不动 " + 本册未 + ((册.Count > 400) ? ("（本轮限额 " + 400 + "）") : ""));
			}
			return 本册改;
		}

		private static void 齐人物(MapBox box)
		{
			List<Actor> 册 = 容器.人物(box);
			轮++;
			if (轮 == 1 || 轮 % 3 == 0)
			{
				try
				{
					命名.校齐();
				}
				catch (Exception)
				{
				}
			}
			int 本改 = 0;
			for (int i = 0; i < 册.Count && 本改 < 200; i++)
			{
				Actor a = 册[i];
				if (a == null || !a.isSapient() || (a.clan == null && a.family == null))
				{
					continue;
				}
				string 现 = ((NanoObject)a).name;
				if (!有中文(现) || 现.Length < 2)
				{
					continue;
				}
				族档 档0;
				try
				{
					档0 = 命名.档(a);
				}
				catch (Exception)
				{
					continue;
				}
				if (档0.类 != "人类")
				{
					continue;
				}
				string 姓 = 档0.姓;
				if (string.IsNullOrEmpty(姓) || 现.Substring(0, 1) == 姓)
				{
					continue;
				}
				try
				{
					string 新 = 命名.重取(a);
					if (!string.IsNullOrEmpty(新) && !(新 == 现))
					{
						((NanoObject)a).setName(新, false);
						string 键 = "人物#" + ((NanoObject)a).id;
						改过[键] = (NanoObject)(object)a;
						旧名[键] = 现;
						本改++;
						改++;
					}
				}
				catch (Exception)
				{
				}
			}
			if (本改 > 0)
			{
				ModEntry.说("名牌·齐姓：把 " + 本改 + " 个人的姓拉回族/家的姓");
			}
		}

		private static void 占位(string 类, NanoObject 个, string 现)
		{
			string 键 = 类 + "#" + 个.id;
			if (!改过.ContainsKey(键))
			{
				改过[键] = 个;
				旧名[键] = "";
			}
		}

		public static bool 有中文(string 名)
		{
			if (string.IsNullOrEmpty(名))
			{
				return false;
			}
			foreach (char c in 名)
			{
				if (c >= '一' && c <= '鿿')
				{
					return true;
				}
			}
			return false;
		}

		public static string 还原全部()
		{
			int 回 = 0;
			int 失 = 0;
			List<string> 键们 = new List<string>();
			foreach (KeyValuePair<string, NanoObject> item in 改过)
			{
				键们.Add(item.Key);
			}
			for (int i = 0; i < 键们.Count; i++)
			{
				string 键 = 键们[i];
				NanoObject 个;
				string 旧;
				if (!改过.TryGetValue(键, out 个) || 个 == null)
				{
					改过.Remove(键);
					旧名.Remove(键);
				}
				else if (旧名.TryGetValue(键, out 旧) && !string.IsNullOrEmpty(旧))
				{
					try
					{
						个.setName(旧, false);
						回++;
					}
					catch (Exception)
					{
						失++;
					}
				}
			}
			改过.Clear();
			旧名.Clear();
			return "还原原名：退回 " + 回 + " 个" + ((失 > 0) ? ("，失败 " + 失 + " 个") : "") + "，榜单已清空";
		}
	}
}
