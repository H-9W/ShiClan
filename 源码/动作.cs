using System;
using System.Collections.Generic;

namespace 氏族
{
    // 面板上的三颗钮。每颗都要能反复按：有进展、不失控、每次都说清这一趟动了几个。
    public static class 动作
    {
        // 单人立族后界面要立刻跳进这一族的族谱，所以把刚立的族号留一手。
        public static long 最近族ID;
        // 立族：给场上无族的文明成年人立中式氏族。
        // ClanManager.newClan(Actor, bool) 是公开签名（Cecil 点过），内部就是 Clan.newClan(族长, 加不加默认天赋）。
        // 一次上限 40 族：人口上万的城市一口气造几千族，下一帧就等死。
        public static string 立族()
        {
            MapBox box = MapBox.instance;
            if (box == null || box.clans == null)
            {
                return "立族失败：氏族容器读不到";
            }
            List<Actor> 人 = 容器.人物(box);
            int 新立 = 0;
            int 缺族 = 0;
            int 跳过 = 0;
            for (int i = 0; i < 人.Count; i++)
            {
                Actor a = 人[i];
                if (a == null)
                {
                    continue;
                }
                if (!a.isSapient() || !a.isAdult() || a.isKing())
                {
                    continue;
                }
                if (a.kingdom == null || !a.kingdom.isCiv())
                {
                    跳过++;
                    continue;
                }
                if (a.clan != null)
                {
                    continue;
                }
                缺族++;
                if (新立 >= 40)
                {
                    continue;
                }
                try
                {
                    Clan 族 = box.clans.newClan(a, true);
                    if (族 != null && a.clan == 族)
                    {
                        新立++;
                    }
                }
                catch (Exception e)
                {
                    ModEntry.说("立族失败：" + 名(a) + " ｜ " + e.GetType().Name);
                }
            }
            读数.采集();
            return "立族：新立 " + 新立 + " 族（无族文明成人 " + 缺族 + " 人，单次上限 40）"
                + " ｜ 非文明单位跳过 " + 跳过 + " ｜ 现共 " + 读数.族数 + " 族";
        }

        // 立族页的候选：能立族的人，按年龄从大到小取前「数」个（起点用「换一批」往后挪）。
        // 条件与 检测.可立族 / 立族() 完全一致，页上选得到的人一定立得成。
        public static List<Actor> 候选人(int 起, int 数)
        {
            List<Actor> 出 = new List<Actor>();
            MapBox box = MapBox.instance;
            if (box == null)
            {
                return 出;
            }
            List<Actor> 人 = 容器.人物(box);
            List<Actor> 合 = new List<Actor>();
            for (int i = 0; i < 人.Count; i++)
            {
                Actor a = 人[i];
                if (a == null)
                {
                    continue;
                }
                if (!a.isSapient() || !a.isAdult() || a.isKing())
                {
                    continue;
                }
                if (a.kingdom == null || !a.kingdom.isCiv() || a.clan != null)
                {
                    continue;
                }
                合.Add(a);
            }
            // 年龄大的先给：年纪越老，越像开族的那一位。
            for (int i = 1; i < 合.Count; i++)
            {
                Actor 手 = 合[i];
                int j = i - 1;
                while (j >= 0 && 合[j].age < 手.age)
                {
                    合[j + 1] = 合[j];
                    j--;
                }
                合[j + 1] = 手;
            }
            for (int i = 起; i < 合.Count && 出.Count < 数; i++)
            {
                出.Add(合[i]);
            }
            return 出;
        }

