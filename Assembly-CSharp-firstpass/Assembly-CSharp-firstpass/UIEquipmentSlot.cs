using System;
using UnityEngine;

// Token: 0x02000219 RID: 537
[AddComponentMenu("NGUI/Examples/UI Equipment Slot")]
public class UIEquipmentSlot : UIItemSlot
{
	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06000E30 RID: 3632 RVA: 0x0000DCDE File Offset: 0x0000BEDE
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.equipment != null)) ? null : this.equipment.GetItem(this.slot);
		}
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x0000DD08 File Offset: 0x0000BF08
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.equipment != null)) ? item : this.equipment.Replace(this.slot, item);
	}

	// Token: 0x04000951 RID: 2385
	public InvEquipment equipment;

	// Token: 0x04000952 RID: 2386
	public InvBaseItem.Slot slot;
}
