using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000128 RID: 296
	public abstract class Condition : Operation
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x0000A48C File Offset: 0x0000868C
		public override void OnInputChanged()
		{
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0000A4A0 File Offset: 0x000086A0
		public override void Init()
		{
			base.Init();
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00009CEE File Offset: 0x00007EEE
		[Entry]
		public void Check()
		{
			this.Activate();
		}

		// Token: 0x0400057D RID: 1405
		[Property]
		public bool AutoCheck = true;
	}
}
