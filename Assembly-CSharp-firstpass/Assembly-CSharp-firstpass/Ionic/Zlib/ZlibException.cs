using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x020002F7 RID: 759
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000E")]
	public class ZlibException : Exception
	{
		// Token: 0x06001415 RID: 5141 RVA: 0x00012161 File Offset: 0x00010361
		public ZlibException()
		{
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x000117B7 File Offset: 0x0000F9B7
		public ZlibException(string s)
			: base(s)
		{
		}
	}
}