        // 单人立族：族长、族名、姓、聚落、字辈、格数全由立族页给。
        // 与批量立族共用同一条 newClan，只是把名字写死成玩家选的那一套。
        public static string 立族(Actor a, string 族名, string 姓, string 聚落, string 首诗, int 格数)
        {
            MapBox box = MapBox.instance;
            if (box == null || box.clans == null)
            {
                return "立族失败：氏族容器读不到";
            }
            if (a == null)
            {
                return "立族失败：没选族长";
            }
            if (!a.isSapient() || !a.isAdult() || a.isKing())
            {
                return "立族失败：" + 名(a) + " 不满足（会思考/成年/非国王）";
            }
            if (a.kingdom == null || !a.kingdom.isCiv())
            {
                return "立族失败：" + 名(a) + " 不在文明王国里";
            }
            if (a.clan != null)
            {
                return "立族失败：" + 名(a) + " 已经有族了";
            }
            string 原名 = 名(a);
            Clan 族 = null;
            try
            {
                族 = box.clans.newClan(a, true);
            }
            catch (Exception e)
            {
                return "立族失败：" + 名(a) + " ｜ " + e.GetType().Name + " " + e.Message;
            }
            if (族 == null || a.clan != 族)
            {
                return "立族失败：" + 名(a) + " 没被挂进新族";
            }
            最近族ID = 族.id;
            // 名字这一层单独兜一次：就算定族里读族档抛了，族也已经立起来了，
            // 界面该拿到「立族了，但取名没成」而不是整条动作一起崩。
            string 名报 = "";
            try
            {
                命名.定族(族, 族名, 姓, 聚落, 首诗, 格数);
            }
            catch (Exception e)
            {
                名报 = " ｜ 取名没成：" + e.GetType().Name + " " + e.Message;
            }
            try
            {
                // 族长立了族还是本人：他叫唐三，族叫唐氏，名字不该被字辈重排成唐安。
                if (!string.IsNullOrEmpty(姓) && 原名.Length > 1 && 原名.Substring(0, 1) == 姓)
                {
                    命名.钉名(a, 原名);
                }
                else
                {
                    string 新名 = 命名.人名(a);
                    if (!string.IsNullOrEmpty(新名))
                    {
                        a.setName(新名, false);
                    }
                }
            }
            catch (Exception)
            {
            }
            读数.采集();
            检测.作废();
            string 族真名 = "";
            try
            {
                族真名 = 命名.氏族名(族);
            }
            catch (Exception)
            {
            }
            return "立族：" + (string.IsNullOrEmpty(族名) ? 族真名 : 族名)
                + "（族长 " + 名(a) + "，" + (格数 == 18 ? "18 格" : "19 格") + "）" + 名报;
        }

        // 续辈起名：只补「族内还没有中文名」的人，不动已经定过名的。
        // 名字按代数取辈字，所以新出生的这一代自动接在上一代下面。
        public static string 续辈()
        {
            MapBox box = MapBox.instance;
            if (box == null)
            {
                return "续辈失败：世界还没加载";
            }
            List<Actor> 人 = 容器.人物(box);
            int 补 = 0;
            int 过 = 0;
            int 失 = 0;
            for (int i = 0; i < 人.Count; i++)
            {
                Actor a = 人[i];
                if (a == null || !a.isSapient() || a.clan == null)
                {
                    continue;
                }
                if (改名.有中文(a.name))
                {
                    过++;
                    continue;
                }
                try
                {
                    string 新 = 命名.人名(a);
                    if (!string.IsNullOrEmpty(新))
                    {
                        a.setName(新, false);
                        补++;
                    }
                }
                catch (Exception)
                {
                    失++;
                }
            }
            读数.采族谱();
            return "续辈：补名 " + 补 + " 人 ｜ 本已有中文名 " + 过 + " 人" + (失 > 0 ? " ｜ 失败 " + 失 : "");
        }

        // 还原原名：把 setName 改过的对象退回英文原名，榜单清空。
        // 这条是回滚钮，不是「关模组」——关模组要删 mods\氏族 那一整个文件夹。
        public static string 还原()
        {
            string 回 = 改名.还原全部();
            读数.采集();
            return 回;
        }

        public static string 名(Actor a)
        {
            if (a == null)
            {
                return "null";
            }
            return string.IsNullOrEmpty(a.name) ? "无名者" : a.name;
        }
    }
}


