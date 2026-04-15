using System;

namespace EB.Sparx
{
	// Token: 0x0200017D RID: 381
	public enum LoginScreenFlags
	{
		// Token: 0x04000686 RID: 1670
		None,
		// Token: 0x04000687 RID: 1671
		AllowSkip,
		// Token: 0x04000688 RID: 1672
		NameSelect,
		// Token: 0x04000689 RID: 1673
		AccountMerge = 4,
		// Token: 0x0400068A RID: 1674
		CreateAccount = 8,
		// Token: 0x0400068B RID: 1675
		InvalidCredential = 16
	}
}
