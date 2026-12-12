using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace 氏族
{
	public static class 中文
	{
		public static readonly string[][] 表 = new string[16][]
		{
			new string[2] { "shiclan_main", "氏族" },
			new string[2] { "shiclan_enabled", "启用氏族模组" },
			new string[2] { "shiclan_take_names", "接管场上名牌（全改中文）" },
			new string[2] { "shiclan_gen_gap", "代距（几年算一代）" },
			new string[2] { "shiclan_zi_cycle", "字辈满十八代后循环" },
			new string[2] { "shiclan_female_gen", "女子也取辈字" },
			new string[2] { "shiclan_long_clan", "长氏族名（郡望＋姓＋氏）" },
			new string[2] { "shiclan_style_other", "非人族也走中式" },
			new string[2] { "shiclan_live_watch", "实时补名（新出生也起中文名）" },
			new string[2] { "shiclan_hotkey", "F8 开合族谱窗" },
			new string[2] { "shiclan_open_on_load", "进世界自动展开族谱" },
			new string[2] { "shiclan_tab_name", "氏族" },
			new string[2] { "shiclan_tab_desc", "中式氏族、字辈起名、十八代族谱" },
			new string[2] { "shiclan_tab_option", "氏族" },
			new string[2] { "shiclan_tab_button", "打开族谱" },
			new string[2] { "shiclan_win_title", "氏族 · 族谱" }
		};

		private static readonly HashSet<string> 已录 = new HashSet<string>();

		public static bool 语言表就绪()
		{
			return LocalizedTextManager.instance != null;
		}

		public static Font 字体()
		{
			try
			{
				LocalizedTextManager 表2 = LocalizedTextManager.instance;
				if (表2 != null && (object)(object)表2.simplified_chinese_font != (object)null)
				{
					return 表2.simplified_chinese_font;
				}
				return LocalizedTextManager.current_font;
			}
			catch (Exception)
			{
				return null;
			}
		}

		public static int[] 补一次(out string 读数)
		{
			int 成 = 0;
			List<string> 掉 = new List<string>();
			for (int i = 0; i < 表.Length; i++)
			{
				string 键 = 表[i][0];
				if (已录.Contains(键))
				{
					成++;
					continue;
				}
				try
				{
					LocalizedTextManager.add(键, 表[i][1], true, "shiclan", false);
				}
				catch (Exception e)
				{
					读数 = "add 抛了：" + e.GetType().Name + " " + e.Message;
					return new int[2] { 0, 表.Length };
				}
				if (LocalizedTextManager.stringExists(键))
				{
					已录.Add(键);
					成++;
				}
				else
				{
					掉.Add(键);
				}
			}
			读数 = "写入 " + 成 + "/" + 表.Length + ((掉.Count > 0) ? ("，没落进去：" + string.Join("、", 掉.ToArray())) : "，全部回读命中");
			return new int[2] { 成, 表.Length };
		}

		public static string 取(string 键, string 退路)
		{
			try
			{
				if (LocalizedTextManager.stringExists(键))
				{
					string 文 = LocalizedTextManager.getText(键, (Text)null, false);
					if (!string.IsNullOrEmpty(文))
					{
						return 文;
					}
				}
			}
			catch (Exception)
			{
			}
			return 退路;
		}

		public static int 导出键表(string 路径, out string 读数)
		{
			读数 = "";
			try
			{
				LocalizedTextManager 表2 = LocalizedTextManager.instance;
				if (表2 == null)
				{
					读数 = "语言表还没起来";
					return 0;
				}
				List<string> 行 = new List<string>();
				int 计 = 0;
				foreach (string 键 in LocalizedTextManager.getKeys())
				{
					string 值 = "";
					try
					{
						值 = LocalizedTextManager.getText(键, (Text)null, false);
					}
					catch (Exception)
					{
						值 = "";
					}
					if (值 == null)
					{
						值 = "";
					}
					行.Add(键 + "\t" + 值.Replace("\n", "\\n").Replace("\r", ""));
					计++;
				}
				行.Sort(StringComparer.Ordinal);
				File.WriteAllText(路径, string.Join("\n", 行.ToArray()), Encoding.UTF8);
				读数 = "键表 " + 计 + " 条 → " + 路径;
			}
			catch (Exception e)
			{
				读数 = "导出键表抛了：" + e.GetType().Name + " " + e.Message;
			}
			return 0;
		}
	}
}
