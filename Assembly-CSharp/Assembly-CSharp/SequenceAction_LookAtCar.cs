using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C1 RID: 193
[MenuItem(Path = "Actions/Look At Car")]
public class SequenceAction_LookAtCar : EB.Sequence.Runtime.Action
{
	// Token: 0x060004FB RID: 1275 RVA: 0x00005962 File Offset: 0x00003B62
	[Entry]
	public void LookAtCar()
	{
		GameObject.Find("Main Camera").GetComponentInChildren<DragCameraController>().gameObject.SendMessage("DirectorLookAtCar");
		this.Finished.Invoke();
	}

	// Token: 0x040004F7 RID: 1271
	[Trigger]
	public Trigger Finished = new Trigger();
}
