using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x0200006C RID: 108
	public class FNV64_Digest : IDigest
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x00007A15 File Offset: 0x00005C15
		public int GetDigestSize()
		{
			return 8;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000071A6 File Offset: 0x000053A6
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00007A18 File Offset: 0x00005C18
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_64;
			this._hash ^= (ulong)b;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000201C4 File Offset: 0x0001E3C4
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_64;
				this._hash ^= (ulong)input[i + inOff];
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00020208 File Offset: 0x0001E408
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00007A3B File Offset: 0x00005C3B
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_64;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00007A48 File Offset: 0x00005C48
		public string AlgorithmName
		{
			get
			{
				return "FVN64";
			}
		}

		// Token: 0x040002A8 RID: 680
		private ulong _hash = Hash.HASH_INIT_64;
	}
}
