using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000103 RID: 259
[MenuItem(Path = "Actions/Unlock")]
public class SequenceAction_Unlock : EB.Sequence.Runtime.Action
{
	// Token: 0x060005BD RID: 1469 RVA: 0x0002E960 File Offset: 0x0002CB60
	[Entry]
	public void Unlock()
	{
		switch (this._lockType)
		{
		case 0:
			if (!string.IsNullOrEmpty(this.prefabName))
			{
				UnlocksManager.Instance.Unlock(this.prefabName);
			}
			break;
		case 2:
			foreach (string text in this.Unlocks)
			{
				UnlocksManager.Instance.Unlock(text);
			}
			break;
		}
		this.Out.Invoke();
	}

	// Token: 0x040005E6 RID: 1510
	[Property(MapTo = typeof(SequenceAction_Unlock.LockType))]
	public int _lockType;

	// Token: 0x040005E7 RID: 1511
	[Property(Description = "prefab to unlock (vehicles, visual upgrades)")]
	public string prefabName;

	// Token: 0x040005E8 RID: 1512
	[Property]
	public string[] Unlocks = new string[0];

	// Token: 0x040005E9 RID: 1513
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x02000104 RID: 260
	public enum LockType
	{
		// Token: 0x040005EB RID: 1515
		VEHICLE,
		// Token: 0x040005EC RID: 1516
		PART,
		// Token: 0x040005ED RID: 1517
		MISC
	}
}
