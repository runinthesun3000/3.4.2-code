using System;

namespace EB.Sequence
{
	// Token: 0x02000134 RID: 308
	public class MenuItemAttribute : Attribute
	{
		// Token: 0x040005B2 RID: 1458
		public string Path = string.Empty;

		// Token: 0x040005B3 RID: 1459
		public Type VariableType;
	}
}
