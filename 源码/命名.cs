using System;
using System.Collections.Generic;

namespace 氏族
{
    // 一族的档案：姓、郡望、字辈、锚（这一族最小世系深度）、已经发出去的名字。
    // 名字只发一次就记在名册里，之后按 id 取回来 —— 不许每帧重算，
    // 否则「李承宗」下一帧变「李绍衡」，玩家看到的就是牌子在乱跳。
    public class 族档
    {
        public string 类;          // 人类 / 精灵 / 兽人 / 矮人 / 异族
        public long 键;            // 氏族 id、家族 id 或人物 id
        public string 姓;          // 李 / 风 / 黑石 / 铁炉 / 幽冥
        public string 望;          // 郡望（只有人族有）
        public string 字辈;        // 十八字
        public int 锚;             // 本族最小世系深度：这一族的第一代就是这个深度
        public int 已用代 = 0;     // 族谱「用到第几字」用
        public string 地名 = "";   // 立族时族长所在聚落的基名（安阳），空则不用地名式
        public string 自定名 = ""; // 玩家在立族页亲手定下的族名，最高优先
        public int 格数 = 19;      // 族谱格数：18（上九＋下九）或 19（含「己」）
        public Dictionary<long, int> 代册 = new Dictionary<long, int>();
        public Dictionary<long, string> 名册 = new Dictionary<long, string>();
        public HashSet<string> 已用 = new HashSet<string>();
    }

    // 命名：四族四套句式，全部中文。
    // 人类：郡望+姓+氏（陇西李氏）；人名＝姓+辈字+单字名（李承宗）
    // 精灵：姓+氏·自然词+庭/林（风氏·银月林）；人名＝姓+辈字+单字名
    // 兽人：部族+部（黑石部）；人名＝辈字+名·部族（承虎·黑石）
    // 矮人：锻造+氏（铁炉氏）；人名＝辈字+名·锻造（承锤·铁炉）
    // 异族：玄夜词+氏（幽冥氏）；人名＝辈字+名·玄夜（冥夜·幽冥）
    public static class 命名
    {
        public static readonly string[] 自然词 =
        {
            "银月", "永歌", "翡翠", "晨曦", "幽林", "星落", "露集", "风语",
            "月影", "碧落", "清漪", "疏影", "流萤", "栖梧", "落霞", "含芷",
            "朝颜", "夕岚", "霜叶", "烟汀", "云杉", "溪兰", "松照", "荷风"
        };

        public static readonly string[] 男字 =
        {
            "尧", "舜", "禹", "汤", "文", "武", "成", "康", "昭", "明",
            "景", "桓", "穆", "襄", "简", "定", "献", "孝", "惠", "怀",
            "思", "敬", "慎", "恭", "俭", "让", "仁", "义", "礼", "智",
            "信", "忠", "恕", "敏", "朗", "清", "澄", "渊", "源", "淇",
            "洛", "渭", "汾", "淮", "汉", "沛", "泽", "霖", "霄", "峻",
            "岱", "崧", "岳", "岐", "岑", "岩", "松", "柏", "桐", "楠"
        };

        public static readonly string[] 女字 =
        {
            "婉", "淑", "娴", "静", "姝", "妍", "娟", "娥", "媛", "嫣",
            "绮", "绫", "纨", "素", "罗", "缇", "绯", "绛", "黛", "翠",
            "碧", "玉", "瑶", "琼", "琳", "璇", "瑛", "珊", "瑚", "珠",
            "佩", "珩", "琬", "琰", "瑾", "瑜", "芝", "兰", "蕙", "蘅"
        };

        public static readonly string[] 精字 =
        {
            "月", "星", "霜", "露", "岚", "溪", "云", "雪", "羽", "蝶",
            "花", "叶", "竹", "莹", "曦", "晨", "暮", "微", "澜", "漪",
            "汐", "澈", "沐", "沁", "芷", "葭", "苓", "萝", "蕖", "蓉",
            "荷", "莲", "蕊", "萼", "蕾", "芬", "芳", "馥", "馨", "疏"
        };

