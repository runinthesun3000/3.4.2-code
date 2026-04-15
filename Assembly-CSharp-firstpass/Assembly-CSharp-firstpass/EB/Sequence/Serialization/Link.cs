using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000129 RID: 297
	[Serializable]
	public class Link
	{
		// Token: 0x0400057E RID: 1406
		public int outId;

		// Token: 0x0400057F RID: 1407
		public string outName = string.Empty;

		// Token: 0x04000580 RID: 1408
		public int inId;

		// Token: 0x04000581 RID: 1409
		public string inName = string.Empty;
	}
}
