using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200017C RID: 380
	public interface InventoryListener
	{
		// Token: 0x06000980 RID: 2432
		void OnInventorySynced(int requestId);

		// Token: 0x06000981 RID: 2433
		void OnInventoryItemsAdded(int requestId, Hashtable items);

		// Token: 0x06000982 RID: 2434
		void OnInventoryPurchaseFailed(int requestId);
	}
}
