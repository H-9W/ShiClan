using System;
using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
	public static class 检测
	{
		public class 快照
		{
			public int 族;

			public int 在册;

			public int 可立;

			public int 非文明;

			public int 大宗;

			public int 最大;

			public int 坏读;

			public string 一句 = "还没扫";

			public float 时刻 = -999f;

			public bool 有效;
		}

		public const int 大宗线 = 60;

		public const float 寿命 = 2.5f;

		private static 快照 存 = new 快照();

		public static void 作废()
		{
			存.有效 = false;
		}

		public static 快照 取(bool 强)
		{
			if (!强 && 存.有效 && (存.族 != 读数.族数 || 存.在册 != 读数.总人))
			{
				存.有效 = false;
			}
			if (!强 && 存.有效 && Time.unscaledTime - 存.时刻 <= 2.5f)
			{
				return 存;
			}
			扫();
			return 存;
		}

		public static 快照 取()
		{
			return 取(false);
		}

		private static void 扫()
		{
			快照 新 = new 快照();
			新.时刻 = Time.unscaledTime;
			新.族 = 读数.族数;
			新.在册 = 读数.总人;
			for (int i = 0; i < 读数.族表.Count; i++)
			{
				族行 行2 = 读数.族表[i];
				if (行2 != null)
				{
					if (行2.人数 >= 60)
					{
						新.大宗++;
					}
					if (行2.人数 > 新.最大)
					{
						新.最大 = 行2.人数;
					}
				}
			}
			新.坏读 = ((容器.坏读数().Length > 0) ? 1 : 0);
			数立族(新);
新.一句 = "族 " + 新.族 + " ｜ 在册 " + 新.在册 + " 人 ｜ 可立 " + 新.可立 + " 人 ｜ 大宗 " + 新.大宗;
			新.有效 = true;
			存 = 新;
		}

		private static void 数立族(快照 新)
		{
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null)
			{
				return;
			}
			try
			{
				List<Actor> 人 = 容器.人物(box);
				for (int i = 0; i < 人.Count; i++)
				{
					Actor a = 人[i];
					if (a == null || !a.isSapient() || !a.isAdult() || a.isKing())
					{
						continue;
					}
					if (((BaseSimObject)a).kingdom == null || !((BaseSimObject)a).kingdom.isCiv())
					{
						if (a.clan == null)
						{
							新.非文明++;
						}
					}
					else if (a.clan == null)
					{
						新.可立++;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public static int 可立族()
		{
			return 取(false).可立;
		}

		public static int 最大族()
		{
			return 取(false).最大;
		}

		public static int 大宗数()
		{
			return 取(false).大宗;
		}

		public static string 一句话()
		{
			return 取(false).一句;
		}
	}
}
