using System;
using UnityEngine;
using NeoModLoader.General;
using NeoModLoader.General.UI.Tab;

namespace 氏族
{
    // 原生页签：走 NML 的 TabManager.CreateTab，拿到的是真 PowersTab，
    // 和「世界塑造」那一排同一套东西，不是自建窗口。
    // 页签上只挂一颗「开窗」钮（CreateWindowButton）：点下去由游戏自己调
    // ScrollWindow.showWindow(窗id) 开窗，关也是游戏自己的关闭钮。
    //
    // 一次建不成要能再试：CreateWindowButton 内部是
    // ResourcesFinder.FindResource<PowerButton>("world_laws")，那个预制件要等
    // 「Preloading windows」跑完才在资源里；PostInit 阶段点这一下会拿到 null，
    // 于是 .gameObject 直接 NullReferenceException。所以钮与页签分开记状态，
    // 页签建好了、钮没建好，下一轮只补钮、不重建页签。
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
            get { return 页 != null && 钮 != null; }
        }

        public static bool 钮已建
        {
            get { return 钮 != null; }
        }

        public static bool 建(out string 读数)
        {
            if (页 == null)
            {
                Sprite 图 = 图标.取("页签");
                if (图 == null)
                {
                    读数 = "页签图标没注入成功，这一趟不建页签（先看 图标\\页签.png 在不在）";
                    最近读数 = 读数;
                    return false;
                }
                try
                {
                    页 = TabManager.CreateTab(页签名, 标题键, 说明键, 图, 选项键);
                }
                catch (Exception e)
                {
                    读数 = "TabManager.CreateTab 抛了：" + e.GetType().Name + " " + e.Message;
                    最近读数 = 读数;
                    return false;
                }
                if (页 == null)
                {
                    读数 = "TabManager.CreateTab 返回 null";
                    最近读数 = 读数;
                    return false;
                }
            }

            if (钮 != null)
            {
                // 钮挂上去了，但 recalc/sortButtons 可能当帧抛过（它会摸页签布局里的子物体）。
                // 所以「排列」单独记一个状态，排好了才算完；排不动也不影响钮本身已挂上。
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
                读数 = "氏族页签与开窗钮都在（" + 页签名 + " → 自建族谱面板）"
                    + (已排 ? "，布局已排" : "，布局未重排");
                return true;
            }

            Sprite 标 = 图标.取("页签");
            if (标 == null)
            {
                读数 = "页签在，但图标取不到，开窗钮没建";
                最近读数 = 读数;
                return false;
            }
            try
            {
                // 不再用 CreateWindowButton：它绑的是游戏的 ScrollWindow 窗口 id，
                // 我们的族谱面板是自己造的，所以这里挂一颗普通按钮，回调直接切面板显隐。
                钮 = PowerButtonCreator.CreateSimpleButton(钮id, new UnityEngine.Events.UnityAction(族谱窗.切换), 标, 页.transform, Vector2.zero);
            }
            catch (Exception e)
            {
                // 这一支最常见：world_laws 预制件还没进资源，等下一轮再试。
                钮 = null;
                读数 = "开窗钮这一轮没建起来（" + e.GetType().Name + "），等下一次重试";
                最近读数 = 读数;
                return false;
            }
            if (钮 == null)
            {
                读数 = "开窗钮返回 null（world_laws 预制件未就绪），等下一次重试";
                最近读数 = 读数;
                return false;
            }
            try
            {
                PowerButtonCreator.AddButtonToTab(钮, 页, null);
            }
            catch (Exception e)
            {
                // 挂不上就当没建过，下一轮重来；留着钮会让状态变成「都在」但其实没挂上去。
                钮 = null;
                读数 = "开窗钮挂到页签时抛了：" + e.GetType().Name + " " + e.Message;
                最近读数 = 读数;
                return false;
            }
            // 排列只是让页签重新量一次布局，排不动不影响钮已经挂上这件事：
            // 实测 recalc/sortButtons 在「页签刚建、页签栏布局还没起来」这一帧会 NRE，
            // 卡在这里会让整块界面永远报「未建」。所以这里只试不判，失败留一行日志。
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
            读数 = "氏族页签已建：" + 页签名 + "（开窗钮 " + 钮id + " → 自建族谱面板）"
                + (已排 ? "，布局已排" : "，布局未重排（钮已挂上，靠页签自身布局落位）");
            最近读数 = 读数;
            return true;
        }
    }
}
