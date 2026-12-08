using System;
using System.Collections.Generic;

namespace 氏族
{
    // 族行：名录里的一行，也是族谱页的选中对象。
    public class 族行
    {
        public Clan 族;
        public string 名;
        public int 人数;
        public string 族长;
        public string 字辈;
        public int 已用辈;
        public int 最高代;
        public int 格数 = 19;                // 这一族的族谱格数：18 或 19
        public int[] 代分布 = new int[24];   // 1..22 逐格，23 收「第 23 代以上」
        public List<string> 各代代表 = new List<string>();

        public int 某代人数(int 代)
        {
            if (代 < 1)
            {
                return 0;
            }
            if (代 >= 代分布.Length)
            {
                return 代分布[代分布.Length - 1];
            }
            return 代分布[代];
        }
    }

    // 读数：族数、人数、代数分布、字辈进度。
    // 面板与日志读同一份，绝不在界面层再摸一次管理器 —— 两把尺子就会各说一套。
    public static class 读数
    {
        public static readonly List<族行> 族表 = new List<族行>();
        public static long 选中ID;
        public static int 族数;
        public static int 总人;
        public static string 最近 = "还没采";
        public static string 最近谱 = "";

        public static void 采集()
        {
            MapBox box = MapBox.instance;
            族表.Clear();
            if (box == null)
            {
                族数 = 0;
                总人 = 0;
                最近 = "世界未加载";
                return;
            }
            容器.开局();
            List<Clan> 册 = 容器.世族(box);
            族数 = 册.Count;
            总人 = 0;
            for (int i = 0; i < 册.Count; i++)
            {
                Clan c = 册[i];
                if (c == null)
                {
                    continue;
                }
                族行 行 = new 族行();
                行.族 = c;
                try
                {
                    行.名 = 命名.氏族名(c);
                    行.人数 = c.countUnits();
                    Actor 长 = c.hasChief() ? c.getChief() : null;
                    行.族长 = 长 == null ? "无族长" : (string.IsNullOrEmpty(长.name) ? "无名" : 长.name);
                    总人 += 行.人数;
                }
                catch (Exception e)
                {
                    行.名 = "（读不到：" + e.GetType().Name + "）";
                }
                族表.Add(行);
            }
            // 人多的大族排前面：面板一屏只放得下十几行，先给玩家看最能看见的那几族。
            族表.Sort(delegate(族行 a, 族行 b) { return b.人数 - a.人数; });
            校准选中();
            采族谱();
            最近 = "氏族 " + 族数 + " 族 ｜ 在册 " + 总人 + " 人"
                + (容器.坏读数().Length > 0 ? " ｜ 读不到：" + 容器.坏读数() : "");
        }

        private static void 校准选中()
        {
            if (族表.Count == 0)
            {
                选中ID = 0;
                return;
            }
            for (int i = 0; i < 族表.Count; i++)
            {
                if (族表[i].族 != null && 族表[i].族.id == 选中ID)
                {
                    return;
                }
            }
            选中ID = 族表[0].族.id;
        }

        public static 族行 选中()
        {
            for (int i = 0; i < 族表.Count; i++)
            {
                if (族表[i].族 != null && 族表[i].族.id == 选中ID)
                {
                    return 族表[i];
                }
            }
            return 族表.Count > 0 ? 族表[0] : null;
        }

        public static string 下一族()
        {
            if (族表.Count == 0)
            {
                采集();
            }
            if (族表.Count == 0)
            {
                return "场上还没有氏族：先按「立族」";
            }
            int 位 = 0;
            for (int i = 0; i < 族表.Count; i++)
            {
                if (族表[i].族 != null && 族表[i].族.id == 选中ID)
                {
                    位 = i;
                    break;
                }
            }
            位 = (位 + 1) % 族表.Count;
            选中ID = 族表[位].族.id;
            采族谱();
            族行 行 = 族表[位];
            return "选中：" + 行.名 + "（" + 行.人数 + " 人，族长 " + 行.族长 + "）";
        }

        // 只给选中的那一族算十九格：场上一百族、每族几百人，全算一遍会把界面拖死。
        public static void 采族谱()
        {
            族行 行 = 选中();
            if (行 == null || 行.族 == null)
            {
                最近谱 = "没有选中的氏族";
                return;
            }
            for (int i = 0; i < 行.代分布.Length; i++)
            {
                行.代分布[i] = 0;
            }
            行.各代代表.Clear();
            for (int i = 0; i < 行.代分布.Length; i++)
            {
                行.各代代表.Add("");
            }
            行.最高代 = 0;
            int 总 = 0;
            try
            {
                族档 档0 = 命名.取族档(行.族);
                行.字辈 = 档0.字辈;
                行.格数 = 档0.格数 == 18 ? 18 : 19;
                foreach (Actor a in 行.族.getUnits())
                {
                    if (a == null)
                    {
                        continue;
                    }
                    int 代 = 世代.代(a, 档0);
                    int 格 = 代 >= 行.代分布.Length ? 行.代分布.Length - 1 : 代;
                    行.代分布[格]++;
                    总++;
                    if (代 > 行.最高代)
                    {
                        行.最高代 = 代;
                    }
                    if (格 < 行.各代代表.Count && string.IsNullOrEmpty(行.各代代表[格]))
                    {
                        行.各代代表[格] = string.IsNullOrEmpty(a.name) ? "无名" : a.name;
                    }
                }
                行.已用辈 = 档0.已用代;
            }
            catch (Exception e)
            {
                最近谱 = "算族谱抛了：" + e.GetType().Name + " " + e.Message;
                return;
            }
            最近谱 = "族谱：" + 行.名 + " ｜ 在册 " + 总 + " 人 ｜ 最高第 " + 行.最高代 + " 代";
        }

        public static string 总览()
        {
            return 最近;
        }
    }
}

