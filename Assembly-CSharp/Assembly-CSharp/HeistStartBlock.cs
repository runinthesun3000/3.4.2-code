using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200025F RID: 607
public class HeistStartBlock : MonoBehaviour
{
	// Token: 0x06000F21 RID: 3873 RVA: 0x0000BB7A File Offset: 0x00009D7A
	private void OutOfGarage(GameObject carObj)
	{
		if (carObj.transform.root.tag == "Player")
		{
			EB.Sequence.Component.Activate(base.gameObject, "OutOfGarage", typeof(SequenceEvent_GameEvent));
		}
	}
}
