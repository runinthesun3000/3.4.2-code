using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000106 RID: 262
[MenuItem(Path = "Actions/Use Main Camera")]
public class SequenceAction_UseMainCamera : EB.Sequence.Runtime.Action
{
	// Token: 0x060005C1 RID: 1473 RVA: 0x000067AA File Offset: 0x000049AA
	[Entry]
	public void UseMainCamera()
	{
		GameObject.Find("Main Camera").SendMessage("OnDirectorRelease");
		this.Finished.Invoke();
	}

	// Token: 0x040005EF RID: 1519
	[Trigger]
	public Trigger Finished = new Trigger();
}
