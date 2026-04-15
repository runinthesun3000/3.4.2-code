using System;
using System.Collections.Generic;
using EB.IAP.Internal;

namespace EB.IAP
{
	// Token: 0x020000D9 RID: 217
	public class Manager
	{
		// Token: 0x06000644 RID: 1604 RVA: 0x00009025 File Offset: 0x00007225
		public Manager(Config config)
		{
			this._provider = ProviderFactory.Create(config);
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00009039 File Offset: 0x00007239
		public string ProviderName
		{
			get
			{
				return this._provider.Name;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00009046 File Offset: 0x00007246
		public void PurchaseItem(Item item)
		{
			this._provider.PurchaseItem(item);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00009054 File Offset: 0x00007254
		public void Enumerate(List<Item> items)
		{
			this._provider.Enumerate(items);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00009062 File Offset: 0x00007262
		public void Complete(Transaction t)
		{
			this._provider.Complete(t);
		}

		// Token: 0x04000443 RID: 1091
		private Provider _provider;
	}
}
