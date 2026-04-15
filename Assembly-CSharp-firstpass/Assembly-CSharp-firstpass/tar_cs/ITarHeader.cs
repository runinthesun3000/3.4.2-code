using System;

namespace tar_cs
{
	// Token: 0x020002DB RID: 731
	public interface ITarHeader
	{
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001302 RID: 4866
		// (set) Token: 0x06001303 RID: 4867
		string FileName { get; set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001304 RID: 4868
		// (set) Token: 0x06001305 RID: 4869
		int Mode { get; set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001306 RID: 4870
		// (set) Token: 0x06001307 RID: 4871
		int UserId { get; set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001308 RID: 4872
		// (set) Token: 0x06001309 RID: 4873
		string UserName { get; set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600130A RID: 4874
		// (set) Token: 0x0600130B RID: 4875
		int GroupId { get; set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600130C RID: 4876
		// (set) Token: 0x0600130D RID: 4877
		string GroupName { get; set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600130E RID: 4878
		// (set) Token: 0x0600130F RID: 4879
		long SizeInBytes { get; set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001310 RID: 4880
		// (set) Token: 0x06001311 RID: 4881
		DateTime LastModification { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001312 RID: 4882
		int HeaderSize { get; }
	}
}
