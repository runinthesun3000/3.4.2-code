using System;

namespace EB
{
	// Token: 0x02000070 RID: 112
	public static class Crypto
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x00007B9A File Offset: 0x00005D9A
		public static byte[] CreateKey(string str)
		{
			return Encoding.GetBytes(str);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00020344 File Offset: 0x0001E544
		public static byte[] RandomBytes(int length)
		{
			Random random = new Random(Time.Now);
			byte[] array = new byte[length];
			random.NextBytes(array);
			return array;
		}
	}
}
