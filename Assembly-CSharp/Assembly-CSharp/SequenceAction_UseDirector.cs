using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000105 RID: 261
[MenuItem(Path = "Actions/Use Director Camera")]
public class SequenceAction_UseDirector : EB.Sequence.Runtime.Action
{
	// Token: 0x060005BF RID: 1471 RVA: 0x00006776 File Offset: 0x00004976
	[Entry]
	public void UseDirectorCamera()
	{
		GameObject.Find("Main Camera").BroadcastMessage("OnDirectorControl");
		this.Finished.Invoke();
	}

	// Token: 0x040005EE RID: 1518
	[Trigger]
	public Trigger Finished = new Trigger();
}
