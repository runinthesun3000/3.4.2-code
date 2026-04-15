using System;
using UnityEngine;

// Token: 0x0200021C RID: 540
[AddComponentMenu("NGUI/Examples/UI Storage Slot")]
public class UIStorageSlot : UIItemSlot
{
	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0000DE15 File Offset: 0x0000C015
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.storage != null)) ? null : this.storage.GetItem(this.slot);
		}
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0000DE3F File Offset: 0x0000C03F
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.storage != null)) ? item : this.storage.Replace(this.slot, item);
	}

	// Token: 0x04000964 RID: 2404
	public UIItemStorage storage;

	// Token: 0x04000965 RID: 2405
	public int slot;
}
