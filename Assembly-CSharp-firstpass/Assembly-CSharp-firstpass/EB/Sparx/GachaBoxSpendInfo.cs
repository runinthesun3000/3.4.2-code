using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200019F RID: 415
	public class GachaBoxSpendInfo
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x0000B7D5 File Offset: 0x000099D5
		public GachaBoxSpendInfo(Hashtable data = null)
		{
			this.Cost = 0;
			this.Xp = 0;
			if (data != null)
			{
				this.Cost = Dot.Integer("cost", data, 0);
				this.Xp = Dot.Integer("xp", data, 0);
			}
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0000B815 File Offset: 0x00009A15
		public override string ToString()
		{
			return string.Format("Cost:{0} Xp:{1}", this.Cost, this.Xp);
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0000B837 File Offset: 0x00009A37
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0000B83F File Offset: 0x00009A3F
		public int Cost { get; private set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0000B848 File Offset: 0x00009A48
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x0000B850 File Offset: 0x00009A50
		public int Xp { get; private set; }
	}
}
