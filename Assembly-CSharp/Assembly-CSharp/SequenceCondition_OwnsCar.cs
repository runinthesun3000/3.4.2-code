using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000126 RID: 294
[MenuItem(Path = "Conditions/OwnsCar")]
public class SequenceCondition_OwnsCar : Condition
{
	// Token: 0x0600060B RID: 1547 RVA: 0x0002F988 File Offset: 0x0002DB88
	public override bool Update()
	{
		if (CarManager.Instance.OwnedCars.Count > 0)
		{
			this.OwnsCar.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.NoCar.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000662 RID: 1634
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x04000663 RID: 1635
	[Trigger]
	public Trigger OwnsCar = new Trigger();

	// Token: 0x04000664 RID: 1636
	[Trigger]
	public Trigger NoCar = new Trigger();
}
