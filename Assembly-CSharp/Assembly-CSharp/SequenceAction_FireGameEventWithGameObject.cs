using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000A5 RID: 165
[MenuItem(Path = "Actions/Fire Game Event With Param")]
public class SequenceAction_FireGameEventWithGameObject : EB.Sequence.Runtime.Action
{
	// Token: 0x06000474 RID: 1140 RVA: 0x000050A3 File Offset: 0x000032A3
	[Entry]
	public void FireGameEvent()
	{
		EB.Sequence.Runtime.Event.Activate((GameObject)this.instigator.Value, this.GameEventName, typeof(SequenceEvent_GameEvent));
		this.Out.Invoke();
	}

	// Token: 0x04000493 RID: 1171
	[Property]
	public string GameEventName = string.Empty;

	// Token: 0x04000494 RID: 1172
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable instigator = Variable.Null;

	// Token: 0x04000495 RID: 1173
	[Trigger]
	private Trigger Out = new Trigger();
}
