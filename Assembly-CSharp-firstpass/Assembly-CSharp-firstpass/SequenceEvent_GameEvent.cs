using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000114 RID: 276
[MenuItem(Path = "Events/Game Event")]
public class SequenceEvent_GameEvent : EB.Sequence.Runtime.Event
{
	// Token: 0x060007AB RID: 1963 RVA: 0x0000A05D File Offset: 0x0000825D
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (target.ToString() == this.eventName)
		{
			this.Instigator.Value = instigator;
			return true;
		}
		return false;
	}

	// Token: 0x0400055B RID: 1371
	[Property]
	public string eventName = string.Empty;

	// Token: 0x0400055C RID: 1372
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Instigator = Variable.Null;
}
