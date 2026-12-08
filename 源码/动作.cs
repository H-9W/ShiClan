using System;
using System.Collections.Generic;

namespace 氏族
{
    // 面板上的三颗钮。每颗都要能反复按：有进展、不失控、每次都说清这一趟动了几个。
    public static class 动作
    {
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

        private static string 名(Actor a)
        {
            if (a == null)
            {
                return "null";
            }
            return string.IsNullOrEmpty(a.name) ? "无名者" : a.name;
        }
    }
}
