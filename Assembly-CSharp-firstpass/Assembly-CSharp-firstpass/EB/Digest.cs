using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;

namespace EB
{
	// Token: 0x0200006E RID: 110
	public class Digest
	{
		// Token: 0x060003F1 RID: 1009 RVA: 0x00007A9B File Offset: 0x00005C9B
		public Digest(IDigest digest)
		{
			this._digest = digest;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00007AAA File Offset: 0x00005CAA
		public IDigest Implementation
		{
			get
			{
				return this._digest;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00007AB2 File Offset: 0x00005CB2
		public int DigestSize
		{
			get
			{
				return this._digest.GetDigestSize();
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00007ABF File Offset: 0x00005CBF
		public Digest Reset()
		{
			this._digest.Reset();
			return this;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00007ACD File Offset: 0x00005CCD
		public Digest Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
			return this;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00007ADC File Offset: 0x00005CDC
		public Digest Update(byte[] data, int offset, int length)
		{
			this._digest.BlockUpdate(data, offset, length);
			return this;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000202A4 File Offset: 0x0001E4A4
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._digest.DoFinal(array, 0);
			return array;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00007AED File Offset: 0x00005CED
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00007AFD File Offset: 0x00005CFD
		public static Digest Sha1()
		{
			return new Digest(new Sha1Digest());
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00007B09 File Offset: 0x00005D09
		public static Digest MD5()
		{
			return new Digest(new MD5Digest());
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00007B15 File Offset: 0x00005D15
		public static Digest FNV32()
		{
			return new Digest(new FNV32_Digest());
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00007B21 File Offset: 0x00005D21
		public static Digest FNV64()
		{
			return new Digest(new FNV64_Digest());
		}

		// Token: 0x040002AA RID: 682
		private IDigest _digest;
	}
}
