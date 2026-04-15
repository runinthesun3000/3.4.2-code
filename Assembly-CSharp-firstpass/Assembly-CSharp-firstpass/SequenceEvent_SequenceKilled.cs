using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000116 RID: 278
[MenuItem(Path = "Events/Sequence Killed")]
public class SequenceEvent_SequenceKilled : EB.Sequence.Runtime.Event
{
	// Token: 0x060007B0 RID: 1968 RVA: 0x0000A0CB File Offset: 0x000082CB
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.Sequence.IsNull)
		{
			return instigator == base.Parent.gameObject;
		}
		return Utils.Filter<GameObject>(this.Sequence, instigator);
	}

	// Token: 0x04000561 RID: 1377
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;
}
