using System;
using System.Collections.Generic;
using System.Reflection;

namespace 氏族
{
    // 与「修仙模组」的深度联动。
    //
    // 两套模组各自编译成不同程序集，所以只走反射：
    //   修仙模组.境界授受.查境界(Actor) -> 境界{ 序, 名, 大境界, 生命, 攻击… }
    //   修仙模组.灵气复苏.当前浓度 / .开着
    //   修仙模组.面板数据.榜单(int)     -> List<榜行>{ 名, 境界, 境界序, 人 }
    //
    // 这里算的不是「一张榜」，而是三件真能改局面的事：
    // ① 修士归族：每个修士按 Actor.clan 归到某个氏族，族谱与族卡因此能标「修 n ｜ 金丹」。
    // ② 族运：族运 = 修士 ×2 + 飞升 ×10 + 大宗 +5。族运够高的族升格「仙门」，族名后挂出来。
    // ③ 道号供给：修士的名字由本模组的中文命名体系给（修仙模组榜里显示的就是这套名字）。
    public static class 联动
    {
        public class 修士行
        {
            public Actor 人;
            public string 名 = "";
            public string 境界 = "—";
            public int 序;
            public long 族ID;
            public string 族名 = "";
        }

        private static Type 授受类;
        private static Type 灵气类;
        private static Type 数据类;
        private static bool 找过;
        public static bool 已扫;
        public static string 最近读数 = "还没扫修士";

        public static readonly List<修士行> 表 = new List<修士行>();
        public static readonly Dictionary<long, int> 族修士 = new Dictionary<long, int>();
        public static readonly Dictionary<long, int> 族最高序 = new Dictionary<long, int>();
        public static readonly Dictionary<long, string> 族最高名 = new Dictionary<long, string>();
        public static readonly Dictionary<long, int> 族飞升 = new Dictionary<long, int>();
        public static readonly Dictionary<string, string> 名境 = new Dictionary<string, string>();

        private static float 上次扫;
        private static readonly List<string> 近事 = new List<string>();

        public static bool 有修仙
        {
            get
            {
                确保();
                return 授受类 != null;
            }
        }

        private static void 确保()
        {
            if (找过)
            {
                return;
            }
            找过 = true;
            try
            {
                授受类 = 找("修仙模组.境界授受");
                灵气类 = 找("修仙模组.灵气复苏");
                数据类 = 找("修仙模组.面板数据");
            }
            catch (Exception)
            {
                授受类 = null;
                灵气类 = null;
                数据类 = null;
            }
        }

        private static Type 找(string 全名)
        {
            Assembly[] 组 = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < 组.Length; i++)
            {
                try
                {
                    Type t = 组[i].GetType(全名, false);
                    if (t != null)
                    {
                        return t;
                    }
                }
                catch (Exception)
                {
                }
            }
            return null;
        }

