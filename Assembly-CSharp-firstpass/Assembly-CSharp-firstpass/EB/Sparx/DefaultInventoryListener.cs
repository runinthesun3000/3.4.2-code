using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000177 RID: 375
	public class DefaultInventoryListener : InventoryListener
	{
		// Token: 0x0600095D RID: 2397 RVA: 0x0000AF09 File Offset: 0x00009109
		public void OnInventorySynced(int requestId)
		{
			Util.BroadcastMessage("OnInventorySynced");
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0000AF15 File Offset: 0x00009115
		public void OnInventoryItemsAdded(int requestId, Hashtable items)
		{
			Util.BroadcastMessage("OnInventoryItemsAdded", items);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0000AF22 File Offset: 0x00009122
		public void OnInventoryPurchaseFailed(int requestId)
		{
			Util.BroadcastMessage("OnInventoryPurchaseFailed");
		}
	}
}
