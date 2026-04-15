using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x0200006D RID: 109
	public class FNV32_Digest : IDigest
	{
		// Token: 0x060003EA RID: 1002 RVA: 0x00007A62 File Offset: 0x00005C62
		public int GetDigestSize()
		{
			return 4;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x000071A6 File Offset: 0x000053A6
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00007A65 File Offset: 0x00005C65
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_32;
			this._hash ^= (uint)b;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00020234 File Offset: 0x0001E434
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_32;
				this._hash ^= (uint)input[i + inOff];
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00020278 File Offset: 0x0001E478
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00007A87 File Offset: 0x00005C87
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_32;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00007A94 File Offset: 0x00005C94
		public string AlgorithmName
		{
			get
			{
				return "FVN32";
			}
		}

		// Token: 0x040002A9 RID: 681
		private uint _hash = Hash.HASH_INIT_32;
	}
}
