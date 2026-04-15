using System;

namespace EB
{
	// Token: 0x0200007D RID: 125
	public static class Fixed
	{
		// Token: 0x0600044C RID: 1100 RVA: 0x000210D8 File Offset: 0x0001F2D8
		public static short ToFixed16(float value, int bits)
		{
			int num = 1 << bits;
			return (short)(value * (float)num);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000210F4 File Offset: 0x0001F2F4
		public static float FromFixed16(short value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00021110 File Offset: 0x0001F310
		public static byte ToFixed8(float value, int bits)
		{
			int num = 1 << bits;
			return (byte)(value * (float)num);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x000210F4 File Offset: 0x0001F2F4
		public static float FromFixed8(byte value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}
	}
}
