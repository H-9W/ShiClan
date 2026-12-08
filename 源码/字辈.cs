using System;
using System.Text;

namespace 氏族
{
    // 字辈：一族一首，十八个字，一字一代。
    // 为什么是十八：祖宗十八代上九下九共十八格，字辈正好一字对一代，第 19 代以后按配置循环。
    // 每首一律十八字（4+4+4+6 折行显示），不写十九字也不写十七字——
    // 数目对不上，族谱里「用到第几字」这一行就会与代数错一位，屏上看着就是族谱在胡说。
    public static class 字辈
    {
        public const int 一首字数 = 18;

        public static readonly string[] 诗 =
        {
            "承宗绍祖德厚流光永世其昌家声丕振克绳",
            "文运开泰忠孝传家诗礼继世光前裕后永昌",
            "国正天顺官清民安家和福厚志学崇德立元",
            "元亨利贞仁义礼智温良恭俭让承先启后昆",
            "世德作求修齐治平忠厚传家诗书继世永昌",
            "克勤克俭惟耕惟读传家礼义廉耻为纲守正",
            "光宗耀祖显亲扬名立身行道忠孝节义传芳",
            "天锡纯嘏世泽绵长诒谋燕翼绳其祖武永昌",
            "崇文尚武敦品励学敦亲睦族忠信笃敬永昌",
            "积善余庆积德裕后敦伦饬纪光耀门楣永昌",
            "诗礼簪缨耕读渔樵忠孝传家世守勿替永昌",
            "敦宗睦族崇德象贤克绍箕裘燕翼贻谋永昌",
            "孝悌忠信礼义廉耻温良恭俭让勤勇诚明恕",
            "源远流长根深叶茂诗书继世忠厚传家永昌",
            "志存高远学以致用修身齐家治国安邦永昌",
            "承先启后继往开来敦亲睦族和顺致祥永昌"
        };

        public static string 取(long 种子)
        {
            string 首 = 诗[随机.位(种子, 31, 诗.Length)];
            // 长度不对就退回第一首：宁可全族共用一个常见字辈，也不要越界取字取出一串空格。
            return 首.Length == 一首字数 ? 首 : 诗[0];
        }

        // 第 代（从 1 起）用哪个辈字。循环关掉以后，第 19 代起不再取字（返回空串），
        // 名字就退回「姓 + 单字名」，族谱里仍按「第 N 代」记数 —— 这一条要如实写在 README 里。
        public static string 字(string 首, int 代, bool 循环)
        {
            if (首 == null || 首.Length != 一首字数 || 代 < 1)
            {
                return "";
            }
            int 位 = 代 - 1;
            if (位 >= 一首字数)
            {
                if (!循环)
                {
                    return "";
                }
                位 = 位 % 一首字数;
            }
            return 首.Substring(位, 1);
        }

        // 4+4+4+6 折行：屏上和日志里都按这个读，别一处四字一处六字。
        public static string 排版(string 首)
        {
            if (首 == null || 首.Length != 一首字数)
            {
                return 首 == null ? "" : 首;
            }
            StringBuilder 出 = new StringBuilder();
            出.Append(首.Substring(0, 4)).Append('，');
            出.Append(首.Substring(4, 4)).Append('，');
            出.Append(首.Substring(8, 4)).Append('，');
            出.Append(首.Substring(12, 6));
            return 出.ToString();
        }
    }
}


