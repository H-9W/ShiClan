using System;
using System.Collections.Generic;

namespace 氏族
{
	public static class 世代
	{
		public const int 格数 = 19;

		public static readonly string[] 称 = new string[19]
		{
			"鼻祖", "远祖", "太祖", "烈祖", "天祖", "高祖", "曾祖", "祖", "父", "己",
			"子", "孙", "曾孙", "玄孙", "来孙", "晜孙", "仍孙", "云孙", "耳孙"
		};

		private static readonly Dictionary<long, int> 深表 = new Dictionary<long, int>();

		private const int 深表上限 = 20000;

		public static int 缓存条数
		{
			get
			{
				return 深表.Count;
			}
		}

		public static string 称谓(int 代)
		{
			return 称谓(代, 19);
		}

		public static string 称谓(int 代, int 格数)
		{
			if (格数 == 18)
			{
				if (代 >= 1 && 代 <= 9)
				{
					return 称[代 - 1];
				}
				if (代 >= 10 && 代 <= 18)
				{
					return 称[代];
				}
				return "第" + 代 + "代";
			}
			if (代 >= 1 && 代 <= 格数)
			{
				return 称[代 - 1];
			}
			return "第" + 代 + "代";
		}

		public static string 一句话(int 代)
		{
			if (代 < 1)
			{
				代 = 1;
			}
			if (代 <= 9)
			{
				return "上九代第 " + 代 + " 格（" + 称[代 - 1] + "）";
			}
			if (代 == 10)
			{
				return "己身这一格（宗子）";
			}
			if (代 <= 19)
			{
				return "下九代第 " + (代 - 9) + " 格（" + 称[代 - 1] + "）";
			}
			return "已出十八代，按第 " + 代 + " 代记数";
		}

		public static int 原深度(Actor a, int 递归)
		{
			if (a == null)
			{
				return -1;
			}
			if (递归 > 18)
			{
				return -1;
			}
			long id = ((NanoObject)a).id;
			int 有;
			if (深表.TryGetValue(id, out 有))
			{
				return 有;
			}
			深表[id] = -1;
			int 深 = -1;
			try
			{
				foreach (Actor 亲 in a.getParents())
				{
					if (亲 != null && ((NanoObject)亲).id != id)
					{
						int 父深 = 原深度(亲, 递归 + 1);
						if (父深 >= 0 && 父深 + 1 > 深)
						{
							深 = 父深 + 1;
						}
					}
				}
				if (深 < 0 && a.family != null)
				{
					Actor 祖 = a.family.getFounderFirst();
					if (祖 != null && ((NanoObject)祖).id != id)
					{
						int 祖深 = 原深度(祖, 递归 + 1);
						if (祖深 >= 0)
						{
							int 岁差 = 祖.age - a.age;
							if (岁差 < 0)
							{
								岁差 = 0;
							}
							深 = 祖深 + 岁差 / ((Settings.代距 < 1) ? 1 : Settings.代距);
						}
					}
				}
			}
			catch (Exception)
			{
				深 = -1;
			}
			if (深表.Count > 20000)
			{
				深表.Clear();
			}
			深表[id] = 深;
			return 深;
		}

		public static int 代(Actor a, 族档 档0)
		{
			int 深 = 原深度(a, 0);
			if (深 < 0)
			{
				深 = 档0.锚;
			}
			int 代 = 深 - 档0.锚 + 1;
			if (代 < 1)
			{
				代 = 1;
			}
			if (档0.代册 != null)
			{
				档0.代册[((NanoObject)a).id] = 代;
			}
			return 代;
		}

		public static void 清空()
		{
			深表.Clear();
		}
	}
}
