using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000140 RID: 320
[MenuItem(Path = "Events/On Race Complete")]
public class SequenceEvent_OnRaceComplete : EB.Sequence.Runtime.Event
{
	// Token: 0x0600064B RID: 1611 RVA: 0x00030654 File Offset: 0x0002E854
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target as string;
		return this.RaceID == text;
	}

	// Token: 0x040006C4 RID: 1732
	[Property]
	public string RaceID = string.Empty;
}
