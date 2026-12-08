using System;
using System.Collections.Generic;

namespace 氏族
{
    // 名牌层：把场上所有名字改成中文古风。
    // 为什么只能改写对象本身：名字不在语言表里，是 NameGeneratorLibrary 现场拼出来的字符串，
    // 6439 条词条里没有它，切语言救不了，只有 NanoObject.setName(string, bool) 这一条路。
    //
    // 三条硬规矩：
    // ① 已经是中文的名字一律跳过，不重复改；
    // ② 每册先把「场上现成的名字」收进已用集合，再发新名，否则新出生的可以领走别人的名字；
    // ③ 人物每轮最多改 400 个 —— 上千人一帧全改会明显卡一下。
    public static class 改名
    {
        public delegate string 名法<T>(T 个, int 盐);

        private static readonly Dictionary<string, NanoObject> 改过 = new Dictionary<string, NanoObject>();
        private static readonly Dictionary<string, string> 旧名 = new Dictionary<string, string>();

        public static int 扫;
        public static int 改;
        public static int 重;
        public static int 未;
        public static string 最近回执 = "还没动过";
        public static bool 名字已改;

        public const int 人物限额 = 400;

        public static void 一跳()
        {
            if (!Settings.启用 || !Settings.接管名牌)
            {
                return;
            }
            MapBox box = MapBox.instance;
            if (box == null)
            {
                最近回执 = "世界还没加载（MapBox.instance 为 null），本轮没动";
                return;
            }
            容器.开局();
            扫 = 0;
            改 = 0;
            重 = 0;
            未 = 0;

            // 每一册自己把 扫/改/重/未 累加进静态格，这里只按顺序调用，不再二次相加。
            一册<Clan>(容器.世族(box), "世族",
                delegate(Clan c, int 盐) { return 命名.氏族名(c); });
            一册<Family>(容器.家族(box), "家族",
                delegate(Family f, int 盐) { return 命名.家族名(f, f.getAlpha()); });
            一册<Kingdom>(容器.王国(box), "王国",
                delegate(Kingdom k, int 盐) { return 命名.王国名(k, 盐); });
            一册<City>(容器.城市(box), "城市",
                delegate(City c, int 盐) { return 命名.城市名(c, 盐); });
            一册<Culture>(容器.文明(box), "文明",
                delegate(Culture c, int 盐) { return 命名.文明名(c, 盐); });
            一册<Language>(容器.语言(box), "语言",
                delegate(Language l, int 盐) { return 命名.语言名(l, 盐); });
            一册<Religion>(容器.宗教(box), "宗教",
                delegate(Religion r, int 盐) { return 命名.宗教名(r, 盐); });
            一册<Alliance>(容器.联盟(box), "联盟",
                delegate(Alliance al, int 盐) { return 命名.联盟名(al, 盐); });
            一册<Subspecies>(容器.亚种(box), "亚种",
                delegate(Subspecies s, int 盐) { return 命名.亚种名(s, 盐); });
            人物册(box);

            如果改过();
        }

        private static void 如果改过()
        {
            名字已改 = 名字已改 || 改 > 0;
            最近回执 = "名牌层：扫 " + 扫 + "｜改 " + 改 + "｜重 " + 重 + "｜翻不动 " + 未
                + (容器.坏读数().Length > 0 ? "｜" + 容器.坏读数() : "");
        }

        private static int 一册<T>(List<T> 册, string 类, 名法<T> 造, bool 分册回执 = true) where T : NanoObject
        {
            HashSet<string> 用过 = new HashSet<string>();
            for (int i = 0; i < 册.Count; i++)
            {
                if (册[i] != null)
                {
                    string 现 = 册[i].name;
                    if (!string.IsNullOrEmpty(现))
                    {
                        用过.Add(现);
                        if (有中文(现))
                        {
                            // 已经是中文的也进「用过」：这是「新人不抢旧人名字」的唯一保障。
                            占位(类, 册[i], 现);
                        }
                    }
                }
            }
            int 本册改 = 0;
            int 本册重 = 0;
            int 本册未 = 0;
            for (int i = 0; i < 册.Count; i++)
            {
                T 个 = 册[i];
                if (个 == null)
                {
                    continue;
                }
                扫++;
                string 旧 = 个.name;
                if (有中文(旧))
                {
                    continue;
                }
                string 新 = null;
                for (int 试 = 0; 试 < 12; 试++)
                {
                    string 候;
                    try
                    {
                        候 = 造(个, 试);
                    }
                    catch (Exception)
                    {
                        候 = null;
                    }
                    if (string.IsNullOrEmpty(候))
                    {
                        continue;
                    }
                    新 = 候;
                    if (!用过.Contains(候))
                    {
                        break;
                    }
                    if (试 == 11)
                    {
                        本册重++;
                    }
                }
                if (string.IsNullOrEmpty(新))
                {
                    本册未++;
                    continue;
                }
                用过.Add(新);
                string 键 = 类 + "#" + 个.id;
                try
                {
                    个.setName(新, false);
                    改过[键] = 个;
                    旧名[键] = 旧 == null ? "" : 旧;
                    本册改++;
                }
                catch (Exception)
                {
                    本册未++;
                    改过.Remove(键);
                    旧名.Remove(键);
                }
            }
            改 += 本册改;
            重 += 本册重;
            未 += 本册未;
            if (分册回执 && (本册改 > 0 || 本册未 > 0))
            {
                ModEntry.说("名牌·" + 类 + "：扫 " + 册.Count + "｜改 " + 本册改 + "｜重 " + 本册重 + "｜翻不动 " + 本册未);
            }
            return 本册改;
        }

