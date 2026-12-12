using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace 氏族
{
	public static class 导出
	{
		public static string 目录()
		{
			string 根 = ModEntry.模组目录;
			if (string.IsNullOrEmpty(根))
			{
				return "";
			}
			string 谱 = Path.Combine(根, "族谱");
			if (!Directory.Exists(谱))
			{
				Directory.CreateDirectory(谱);
			}
			return 谱;
		}

		public static string 一族(族行 行)
		{
			string 目 = 目录();
			if (目.Length == 0)
			{
				return "拿不到模组目录，导出没落地";
			}
			if (行 == null)
			{
				return "没有选中的氏族";
			}
			string 名 = 行.名.Replace("·", "·").Replace("/", "／").Replace("\\", "＼");
			string 文 = 写(行);
			string 路 = Path.Combine(目, 名 + "-族谱.txt");
			try
			{
				if (File.Exists(路))
				{
					路 = Path.Combine(目, 名 + "-族谱-" + DateTime.Now.ToString("MMdd-HHmm") + ".txt");
				}
				File.WriteAllText(路, 文, new UTF8Encoding(false));
				return "已导出：" + Path.GetFileName(路);
			}
			catch (Exception e)
			{
				return "导出失败：" + e.GetType().Name;
			}
		}

		public static string 全部()
		{
			string 目 = 目录();
			if (目.Length == 0)
			{
				return "拿不到模组目录，导出没落地";
			}
			if (读数.族表.Count == 0)
			{
				return "场上还没有本模组管得到的氏族";
			}
			StringBuilder 总 = new StringBuilder();
			总.AppendLine("氏族模组 v1.0.3 全族谱");
			总.AppendLine("导出时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			总.AppendLine();
			for (int i = 0; i < 读数.族表.Count; i++)
			{
				总.AppendLine(写(读数.族表[i]));
				总.AppendLine();
				总.AppendLine("────────────────");
				总.AppendLine();
			}
			string 路 = Path.Combine(目, "全族谱-" + DateTime.Now.ToString("MMdd-HHmm") + ".txt");
			try
			{
				File.WriteAllText(路, 总.ToString(), new UTF8Encoding(false));
				return "已导出 " + 读数.族表.Count + " 族的全谱：" + Path.GetFileName(路);
			}
			catch (Exception e)
			{
				return "导出失败：" + e.GetType().Name;
			}
		}


	public static string 文(族行 行)
	{
		return 写(行);
	}

	public static string 全族CSV()
	{
		string 目 = 目录();
		if (目.Length == 0)
		{
			return "拿不到模组目录，导出没落地";
		}
		if (读数.族表.Count == 0)
		{
			return "场上还没有本模组管得到的氏族";
		}
		StringBuilder 表 = new StringBuilder();
		表.Append("族名,在册人数,族长,最高代,字辈已用,字辈");
		for (int 代 = 1; 代 <= 19; 代++)
		{
			表.Append(",第" + 代 + "格");
		}
		表.AppendLine();
		for (int i = 0; i < 读数.族表.Count; i++)
		{
			族行 行 = 读数.族表[i];
			表.Append(引(行.名) + "," + 行.人数 + "," + 引(行.族长) + "," + Math.Max(1, 行.最高代) + "," + 行.已用辈 + "," + 引(行.字辈));
			for (int 代 = 1; 代 <= 19; 代++)
			{
				string 表名 = ((代 - 1 < 行.各代代表.Count) ? 行.各代代表[代 - 1] : "");
				表.Append("," + 引(((行.某代人数(代)) + " 人 " + 表名).Trim()));
			}
			表.AppendLine();
		}
		string 路 = Path.Combine(目, "氏族总表-" + DateTime.Now.ToString("MMdd-HHmm") + ".csv");
		try
		{
			File.WriteAllText(路, 表.ToString(), new UTF8Encoding(true));
			return "已导出 CSV（" + 读数.族表.Count + " 族）：" + Path.GetFileName(路);
		}
		catch (Exception ex)
		{
			return "导出失败：" + ex.GetType().Name;
		}
	}

	public static string 全族MD()
	{
		string 目 = 目录();
		if (目.Length == 0)
		{
			return "拿不到模组目录，导出没落地";
		}
		if (读数.族表.Count == 0)
		{
			return "场上还没有本模组管得到的氏族";
		}
		List<族行> 册 = new List<族行>();
		for (int i = 0; i < 读数.族表.Count; i++)
		{
			册.Add(读数.族表[i]);
		}
		for (int i2 = 1; i2 < 册.Count; i2++)
		{
			族行 手 = 册[i2];
			int k = i2 - 1;
			while (k >= 0 && 册[k].人数 < 手.人数)
			{
				册[k + 1] = 册[k];
				k--;
			}
			册[k + 1] = 手;
		}
		StringBuilder 文 = new StringBuilder();
		文.AppendLine("# 氏族总谱 · v1.0.3");
		文.AppendLine();
		文.AppendLine("导出时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "　｜　共 " + 册.Count + " 族");
		文.AppendLine();
		文.AppendLine("| # | 族名 | 在册 | 族长 | 最高代 | 字辈 |");
		文.AppendLine("| --- | --- | --- | --- | --- | --- |");
		for (int j = 0; j < 册.Count; j++)
		{
			族行 行 = 册[j];
			文.AppendLine("| " + (j + 1) + " | " + 行.名 + " | " + 行.人数 + " | " + 行.族长 + " | 第" + Math.Max(1, 行.最高代) + "代 | " + 行.字辈 + " |");
		}
		文.AppendLine();
		for (int m = 0; m < 册.Count; m++)
		{
			文.AppendLine("## " + 册[m].名);
			文.AppendLine();
			文.AppendLine("```");
			文.Append(写(册[m]));
			文.AppendLine("```");
			文.AppendLine();
		}
		string 路 = Path.Combine(目, "氏族总谱-" + DateTime.Now.ToString("MMdd-HHmm") + ".md");
		try
		{
			File.WriteAllText(路, 文.ToString(), new UTF8Encoding(false));
			return "已导出 Markdown（" + 册.Count + " 族）：" + Path.GetFileName(路);
		}
		catch (Exception ex)
		{
			return "导出失败：" + ex.GetType().Name;
		}
	}

	private static string 引(string 值)
	{
		if (值 == null)
		{
			return "";
		}
		if (值.IndexOf('"') >= 0 || 值.IndexOf(',') >= 0 || 值.IndexOf('\n') >= 0)
		{
			return "\"" + 值.Replace("\"", "\"\"") + "\"";
		}
		return 值;
	}

		private static string 写(族行 行)
		{
			StringBuilder 文 = new StringBuilder();
			文.AppendLine(行.名 + "\u3000族谱");
			文.AppendLine("在册 " + 行.人数 + " 人\u3000族长 " + 行.族长 + "\u3000最高第 " + Math.Max(1, 行.最高代) + " 代");
			文.AppendLine("字辈（十八字，今辈第 " + Math.Max(1, 行.已用辈) + " 字）：" + 行.字辈);
			文.AppendLine();
			文.AppendLine("祖宗十八代\u3000十九格");
			for (int 代 = 1; 代 <= 19; 代++)
			{
				int 人 = 行.某代人数(代);
				string 表 = ((代 - 1 < 行.各代代表.Count) ? 行.各代代表[代 - 1] : "");
				文.AppendLine(string.Format("第{0,2}格\u3000{1}\u3000{2} 人\u3000{3}", 代, (世代.称谓(代) + "\u3000").PadRight(6, '\u3000'), 人, string.IsNullOrEmpty(表) ? "—" : 表));
			}
			return 文.ToString();
		}
	}
}
