using System;
using System.Collections.Generic;

namespace 氏族
{
    // 检测：面板上那些「这一局现在能干什么」的数，都从这里拿，
    // 免得界面自己去翻游戏容器（界面只该管画，不该管怎么数人）。
    public static class 检测
    {
        // 能立族的人：会思考、成年、不是国王、在文明王国里、手上还没有族。
        // 与 动作.立族() 的取舍逐条对齐，否则按钮说「可立 37 人」而实际只立了 12 族。
        public static int 可立族()
        {
            MapBox box = MapBox.instance;
            if (box == null)
            {
                return 0;
            }
            int 计 = 0;
            try
            {
                List<Actor> 人 = 容器.人物(box);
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
                        continue;
                    }
                    if (a.clan != null)
                    {
                        continue;
                    }
                    计++;
                }
            }
            catch (Exception)
            {
                return 计;
            }
            return 计;
        }

        // 场上族里最大的那一个有多少人，用来给「大宗」定线（60 人以上算大宗）。
        public static int 最大族()
        {
            int 大 = 0;
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                if (读数.族表[i].人数 > 大)
                {
                    大 = 读数.族表[i].人数;
                }
            }
            return 大;
        }

        public static int 大宗数()
        {
            int 计 = 0;
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                if (读数.族表[i].人数 >= 60)
                {
                    计++;
                }
            }
            return 计;
        }

        public static string 一句话()
        {
            return "族 " + 读数.族数 + " ｜ 在册 " + 读数.总人 + " 人 ｜ 可立 " + 可立族() + " 人"
                + " ｜ 大宗 " + 大宗数() + " 族";
        }
    }
}
