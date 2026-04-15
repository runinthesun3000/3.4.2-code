using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200011F RID: 287
	public class Exception : Exception
	{
		// Token: 0x060007CA RID: 1994 RVA: 0x0000A2C9 File Offset: 0x000084C9
		public Exception(Node node, string message)
			: base(message)
		{
			this.Node = node;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0000A2D9 File Offset: 0x000084D9
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x0000A2E1 File Offset: 0x000084E1
		public Node Node { get; set; }
	}
}
