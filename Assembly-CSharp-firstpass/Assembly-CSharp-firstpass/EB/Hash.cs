using System;

namespace EB
{
	// Token: 0x0200007E RID: 126
	public static class Hash
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x0002112C File Offset: 0x0001F32C
		public static long FNV64(byte[] data, long init)
		{
			ulong num = (ulong)init;
			foreach (byte b in data)
			{
				num *= Hash.HASH_PRIME_64;
				num ^= (ulong)b;
			}
			return (long)num;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public static int StringHash(string data)
		{
			return Hash.FNV32(data);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00007E00 File Offset: 0x00006000
		public static int FNV32(string data)
		{
			return Hash.FNV32(data, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00007E0D File Offset: 0x0000600D
		public static int FNV32(string data, int init)
		{
			return Hash.FNV32(Encoding.GetBytes(data), init);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00007E1B File Offset: 0x0000601B
		public static int FNV32(byte[] data, int init)
		{
			return Hash.FNV32(data, 0, data.Length, init);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00021164 File Offset: 0x0001F364
		public static int FNV32(byte[] data, int offset, int count, int init)
		{
			uint num = (uint)init;
			for (int i = 0; i < count; i++)
			{
				num *= Hash.HASH_PRIME_32;
				num ^= (uint)data[i + offset];
			}
			return (int)num;
		}

		// Token: 0x040002C2 RID: 706
		public static ulong HASH_PRIME_64 = 1099511628211UL;

		// Token: 0x040002C3 RID: 707
		public static ulong HASH_INIT_64 = 14695981039346656037UL;

		// Token: 0x040002C4 RID: 708
		public static uint HASH_PRIME_32 = 16777619U;

		// Token: 0x040002C5 RID: 709
		public static uint HASH_INIT_32 = 2166136261U;
	}
}
