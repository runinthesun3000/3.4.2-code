using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x0200010C RID: 268
[MenuItem(Path = "Conditions/Inventory Item Owned")]
public class SequenceCondition_InventoryItemOwned : Condition
{
	// Token: 0x060005D0 RID: 1488 RVA: 0x0000691A File Offset: 0x00004B1A
	public override bool Update()
	{
		if (Hub.Instance.InventoryManager.GetCount(this.ItemName) > 0)
		{
			this.Owned.Invoke();
		}
		else
		{
			this.NotOwned.Invoke();
		}
		return false;
	}

	// Token: 0x040005FF RID: 1535
	[Property]
	public string ItemName = string.Empty;

	// Token: 0x04000600 RID: 1536
	[Trigger(EditorName = "Owned")]
	public Trigger Owned = new Trigger();

	// Token: 0x04000601 RID: 1537
	[Trigger(EditorName = "Not Owned")]
	public Trigger NotOwned = new Trigger();
}
