using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200012C RID: 300
	[Serializable]
	public enum NodeType
	{
		// Token: 0x04000596 RID: 1430
		None,
		// Token: 0x04000597 RID: 1431
		Event,
		// Token: 0x04000598 RID: 1432
		Action,
		// Token: 0x04000599 RID: 1433
		Condition,
		// Token: 0x0400059A RID: 1434
		Variable
	}
}
