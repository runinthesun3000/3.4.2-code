using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000141 RID: 321
[MenuItem(Path = "Events/On Race Selected")]
public class SequenceEvent_OnRaceSelected : EB.Sequence.Runtime.Event
{
	// Token: 0x0600064D RID: 1613 RVA: 0x0003067C File Offset: 0x0002E87C
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this._raceID) || this._raceID == text;
	}

	// Token: 0x040006C5 RID: 1733
	[Property]
	public string _raceID = string.Empty;
}
