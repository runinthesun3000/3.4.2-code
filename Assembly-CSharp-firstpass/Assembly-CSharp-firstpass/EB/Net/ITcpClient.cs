using System;

namespace EB.Net
{
	// Token: 0x020000E7 RID: 231
	public interface ITcpClient
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000693 RID: 1683
		// (set) Token: 0x06000694 RID: 1684
		int ReadTimeout { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000695 RID: 1685
		// (set) Token: 0x06000696 RID: 1686
		int WriteTimeout { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000697 RID: 1687
		DateTime LastTime { get; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000698 RID: 1688
		bool Connected { get; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000699 RID: 1689
		bool DataAvailable { get; }

		// Token: 0x0600069A RID: 1690
		bool Connect(string host, int port, int connectTimeout);

		// Token: 0x0600069B RID: 1691
		void Close();

		// Token: 0x0600069C RID: 1692
		int Read(byte[] buffer, int index, int count);

		// Token: 0x0600069D RID: 1693
		void Write(byte[] buffer, int index, int count);
	}
}
