using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000127 RID: 295
[MenuItem(Path = "Conditions/Player Current State")]
public class SequenceCondition_PlayerCurrentState : Condition
{
	// Token: 0x0600060D RID: 1549 RVA: 0x00006DAA File Offset: 0x00004FAA
	public override bool Update()
	{
		return false;
	}

	// Token: 0x04000665 RID: 1637
	[Trigger(EditorName = "Idle")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000666 RID: 1638
	[Trigger(EditorName = "Start")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04000667 RID: 1639
	[Trigger(EditorName = "Accelerating")]
	public Trigger Check3 = new Trigger();

	// Token: 0x04000668 RID: 1640
	[Trigger(EditorName = "Drift Entrance")]
	public Trigger Check4 = new Trigger();

	// Token: 0x04000669 RID: 1641
	[Trigger(EditorName = "Drifting")]
	public Trigger Check5 = new Trigger();

	// Token: 0x0400066A RID: 1642
	[Trigger(EditorName = "Finish")]
	public Trigger Check6 = new Trigger();

	// Token: 0x0400066B RID: 1643
	[Trigger(EditorName = "Nitrous")]
	public Trigger Check7 = new Trigger();

	// Token: 0x0400066C RID: 1644
	[Trigger(EditorName = "No State")]
	public Trigger Check8 = new Trigger();
}
