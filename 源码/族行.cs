using System.Collections.Generic;

namespace 氏族
{
	public class 族行
	{
		public Clan 族;

		public string 名;

		public int 人数;

		public string 族长;

		public string 字辈;

		public int 已用辈;

		public int 最高代;

		public int 格数 = 19;

		public int[] 代分布 = new int[24];

		public List<string> 各代代表 = new List<string>();

		public int 某代人数(int 代)
		{
			if (代 < 1)
			{
				return 0;
			}
			if (代 >= 代分布.Length)
			{
				return 代分布[代分布.Length - 1];
			}
			return 代分布[代];
		}
	}
}
