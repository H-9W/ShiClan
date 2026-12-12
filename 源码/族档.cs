using System.Collections.Generic;

namespace 氏族
{
	public class 族档
	{
		public string 类;

		public long 键;

		public string 姓;

		public string 望;

		public string 字辈;

		public int 锚;

		public int 已用代 = 0;

		public string 地名 = "";

		public string 自定名 = "";

		public int 格数 = 19;

		public bool 校过;

		public Dictionary<long, int> 代册 = new Dictionary<long, int>();

		public Dictionary<long, string> 名册 = new Dictionary<long, string>();

		public HashSet<string> 已用 = new HashSet<string>();
	}
}
