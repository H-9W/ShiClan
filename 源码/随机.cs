using System;

namespace 氏族
{
    // 确定性取字：同一个种子永远得到同一个下标，否则滴答一响牌子就换人。
    // 取模前先过一遍 splitmix64 的收尾混合，把高位搅匀——池子长度多是 4/8/16/20 这类
    // 含因子 2 的数，直接用 LCG 低位取模会让「国号」和「国尾」被同几个比特钉在一起。
    public static class 随机
    {
        public static ulong 搅(ulong z)
        {
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        public static int 位(long 种子, int 盐, int 模)
        {
            if (模 <= 0)
            {
                return 0;
            }
            ulong s = (ulong)(种子 < 0 ? -种子 : 种子);
            s = s + (ulong)(盐 * 7919) + 0x9E3779B97F4A7C15UL;
            ulong z = 搅(s);
            return (int)(z % (ulong)模);
        }

        public static bool 真假(long 种子, int 盐)
        {
            return 位(种子, 盐, 2) == 0;
        }
    }
}
