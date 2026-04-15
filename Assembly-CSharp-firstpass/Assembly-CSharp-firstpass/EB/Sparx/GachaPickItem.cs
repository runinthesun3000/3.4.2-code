using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200019C RID: 412
	public class GachaPickItem
	{
		// Token: 0x06000A55 RID: 2645 RVA: 0x0003770C File Offset: 0x0003590C
		public GachaPickItem(Hashtable data = null)
		{
			if (data != null)
			{
				this.RewardType = Dot.String("type", data, string.Empty);
				this.RewardData = Dot.String("data", data, string.Empty);
				this.RewardCount = Dot.Integer("quantity", data, 0);
				if (this.RewardCount == 0)
				{
					this.RewardCount = Dot.Integer("count", data, 0);
				}
			}
			else
			{
				this.RewardType = string.Empty;
				this.RewardData = string.Empty;
				this.RewardCount = 0;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0000B6EB File Offset: 0x000098EB
		public override string ToString()
		{
			return string.Format("RewardType:{0} RewardData:{1} RewardCount:{2}", this.RewardType, this.RewardData, this.RewardCount);
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0000B70E File Offset: 0x0000990E
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0000B716 File Offset: 0x00009916
		public string RewardType { get; private set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0000B71F File Offset: 0x0000991F
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0000B727 File Offset: 0x00009927
		public string RewardData { get; private set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0000B730 File Offset: 0x00009930
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0000B738 File Offset: 0x00009938
		public int RewardCount { get; private set; }
	}
}
