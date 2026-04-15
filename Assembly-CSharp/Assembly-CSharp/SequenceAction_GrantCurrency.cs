using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B0 RID: 176
[MenuItem(Path = "Actions/Grant Currency")]
public class SequenceAction_GrantCurrency : EB.Sequence.Runtime.Action
{
	// Token: 0x0600048F RID: 1167 RVA: 0x00005327 File Offset: 0x00003527
	[Entry]
	public void Reward()
	{
		Profile.Instance.AddSoftCurrency(this.SoftAmount);
		this.Finished.Invoke();
	}

	// Token: 0x040004B5 RID: 1205
	[Property]
	public int SoftAmount;

	// Token: 0x040004B6 RID: 1206
	[Trigger]
	public Trigger Finished = new Trigger();
}