        public static readonly string[] 兽字 =
        {
            "猛", "烈", "悍", "蛮", "凶", "暴", "怒", "啸", "吼", "嗥",
            "咬", "噬", "掠", "劫", "屠", "斩", "劈", "砍", "砸", "撞",
            "冲", "突", "袭", "侵", "攻", "战", "斗", "伐", "征", "剿",
            "灭", "焚", "燎", "燃", "焰", "炬", "炭", "烬", "岩", "骨"
        };

        public static readonly string[] 矮字 =
        {
            "铁", "铜", "锡", "铅", "银", "金", "钻", "炉", "砧", "锤",
            "凿", "镐", "铲", "锹", "锯", "刨", "铆", "钉", "栓", "轴",
            "轮", "齿", "梁", "柱", "墙", "壁", "垣", "堡", "砦", "厅",
            "窑", "窖", "井", "矿", "脉", "砾", "砂", "灰", "炭", "磐"
        };

        public static readonly string[] 异字 =
        {
            "冥", "幽", "玄", "沧", "溟", "荒", "墟", "烬", "焰", "血",
            "月", "霜", "雾", "沙", "渊", "磷", "魂", "魄", "魅", "魇",
            "魑", "魍", "魉", "影", "寂", "灭", "殇", "暝", "黯", "晦"
        };

        public static readonly string[] 雅词 =
        {
            "昭明", "崇德", "怀仁", "尚义", "敦礼", "秉信", "承天", "景行",
            "清和", "端本", "弘道", "广泽", "思贤", "望舒", "含章", "履素",
            "惟馨", "守正", "持中", "养德", "宝善", "敦本", "贻谷", "燕翼",
            "绍庭", "扬烈", "树德", "务本", "立诚", "崇实", "履中", "蹈和",
            "含弘", "光大", "贞固", "干行", "坤载", "谦益", "恒升", "泰来",
            "凝晖", "清晏", "嘉遁", "安贞"
        };

        // 种群判定：资产号的真实形状是复数（men / elves / orcs / dwarves），
        // 所以只认词干；「精灵」在 elves 里根本没有 e-l-f，必须补 elv；
        // snowman 里有 man，所以先立一条「带 man 却不是人类」的白名单。
        public static string 族名(string 号)
        {
            string s = 号 == null ? "" : 号.ToLowerInvariant();
            if (s.IndexOf("精灵") >= 0 || s.IndexOf("elf") >= 0 || s.IndexOf("elv") >= 0) { return "精灵"; }
            if (s.IndexOf("兽人") >= 0 || s.IndexOf("orc") >= 0) { return "兽人"; }
            if (s.IndexOf("矮人") >= 0 || s.IndexOf("dwar") >= 0) { return "矮人"; }
            if (s.IndexOf("snowman") >= 0 || s.IndexOf("yeti") >= 0 || s.IndexOf("vamp") >= 0
                || s.IndexOf("demon") >= 0 || s.IndexOf("angel") >= 0 || s.IndexOf("incub") >= 0
                || s.IndexOf("zomb") >= 0 || s.IndexOf("mumm") >= 0 || s.IndexOf("skelet") >= 0
                || s.IndexOf("ghost") >= 0 || s.IndexOf("ifrit") >= 0 || s.IndexOf("undead") >= 0)
            {
                return "异族";
            }
            if (s.IndexOf("人类") >= 0 || s.IndexOf("human") >= 0 || s.IndexOf("people") >= 0
                || s.IndexOf("men") >= 0 || s.IndexOf("man") >= 0)
            {
                return "人类";
            }
            return "异族";
        }

        public static string[] 字池(string 类)
        {
            if (类 == "精灵") { return 精字; }
            if (类 == "兽人") { return 兽字; }
            if (类 == "矮人") { return 矮字; }
            if (类 == "异族") { return 异字; }
            return 男字;
        }

