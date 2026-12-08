using System;
using System.Collections.Generic;

namespace 氏族
{
    // 活容器层：唯一一条「这一类对象现在到底有哪些」的通路。
    // 管理器的 list 是懒重建的缓存（_dirty_list 脏了会重建），所以 list 为空、
    // 但 Count>0 时不能念成「场上没有」，要退到 dict；两条都空才报读不到。
    // 人物比较特殊：ActorManager 往下继承到 SimSystemManager`2，公开面没有 list，
    // 只有 getSimpleList()（Cecil 点过签名）。
    public static class 容器
    {
        public static List<Actor> 人物(MapBox box)
        {
            if (box == null || box.units == null)
            {
                报("人物", "管理器 null");
                return new List<Actor>();
            }
            try
            {
                List<Actor> 册 = box.units.getSimpleList();
                return 册 == null ? new List<Actor>() : 册;
            }
            catch (Exception e)
            {
                报("人物", e.GetType().Name);
                return new List<Actor>();
            }
        }

        public static List<Clan> 世族(MapBox box)
        {
            if (box == null || box.clans == null)
            {
                报("世族", "管理器 null");
                return new List<Clan>();
            }
            return 抄(box.clans.list, box.clans.dict, "世族");
        }

        public static List<Family> 家族(MapBox box)
        {
            if (box == null || box.families == null)
            {
                报("家族", "管理器 null");
                return new List<Family>();
            }
            return 抄(box.families.list, box.families.dict, "家族");
        }

        public static List<Kingdom> 王国(MapBox box)
        {
            if (box == null || box.kingdoms == null)
            {
                报("王国", "管理器 null");
                return new List<Kingdom>();
            }
            return 抄(box.kingdoms.list, box.kingdoms.dict, "王国");
        }

        public static List<City> 城市(MapBox box)
        {
            if (box == null || box.cities == null)
            {
                报("城市", "管理器 null");
                return new List<City>();
            }
            return 抄(box.cities.list, box.cities.dict, "城市");
        }

        public static List<Culture> 文明(MapBox box)
        {
            if (box == null || box.cultures == null)
            {
                报("文明", "管理器 null");
                return new List<Culture>();
            }
            return 抄(box.cultures.list, box.cultures.dict, "文明");
        }

        public static List<Language> 语言(MapBox box)
        {
            if (box == null || box.languages == null)
            {
                报("语言", "管理器 null");
                return new List<Language>();
            }
            return 抄(box.languages.list, box.languages.dict, "语言");
        }

        public static List<Religion> 宗教(MapBox box)
        {
            if (box == null || box.religions == null)
            {
                报("宗教", "管理器 null");
                return new List<Religion>();
            }
            return 抄(box.religions.list, box.religions.dict, "宗教");
        }

        public static List<Alliance> 联盟(MapBox box)
        {
            if (box == null || box.alliances == null)
            {
                报("联盟", "管理器 null");
                return new List<Alliance>();
            }
            return 抄(box.alliances.list, box.alliances.dict, "联盟");
        }

        public static List<Subspecies> 亚种(MapBox box)
        {
            if (box == null || box.subspecies == null)
            {
                报("亚种", "管理器 null");
                return new List<Subspecies>();
            }
            return 抄(box.subspecies.list, box.subspecies.dict, "亚种");
        }

        private static List<T> 抄<T>(List<T> 列, Dictionary<long, T> 字, string 类) where T : NanoObject
        {
            List<T> 出 = new List<T>();
            if (列 != null && 列.Count > 0)
            {
                for (int i = 0; i < 列.Count; i++)
                {
                    if (列[i] != null)
                    {
                        出.Add(列[i]);
                    }
                }
                if (出.Count > 0)
                {
                    return 出;
                }
            }
            if (字 != null && 字.Count > 0)
            {
                foreach (KeyValuePair<long, T> 对 in 字)
                {
                    if (对.Value != null)
                    {
                        出.Add(对.Value);
                    }
                }
                if (出.Count > 0)
                {
                    return 出;
                }
            }
            报(类, "两条通路都空（本体不报数）");
            return 出;
        }

        // 读数用：报读不到必须能单独问出来，不能混成一个假 0。
        private static readonly List<string> 坏 = new List<string>();

        public static void 开局()
        {
            坏.Clear();
        }

        public static string 坏读数()
        {
            return 坏.Count == 0 ? "" : string.Join("；", 坏.ToArray());
        }

        private static void 报(string 类, string 因)
        {
            string 行 = 类 + "：" + 因;
            if (!坏.Contains(行) && 坏.Count < 20)
            {
                坏.Add(行);
            }
        }
    }
}
