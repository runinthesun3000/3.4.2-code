using System;

namespace EB
{
	// Token: 0x020000A7 RID: 167
	public static class StringUtil
	{
		// Token: 0x06000534 RID: 1332 RVA: 0x000084D9 File Offset: 0x000066D9
		public static string Possesive(string value)
		{
			if (value.EndsWith("s") || value.EndsWith("S"))
			{
				return value + "'";
			}
			return value + "'s";
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00025910 File Offset: 0x00023B10
		public static string SafeKey(string src)
		{
			src = src.ToLower();
			int i = 0;
			while (i < src.Length)
			{
				if (Array.IndexOf<char>(StringUtil.valid, src[i]) < 0)
				{
					src = src.Remove(i, 1);
				}
				else
				{
					i++;
				}
			}
			return src;
		}

		// Token: 0x0400036D RID: 877
		private static char[] valid = "abcdefghijklmnopqrstuvwxyz0123456789/_".ToCharArray();
	}
}