        // ── 建档 ────────────────────────────────────────────────
        private static readonly Dictionary<long, 族档> 族档表 = new Dictionary<long, 族档>();
        private static readonly Dictionary<long, 族档> 家档表 = new Dictionary<long, 族档>();
        private static readonly Dictionary<long, 族档> 散档表 = new Dictionary<long, 族档>();

        public static int 档数
        {
            get { return 族档表.Count + 家档表.Count + 散档表.Count; }
        }

        public static 族档 取族档(Clan c)
        {
            族档 有;
            if (族档表.TryGetValue(c.id, out 有) && 有 != null)
            {
                return 有;
            }
            族档 新 = 造档(c.species_id, c.id);
            族档表[c.id] = 新;
            新.锚 = 祖先深度(新, c.getUnits());
            // 姓名式族名：老族没有立族记录，就按族长姓＋最老成员的聚落补一个地名。
            if (Settings.族名风格 == 1)
            {
                新.地名 = 取聚落名(c);
            }
            return 新;
        }

        public static 族档 取家档(Family f, Actor a)
        {
            族档 有;
            if (家档表.TryGetValue(f.id, out 有) && 有 != null)
            {
                return 有;
            }
            string 号 = null;
            Actor 长 = f.getAlpha();
            if (长 == null)
            {
                长 = f.getFounderFirst();
            }
            if (长 != null && 长.asset != null)
            {
                号 = 长.asset.id;
            }
            if (号 == null && a != null && a.asset != null)
            {
                号 = a.asset.id;
            }
            族档 新 = 造档(号, f.id);
            家档表[f.id] = 新;
            新.锚 = a == null ? 0 : 世代.原深度(a, 0);
            return 新;
        }

        public static 族档 取散档(Actor a)
        {
            族档 有;
            if (散档表.TryGetValue(a.id, out 有) && 有 != null)
            {
                return 有;
            }
            string 号 = a.asset == null ? null : a.asset.id;
            族档 新 = 造档(号, a.id);
            散档表[a.id] = 新;
            return 新;
        }

        public static 族档 档(Actor a)
        {
            if (a.clan != null)
            {
                return 取族档(a.clan);
            }
            if (a.family != null)
            {
                return 取家档(a.family, a);
            }
            return 取散档(a);
        }

        private static 族档 造档(string 号, long 键)
        {
            族档 新 = new 族档();
            新.类 = 族名(号);
            // 非人族中式开关关掉时，其他族退回「异族」池：仍然是中文，只是不用人族的郡望句式。
            if (!Settings.非人族中式 && 新.类 != "人类")
            {
                新.类 = "异族";
            }
            新.键 = 键;
            string 望;
            if (新.类 == "人类")
            {
                新.姓 = 姓望.取人族姓(键, out 望);
                新.望 = 望;
            }
            else
            {
                新.姓 = 姓望.池(新.类)[随机.位(键, 21, 姓望.池(新.类).Length)];
                新.望 = "";
            }
            新.字辈 = 字辈.取(键);
            新.锚 = 0;
            return 新;
        }

