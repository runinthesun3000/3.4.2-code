using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013F RID: 319
[MenuItem(Path = "Events/OnDisconnect")]
public class SequenceEvent_OnDisconnect : EB.Sequence.Runtime.Event
{
	// Token: 0x06000649 RID: 1609 RVA: 0x000071D1 File Offset: 0x000053D1
	public override bool CheckActivate(GameObject instigator, object target)
	{
		return true;
	}
}
