using System;

namespace EB.Sequence
{
	// Token: 0x02000131 RID: 305
	public class VariableAttribute : Attribute
	{
		// Token: 0x040005AD RID: 1453
		public Type ExpectedType;

		// Token: 0x040005AE RID: 1454
		public Direction Direction;

		// Token: 0x040005AF RID: 1455
		public bool Show = true;
	}
}
