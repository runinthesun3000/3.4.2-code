using System;

namespace EB.Net
{
	// Token: 0x020000E8 RID: 232
	public static class TcpClientFactory
	{
		// Token: 0x0600069E RID: 1694 RVA: 0x00009277 File Offset: 0x00007477
		public static ITcpClient Create(bool secure)
		{
			return new TcpClientBouncy(secure);
		}
	}
}
