using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000121 RID: 289
	public class Trigger
	{
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060007D9 RID: 2009 RVA: 0x0000A318 File Offset: 0x00008518
		// (remove) Token: 0x060007DA RID: 2010 RVA: 0x0000A331 File Offset: 0x00008531
		public event Action trigger;

		// Token: 0x060007DB RID: 2011 RVA: 0x0000A34A File Offset: 0x0000854A
		public bool IsValid()
		{
			return this.trigger != null;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0000A35A File Offset: 0x0000855A
		public void Invoke()
		{
			if (this.trigger != null)
			{
				this.trigger();
			}
		}
	}
}
