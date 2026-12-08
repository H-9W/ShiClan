using System;
using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
    // 本地化补录：本模组用到的每一个键都写成中文。
    // 为什么必须做：NML 的配置窗、页签标题/说明、窗口标题都拿「键名」去 LocalizedTextManager 查，
    // 查不到就打 missing text，那一行直接渲染不出来。
    // 键名统一带 shiclan_ 前缀，不用裸名 —— 裸名会撞游戏自带的键（"clan" 这类）。
    // 走原生 add(key, text, replace, file, checkChars)，写完立刻 stringExists 回读：
    // 只信写入的返回值，等于没验。
    public static class 中文
    {
        public static readonly string[][] 表 = new string[][]
        {
            new string[] { ModEntry.组, "氏族" },
            new string[] { ModEntry.键启用, "启用氏族模组" },
            new string[] { ModEntry.键接管, "接管场上名牌（全改中文）" },
            new string[] { ModEntry.键代距, "代距（几年算一代）" },
            new string[] { ModEntry.键循环, "字辈满十八代后循环" },
            new string[] { ModEntry.键女子, "女子也取辈字" },
            new string[] { ModEntry.键长名, "长氏族名（郡望＋姓＋氏）" },
            new string[] { ModEntry.键他族, "非人族也走中式" },
            new string[] { ModEntry.键实时, "实时补名（新出生也起中文名）" },
            new string[] { ModEntry.键热键, "F8 开合族谱窗" },
            new string[] { ModEntry.键自动开, "进世界自动展开族谱" },

            new string[] { 页签.标题键, "氏族" },
            new string[] { 页签.说明键, "中式氏族、字辈起名、十八代族谱" },
            new string[] { 页签.选项键, "氏族" },
            new string[] { 页签.钮键, "打开族谱" },
            new string[] { 族谱窗.标题键, "氏族 · 族谱" }
        };

        private static readonly HashSet<string> 已录 = new HashSet<string>();

        public static bool 语言表就绪()
        {
            return LocalizedTextManager.instance != null;
        }

        // 中文有没有字形全看这一颗字体：拿不到简体中文字体就退回当前字体。
        public static Font 字体()
        {
            try
            {
                LocalizedTextManager 表2 = LocalizedTextManager.instance;
                if (表2 != null && 表2.simplified_chinese_font != null)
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
                    return new int[] { 0, 表.Length };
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
            读数 = "写入 " + 成 + "/" + 表.Length
                + (掉.Count > 0 ? "，没落进去：" + string.Join("、", 掉.ToArray()) : "，全部回读命中");
            return new int[] { 成, 表.Length };
        }

        public static string 取(string 键, string 退路)
        {
            try
            {
                if (LocalizedTextManager.stringExists(键))
                {
                    string 文 = LocalizedTextManager.getText(键, null, false);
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

        // 键表导出：把当前语言包里所有键和值写成「键　值」两列。
        // 为什么要有这一步：世界公告里还剩英文，但到底是「包里就没有这条键」
        // 还是「有键没译」，光看屏幕分不出来。导出一次，按全英文行筛，
        // 才知道要补哪些键、补成什么。只在 PostInit 里跑一次，写完就打一行路径。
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
                        值 = LocalizedTextManager.getText(键, null, false);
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
                System.IO.File.WriteAllText(路径, string.Join("\n", 行.ToArray()), System.Text.Encoding.UTF8);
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