        // 锚＝这一族当前最小世系深度。只在首次建档时算一次，
        // 之后就算有更老的祖宗进来也不改锚：改了锚等于全族代数整体跳一格，名字会和族谱对不上。
        private static int 祖先深度(族档 档0, IEnumerable<Actor> 众)
        {
            int 小 = -1;
            if (众 == null)
            {
                return 0;
            }
            try
            {
                foreach (Actor a in 众)
                {
                    if (a == null)
                    {
                        continue;
                    }
                    int d = 世代.原深度(a, 0);
                    if (d < 0)
                    {
                        continue;
                    }
                    if (小 < 0 || d < 小)
                    {
                        小 = d;
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
            return 小 < 0 ? 0 : 小;
        }

        // ── 氏族与家族名 ───────────────────────────────────────
        public static string 氏族名(Clan c)
        {
            族档 档0 = 取族档(c);
            // 玩家在立族页亲手定的名字优先，一个字都不再改。
            if (!string.IsNullOrEmpty(档0.自定名))
            {
                return 档0.自定名;
            }
            if (档0.类 == "人类")
            {
                // 三种口径，按设置里的「族名风格」走：
                //  0 姓＋氏（唐氏）  1 聚落＋姓＋氏（安阳唐氏）  2 郡望＋姓＋氏（陇西唐氏）
                if (Settings.族名风格 == 1 && 档0.地名.Length > 0)
                {
                    return 档0.地名 + 档0.姓 + "氏";
                }
                if (Settings.族名风格 == 2 && 档0.望.Length > 0)
                {
                    return 档0.望 + 档0.姓 + "氏";
                }
                return 档0.姓 + "氏";
            }
            if (档0.类 == "精灵")
            {
                string 自然 = 自然词[随机.位(c.id, 22, 自然词.Length)];
                return 档0.姓 + "氏·" + 自然 + 姓望.国尾精[随机.位(c.id, 23, 姓望.国尾精.Length)];
            }
            if (档0.类 == "兽人")
            {
                return 档0.姓 + "部";
            }
            if (档0.类 == "矮人")
            {
                return 档0.姓 + "氏";
            }
            return 档0.姓 + "氏";
        }

        // ── 立族用的姓氏与聚落 ──────────────────────────────────
        public static int 姓数()
        {
            return 姓望.人族姓望.Length;
        }

        // 「李|陇西」拆成姓与郡望，位号越界就回第 0 条，界面上的「换姓」不会取空。
        public static string 姓取(int 位, out string 望)
        {
            if (姓望.人族姓望.Length == 0)
            {
                望 = "";
                return "李";
            }
            int 条 = 位 % 姓望.人族姓望.Length;
            if (条 < 0)
            {
                条 += 姓望.人族姓望.Length;
            }
            string 一 = 姓望.人族姓望[条];
            int 竖 = 一.IndexOf('|');
            if (竖 < 0)
            {
                望 = "";
                return 一;
            }
            望 = 一.Substring(竖 + 1);
            return 一.Substring(0, 竖);
        }

        // 只认汉字：英文/拼音城名不能进族名（「Anfan唐氏」没人看得懂）。
        public static bool 有汉字(string s)
        {
            if (s == null)
            {
                return false;
            }
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] >= '\u4e00' && s[i] <= '\u9fff')
                {
                    return true;
                }
            }
            return false;
        }

        // 聚落基名：先认游戏里这座城当前的名字（改名模块会把城改成中文，玩家自己也看得见），
        // 拿不到中文名才退回地名池。用户口径：「哪个村哪个镇诞生的，就叫镇或村加姓」。
        public static string 市名基(City c)
        {
            if (c == null)
            {
                return "";
            }
            string 真 = "";
            try
            {
                真 = c.name;
            }
            catch (Exception)
            {
                真 = "";
            }
            if (真 != null)
            {
                真 = 真.Trim();
            }
            if (真 != null && 真.Length > 0 && 有汉字(真))
            {
                return 真;
            }
            return 姓望.地名[随机.位(c.id, 43, 姓望.地名.Length)];
        }

        // 「唐三」的头一个字就是姓：用户口径「姓唐的人开创的氏族叫唐氏」，姓跟着人走，不能随机发。
        public static string 名首字(Actor a)
        {
            if (a == null)
            {
                return "";
            }
            string 名0 = "";
            try
            {
                名0 = a.name;
            }
            catch (Exception)
            {
                return "";
            }
            if (名0 == null || 名0.Length < 2)
            {
                return "";
            }
            char 头 = 名0[0];
            if (头 < '\u4e00' || 头 > '\u9fff')
            {
                return "";
            }
            return 头.ToString();
        }

        // 立族默认姓：先看这人名字的头一个字，没有中文名才退回种群姓池。
        public static string 取立族姓(Actor a)
        {
            string 己 = 名首字(a);
            if (己.Length > 0)
            {
                return 己;
            }
            return 取散档(a).姓;
        }

