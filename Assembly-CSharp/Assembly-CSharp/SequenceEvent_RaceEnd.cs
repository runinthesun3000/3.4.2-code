using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000142 RID: 322
[MenuItem(Path = "Events/Race End")]
public class SequenceEvent_RaceEnd : EB.Sequence.Runtime.Event
{
	// Token: 0x0600064F RID: 1615 RVA: 0x000071D1 File Offset: 0x000053D1
	public override bool CheckActivate(GameObject instigator, object target)
	{
		return true;
	}
}
