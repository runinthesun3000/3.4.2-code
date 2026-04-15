using System;

namespace EB.Sparx
{
	// Token: 0x020001F7 RID: 503
	public struct EndPointOptions
	{
		// Token: 0x040008AD RID: 2221
		public byte[] Key;

		// Token: 0x040008AE RID: 2222
		public string Protocol;

		// Token: 0x040008AF RID: 2223
		public bool KeepAlive;

		// Token: 0x040008B0 RID: 2224
		public string KeepAliveUrl;

		// Token: 0x040008B1 RID: 2225
		public int KeepAliveInterval;

		// Token: 0x040008B2 RID: 2226
		public int ActivityTimeout;
	}
}
