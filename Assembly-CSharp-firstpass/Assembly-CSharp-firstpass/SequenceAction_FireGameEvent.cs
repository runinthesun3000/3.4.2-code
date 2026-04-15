using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000FF RID: 255
[MenuItem(Path = "Actions/Fire Game Event")]
public class SequenceAction_FireGameEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x0600076C RID: 1900 RVA: 0x00009B7C File Offset: 0x00007D7C
	[Entry]
	public void FireGameEvent()
	{
		Event.Activate(null, this.GameEventName, typeof(SequenceEvent_GameEvent));
		this.Out.Invoke();
	}

	// Token: 0x040004F5 RID: 1269
	[Property]
	public string GameEventName = string.Empty;

	// Token: 0x040004F6 RID: 1270
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
