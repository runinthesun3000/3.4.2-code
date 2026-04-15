using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200019F RID: 415
public class FireNameAsGameEvent : MonoBehaviour
{
	// Token: 0x06000965 RID: 2405 RVA: 0x00047364 File Offset: 0x00045564
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player" || col.tag == "FlipCar")
		{
			EB.Sequence.Component.Activate(base.gameObject, base.gameObject.name, typeof(SequenceEvent_GameEvent));
		}
	}
}
