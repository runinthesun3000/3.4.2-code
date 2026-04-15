using System;

namespace EB.Sparx
{
	// Token: 0x020001C0 RID: 448
	public class LoginConfig
	{
		// Token: 0x040007A4 RID: 1956
		public LoginListener Listener;

		// Token: 0x040007A5 RID: 1957
		public bool RequireName;

		// Token: 0x040007A6 RID: 1958
		public Type LoginManagerType = typeof(LoginManagerSparx);
	}
}
