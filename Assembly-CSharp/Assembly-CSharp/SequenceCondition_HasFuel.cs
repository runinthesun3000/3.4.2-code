using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010B RID: 267
[MenuItem(Path = "Conditions/Has Fuel")]
public class SequenceCondition_HasFuel : Condition
{
	// Token: 0x060005CE RID: 1486 RVA: 0x000068C3 File Offset: 0x00004AC3
	public override bool Update()
	{
		if (Profile.Instance.Energy > 0)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040005FD RID: 1533
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040005FE RID: 1534
	[Trigger]
	public Trigger False = new Trigger();
}
