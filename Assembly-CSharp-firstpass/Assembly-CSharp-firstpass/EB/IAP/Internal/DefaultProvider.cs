using System;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020000DE RID: 222
	internal class DefaultProvider : Provider
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x0000914C File Offset: 0x0000734C
		private DefaultProvider(Config config)
		{
			this._config = config;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0000915B File Offset: 0x0000735B
		public static DefaultProvider Create(Config config)
		{
			return new DefaultProvider(config);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00009163 File Offset: 0x00007363
		public void PurchaseItem(Item item)
		{
			if (this._config.OnPurchaseFailed != null)
			{
				this._config.OnPurchaseFailed("Not supported");
			}
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0002AEDC File Offset: 0x000290DC
		public void Enumerate(List<Item> items)
		{
			foreach (Item item in items)
			{
				item.valid = true;
			}
			if (this._config.OnEnumerate != null)
			{
				this._config.OnEnumerate();
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Complete(Transaction transaction)
		{
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0000918A File Offset: 0x0000738A
		public string Name
		{
			get
			{
				return "default";
			}
		}

		// Token: 0x0400045B RID: 1115
		private Config _config;
	}
}
