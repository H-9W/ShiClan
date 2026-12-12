using System;
using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
	public static class 命名
	{
		public static readonly string[] 自然词 = new string[24]
		{
			"银月", "永歌", "翡翠", "晨曦", "幽林", "星落", "露集", "风语", "月影", "碧落",
			"清漪", "疏影", "流萤", "栖梧", "落霞", "含芷", "朝颜", "夕岚", "霜叶", "烟汀",
			"云杉", "溪兰", "松照", "荷风"
		};

		public static readonly string[] 男字 = new string[60]
		{
			"尧", "舜", "禹", "汤", "文", "武", "成", "康", "昭", "明",
			"景", "桓", "穆", "襄", "简", "定", "献", "孝", "惠", "怀",
			"思", "敬", "慎", "恭", "俭", "让", "仁", "义", "礼", "智",
			"信", "忠", "恕", "敏", "朗", "清", "澄", "渊", "源", "淇",
			"洛", "渭", "汾", "淮", "汉", "沛", "泽", "霖", "霄", "峻",
			"岱", "崧", "岳", "岐", "岑", "岩", "松", "柏", "桐", "楠"
		};

		public static readonly string[] 女字 = new string[40]
		{
			"婉", "淑", "娴", "静", "姝", "妍", "娟", "娥", "媛", "嫣",
			"绮", "绫", "纨", "素", "罗", "缇", "绯", "绛", "黛", "翠",
			"碧", "玉", "瑶", "琼", "琳", "璇", "瑛", "珊", "瑚", "珠",
			"佩", "珩", "琬", "琰", "瑾", "瑜", "芝", "兰", "蕙", "蘅"
		};

		public static readonly string[] 精字 = new string[40]
		{
			"月", "星", "霜", "露", "岚", "溪", "云", "雪", "羽", "蝶",
			"花", "叶", "竹", "莹", "曦", "晨", "暮", "微", "澜", "漪",
			"汐", "澈", "沐", "沁", "芷", "葭", "苓", "萝", "蕖", "蓉",
			"荷", "莲", "蕊", "萼", "蕾", "芬", "芳", "馥", "馨", "疏"
		};

		public static readonly string[] 兽字 = new string[40]
		{
			"猛", "烈", "悍", "蛮", "凶", "暴", "怒", "啸", "吼", "嗥",
			"咬", "噬", "掠", "劫", "屠", "斩", "劈", "砍", "砸", "撞",
			"冲", "突", "袭", "侵", "攻", "战", "斗", "伐", "征", "剿",
			"灭", "焚", "燎", "燃", "焰", "炬", "炭", "烬", "岩", "骨"
		};

		public static readonly string[] 矮字 = new string[40]
		{
			"铁", "铜", "锡", "铅", "银", "金", "钻", "炉", "砧", "锤",
			"凿", "镐", "铲", "锹", "锯", "刨", "铆", "钉", "栓", "轴",
			"轮", "齿", "梁", "柱", "墙", "壁", "垣", "堡", "砦", "厅",
			"窑", "窖", "井", "矿", "脉", "砾", "砂", "灰", "炭", "磐"
		};

		public static readonly string[] 异字 = new string[30]
		{
			"冥", "幽", "玄", "沧", "溟", "荒", "墟", "烬", "焰", "血",
			"月", "霜", "雾", "沙", "渊", "磷", "魂", "魄", "魅", "魇",
			"魑", "魍", "魉", "影", "寂", "灭", "殇", "暝", "黯", "晦"
		};

		public static readonly string[] 雅词 = new string[44]
		{
			"昭明", "崇德", "怀仁", "尚义", "敦礼", "秉信", "承天", "景行", "清和", "端本",
			"弘道", "广泽", "思贤", "望舒", "含章", "履素", "惟馨", "守正", "持中", "养德",
			"宝善", "敦本", "贻谷", "燕翼", "绍庭", "扬烈", "树德", "务本", "立诚", "崇实",
			"履中", "蹈和", "含弘", "光大", "贞固", "干行", "坤载", "谦益", "恒升", "泰来",
			"凝晖", "清晏", "嘉遁", "安贞"
		};

		private static readonly Dictionary<long, 族档> 族档表 = new Dictionary<long, 族档>();

		private static readonly Dictionary<long, 族档> 家档表 = new Dictionary<long, 族档>();

		private static readonly Dictionary<long, 族档> 散档表 = new Dictionary<long, 族档>();

		public static int 档数
		{
			get
			{
				return 族档表.Count + 家档表.Count + 散档表.Count;
			}
		}

		public static string 族名(string 号)
		{
			string s = ((号 == null) ? "" : 号.ToLowerInvariant());
			if (s.IndexOf("精灵") >= 0 || s.IndexOf("elf") >= 0 || s.IndexOf("elv") >= 0)
			{
				return "精灵";
			}
			if (s.IndexOf("兽人") >= 0 || s.IndexOf("orc") >= 0)
			{
				return "兽人";
			}
			if (s.IndexOf("矮人") >= 0 || s.IndexOf("dwar") >= 0)
			{
				return "矮人";
			}
			if (s.IndexOf("snowman") >= 0 || s.IndexOf("yeti") >= 0 || s.IndexOf("vamp") >= 0 || s.IndexOf("demon") >= 0 || s.IndexOf("angel") >= 0 || s.IndexOf("incub") >= 0 || s.IndexOf("zomb") >= 0 || s.IndexOf("mumm") >= 0 || s.IndexOf("skelet") >= 0 || s.IndexOf("ghost") >= 0 || s.IndexOf("ifrit") >= 0 || s.IndexOf("undead") >= 0)
			{
				return "异族";
			}
			if (s.IndexOf("人类") >= 0 || s.IndexOf("human") >= 0 || s.IndexOf("people") >= 0 || s.IndexOf("men") >= 0 || s.IndexOf("man") >= 0)
			{
				return "人类";
			}
			return "异族";
		}

		public static string[] 字池(string 类)
		{
			switch (类)
			{
			case "精灵":
				return 精字;
			case "兽人":
				return 兽字;
			case "矮人":
				return 矮字;
			case "异族":
				return 异字;
			default:
				return 男字;
			}
		}

		public static 族档 取族档(Clan c)
		{
			族档 有;
			if (族档表.TryGetValue(((NanoObject)c).id, out 有) && 有 != null)
			{
				return 有;
			}
			族档 新 = 造档(((MetaObjectWithTraits<ClanData, ClanTrait>)(object)c).species_id, ((NanoObject)c).id);
			族档表[((NanoObject)c).id] = 新;
			新.锚 = 祖先深度(新, ((MetaObject<ClanData>)(object)c).getUnits());
			if (Settings.族名风格 == 1)
			{
				新.地名 = 取聚落名(c);
			}
			return 新;
		}

		public static 族档 取家档(Family f, Actor a)
		{
			族档 有;
			if (家档表.TryGetValue(((NanoObject)f).id, out 有) && 有 != null)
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
				号 = ((Asset)长.asset).id;
			}
			if (号 == null && a != null && a.asset != null)
			{
				号 = ((Asset)a.asset).id;
			}
			族档 新 = 造档(号, ((NanoObject)f).id);
			家档表[((NanoObject)f).id] = 新;
			新.锚 = ((a != null) ? 世代.原深度(a, 0) : 0);
			return 新;
		}

		public static 族档 取散档(Actor a)
		{
			族档 有;
			if (散档表.TryGetValue(((NanoObject)a).id, out 有) && 有 != null)
			{
				return 有;
			}
			string 号 = ((a.asset == null) ? null : ((Asset)a.asset).id);
			族档 新 = 造档(号, ((NanoObject)a).id);
			散档表[((NanoObject)a).id] = 新;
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
			if (!Settings.非人族中式 && 新.类 != "人类")
			{
				新.类 = "异族";
			}
			新.键 = 键;
			if (新.类 == "人类")
			{
				string 望;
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
					if (a != null)
					{
						int d = 世代.原深度(a, 0);
						if (d >= 0 && (小 < 0 || d < 小))
						{
							小 = d;
						}
					}
				}
			}
			catch (Exception)
			{
				return 0;
			}
			return (小 >= 0) ? 小 : 0;
		}

		public static string 氏族名(Clan c)
		{
			族档 档0 = 取族档(c);
			if (!string.IsNullOrEmpty(档0.自定名))
			{
				return 档0.自定名;
			}
			if (档0.类 == "人类")
			{
				string 真姓 = 族主姓(c);
				if (真姓.Length == 0)
				{
					真姓 = 档0.姓;
				}
				if (Settings.族名风格 == 1 && 档0.地名.Length > 0)
				{
					return 档0.地名 + 真姓 + "氏";
				}
				if (Settings.族名风格 == 2 && 档0.望.Length > 0 && 真姓 == 档0.姓)
				{
					return 档0.望 + 真姓 + "氏";
				}
				return 真姓 + "氏";
			}
			if (档0.类 == "精灵")
			{
				string 自然 = 自然词[随机.位(((NanoObject)c).id, 22, 自然词.Length)];
				return 档0.姓 + "氏·" + 自然 + 姓望.国尾精[随机.位(((NanoObject)c).id, 23, 姓望.国尾精.Length)];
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

		public static int 姓数()
		{
			return 姓望.人族姓望.Length;
		}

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

		public static bool 有汉字(string s)
		{
			if (s == null)
			{
				return false;
			}
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] >= '一' && s[i] <= '鿿')
				{
					return true;
				}
			}
			return false;
		}

		public static string 市名基(City c)
		{
			if (c == null)
			{
				return "";
			}
			string 真 = "";
			try
			{
				真 = ((NanoObject)c).name;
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
			return 姓望.地名[随机.位(((NanoObject)c).id, 43, 姓望.地名.Length)];
		}

		public static string 名首字(Actor a)
		{
			if (a == null)
			{
				return "";
			}
			string 名0 = "";
			try
			{
				名0 = ((NanoObject)a).name;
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
			if (头 < '一' || 头 > '鿿')
			{
				return "";
			}
			return 头.ToString();
		}

		public static string 取立族姓(Actor a)
		{
			string 己 = 名首字(a);
			if (己.Length > 0)
			{
				return 己;
			}
			return 取散档(a).姓;
		}

		public static void 钉名(Actor a, string 名)
		{
			if (a != null && !string.IsNullOrEmpty(名))
			{
				族档 档0 = 档(a);
				档0.名册[((NanoObject)a).id] = 名;
				if (!档0.已用.Contains(名))
				{
					档0.已用.Add(名);
				}
			}
		}

		public static City 找城(Actor a)
		{
			if (a == null)
			{
				return null;
			}
			object 城 = 反射.取(a, "city", "getCity", "home_city");
			City 有 = (City)((城 is City) ? 城 : null);
			if (有 != null)
			{
				return 有;
			}
			try
			{
				if (((BaseSimObject)a).kingdom != null)
				{
					object obj = 反射.取(((BaseSimObject)a).kingdom, "capital", "getCapital", "capital_city");
					有 = (City)((obj is City) ? obj : null);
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
				Actor 长 = (c.hasChief() ? c.getChief() : null);
				string 名 = 取聚落名(长);
				if (名.Length > 0)
				{
					return 名;
				}
				foreach (Actor a in ((MetaObject<ClanData>)(object)c).getUnits())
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
			if (首诗 != null && 首诗.Length == 18)
			{
				档0.字辈 = 首诗;
			}
			档0.格数 = ((格数 == 18) ? 18 : 19);
			if (!string.IsNullOrEmpty(族名))
			{
				档0.自定名 = 族名;
				try
				{
					((NanoObject)c).name = 族名;
				}
				catch (Exception)
				{
				}
			}
			档0.名册.Clear();
			档0.已用.Clear();
			档0.已用代 = 0;
			档0.校过 = !string.IsNullOrEmpty(姓);
		}

		public static string 避重(Clan 自族, string 名)
		{
			if (string.IsNullOrEmpty(名) || 自族 == null)
			{
				return 名;
			}
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null || box.clans == null)
			{
				return 名;
			}
			int 同 = 0;
			List<Clan> 众 = 容器.世族(box);
			for (int i = 0; i < 众.Count; i++)
			{
				Clan c = 众[i];
				if (c != null && ((NanoObject)c).id != ((NanoObject)自族).id && 基名(((NanoObject)c).name) == 名)
				{
					同++;
				}
			}
			if (同 <= 0)
			{
				return 名;
			}
			string[] 支 = new string[8] { "二", "三", "四", "五", "六", "七", "八", "九" };
			string 序 = ((同 - 1 < 支.Length) ? 支[同 - 1] : (同 + 1).ToString());
			return 名 + "·" + 序 + "支";
		}

		private static string 基名(string 名)
		{
			if (string.IsNullOrEmpty(名))
			{
				return "";
			}
			return 名;
		}

		public static string 首字(string 名)
		{
			if (名 == null || 名.Length < 1)
			{
				return "";
			}
			char 头 = 名[0];
			if (头 < '一' || 头 > '鿿')
			{
				return "";
			}
			return 头.ToString();
		}

		public static string 族主姓(Clan c)
		{
			if (c == null)
			{
				return "";
			}
			Actor 长 = null;
			try
			{
				长 = (c.hasChief() ? c.getChief() : null);
			}
			catch (Exception)
			{
				长 = null;
			}
			string 姓 = 首字((长 == null) ? null : ((NanoObject)长).name);
			if (姓.Length > 0)
			{
				return 姓;
			}
			try
			{
				foreach (Actor a in ((MetaObject<ClanData>)(object)c).getUnits())
				{
					姓 = 首字((a == null) ? null : ((NanoObject)a).name);
					if (姓.Length > 0)
					{
						return 姓;
					}
				}
			}
			catch (Exception)
			{
			}
			return "";
		}

		public static string 家主姓(Family f, Actor a)
		{
			Actor 长 = null;
			try
			{
				if (f != null)
				{
					长 = f.getAlpha();
					if (长 == null)
					{
						长 = f.getFounderFirst();
					}
				}
			}
			catch (Exception)
			{
				长 = null;
			}
			if (长 != null)
			{
				try
				{
					if (长.clan != null)
					{
						string 族姓 = 取族档(长.clan).姓;
						if (!string.IsNullOrEmpty(族姓))
						{
							return 族姓;
						}
					}
				}
				catch (Exception)
				{
				}
			}
			string 姓 = 首字((长 == null) ? null : ((NanoObject)长).name);
			if (姓.Length > 0)
			{
				return 姓;
			}
			return 首字((a == null) ? null : ((NanoObject)a).name);
		}

		public static int 校齐()
		{
			MapBox box = MapBox.instance;
			if ((object)(object)box == (object)null)
			{
				return 0;
			}
			if (!Settings.接管名牌)
			{
				return 0;
			}
			int 修 = 0;
			List<Clan> 众 = 容器.世族(box);
			for (int i = 0; i < 众.Count; i++)
			{
				Clan c = 众[i];
				if (c == null)
				{
					continue;
				}
				族档 档;
				try
				{
					档 = 取族档(c);
				}
				catch (Exception)
				{
					continue;
				}
				if (档.校过)
				{
					continue;
				}
				string 主2 = 族主姓(c);
				string 定姓 = 首字(档.自定名);
				if (定姓.Length > 0)
				{
					主2 = 定姓;
				}
				if (主2.Length > 0 && 主2 != 档.姓)
				{
					档.姓 = 主2;
					档.名册.Clear();
					档.已用.Clear();
					档.已用代 = 0;
					修++;
				}
				if (档.类 == "人类" && string.IsNullOrEmpty(档.自定名))
				{
					try
					{
						string 应2 = 氏族名(c);
						if (!string.IsNullOrEmpty(应2) && ((NanoObject)c).name != 应2)
						{
							((NanoObject)c).name = 应2;
							修++;
						}
					}
					catch (Exception)
					{
					}
				}
				if (主2.Length > 0)
				{
					档.校过 = true;
				}
			}
			List<Family> 家 = 容器.家族(box);
			for (int j = 0; j < 家.Count; j++)
			{
				Family f = 家[j];
				if (f == null)
				{
					continue;
				}
				Actor 长 = null;
				try
				{
					长 = f.getAlpha();
				}
				catch (Exception)
				{
					长 = null;
				}
				族档 档0;
				try
				{
					档0 = 取家档(f, 长);
				}
				catch (Exception)
				{
					continue;
				}
				if (档0.校过)
				{
					continue;
				}
				string 主 = 家主姓(f, 长);
				if (主.Length > 0 && 主 != 档0.姓)
				{
					档0.姓 = 主;
					档0.名册.Clear();
					档0.已用.Clear();
					修++;
				}
				if (档0.类 == "人类")
				{
					try
					{
						string 应 = 家族名(f, 长);
						if (!string.IsNullOrEmpty(应) && ((NanoObject)f).name != 应)
						{
							((NanoObject)f).name = 应;
							修++;
						}
					}
					catch (Exception)
					{
					}
				}
				if (主.Length > 0)
				{
					档0.校过 = true;
				}
			}
			if (修 > 0)
			{
				ModEntry.说("校齐：族/家的姓与族长、家长对齐了 " + 修 + " 处");
			}
			return 修;
		}

		public static string 重取(Actor a)
		{
			if (a == null)
			{
				return "";
			}
			try
			{
				族档 档0 = 档(a);
				档0.名册.Remove(((NanoObject)a).id);
				档0.已用.Remove(((NanoObject)a).name);
				return 人名(a);
			}
			catch (Exception)
			{
				return "";
			}
		}

		public static string 家族名(Family f, Actor a)
		{
			族档 档0 = 取家档(f, a);
			if (档0.类 == "人类")
			{
				string 主 = 家主姓(f, a);
				if (主.Length == 0)
				{
					主 = 档0.姓;
				}
				return 主 + "家";
			}
			return 档0.姓 + "一门";
		}

		public static string 人名(Actor a)
		{
			族档 档0 = 档(a);
			string 旧;
			if (档0.名册.TryGetValue(((NanoObject)a).id, out 旧) && !string.IsNullOrEmpty(旧))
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
				string 单 = 池[随机.位(((NanoObject)a).id, 51 + 试, 池.Length)];
				string 全 = 拼(档0, 辈, 单);
				if (!档0.已用.Contains(全))
				{
					选 = 全;
					break;
				}
				选 = 全;
			}
			档0.已用.Add(选);
			档0.名册[((NanoObject)a).id] = 选;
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

		public static string 王国名(Kingdom k, int 盐)
		{
			string 族 = 王国族(k);
			string[] 词 = 姓望.国号;
			return 词[随机.位(((NanoObject)k).id, 41 + 盐, 词.Length)] + 姓望.国尾(族)[随机.位(((NanoObject)k).id, 42 + 盐, 姓望.国尾(族).Length)];
		}

		public static string 城市名(City c, int 盐)
		{
			string 族 = 城市族(c);
			return 姓望.地名[随机.位(((NanoObject)c).id, 43 + 盐, 姓望.地名.Length)] + 姓望.城尾(族)[随机.位(((NanoObject)c).id, 44 + 盐, 姓望.城尾(族).Length)];
		}

		public static string 文明名(Culture c, int 盐)
		{
			return 雅词[随机.位(((NanoObject)c).id, 45 + 盐, 雅词.Length)] + "文明";
		}

		public static string 语言名(Language l, int 盐)
		{
			return 雅词[随机.位(((NanoObject)l).id, 46 + 盐, 雅词.Length)] + "语";
		}

		public static string 宗教名(Religion r, int 盐)
		{
			return 雅词[随机.位(((NanoObject)r).id, 47 + 盐, 雅词.Length)] + "教";
		}

		public static string 联盟名(Alliance al, int 盐)
		{
			return 雅词[随机.位(((NanoObject)al).id, 48 + 盐, 雅词.Length)] + "之盟";
		}

		public static string 亚种名(Subspecies s, int 盐)
		{
			return 雅词[随机.位(((NanoObject)s).id, 49 + 盐, 雅词.Length)] + "族";
		}

		private static string 王国族(Kingdom k)
		{
			try
			{
				Subspecies 亚 = k.getMainSubspecies();
				if (亚 != null && !string.IsNullOrEmpty(((MetaObjectWithTraits<SubspeciesData, SubspeciesTrait>)(object)亚).species_id))
				{
					return 族名(((MetaObjectWithTraits<SubspeciesData, SubspeciesTrait>)(object)亚).species_id);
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
				if (亚 != null && !string.IsNullOrEmpty(((MetaObjectWithTraits<SubspeciesData, SubspeciesTrait>)(object)亚).species_id))
				{
					return 族名(((MetaObjectWithTraits<SubspeciesData, SubspeciesTrait>)(object)亚).species_id);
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
				Actor 人 = (Actor)(object)((个 is Actor) ? 个 : null);
				if (人 != null && 人.asset != null)
				{
					string 族 = 族名(((Asset)人.asset).id);
					if (族 == "异族")
					{
						族 = 族名(人.asset.base_asset_id);
					}
					return 族;
				}
				Clan 世 = (Clan)(object)((个 is Clan) ? 个 : null);
				if (世 != null)
				{
					return 族名(((MetaObjectWithTraits<ClanData, ClanTrait>)(object)世).species_id);
				}
				Culture 文 = (Culture)(object)((个 is Culture) ? 个 : null);
				if (文 != null)
				{
					return 族名(((MetaObjectWithTraits<CultureData, CultureTrait>)(object)文).species_id);
				}
				Language 语 = (Language)(object)((个 is Language) ? 个 : null);
				if (语 != null)
				{
					return 族名(((MetaObjectWithTraits<LanguageData, LanguageTrait>)(object)语).species_id);
				}
				Religion 教 = (Religion)(object)((个 is Religion) ? 个 : null);
				if (教 != null)
				{
					return 族名(((MetaObjectWithTraits<ReligionData, ReligionTrait>)(object)教).species_id);
				}
				Subspecies 亚 = (Subspecies)(object)((个 is Subspecies) ? 个 : null);
				if (亚 != null)
				{
					return 族名(((MetaObjectWithTraits<SubspeciesData, SubspeciesTrait>)(object)亚).species_id);
				}
				Kingdom 国 = (Kingdom)(object)((个 is Kingdom) ? 个 : null);
				if (国 != null)
				{
					return 王国族(国);
				}
				City 城 = (City)(object)((个 is City) ? 个 : null);
				if (城 != null)
				{
					return 城市族(城);
				}
			}
			catch (Exception)
			{
			}
			return "人类";
		}
	}
}
