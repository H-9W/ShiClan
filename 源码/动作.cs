using System;
using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
	public static class 动作
	{
		public static long 最近族ID;

		public static string 立族()
		{
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null || box.clans == null)
			{
				return "立族失败：氏族容器读不到";
			}
			List<Actor> 人 = 容器.人物(box);
			int 新立 = 0;
			int 缺族 = 0;
			int 跳过 = 0;
			for (int i = 0; i < 人.Count; i++)
			{
				Actor a = 人[i];
				if (a == null || !a.isSapient() || !a.isAdult() || a.isKing())
				{
					continue;
				}
				if (((BaseSimObject)a).kingdom == null || !((BaseSimObject)a).kingdom.isCiv())
				{
					跳过++;
				}
				else
				{
					if (a.clan != null)
					{
						continue;
					}
					缺族++;
					if (新立 >= 40)
					{
						continue;
					}
					try
					{
						Clan 族 = box.clans.newClan(a, true);
						if (族 != null && a.clan == 族)
						{
							新立++;
						}
					}
					catch (Exception e)
					{
						ModEntry.说("立族失败：" + 名(a) + " ｜ " + e.GetType().Name);
					}
				}
			}
			读数.采集();
			return "立族：新立 " + 新立 + " 族（无族文明成人 " + 缺族 + " 人，单次上限 40） ｜ 非文明单位跳过 " + 跳过 + " ｜ 现共 " + 读数.族数 + " 族";
		}

		public static List<Actor> 候选人(int 起, int 数)
		{
			List<Actor> 出 = new List<Actor>();
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null)
			{
				return 出;
			}
			List<Actor> 人 = 容器.人物(box);
			List<Actor> 合 = new List<Actor>();
			for (int k = 0; k < 人.Count; k++)
			{
				Actor a = 人[k];
				if (a != null && a.isSapient() && a.isAdult() && !a.isKing() && ((BaseSimObject)a).kingdom != null && ((BaseSimObject)a).kingdom.isCiv() && a.clan == null)
				{
					合.Add(a);
				}
			}
			for (int j = 1; j < 合.Count; j++)
			{
				Actor 手 = 合[j];
				int l = j - 1;
				while (l >= 0 && 合[l].age < 手.age)
				{
					合[l + 1] = 合[l];
					l--;
				}
				合[l + 1] = 手;
			}
			for (int i = 起; i < 合.Count; i++)
			{
				if (出.Count >= 数)
				{
					break;
				}
				出.Add(合[i]);
			}
			return 出;
		}

		public static string 立族(Actor a, string 族名, string 姓, string 聚落, string 首诗, int 格数)
		{
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null || box.clans == null)
			{
				return "立族失败：氏族容器读不到";
			}
			if (a == null)
			{
				return "立族失败：没选族长";
			}
			if (!a.isSapient() || !a.isAdult() || a.isKing())
			{
				return "立族失败：" + 名(a) + " 不满足（会思考/成年/非国王）";
			}
			if (((BaseSimObject)a).kingdom == null || !((BaseSimObject)a).kingdom.isCiv())
			{
				return "立族失败：" + 名(a) + " 不在文明王国里";
			}
			if (a.clan != null)
			{
				return "立族失败：" + 名(a) + " 已经有族了";
			}
			string 原名 = 名(a);
			Clan 族 = null;
			try
			{
				族 = box.clans.newClan(a, true);
			}
			catch (Exception e)
			{
				return "立族失败：" + 名(a) + " ｜ " + e.GetType().Name + " " + e.Message;
			}
			if (族 == null || a.clan != 族)
			{
				return "立族失败：" + 名(a) + " 没被挂进新族";
			}
			最近族ID = ((NanoObject)族).id;
			string 名报 = "";
			string 用名 = 族名;
			try
			{
				if (string.IsNullOrEmpty(用名))
				{
					用名 = 命名.氏族名(族);
				}
				用名 = 命名.避重(族, 用名);
				命名.定族(族, 用名, 姓, 聚落, 首诗, 格数);
			}
			catch (Exception e2)
			{
				名报 = " ｜ 取名没成：" + e2.GetType().Name + " " + e2.Message;
			}
			try
			{
				if (!string.IsNullOrEmpty(姓) && 原名.Length > 1 && 原名.Substring(0, 1) == 姓)
				{
					命名.钉名(a, 原名);
				}
				else
				{
					string 新名 = 命名.人名(a);
					if (!string.IsNullOrEmpty(新名))
					{
						((NanoObject)a).setName(新名, false);
					}
				}
			}
			catch (Exception)
			{
			}
			读数.采集();
			检测.作废();
			string 族真名 = "";
			try
			{
				族真名 = 命名.氏族名(族);
			}
			catch (Exception)
			{
			}
			return "立族：" + (string.IsNullOrEmpty(用名) ? 族真名 : 用名) + "（族长 " + 名(a) + "，" + ((格数 == 18) ? "18 格" : "19 格") + "）" + 名报;
		}

		public static string 续辈()
		{
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null)
			{
				return "续辈失败：世界还没加载";
			}
			List<Actor> 人 = 容器.人物(box);
			int 补 = 0;
			int 过 = 0;
			int 失 = 0;
			for (int i = 0; i < 人.Count; i++)
			{
				Actor a = 人[i];
				if (a == null || !a.isSapient() || a.clan == null)
				{
					continue;
				}
				if (改名.有中文(((NanoObject)a).name))
				{
					过++;
					continue;
				}
				try
				{
					string 新 = 命名.人名(a);
					if (!string.IsNullOrEmpty(新))
					{
						((NanoObject)a).setName(新, false);
						补++;
					}
				}
				catch (Exception)
				{
					失++;
				}
			}
			读数.采族谱();
			return "续辈：补名 " + 补 + " 人 ｜ 本已有中文名 " + 过 + " 人" + ((失 > 0) ? (" ｜ 失败 " + 失) : "");
		}

		public static string 还原()
		{
			string 回 = 改名.还原全部();
			读数.采集();
			return 回;
		}

		public static string 名(Actor a)
		{
			if (a == null)
			{
				return "null";
			}
			return string.IsNullOrEmpty(((NanoObject)a).name) ? "无名者" : ((NanoObject)a).name;
		}
	}
}
