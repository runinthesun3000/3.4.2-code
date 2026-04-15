using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;

namespace EB
{
	// Token: 0x0200006F RID: 111
	public class Hmac
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x000202CC File Offset: 0x0001E4CC
		public Hmac(Digest digest, byte[] key)
		{
			this._digest = digest;
			this._key = new KeyParameter(key);
			this._mac = new HMac(this._digest.Implementation);
			this._mac.Init(this._key);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00007B2D File Offset: 0x00005D2D
		public int DigestSize
		{
			get
			{
				return this._digest.DigestSize;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00007B3A File Offset: 0x00005D3A
		public byte[] Key
		{
			get
			{
				return this._key.GetKey();
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00007B47 File Offset: 0x00005D47
		public void Reset()
		{
			this._mac.Reset();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00007B54 File Offset: 0x00005D54
		public void Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00007B61 File Offset: 0x00005D61
		public void Update(byte[] data, int offset, int length)
		{
			this._mac.BlockUpdate(data, offset, length);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0002031C File Offset: 0x0001E51C
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._mac.DoFinal(array, 0);
			return array;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00007B71 File Offset: 0x00005D71
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00007B80 File Offset: 0x00005D80
		public static Hmac Sha1(byte[] key)
		{
			return new Hmac(Digest.Sha1(), key);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00007B8D File Offset: 0x00005D8D
		public static Hmac MD5(byte[] key)
		{
			return new Hmac(Digest.MD5(), key);
		}

		// Token: 0x040002AB RID: 683
		private KeyParameter _key;

		// Token: 0x040002AC RID: 684
		private Digest _digest;

		// Token: 0x040002AD RID: 685
		private IMac _mac;
	}
}
