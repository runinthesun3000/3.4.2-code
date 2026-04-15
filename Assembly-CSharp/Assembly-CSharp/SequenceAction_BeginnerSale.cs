using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000097 RID: 151
[MenuItem(Path = "Actions/Beginner Sale")]
public class SequenceAction_BeginnerSale : EB.Sequence.Runtime.Action
{
	// Token: 0x0600044E RID: 1102 RVA: 0x00004E1C File Offset: 0x0000301C
	[Entry]
	public void StartBeginnerSale()
	{
		ScreenManager.Instance.OpenPopup("BeginnerSaleUI", true);
	}

	// Token: 0x0400046D RID: 1133
	[Trigger]
	public Trigger Finished = new Trigger();
}
