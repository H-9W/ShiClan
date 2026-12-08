using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace 氏族
{
    // 族谱导出：把面板里看到的十九格抄成一份文本，放在 模组目录\族谱\。
    // 只写不删；同名已存在就追加时间，绝不覆盖别人的旧谱。
    public static class 导出
    {
        public static string 目录()
        {
            string 根 = ModEntry.模组目录;
            if (string.IsNullOrEmpty(根))
            {
                return "";
            }
            string 谱 = Path.Combine(根, "族谱");
            if (!Directory.Exists(谱))
            {
                Directory.CreateDirectory(谱);
            }
            return 谱;
        }

        public static string 一族(族行 行)
        {
            string 目 = 目录();
            if (目.Length == 0)
            {
                return "拿不到模组目录，导出没落地";
            }
            if (行 == null)
            {
                return "没有选中的氏族";
            }
            string 名 = 行.名.Replace("·", "·").Replace("/", "／").Replace("\\", "＼");
            string 文 = 写(行);
            string 路 = Path.Combine(目, 名 + "-族谱.txt");
            try
            {
                if (File.Exists(路))
                {
                    路 = Path.Combine(目, 名 + "-族谱-" + DateTime.Now.ToString("MMdd-HHmm") + ".txt");
                }
                File.WriteAllText(路, 文, new UTF8Encoding(false));
                return "已导出：" + Path.GetFileName(路);
            }
            catch (Exception e)
            {
                return "导出失败：" + e.GetType().Name;
            }
        }

        public static string 全部()
        {
            string 目 = 目录();
            if (目.Length == 0)
            {
                return "拿不到模组目录，导出没落地";
            }
            if (读数.族表.Count == 0)
            {
                return "场上还没有本模组管得到的氏族";
            }
            StringBuilder 总 = new StringBuilder();
            总.AppendLine("氏族模组 v" + ModEntry.版本 + " 全族谱");
            总.AppendLine("导出时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            总.AppendLine();
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                总.AppendLine(写(读数.族表[i]));
                总.AppendLine();
                总.AppendLine("────────────────");
                总.AppendLine();
            }
            string 路 = Path.Combine(目, "全族谱-" + DateTime.Now.ToString("MMdd-HHmm") + ".txt");
            try
            {
                File.WriteAllText(路, 总.ToString(), new UTF8Encoding(false));
                return "已导出 " + 读数.族表.Count + " 族的全谱：" + Path.GetFileName(路);
            }
            catch (Exception e)
            {
                return "导出失败：" + e.GetType().Name;
            }
        }

        private static string 写(族行 行)
        {
            StringBuilder 文 = new StringBuilder();
            文.AppendLine(行.名 + "　族谱");
            文.AppendLine("在册 " + 行.人数 + " 人　族长 " + 行.族长 + "　最高第 " + Math.Max(1, 行.最高代) + " 代");
            文.AppendLine("字辈（十八字，今辈第 " + Math.Max(1, 行.已用辈) + " 字）：" + (行.字辈 ?? ""));
            文.AppendLine();
            文.AppendLine("祖宗十八代　十九格");
            for (int 代 = 1; 代 <= 19; 代++)
            {
                int 人 = 行.某代人数(代);
                string 表 = 代 - 1 < 行.各代代表.Count ? 行.各代代表[代 - 1] : "";
                文.AppendLine(string.Format("第{0,2}格　{1}　{2} 人　{3}",
                    代, (世代.称谓(代) + "　").PadRight(6, '　'), 人, string.IsNullOrEmpty(表) ? "—" : 表));
            }
            return 文.ToString();
        }
    }
}
