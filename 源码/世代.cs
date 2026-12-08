using System;
using System.Collections.Generic;

namespace 氏族
{
    // 祖宗十八代：上九代（父、祖、曾、高、天、烈、太、远、鼻）＋己＋下九代（子、孙、曾、玄、来、晜、仍、云、耳）。
    // 依据：新华网《祖宗十八代的称呼大全》与光明网《“祖宗十八代”都是谁》——
    // 「生己者为父母，父之父为祖……远祖之父为鼻祖」「耳孙者，谓祖甚远，仅耳目闻之」。
    // 十九格是为「己」在中间留一格：十八代不含己，但族谱没有己那一行就读不懂谁上谁下。
    public static class 世代
    {
        public const int 格数 = 19;

        public static readonly string[] 称 =
        {
            "鼻祖", "远祖", "太祖", "烈祖", "天祖", "高祖", "曾祖", "祖", "父",
            "己", "子", "孙", "曾孙", "玄孙", "来孙", "晜孙", "仍孙", "云孙", "耳孙"
        };

        public static string 称谓(int 代)
        {
            return 称谓(代, 19);
        }

        // 18 格＝上九＋下九（不含「己」）：第 10 格起直接跳到「子」；
        // 19 格＝中间留「己」那一格。格数由每一族自己的族档决定，老族默认 19。
        public static string 称谓(int 代, int 格数)
        {
            if (格数 == 18)
            {
                if (代 >= 1 && 代 <= 9)
                {
                    return 称[代 - 1];
                }
                if (代 >= 10 && 代 <= 18)
                {
                    return 称[代];
                }
                return "第" + 代 + "代";
            }
            if (代 >= 1 && 代 <= 格数)
            {
                return 称[代 - 1];
            }
            return "第" + 代 + "代";
        }

        // 一句话：上九下九，中间是己。
        public static string 一句话(int 代)
        {
            if (代 < 1)
            {
                代 = 1;
            }
            if (代 <= 9)
            {
                return "上九代第 " + 代 + " 格（" + 称[代 - 1] + "）";
            }
            if (代 == 10)
            {
                return "己身这一格（宗子）";
            }
            if (代 <= 格数)
            {
                return "下九代第 " + (代 - 9) + " 格（" + 称[代 - 1] + "）";
            }
            return "已出十八代，按第 " + 代 + " 代记数";
        }

        // 世系深度：父代 +1；找不到父链时，按「家族创始人的深度 + 年龄差 ÷ 代距」估。
        // 这一条不是猜的：Actor 上有 getParents()（Cecil 量过签名，返回 IEnumerable<Actor>），
        // 有父链就是真血缘；没有父链（外来媳妇、迁入的成年人）才落到估算，
        // 估算的边界要如实写进日志与 README，不能装成真族谱。
        private static readonly Dictionary<long, int> 深表 = new Dictionary<long, int>();
        private const int 深表上限 = 20000;

        public static int 原深度(Actor a, int 递归)
        {
            if (a == null)
            {
                return -1;
            }
            if (递归 > 18)
            {
                return -1;
            }
            long id = a.id;
            int 有;
            if (深表.TryGetValue(id, out 有))
            {
                return 有;
            }
            // 先占位，挡环形引用（父链被改成环时不会把栈打穿）
            深表[id] = -1;
            int 深 = -1;
            try
            {
                foreach (Actor 亲 in a.getParents())
                {
                    if (亲 == null || 亲.id == id)
                    {
                        continue;
                    }
                    int 父深 = 原深度(亲, 递归 + 1);
                    if (父深 >= 0 && 父深 + 1 > 深)
                    {
                        深 = 父深 + 1;
                    }
                }
                if (深 < 0 && a.family != null)
                {
                    Actor 祖 = a.family.getFounderFirst();
                    if (祖 != null && 祖.id != id)
                    {
                        int 祖深 = 原深度(祖, 递归 + 1);
                        if (祖深 >= 0)
                        {
                            int 岁差 = 祖.age - a.age;
                            if (岁差 < 0)
                            {
                                岁差 = 0;
                            }
                            深 = 祖深 + 岁差 / (Settings.代距 < 1 ? 1 : Settings.代距);
                        }
                    }
                }
            }
            catch (Exception)
            {
                深 = -1;
            }
            if (深表.Count > 深表上限)
            {
                深表.Clear();
            }
            深表[id] = 深;
            return 深;
        }

        // 族内代数：以本族的锚（最小深度）为第一代，往下逐层记。
        // 锚算一次就钉死：不钉死的话，老一代死光了锚会抬，全族代数一起跳格。
        public static int 代(Actor a, 族档 档0)
        {
            int 深 = 原深度(a, 0);
            if (深 < 0)
            {
                深 = 档0.锚;
            }
            int 代 = 深 - 档0.锚 + 1;
            if (代 < 1)
            {
                代 = 1;
            }
            if (档0.代册 != null)
            {
                档0.代册[a.id] = 代;
            }
            return 代;
        }

        public static int 缓存条数
        {
            get { return 深表.Count; }
        }

        // 换世界/换档时清一次：id 不复用是游戏的承诺，但换一局以后旧 id 的深度没有意义。
        public static void 清空()
        {
            深表.Clear();
        }
    }
}

