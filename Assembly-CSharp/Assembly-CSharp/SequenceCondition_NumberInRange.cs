using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000125 RID: 293
[MenuItem(Path = "Conditions/Number In Range")]
public class SequenceCondition_NumberInRange : Condition
{
	// Token: 0x06000609 RID: 1545 RVA: 0x0002F930 File Offset: 0x0002DB30
	public override bool Update()
	{
		float num = (float)this.A.Value;
		if (num > this._greaterThan && num < this._lessThan)
		{
			this.InRange.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400065D RID: 1629
	[Trigger(EditorName = "InRange")]
	public Trigger InRange = new Trigger();

	// Token: 0x0400065E RID: 1630
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x0400065F RID: 1631
	[Property]
	public float _greaterThan;

	// Token: 0x04000660 RID: 1632
	[Property]
	public float _lessThan;

	// Token: 0x04000661 RID: 1633
	[Variable(ExpectedType = typeof(float))]
	public Variable A = Variable.Null;
}
