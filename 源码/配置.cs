using System;
using System.Collections.Generic;

namespace 氏族
{
    // 配置读数：default_config.json 里声明八项，这里读成字段；界面与行为只读这里。
    // NML 的 ModConfig 索引器是 cfg[组] -> Dictionary<键, ModConfigItem>（Cecil 里是 get_Item(pGroupId)），
    // 写成 cfg.Item["组"] 会被 C# 判成「没有 Item 这个成员」。
    public static class Settings
    {
        public static bool 启用 = true;
        public static bool 接管名牌 = true;
        public static int 代距 = 18;
        public static bool 字辈循环 = true;
        public static bool 女子用辈 = true;
        public static bool 长氏族名 = true;
        public static bool 非人族中式 = true;
        public static bool 实时补名 = true;
        public static bool 热键开窗 = true;
        public static bool 进世界开窗 = false;
        public static int 族名风格 = 0;   // 0 姓＋氏 / 1 聚落＋姓＋氏 / 2 郡望＋姓＋氏

        public static string 最近一次 = "未装载";

        private static NeoModLoader.api.ModConfig 配置;

        public static void 装载(NeoModLoader.api.ModConfig cfg)
        {
            配置 = cfg;
            if (cfg == null)
            {
                最近一次 = "配置对象为 null，全部用代码默认值";
                return;
            }
            int 中 = 0;
            启用 = 读开关(cfg, ModEntry.键启用, 启用, ref 中);
            接管名牌 = 读开关(cfg, ModEntry.键接管, 接管名牌, ref 中);
            代距 = 读整数(cfg, ModEntry.键代距, 代距, ref 中, 8, 30);
            字辈循环 = 读开关(cfg, ModEntry.键循环, 字辈循环, ref 中);
            女子用辈 = 读开关(cfg, ModEntry.键女子, 女子用辈, ref 中);
            长氏族名 = 读开关(cfg, ModEntry.键长名, 长氏族名, ref 中);
            非人族中式 = 读开关(cfg, ModEntry.键他族, 非人族中式, ref 中);
            实时补名 = 读开关(cfg, ModEntry.键实时, 实时补名, ref 中);
            热键开窗 = 读开关(cfg, ModEntry.键热键, 热键开窗, ref 中);
            进世界开窗 = 读开关(cfg, ModEntry.键自动开, 进世界开窗, ref 中);
            族名风格 = 读整数(cfg, ModEntry.键风格, 族名风格, ref 中, 0, 2);
            最近一次 = "读到 " + 中 + "/" + ModEntry.键总数 + " 项";
        }

        public static string 摘要()
        {
            return "启用=" + 启用 + " ｜ 接管名牌=" + 接管名牌 + " ｜ 代距=" + 代距 + " 岁"
                + " ｜ 字辈循环=" + 字辈循环 + " ｜ 女子也取辈=" + 女子用辈
                + " ｜ 长氏族名=" + 长氏族名 + " ｜ 他族中式=" + 非人族中式
                + " ｜ 实时补名=" + 实时补名
                + " ｜ F8 开窗=" + 热键开窗 + " ｜ 进世界展开=" + 进世界开窗
                + " ｜ 族名风格=" + 族名风格;
        }

        private static NeoModLoader.api.ModConfigItem 找项(NeoModLoader.api.ModConfig cfg, string 键)
        {
            try
            {
                Dictionary<string, NeoModLoader.api.ModConfigItem> 表 = cfg[ModEntry.组];
                if (表 == null)
                {
                    return null;
                }
                NeoModLoader.api.ModConfigItem 项;
                if (表.TryGetValue(键, out 项))
                {
                    return 项;
                }
            }
            catch (Exception)
            {
            }
            return null;
        }

        private static bool 读开关(NeoModLoader.api.ModConfig cfg, string 键, bool 默认, ref int 中)
        {
            NeoModLoader.api.ModConfigItem 项 = 找项(cfg, 键);
            if (项 == null)
            {
                ModEntry.说("配置缺项：" + 键 + "，用代码默认 " + 默认);
                return 默认;
            }
            中++;
            return 项.BoolVal;
        }

        private static int 读整数(NeoModLoader.api.ModConfig cfg, string 键, int 默认, ref int 中, int 下, int 上)
        {
            NeoModLoader.api.ModConfigItem 项 = 找项(cfg, 键);
            if (项 == null)
            {
                ModEntry.说("配置缺项：" + 键 + "，用代码默认 " + 默认);
                return 默认;
            }
            中++;
            int 值 = 项.IntVal;
            if (值 < 下)
            {
                值 = 下;
            }
            if (值 > 上)
            {
                值 = 上;
            }
            return 值;
        }

        // 面板上的开关要能写回 NML 自己的配置文件，否则「这一趟开了、重启又关」就是按钮在骗人。
        // 路径不自己拼：ModConfig 的 _path 是私有字段，拼错就是往玩家目录多写一份没人读的文件。
        public static string 写回(string 键, object 值)
        {
            if (配置 == null)
            {
                return 键 + "没存：配置对象没拿到（本次运行内仍生效，重启回到默认）";
            }
            try
            {
                NeoModLoader.api.ModConfigItem 项 = 找项(配置, 键);
                if (项 == null)
                {
                    return 键 + "没存：配置表里没这一项（本次运行内仍生效）";
                }
                项.SetValue(值, true);
                string 径 = 配置路径();
                if (径 == null)
                {
                    return 键 + "已改内存值，但拿不到配置文件路径：重启回到默认";
                }
                配置.Save(径);
                return 键 + "已写回 " + 径;
            }
            catch (Exception e)
            {
                return 键 + "写回失败：" + e.GetType().Name + " " + e.Message + "（本次运行内仍生效）";
            }
        }

        private static string 配置路径()
        {
            try
            {
                System.Reflection.FieldInfo 段 = typeof(NeoModLoader.api.ModConfig).GetField(
                    "_path", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (段 == null)
                {
                    return null;
                }
                string 径 = 段.GetValue(配置) as string;
                return string.IsNullOrEmpty(径) ? null : 径;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}

