using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000202 RID: 514
	public static class Nonce
	{
		// Token: 0x06000D8F RID: 3471 RVA: 0x0003E6C8 File Offset: 0x0003C8C8
		public static string Generate()
		{
			Buffer buffer = new Buffer(12);
			buffer.WriteInt32BE(Time.Now);
			if (Nonce.device == 0)
			{
				Nonce.device = Hash.FNV32(Device.UniqueIdentifier);
			}
			buffer.WriteInt32BE(Nonce.device);
			if (Nonce.pid == 0)
			{
				Nonce.pid = (short)global::UnityEngine.Random.Range(1, 32767);
			}
			buffer.WriteInt16BE(Nonce.pid);
			Buffer buffer2 = buffer;
			short num = Nonce.inc;
			Nonce.inc = num + 1;
			buffer2.WriteInt16BE(num);
			return buffer.ToHexString().ToLower();
		}

		// Token: 0x040008E6 RID: 2278
		private static short inc;

		// Token: 0x040008E7 RID: 2279
		private static short pid;

		// Token: 0x040008E8 RID: 2280
		private static int device;
	}
}
