using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B1 RID: 177
[MenuItem(Path = "Actions/Grant XP")]
public class SequenceAction_GrantXp : EB.Sequence.Runtime.Action
{
	// Token: 0x06000491 RID: 1169 RVA: 0x00005357 File Offset: 0x00003557
	[Entry]
	public void Reward()
	{
		Profile.Instance.AddXP(this.amount);
		this.Finished.Invoke();
	}

	// Token: 0x040004B7 RID: 1207
	[Property]
	public int amount;

	// Token: 0x040004B8 RID: 1208
	[Trigger]
	public Trigger Finished = new Trigger();
}
