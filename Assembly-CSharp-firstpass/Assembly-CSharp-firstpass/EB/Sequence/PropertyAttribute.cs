using System;

namespace EB.Sequence
{
	// Token: 0x0200012F RID: 303
	public class PropertyAttribute : Attribute
	{
		// Token: 0x040005A5 RID: 1445
		public string Description = string.Empty;

		// Token: 0x040005A6 RID: 1446
		public Type MapTo;

		// Token: 0x040005A7 RID: 1447
		public string Hint = string.Empty;

		// Token: 0x040005A8 RID: 1448
		public bool NonEditable;
	}
}