        // 把某个名字钉进名册：族长叫唐三，立了唐氏之后还得叫唐三，不能被字辈重排成唐安。
        public static void 钉名(Actor a, string 名)
        {
            if (a == null || string.IsNullOrEmpty(名))
            {
                return;
            }
            族档 档0 = 档(a);
            档0.名册[a.id] = 名;
            if (!档0.已用.Contains(名))
            {
                档0.已用.Add(名);
            }
        }

        public static City 找城(Actor a)
        {
            if (a == null)
            {
                return null;
            }
            object 城 = 反射.取(a, "city", "getCity", "home_city");
            City 有 = 城 as City;
            if (有 != null)
            {
                return 有;
            }
            try
            {
                if (a.kingdom != null)
                {
                    有 = 反射.取(a.kingdom, "capital", "getCapital", "capital_city") as City;
                }
            }
            catch (Exception)
            {
            }
            return 有;
        }

        public static string 取聚落名(Actor a)
        {
            return 市名基(找城(a));
        }

        public static string 取聚落名(Clan c)
        {
            if (c == null)
            {
                return "";
            }
            try
            {
                Actor 长 = c.hasChief() ? c.getChief() : null;
                string 名 = 取聚落名(长);
                if (名.Length > 0)
                {
                    return 名;
                }
                foreach (Actor a in c.getUnits())
                {
                    名 = 取聚落名(a);
                    if (名.Length > 0)
                    {
                        return 名;
                    }
                }
            }
            catch (Exception)
            {
            }
            return "";
        }

        // 立族页按下「确认」后落到这里：把玩家选的姓、聚落、族名、字辈、格数写进族档。
        // 族名一旦写成自定名，后续改名不再覆盖它；姓与字辈变了，旧名册清空重取。
        public static void 定族(Clan c, string 族名, string 姓, string 聚落, string 首诗, int 格数)
        {
            if (c == null)
            {
                return;
            }
            族档 档0 = 取族档(c);
            if (!string.IsNullOrEmpty(姓))
            {
                档0.姓 = 姓;
            }
            if (!string.IsNullOrEmpty(聚落))
            {
                档0.地名 = 聚落;
            }
            if (首诗 != null && 首诗.Length == 字辈.一首字数)
            {
                档0.字辈 = 首诗;
            }
            档0.格数 = 格数 == 18 ? 18 : 19;
            if (!string.IsNullOrEmpty(族名))
            {
                档0.自定名 = 族名;
                try
                {
                    c.name = 族名;
                }
                catch (Exception)
                {
                }
            }
            档0.名册.Clear();
            档0.已用.Clear();
            档0.已用代 = 0;
        }

        public static string 家族名(Family f, Actor a)        {
            族档 档0 = 取家档(f, a);
            return 档0.类 == "人类" ? 档0.姓 + "家" : 档0.姓 + "一门";
        }

        // ── 人物名 ─────────────────────────────────────────────
        public static string 人名(Actor a)
        {
            族档 档0 = 档(a);
            string 旧;
            if (档0.名册.TryGetValue(a.id, out 旧) && !string.IsNullOrEmpty(旧))
            {
                return 旧;
            }
            int 代 = 世代.代(a, 档0);
            string 辈 = 字辈.字(档0.字辈, 代, Settings.字辈循环);
            if (!Settings.女子用辈 && a.isSexFemale())
            {
                辈 = "";
            }
            string[] 池 = 字池(档0.类);
            if (档0.类 == "人类" && a.isSexFemale())
            {
                池 = 女字;
            }
            string 选 = "";
            for (int 试 = 0; 试 < 12; 试++)
            {
                string 单 = 池[随机.位(a.id, 51 + 试, 池.Length)];
                string 全 = 拼(档0, 辈, 单);
                if (!档0.已用.Contains(全))
                {
                    选 = 全;
                    break;
                }
                选 = 全;
            }
            档0.已用.Add(选);
            档0.名册[a.id] = 选;
            if (代 > 档0.已用代)
            {
                档0.已用代 = 代;
            }
            return 选;
        }

