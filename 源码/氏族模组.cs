using System;
using NeoModLoader.api;

namespace 氏族
{
    // 模组入口：只干四件事——补中文、读配置、建图标/窗/页签、每 60 帧推一轮名牌。
    // 四个阶段各打一行，日志能分清「没装载」「装载了没补词条」「词条补了没建窗」是哪一节断的。
    public class ModEntry : BasicMod<ModEntry>
    {
        public const string 版本 = "1.0.1";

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
            说("阶段 Init：氏族模组 v" + 版本 + " 进了游戏");
        }

        protected override void OnModLoad()
        {
            阶段 = "OnModLoad 已进";
            try
            {
                模组目录 = GetDeclaration() == null ? "" : GetDeclaration().FolderPath;
            }
            catch (Exception)
            {
                模组目录 = "";
            }
            说("阶段 OnModLoad：模组目录 " + (模组目录.Length == 0 ? "拿不到" : 模组目录));

            string 词条读数;
            中文.补一次(out 词条读数);
            说("中文补录：" + 词条读数);

            try
            {
                Settings.装载(GetConfig());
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

        // 游戏里「简体中文」的代码是 cz（Cecil 读 langToCulture：cz → zh-Hans）。
        // 存档/换机后语言被改成别的，公告就会退回英文；这里只在不是 cz 时切一次。
        private static void 确保中文()
        {
            try
            {
                LocalizedTextManager 表 = LocalizedTextManager.instance;
                if (表 == null)
                {
                    return;
                }
                string 现 = 表.language;
                if (现 != "cz")
                {
                    表.setLanguage("cz");
                    说("语言从「" + (现 == null ? "空" : 现) + "」切成 cz（简体中文）");
                }
            }
            catch (Exception e)
            {
                说("切语言失败：" + e.GetType().Name + " " + e.Message);
            }
        }

        // 一次性导出语言包键表，供「世界公告还剩英文」这件事按证据补译。
        private static void 导出语言包()
        {
            if (已导出 || 模组目录.Length == 0)
            {
                return;
            }
            已导出 = true;
            try
            {
                string 目录 = System.IO.Path.Combine(模组目录, "工具", "out");
                if (!System.IO.Directory.Exists(目录))
                {
                    System.IO.Directory.CreateDirectory(目录);
                }
                string 读;
                中文.导出键表(System.IO.Path.Combine(目录, "键表.txt"), out 读);
                说("语言包：" + 读);
            }
            catch (Exception e)
            {
                说("导出语言包失败：" + e.GetType().Name + " " + e.Message);
            }
        }

        private void 建界面()
        {
            string 窗读数;
            if (!族谱窗.已建)
            {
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
                // 页签或开窗钮还没齐：这一行只在重试次数是 1 或每 10 次时打，免得一秒一行把日志刷满。
                if (界面重试 <= 1 || 界面重试 % 10 == 0)
                {
                    说("界面重试第 " + 界面重试 + " 次：" + 页读数);
                }
                return;
            }
            说("页签：" + 页读数);
            已建界面 = 族谱窗.已建 && 页签.已建;
        }

        // BasicMod 自己没有声明 Update（Cecil 里只到 Init/PostInit/OnModLoad），
        // 所以这不是 override，而是 Unity 的 MonoBehaviour 消息，靠组件挂在模组物体上被每帧调。
        private void Update()
        {
            try
            {
                帧++;
                // 面板自己做命中：游戏没装 EventSystem，Unity 的 Button 收不到点击，
                // 只能在每帧拿 Input.mousePosition 跟热区矩形比。空板时这一句几乎零开销。
                族谱窗.每帧();
            族谱窗.自检开窗();
                // 页签有时会被别家模组挤到看不见的位置，所以再留一条不依赖鼠标的入口：
                // F8 直接开关族谱窗（键盘事件不经过页签栏，页签排歪了也能用）。
                if (Settings.热键开窗 && UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.F8))
                {
                    族谱窗.切换();
                }
                // 界面要等「Preloading windows」之后才能建钮：world_laws 预制件那时才进资源。
                // MapBox.instance 有值 = 世界已经起来，这时重试才有意义；上限 120 次后不再刷日志。
                if (!已建界面 && MapBox.instance != null && 帧 % 60 == 0 && 界面重试 < 120)
                {
                    界面重试++;
                    建界面();
                }
                // 开关「进世界就展开族谱」交给 族谱窗.心跳()：世界（重）加载会把窗口
                // 从画布字典里清掉，必须先重建再开，否则只会开出一张空白窗。
                if (帧 % 20 == 0)
                {
                    if (Settings.启用 && Settings.接管名牌)
                    {
                        // 20 帧一轮：新生的宝宝、新立的族，最多 0.6 秒就换成中文名。
                        // 公告是生成那一刻拼好的字符串，改得越早，公告里留英文的机会越小。
                        改名.一跳();
                    }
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
                if (实 != null)
                {
                    // LogInfo 是 BasicMod<T> 上的静态方法（Cecil 里 IsStatic=True），
                    // 不能拿实例去点，只能按类型/无限定名调。
                    LogInfo("[氏族] " + 文);
                }
                else
                {
                    UnityEngine.Debug.Log("[氏族] " + 文);
                }
            }
            catch (Exception)
            {
            }
        }

        public static string 自检()
        {
            return "v" + 版本 + " ｜ 阶段 " + 阶段
                + " ｜ 目录 " + (模组目录.Length == 0 ? "—" : 模组目录)
                + " ｜ 图标 " + 图标.命中数 + "/" + 图标.全部名.Length
                + " ｜ 窗 " + (族谱窗.已建 ? "已建" : "未建")
                + " ｜ 页签 " + (页签.已建 ? "已建" : "未建")
                + " ｜ 档 " + 命名.档数 + " ｜ 深度缓存 " + 世代.缓存条数
                + " ｜ 记着 " + 改名.记着数;
        }
    }
}









