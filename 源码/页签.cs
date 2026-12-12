using System;
using NeoModLoader.General;
using NeoModLoader.General.UI.Tab;
using UnityEngine;
using UnityEngine.Events;

namespace 氏族
{
	public static class 页签
	{
		public const string 页签名 = "shiclan_tab";

		public const string 标题键 = "shiclan_tab_name";

		public const string 说明键 = "shiclan_tab_desc";

		public const string 选项键 = "shiclan_tab_option";

		public const string 钮键 = "shiclan_tab_button";

		public const string 钮id = "shiclan_open";

		private static PowersTab 页;

		private static PowerButton 钮;

		private static bool 已排;

		public static string 最近读数 = "还没建";

		public static bool 已建
		{
			get
			{
				return (object)(object)页 != (object)null && (object)(object)钮 != (object)null;
			}
		}

		public static bool 钮已建
		{
			get
			{
				return (object)(object)钮 != (object)null;
			}
		}

		public static bool 建(out string 读数)
		{
			if ((object)(object)页 == (object)null)
			{
				Sprite 图 = 图标.取("页签");
				if ((object)(object)图 == (object)null)
				{
					读数 = "页签图标没注入成功，这一趟不建页签（先看 图标\\页签.png 在不在）";
					最近读数 = 读数;
					return false;
				}
				try
				{
					页 = TabManager.CreateTab("shiclan_tab", "shiclan_tab_name", "shiclan_tab_desc", 图, "shiclan_tab_option");
				}
				catch (Exception e)
				{
					读数 = "TabManager.CreateTab 抛了：" + e.GetType().Name + " " + e.Message;
					最近读数 = 读数;
					return false;
				}
				if ((object)(object)页 == (object)null)
				{
					读数 = "TabManager.CreateTab 返回 null";
					最近读数 = 读数;
					return false;
				}
			}
			if ((object)(object)钮 != (object)null)
			{
				if (!已排)
				{
					try
					{
						页.recalc();
						页.sortButtons();
						已排 = true;
					}
					catch (Exception)
					{
						已排 = false;
					}
				}
				读数 = "氏族页签与开窗钮都在（shiclan_tab → 自建族谱面板）" + (已排 ? "，布局已排" : "，布局未重排");
				return true;
			}
			Sprite 标 = 图标.取("页签");
			if ((object)(object)标 == (object)null)
			{
				读数 = "页签在，但图标取不到，开窗钮没建";
				最近读数 = 读数;
				return false;
			}
			try
			{
				钮 = PowerButtonCreator.CreateSimpleButton("shiclan_open", new UnityAction(族谱窗.切换), 标, ((Component)页).transform, Vector2.zero);
			}
			catch (Exception e2)
			{
				钮 = null;
				读数 = "开窗钮这一轮没建起来（" + e2.GetType().Name + "），等下一次重试";
				最近读数 = 读数;
				return false;
			}
			if ((object)(object)钮 == (object)null)
			{
				读数 = "开窗钮返回 null（world_laws 预制件未就绪），等下一次重试";
				最近读数 = 读数;
				return false;
			}
			try
			{
				PowerButtonCreator.AddButtonToTab(钮, 页, (int?)null);
			}
			catch (Exception e3)
			{
				钮 = null;
				读数 = "开窗钮挂到页签时抛了：" + e3.GetType().Name + " " + e3.Message;
				最近读数 = 读数;
				return false;
			}
			try
			{
				页.recalc();
				页.sortButtons();
				已排 = true;
			}
			catch (Exception)
			{
				已排 = false;
			}
			读数 = "氏族页签已建：shiclan_tab（开窗钮 shiclan_open → 自建族谱面板）" + (已排 ? "，布局已排" : "，布局未重排（钮已挂上，靠页签自身布局落位）");
			最近读数 = 读数;
			return true;
		}
	}
}
