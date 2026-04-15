using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C2 RID: 194
[MenuItem(Path = "Actions/Look At (None)")]
public class SequenceAction_LookAtNone : EB.Sequence.Runtime.Action
{
	// Token: 0x060004FD RID: 1277 RVA: 0x000059A0 File Offset: 0x00003BA0
	[Entry]
	public void LookAtCar()
	{
		GameObject.Find("Main Camera").GetComponentInChildren<DragCameraController>().gameObject.SendMessage("DirectorNoLookAt");
		this.Finished.Invoke();
	}

	// Token: 0x040004F8 RID: 1272
	[Trigger]
	public Trigger Finished = new Trigger();
}