        private static int 人物册(MapBox box)
        {
            List<Actor> 册 = 容器.人物(box);
            if (册 == null)
            {
                return 0;
            }
            HashSet<string> 用过 = new HashSet<string>();
            for (int i = 0; i < 册.Count; i++)
            {
                Actor a = 册[i];
                if (a == null)
                {
                    continue;
                }
                string 现 = a.name;
                if (!string.IsNullOrEmpty(现))
                {
                    用过.Add(现);
                }
            }
            int 本册改 = 0;
            int 本册重 = 0;
            int 本册未 = 0;
            for (int i = 0; i < 册.Count; i++)
            {
                Actor a = 册[i];
                if (a == null)
                {
                    continue;
                }
                扫++;
                if (!a.isSapient())
                {
                    continue;
                }
                string 旧 = a.name;
                if (有中文(旧))
                {
                    continue;
                }
                if (本册改 >= 人物限额)
                {
                    continue;
                }
                string 新 = null;
                for (int 试 = 0; 试 < 12; 试++)
                {
                    string 候 = null;
                    try
                    {
                        候 = 命名.人名(a);
                    }
                    catch (Exception)
                    {
                        候 = null;
                    }
                    if (string.IsNullOrEmpty(候))
                    {
                        continue;
                    }
                    新 = 候;
                    if (!用过.Contains(候))
                    {
                        break;
                    }
                    if (试 == 11)
                    {
                        本册重++;
                    }
                }
                if (string.IsNullOrEmpty(新))
                {
                    本册未++;
                    continue;
                }
                用过.Add(新);
                string 键 = "人物#" + a.id;
                try
                {
                    a.setName(新, false);
                    改过[键] = a;
                    旧名[键] = 旧 == null ? "" : 旧;
                    本册改++;
                }
                catch (Exception)
                {
                    本册未++;
                    改过.Remove(键);
                    旧名.Remove(键);
                }
            }
            改 += 本册改;
            重 += 本册重;
            未 += 本册未;
            if (本册改 > 0 || 本册未 > 0)
            {
                ModEntry.说("名牌·人物：扫 " + 册.Count + "｜改 " + 本册改 + "｜重 " + 本册重
                    + "｜翻不动 " + 本册未 + (册.Count > 人物限额 ? "（本轮限额 " + 人物限额 + "）" : ""));
            }
            return 本册改;
        }

        // 占位：已经挂着中文名、但不是我们这个模组发的对象，也要能被「还原」认出来，
        // 只是还原时不该动它。这里只登记对象，不登记旧名。
        private static void 占位(string 类, NanoObject 个, string 现)
        {
            string 键 = 类 + "#" + 个.id;
            if (!改过.ContainsKey(键))
            {
                改过[键] = 个;
                旧名[键] = "";
            }
        }

        // 中文判定：汉字区（4E00-9FFF）里出现任何一个字符，就当这个名字已经是中文。
        // 不用「不含英文字母」判：名字里本来就可能带 · 与数字。
        public static bool 有中文(string 名)
        {
            if (string.IsNullOrEmpty(名))
            {
                return false;
            }
            for (int i = 0; i < 名.Length; i++)
            {
                char c = 名[i];
                if (c >= '\u4E00' && c <= '\u9FFF')
                {
                    return true;
                }
            }
            return false;
        }

        // 还原：把 setName 改过的对象退回原名。只退「我们自己改过、且旧名非空」的那批，
        // 别人（原版或别的模组）发的中文名不碰。
        public static string 还原全部()
        {
            int 回 = 0;
            int 失 = 0;
            List<string> 键们 = new List<string>();
            foreach (KeyValuePair<string, NanoObject> 对 in 改过)
            {
                键们.Add(对.Key);
            }
            for (int i = 0; i < 键们.Count; i++)
            {
                string 键 = 键们[i];
                NanoObject 个;
                string 旧;
                if (!改过.TryGetValue(键, out 个) || 个 == null)
                {
                    改过.Remove(键);
                    旧名.Remove(键);
                    continue;
                }
                if (!旧名.TryGetValue(键, out 旧) || string.IsNullOrEmpty(旧))
                {
                    continue;
                }
                try
                {
                    个.setName(旧, false);
                    回++;
                }
                catch (Exception)
                {
                    失++;
                }
            }
            改过.Clear();
            旧名.Clear();
            return "还原原名：退回 " + 回 + " 个" + (失 > 0 ? "，失败 " + 失 + " 个" : "") + "，榜单已清空";
        }

        public static int 记着数
        {
            get { return 改过.Count; }
        }
    }
}
