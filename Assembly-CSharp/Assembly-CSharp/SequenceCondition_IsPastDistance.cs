using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000114 RID: 276
[MenuItem(Path = "Conditions/Car Is Past Distance")]
public class SequenceCondition_IsPastDistance : Condition
{
	// Token: 0x060005E0 RID: 1504 RVA: 0x0002EE6C File Offset: 0x0002D06C
	public override bool Activate()
	{
		GameObject value = this.Target.GetValue<GameObject>();
		if (value != null)
		{
			this._carControl = value.GetComponentInChildren<CarController>();
		}
		else
		{
			global::EB.Debug.LogWarning("Target is NULL | NodeId: {0}", new object[] { base.Id });
		}
		return base.Activate();
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x0002EEC8 File Offset: 0x0002D0C8
	public override bool Update()
	{
		if (this._carControl == null)
		{
			global::EB.Debug.LogWarning("Could not find CarController component on Target | NodeId: {0}", new object[] { base.Id });
			this.AutoCheck = false;
			return false;
		}
		if (this._carControl.DistanceTravelled > this.Distance)
		{
			this.IsPastDistance.Invoke();
			if (this.OnlyCheckOnce || this.CheckUntilTrue)
			{
				return false;
			}
		}
		else if (this._carControl.DistanceTravelled < this.Distance)
		{
			this.IsNotPastDistance.Invoke();
			if (this.OnlyCheckOnce && !this.CheckUntilTrue)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000618 RID: 1560
	[Property]
	public float Distance;

	// Token: 0x04000619 RID: 1561
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x0400061A RID: 1562
	[Property]
	public bool CheckUntilTrue;

	// Token: 0x0400061B RID: 1563
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400061C RID: 1564
	[Trigger]
	public Trigger IsPastDistance = new Trigger();

	// Token: 0x0400061D RID: 1565
	[Trigger]
	public Trigger IsNotPastDistance = new Trigger();

	// Token: 0x0400061E RID: 1566
	private CarController _carControl;
}
