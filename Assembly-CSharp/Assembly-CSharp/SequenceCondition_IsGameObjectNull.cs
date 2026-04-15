using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000111 RID: 273
[MenuItem(Path = "Conditions/Is GameObject Null")]
public class SequenceCondition_IsGameObjectNull : Condition
{
	// Token: 0x060005DA RID: 1498 RVA: 0x000069FE File Offset: 0x00004BFE
	public override bool Update()
	{
		if (this.Target.Value == null)
		{
			this.IsNull.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000610 RID: 1552
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000611 RID: 1553
	[Property]
	public bool _onlyTriggerOnce;

	// Token: 0x04000612 RID: 1554
	[Trigger]
	public Trigger IsNull = new Trigger();
}
