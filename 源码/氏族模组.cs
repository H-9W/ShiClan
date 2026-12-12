using System;
using System.IO;
using NeoModLoader.api;
using UnityEngine;

namespace 氏族
{
	public class ModEntry : BasicMod<ModEntry>
	{
		public const string 版本 = "1.0.3";

		public const string 组 = "shiclan_main";

		public const string 键启用 = "shiclan_enabled";

		public const string 键接管 = "shiclan_take_names";

		public const string 键代距 = "shiclan_gen_gap";

		public const string 键循环 = "shiclan_zi_cycle";

		public const string 键女子 = "shiclan_female_gen";

		public const string 键长名 = "shiclan_long_clan";

		public const string 键他族 = "shiclan_style_other";

		public const string 键实时 = "shiclan_live_watch";

		public const string 键热键 = "shiclan_hotkey";

		public const string 键自动开 = "shiclan_open_on_load";

		public const string 键风格 = "shiclan_name_style";

		public const int 键总数 = 11;

		public static ModEntry 实;

		public static string 阶段 = "还没装载";

		public static string 最近说 = "";

		public static string 模组目录 = "";

		private int 帧;

		private bool 已建界面;

		private int 界面重试;

		private bool 已自动开;

		private static bool 已导出;

		public override void Init()
		{
			实 = this;
			阶段 = "Init 已进";
			说("阶段 Init：氏族模组 v1.0.3 进了游戏");
		}

		protected override void OnModLoad()
		{
			阶段 = "OnModLoad 已进";
			try
			{
				模组目录 = ((base.GetDeclaration() == null) ? "" : base.GetDeclaration().FolderPath);
			}
			catch (Exception)
			{
				模组目录 = "";
			}
			说("阶段 OnModLoad：模组目录 " + ((模组目录.Length == 0) ? "拿不到" : 模组目录));
			string 词条读数;
			中文.补一次(out 词条读数);
			说("中文补录：" + 词条读数);
			try
			{
				Settings.装载(base.GetConfig());
				说("阶段 OnModLoad：配置 " + Settings.最近一次 + " ｜ " + Settings.摘要());
			}
			catch (Exception e)
			{
				说("配置读失败（用代码默认值）：" + e.GetType().Name + " " + e.Message);
			}
		}

		public override void PostInit()
		{
			阶段 = "PostInit 已进";
			图标.注入(模组目录);
			说("阶段 PostInit：图标 " + 图标.最近读数);
			确保中文();
			导出语言包();
			建界面();
			说("阶段 PostInit：界面 " + (已建界面 ? "已建" : "未建，进游戏后每 2 秒重试"));
		}

		private static void 确保中文()
		{
			try
			{
				LocalizedTextManager 表 = LocalizedTextManager.instance;
				if (表 != null)
				{
					string 现 = 表.language;
					if (现 != "cz")
					{
						表.setLanguage("cz");
						说("语言从「" + ((现 == null) ? "空" : 现) + "」切成 cz（简体中文）");
					}
				}
			}
			catch (Exception e)
			{
				说("切语言失败：" + e.GetType().Name + " " + e.Message);
			}
		}

		private static void 导出语言包()
		{
			if (已导出 || 模组目录.Length == 0)
			{
				return;
			}
			已导出 = true;
			try
			{
				string 目录 = Path.Combine(模组目录, "工具", "out");
				if (!Directory.Exists(目录))
				{
					Directory.CreateDirectory(目录);
				}
				string 读;
				中文.导出键表(Path.Combine(目录, "键表.txt"), out 读);
				说("语言包：" + 读);
			}
			catch (Exception e)
			{
				说("导出语言包失败：" + e.GetType().Name + " " + e.Message);
			}
		}

		private void 建界面()
		{
			if (!族谱窗.已建)
			{
				string 窗读数;
				if (!族谱窗.建(out 窗读数))
				{
					说("族谱窗没建起来：" + 窗读数);
					return;
				}
				说("族谱窗：" + 窗读数);
			}
			string 页读数;
			if (!页签.建(out 页读数))
			{
				if (界面重试 <= 1 || 界面重试 % 10 == 0)
				{
					说("界面重试第 " + 界面重试 + " 次：" + 页读数);
				}
			}
			else
			{
				说("页签：" + 页读数);
				已建界面 = 族谱窗.已建 && 页签.已建;
			}
		}

		private void Update()
		{
			try
			{
				帧++;
				族谱窗.每帧();
				族谱窗.自检开窗();
				if (Settings.热键开窗 && Input.GetKeyDown((KeyCode)289))
				{
					族谱窗.切换();
				}
				if (!已建界面 && (object)(object)MapBox.instance != (object)null && 帧 % 60 == 0 && 界面重试 < 120)
				{
					界面重试++;
					建界面();
				}
				if (帧 % 20 == 0 && Settings.启用 && Settings.接管名牌)
				{
					改名.一跳();
				}
				if (帧 % 60 == 0)
				{
					读数.采集();
				}
				if (帧 % 60 == 30)
				{
					族谱窗.心跳();
				}
			}
			catch (Exception e)
			{
				说("Update 抛了（本轮跳过）：" + e.GetType().Name + " " + e.Message);
			}
		}

		public static void 说(string 文)
		{
			最近说 = 文;
			try
			{
				if ((object)(object)实 != (object)null)
				{
					BasicMod<ModEntry>.LogInfo("[氏族] " + 文);
				}
				else
				{
					Debug.Log((object)("[氏族] " + 文));
				}
			}
			catch (Exception)
			{
			}
		}

		public static string 自检()
		{
			return "v1.0.3 ｜ 阶段 " + 阶段 + " ｜ 目录 " + ((模组目录.Length == 0) ? "—" : 模组目录) + " ｜ 图标 " + 图标.命中数 + "/" + 图标.全部名.Length + " ｜ 窗 " + (族谱窗.已建 ? "已建" : "未建") + " ｜ 页签 " + (页签.已建 ? "已建" : "未建") + " ｜ 档 " + 命名.档数 + " ｜ 深度缓存 " + 世代.缓存条数 + " ｜ 记着 " + 改名.记着数;
		}
	}
}