        private static string 拼(族档 档0, string 辈, string 单)
        {
            if (档0.类 == "兽人" || 档0.类 == "矮人" || 档0.类 == "异族")
            {
                return 辈 + 单 + "·" + 档0.姓;
            }
            return 档0.姓 + 辈 + 单;
        }

        // ── 其余名牌 ───────────────────────────────────────────
        public static string 王国名(Kingdom k, int 盐)
        {
            string 族 = 王国族(k);
            string[] 词 = 姓望.国号;
            return 词[随机.位(k.id, 41 + 盐, 词.Length)]
                + 姓望.国尾(族)[随机.位(k.id, 42 + 盐, 姓望.国尾(族).Length)];
        }

        public static string 城市名(City c, int 盐)
        {
            string 族 = 城市族(c);
            return 姓望.地名[随机.位(c.id, 43 + 盐, 姓望.地名.Length)]
                + 姓望.城尾(族)[随机.位(c.id, 44 + 盐, 姓望.城尾(族).Length)];
        }

        public static string 文明名(Culture c, int 盐)
        {
            return 雅词[随机.位(c.id, 45 + 盐, 雅词.Length)] + "文明";
        }

        public static string 语言名(Language l, int 盐)
        {
            return 雅词[随机.位(l.id, 46 + 盐, 雅词.Length)] + "语";
        }

        public static string 宗教名(Religion r, int 盐)
        {
            return 雅词[随机.位(r.id, 47 + 盐, 雅词.Length)] + "教";
        }

        public static string 联盟名(Alliance al, int 盐)
        {
            return 雅词[随机.位(al.id, 48 + 盐, 雅词.Length)] + "之盟";
        }

        public static string 亚种名(Subspecies s, int 盐)
        {
            return 雅词[随机.位(s.id, 49 + 盐, 雅词.Length)] + "族";
        }

        private static string 王国族(Kingdom k)
        {
            try
            {
                Subspecies 亚 = k.getMainSubspecies();
                if (亚 != null && !string.IsNullOrEmpty(亚.species_id))
                {
                    return 族名(亚.species_id);
                }
                return 族名(k.getSpecies());
            }
            catch (Exception)
            {
                return "人类";
            }
        }

        private static string 城市族(City c)
        {
            try
            {
                Subspecies 亚 = c.getMainSubspecies();
                if (亚 != null && !string.IsNullOrEmpty(亚.species_id))
                {
                    return 族名(亚.species_id);
                }
                return 族名(c.getSpecies());
            }
            catch (Exception)
            {
                return "人类";
            }
        }

        public static string 对象族(NanoObject 个)
        {
            if (个 == null)
            {
                return "人类";
            }
            try
            {
                Actor 人 = 个 as Actor;
                if (人 != null && 人.asset != null)
                {
                    string 族 = 族名(人.asset.id);
                    if (族 == "异族")
                    {
                        族 = 族名(人.asset.base_asset_id);
                    }
                    return 族;
                }
                Clan 世 = 个 as Clan;
                if (世 != null) { return 族名(世.species_id); }
                Culture 文 = 个 as Culture;
                if (文 != null) { return 族名(文.species_id); }
                Language 语 = 个 as Language;
                if (语 != null) { return 族名(语.species_id); }
                Religion 教 = 个 as Religion;
                if (教 != null) { return 族名(教.species_id); }
                Subspecies 亚 = 个 as Subspecies;
                if (亚 != null) { return 族名(亚.species_id); }
                Kingdom 国 = 个 as Kingdom;
                if (国 != null) { return 王国族(国); }
                City 城 = 个 as City;
                if (城 != null) { return 城市族(城); }
            }
            catch (Exception)
            {
            }
            return "人类";
        }
    }
}





