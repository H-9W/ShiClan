namespace 氏族
{
	public static class 族谱窗
	{
		public const string 窗id = "shiclan_window";

		public const string 标题键 = "shiclan_win_title";

		public static bool 已建
		{
			get
			{
				return 界面.已建;
			}
		}

		public static bool 开在屏上
		{
			get
			{
				return 界面.开着;
			}
		}

		public static string 最近读数
		{
			get
			{
				return 界面.最近;
			}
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

		public static void 自检开窗()
		{
			界面.自检开窗();
		}
	}
}