        private static object 调静态(Type t, string 名, object[] 参)
        {
            if (t == null)
            {
                return null;
            }
            try
            {
                MethodInfo 法 = null;
                MethodInfo[] 全 = t.GetMethods(BindingFlags.Public | BindingFlags.Static);
                for (int i = 0; i < 全.Length; i++)
                {
                    if (全[i].Name == 名 && 全[i].GetParameters().Length == (参 == null ? 0 : 参.Length))
                    {
                        法 = 全[i];
                        break;
                    }
                }
                if (法 == null)
                {
                    return null;
                }
                return 法.Invoke(null, 参);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static object 读静态(Type t, string 名)
        {
            if (t == null)
            {
                return null;
            }
            try
            {
                PropertyInfo p = t.GetProperty(名, BindingFlags.Public | BindingFlags.Static);
                if (p != null)
                {
                    return p.GetValue(null, null);
                }
                FieldInfo f = t.GetField(名, BindingFlags.Public | BindingFlags.Static);
                if (f != null)
                {
                    return f.GetValue(null);
                }
            }
            catch (Exception)
            {
            }
            return null;
        }

        private static object 读字段(Type t, object 对, string 名)
        {
            try
            {
                FieldInfo f = t.GetField(名);
                return f == null ? null : f.GetValue(对);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string 灵气话()
        {
            确保();
            if (灵气类 == null)
            {
                return "";
            }
            object 浓度 = 读静态(灵气类, "当前浓度");
            object 开 = 读静态(灵气类, "开着");
            if (浓度 == null)
            {
                return "";
            }
            return "灵气 " + 浓度 + "/100" + (开 is bool && (bool)开 ? "" : "（封禁）");
        }

        private static bool 飞升(string 境)
        {
            return 境 != null && (境 == "飞升" || 境.Contains("飞升"));
        }

        // 扫一遍全场修士并归族。界面在打开、按刷、进榜/仙门页时调，不做每帧扫描。
        public static string 刷新(bool 强)
        {
            确保();
            if (!有修仙)
            {
                return "未检测到修仙模组";
            }
            if (!强 && 已扫 && UnityEngine.Time.unscaledTime - 上次扫 < 5f)
            {
                return 最近读数;
            }
            上次扫 = UnityEngine.Time.unscaledTime;
            已扫 = true;
            表.Clear();
            族修士.Clear();
            族最高序.Clear();
            族最高名.Clear();
            族飞升.Clear();
            名境.Clear();

            List<Actor> 人 = null;
            try
            {
                MapBox box = MapBox.instance;
                人 = box == null ? null : 容器.人物(box);
            }
            catch (Exception)
            {
                人 = null;
            }
            if (人 == null)
            {
                最近读数 = "读不到人物表";
                return 最近读数;
            }
            int 修 = 0;
            for (int i = 0; i < 人.Count; i++)
            {
                Actor a = 人[i];
                if (a == null)
                {
                    continue;
                }
                object 境 = 调静态(授受类, "查境界", new object[] { a });
                if (境 == null)
                {
                    continue;
                }
                修++;
                string 境名 = "—";
                int 序 = 0;
                try
                {
                    Type t = 境.GetType();
                    object 名对 = 读字段(t, 境, "名");
                    object 序对 = 读字段(t, 境, "序");
                    if (名对 != null)
                    {
                        境名 = 名对.ToString();
                    }
                    if (序对 != null && 序对 is int)
                    {
                        序 = (int)序对;
                    }
                }
                catch (Exception)
                {
                }
                修士行 行 = new 修士行();
                行.人 = a;
                行.名 = a.name == null ? "—" : a.name;
                行.境界 = 境名;
                行.序 = 序;
                try
                {
                    Clan 族 = a.clan;
                    if (族 != null)
                    {
                        行.族ID = 族.id;
                        行.族名 = 族.name;
                        int 旧;
                        if (族修士.TryGetValue(族.id, out 旧))
                        {
                            族修士[族.id] = 旧 + 1;
                        }
                        else
                        {
                            族修士[族.id] = 1;
                        }
                        int 上;
                        if (!族最高序.TryGetValue(族.id, out 上))
                        {
                            上 = -1;
                        }
                        if (序 > 上)
                        {
                            族最高序[族.id] = 序;
                            族最高名[族.id] = 境名;
                        }
                        if (飞升(境名))
                        {
                            int 飞;
                            族飞升.TryGetValue(族.id, out 飞);
                            族飞升[族.id] = 飞 + 1;
                        }
                    }
                }
                catch (Exception)
                {
                }
                表.Add(行);
                if (行.名.Length > 0 && !名境.ContainsKey(行.名))
                {
                    名境[行.名] = 境名;
                }
            }
            最近读数 = "修士 " + 修 + " 人 ｜ 名录 " + 表.Count + " 条";
            if (近事.Count == 0)
            {
                近事.Add("修士名录已接上：本模组供名，修仙模组授境界");
            }
            return 最近读数;
        }

        public static int 修士数()
        {
            return 表.Count;
        }

        // 给界面复用的一次性快照，避免排行页每行都重扫一遍全场。
        public static HashSet<Actor> 修士集(int 上限)
        {
            HashSet<Actor> 集 = new HashSet<Actor>();
            for (int i = 0; i < 表.Count && 集.Count < 上限; i++)
            {
                if (表[i].人 != null)
                {
                    集.Add(表[i].人);
                }
            }
            return 集;
        }

        public static int 族内修士(Clan 族, HashSet<Actor> 集)
        {
            if (族 == null || 集 == null)
            {
                return 0;
            }
            int 计 = 0;
            foreach (Actor a in 集)
            {
                if (a != null && a.clan == 族)
                {
                    计++;
                }
            }
            return 计;
        }

        public static int 飞升数()
        {
            int 计 = 0;
            for (int i = 0; i < 表.Count; i++)
            {
                if (飞升(表[i].境界))
                {
                    计++;
                }
            }
            return 计;
        }

        public static int 某族修士(long 族ID)
        {
            int 数;
            return 族修士.TryGetValue(族ID, out 数) ? 数 : 0;
        }

        public static string 某族最高(long 族ID)
        {
            string 名;
            return 族最高名.TryGetValue(族ID, out 名) ? 名 : "—";
        }

        public static int 某族飞升(long 族ID)
        {
            int 数;
            return 族飞升.TryGetValue(族ID, out 数) ? 数 : 0;
        }

        public static string 人的族名(string 名)
        {
            if (名 == null)
            {
                return "";
            }
            for (int i = 0; i < 表.Count; i++)
            {
                if (表[i].名 == 名)
                {
                    return 表[i].族名;
                }
            }
            return "";
        }

        public static string 人的境界(string 名)
        {
            string 境;
            if (名 != null && 名境.TryGetValue(名, out 境))
            {
                return 境;
            }
            return "";
        }

        // 族运：修士 ×2 + 飞升 ×10 + 大宗 +5。够 25 就是仙门。
        public static int 族运(long 族ID, int 人数)
        {
            return 某族修士(族ID) * 2 + 某族飞升(族ID) * 10 + (人数 >= 60 ? 5 : 0);
        }

        public static bool 是仙门(long 族ID, int 人数)
        {
            return 有修仙 && 族运(族ID, 人数) >= 25;
        }

        // 升格：族运够的族在名字后面挂「·仙门」，只挂一次；升格记录进近事。
        public static int 升格()
        {
            if (!有修仙 || !Settings.接管名牌)
            {
                return 0;
            }
            int 升 = 0;
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                族行 行 = 读数.族表[i];
                if (行.族 == null || 行.名 == null)
                {
                    continue;
                }
                if (!是仙门(行.族.id, 行.人数) || 行.名.EndsWith("仙门"))
                {
                    continue;
                }
                try
                {
                    行.族.name = 行.名 + "·仙门";
                    行.名 = 行.族.name;
                    升++;
                    记("升格仙门：" + 行.名 + "（修士 " + 某族修士(行.族.id) + " 人，族运 "
                        + 族运(行.族.id, 行.人数) + "）");
                }
                catch (Exception)
                {
                }
            }
            return 升;
        }

        public static void 记(string 事)
        {
            if (string.IsNullOrEmpty(事))
            {
                return;
            }
            近事.Insert(0, 事);
            while (近事.Count > 6)
            {
                近事.RemoveAt(近事.Count - 1);
            }
        }

        public static List<string> 近事表()
        {
            return 近事;
        }

        // 族内修士名单（按境界序倒序），族谱页用来铺「本族修士」。
        public static List<修士行> 某族名单(long 族ID, int 上限)
        {
            List<修士行> 出 = new List<修士行>();
            for (int i = 0; i < 表.Count; i++)
            {
                if (表[i].族ID == 族ID)
                {
                    出.Add(表[i]);
                }
            }
            for (int i = 1; i < 出.Count; i++)
            {
                修士行 手 = 出[i];
                int j = i - 1;
                while (j >= 0 && 出[j].序 < 手.序)
                {
                    出[j + 1] = 出[j];
                    j--;
                }
                出[j + 1] = 手;
            }
            while (出.Count > 上限)
            {
                出.RemoveAt(出.Count - 1);
            }
            return 出;
        }

        // 修仙模组自己那张榜，保留给排行页。
        public static List<object[]> 榜(int 上限)
        {
            List<object[]> 出 = new List<object[]>();
            确保();
            if (数据类 == null)
            {
                return 出;
            }
            object 果 = 调静态(数据类, "榜单", new object[] { 上限 });
            System.Collections.IEnumerable 行 = 果 as System.Collections.IEnumerable;
            if (行 == null)
            {
                return 出;
            }
            foreach (object 一 in 行)
            {
                if (一 == null)
                {
                    continue;
                }
                Type t = 一.GetType();
                object 名 = 读字段(t, 一, "名");
                object 境 = 读字段(t, 一, "境界");
                object 序 = 读字段(t, 一, "境界序");
                出.Add(new object[] { 名, 境, 序 });
            }
            return 出;
        }
    }
}


