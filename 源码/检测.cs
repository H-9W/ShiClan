using System;
using System.Collections.Generic;
using UnityEngine;

namespace 氏族
{
    // 检测：面板上那些「这一局现在能干什么」的数，都从这里拿，
    // 免得界面自己去翻游戏容器（界面只该管画，不该管怎么数人）。
    //
    // v1.0.1 的改法：
    // ① 加快照。以前每画一次面板就把全场单位扫一遍（层 0 的画板块 + 底部注释各扫一次，
    //    排行页再扫一次），族多、人多的局光是「可立族」就要扫几千个 Actor。
    //    现在一份快照 2.5 秒内复用，按「刷」强制重算，重绘只读字段。
    // ② 口径统一。族数 / 在册 / 大宗 / 最大族都从 读数.族表 一次算完，
    //    不再让三个方法各扫一遍列表；「可立族」仍与 动作.立族() 逐条对齐。
    // ③ 读数更全。加修士数、仙门数、读不到的容器数，层 0 底部一行说清这一局能干什么。
    public static class 检测
    {
        public const int 大宗线 = 60;      // 60 人以上算大宗
        public const float 寿命 = 2.5f;    // 快照过期时间（秒）

        public class 快照
        {
            public int 族;
            public int 在册;
            public int 可立;      // 场上能立族的人（无族的文明成年）
            public int 非文明;    // 有族但不在文明里的单位，用来解释「为什么可立的比想的多」
            public int 大宗;
            public int 最大;
            public int 修士;
            public int 仙门;
            public int 坏读;      // 读不到的容器数
            public string 一句 = "还没扫";
            public float 时刻 = -999f;
            public bool 有效;
        }

        private static 快照 存 = new 快照();

        // 场上数据被改了（立族、续辈、改配置、按刷）就把快照作废，下一次取必然重算。
        public static void 作废()
        {
            存.有效 = false;
        }

        public static 快照 取(bool 强)
        {
            if (!强 && 存.有效 && Time.unscaledTime - 存.时刻 <= 寿命)
            {
                return 存;
            }
            扫();
            return 存;
        }

        public static 快照 取()
        {
            return 取(false);
        }

        private static void 扫()
        {
            快照 新 = new 快照();
            新.时刻 = Time.unscaledTime;
            新.族 = 读数.族数;
            新.在册 = 读数.总人;
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                族行 行 = 读数.族表[i];
                if (行 == null)
                {
                    continue;
                }
                if (行.人数 >= 大宗线)
                {
                    新.大宗++;
                }
                if (行.人数 > 新.最大)
                {
                    新.最大 = 行.人数;
                }
            }
            新.坏读 = 容器.坏读数().Length > 0 ? 1 : 0;
            数立族(新);
            if (联动.有修仙)
            {
                新.修士 = 联动.修士数();
                for (int i = 0; i < 读数.族表.Count; i++)
                {
                    族行 行 = 读数.族表[i];
                    if (行 != null && 行.族 != null && 联动.是仙门(行.族.id, 行.人数))
                    {
                        新.仙门++;
                    }
                }
            }
            新.一句 = "族 " + 新.族 + " ｜ 在册 " + 新.在册 + " 人 ｜ 可立 " + 新.可立 + " 人"
                + " ｜ 大宗 " + 新.大宗
                + (联动.有修仙 ? (" ｜ 修士 " + 新.修士 + " ｜ 仙门 " + 新.仙门) : "");
            新.有效 = true;
            存 = 新;
        }

        // 能立族的人：会思考、成年、不是国王、在文明王国里、手上还没有族。
        // 与 动作.立族() 的取舍逐条对齐，否则按钮说「可立 37 人」而实际只立了 12 族。
        private static void 数立族(快照 新)
        {
            MapBox box = MapBox.instance;
            if (box == null)
            {
                return;
            }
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
                        if (a.clan == null)
                        {
                            新.非文明++;
                        }
                        continue;
                    }
                    if (a.clan != null)
                    {
                        continue;
                    }
                    新.可立++;
                }
            }
            catch (Exception)
            {
                // 世界正在重载时容器会半空：保住已经数到的数，别把面板打成 0。
            }
        }

        public static int 可立族()
        {
            return 取(false).可立;
        }

        public static int 最大族()
        {
            return 取(false).最大;
        }

        public static int 大宗数()
        {
            return 取(false).大宗;
        }

        public static string 一句话()
        {
            return 取(false).一句;
        }
    }
}
