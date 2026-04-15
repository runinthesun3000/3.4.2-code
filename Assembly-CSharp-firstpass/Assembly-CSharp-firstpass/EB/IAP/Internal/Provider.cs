using System;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020000E5 RID: 229
	public interface Provider
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600068D RID: 1677
		string Name { get; }

		// Token: 0x0600068E RID: 1678
		void PurchaseItem(Item item);

		// Token: 0x0600068F RID: 1679
		void Enumerate(List<Item> items);

		// Token: 0x06000690 RID: 1680
		void Complete(Transaction transaction);
	}
}
