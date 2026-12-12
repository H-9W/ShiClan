namespace 氏族
{
	public static class 随机
	{
		public static ulong 搅(ulong z)
		{
			z = (z ^ (z >> 30)) * 13787848793156543929uL;
			z = (z ^ (z >> 27)) * 10723151780598845931uL;
			return z ^ (z >> 31);
		}

		public static int 位(long 种子, int 盐, int 模)
		{
			if (模 <= 0)
			{
				return 0;
			}
			ulong s = (ulong)((种子 < 0) ? (-种子) : 种子);
			s = (ulong)((long)s + (long)(盐 * 7919) + -7046029254386353131L);
			ulong z = 搅(s);
			return (int)(z % (ulong)模);
		}

		public static bool 真假(long 种子, int 盐)
		{
			return 位(种子, 盐, 2) == 0;
		}
	}
}
