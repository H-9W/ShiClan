using System;

namespace 氏族
{
    // 族谱窗：只留一个门面，真正的面板在 界面 里（三层：板块 → 氏族 → 族谱）。
    // 保留这层是因为页签钮、F8 热键、中文词条都按名字点这颗门面；
    // 换实现不换入口，名字不着地就不用把外面全改一遍。
    public static class 族谱窗
    {
        public const string 窗id = "shiclan_window";
        public const string 标题键 = "shiclan_win_title";

        public static bool 已建
        {
            get { return 界面.已建; }
        }

        public static bool 开在屏上
        {
            get { return 界面.开着; }
        }

        public static string 最近读数
        {
            get { return 界面.最近; }
        }

        public static bool 建(out string 读数)
        {
            return 界面.建(out 读数);
        }

        public static void 打开()
        {
            界面.打开();
        }

        public static void 关闭()
        {
            界面.关闭();
        }

        public static void 切换()
        {
            界面.切换();
        }

        public static void 心跳()
        {
            界面.心跳();
        }

        public static void 刷新()
        {
            界面.重绘();
        }

        public static void 每帧()
        {
            界面.每帧();
        }

        // 进世界后按配置自动展开一次（只展一次，收起后不再自己弹）。
        public static void 自检开窗()
        {
            界面.自检开窗();
        }
    }
}
