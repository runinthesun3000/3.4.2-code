using System;

namespace Ionic.Zlib
{
	// Token: 0x020002F9 RID: 761
	internal static class InternalConstants
	{
		// Token: 0x04000ECB RID: 3787
		internal static readonly int MAX_BITS = 15;

		// Token: 0x04000ECC RID: 3788
		internal static readonly int BL_CODES = 19;

		// Token: 0x04000ECD RID: 3789
		internal static readonly int D_CODES = 30;

		// Token: 0x04000ECE RID: 3790
		internal static readonly int LITERALS = 256;

		// Token: 0x04000ECF RID: 3791
		internal static readonly int LENGTH_CODES = 29;

		// Token: 0x04000ED0 RID: 3792
		internal static readonly int L_CODES = InternalConstants.LITERALS + 1 + InternalConstants.LENGTH_CODES;

		// Token: 0x04000ED1 RID: 3793
		internal static readonly int MAX_BL_BITS = 7;

		// Token: 0x04000ED2 RID: 3794
		internal static readonly int REP_3_6 = 16;

		// Token: 0x04000ED3 RID: 3795
		internal static readonly int REPZ_3_10 = 17;

		// Token: 0x04000ED4 RID: 3796
		internal static readonly int REPZ_11_138 = 18;
	}
}
