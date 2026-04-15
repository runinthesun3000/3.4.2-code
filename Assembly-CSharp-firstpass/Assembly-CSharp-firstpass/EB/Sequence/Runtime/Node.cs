using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000120 RID: 288
	public class Node : IDisposable
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x0000A2F6 File Offset: 0x000084F6
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x0000A2FE File Offset: 0x000084FE
		public Component Parent { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0000A307 File Offset: 0x00008507
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x0000A30F File Offset: 0x0000850F
		public int Id { get; set; }

		// Token: 0x060007D3 RID: 2003 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void Init()
		{
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void Dispose()
		{
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void OnInputChanged()
		{
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void GlobalValueChanged()
		{
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void Serialize(BitStream bs)
		{
		}

		// Token: 0x04000570 RID: 1392
		public static string kAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
	}
}
