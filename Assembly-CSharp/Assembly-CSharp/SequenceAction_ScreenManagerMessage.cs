using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D4 RID: 212
[MenuItem(Path = "Actions/Screen Message")]
public class SequenceAction_ScreenManagerMessage : EB.Sequence.Runtime.Action
{
	// Token: 0x06000534 RID: 1332 RVA: 0x00005D78 File Offset: 0x00003F78
	[Entry]
	public void Broadcast()
	{
		ScreenManager.Instance.BroadcastMessage(this.Message, SendMessageOptions.DontRequireReceiver);
		this.Finished.Invoke();
	}

	// Token: 0x04000539 RID: 1337
	[Property]
	public string Message;

	// Token: 0x0400053A RID: 1338
	[Trigger]
	public Trigger Finished = new Trigger();
}
