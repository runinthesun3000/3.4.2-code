using System;

namespace tar_cs
{
	// Token: 0x020002DA RID: 730
	public interface IArchiveDataWriter
	{
		// Token: 0x06001300 RID: 4864
		int Write(byte[] buffer, int count);

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001301 RID: 4865
		bool CanWrite { get; }
	}
}
