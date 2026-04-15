using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000A6 RID: 166
[MenuItem(Path = "Actions/Fire Generic Game Event")]
public class SequenceAction_FireGenericGameEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x06000476 RID: 1142 RVA: 0x00028D28 File Offset: 0x00026F28
	[Entry]
	public void FireGameEvent()
	{
		SequenceEvent_GenericGameEvent.GenericGameEventTarget genericGameEventTarget = new SequenceEvent_GenericGameEvent.GenericGameEventTarget(this.gameEventName, this.instigator);
		Event.Activate(null, genericGameEventTarget, typeof(SequenceEvent_GenericGameEvent));
		this.Out.Invoke();
	}

	// Token: 0x04000496 RID: 1174
	[Property]
	public string gameEventName = string.Empty;

	// Token: 0x04000497 RID: 1175
	[Variable(ExpectedType = typeof(object), Direction = Direction.Out)]
	public Variable instigator = Variable.Null;

	// Token: 0x04000498 RID: 1176
	[Trigger]
	private Trigger Out = new Trigger();
}
