using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011E RID: 286
[MenuItem(Path = "Conditions/Is Samsung Rewarded")]
public class SequenceCondition_IsSamsungRewarded : Condition
{
	// Token: 0x060005FB RID: 1531 RVA: 0x0002F618 File Offset: 0x0002D818
	public override bool Update()
	{
		if (Profile.Instance != null && Profile.Instance.SamsungRewarded)
		{
			this.IsRewarded.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotRewarded.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000644 RID: 1604
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x04000645 RID: 1605
	[Trigger]
	public Trigger IsRewarded = new Trigger();

	// Token: 0x04000646 RID: 1606
	[Trigger]
	public Trigger IsNotRewarded = new Trigger();
}
