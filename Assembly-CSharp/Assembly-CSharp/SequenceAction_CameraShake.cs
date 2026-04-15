using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000099 RID: 153
[MenuItem(Path = "Actions/Camera Shake")]
public class SequenceAction_CameraShake : EB.Sequence.Runtime.Action
{
	// Token: 0x06000453 RID: 1107 RVA: 0x00004E85 File Offset: 0x00003085
	[Entry]
	public void Enable()
	{
		GameObject.Find("DC").GetComponent<CameraShake>().Enable(true);
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00004E9C File Offset: 0x0000309C
	[Entry]
	public void Disable()
	{
		GameObject.Find("DC").GetComponent<CameraShake>().Enable(false);
	}

	// Token: 0x0400046F RID: 1135
	[Property]
	public int amount;
}
