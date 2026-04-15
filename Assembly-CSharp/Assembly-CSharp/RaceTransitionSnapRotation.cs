using System;
using UnityEngine;

// Token: 0x02000041 RID: 65
public class RaceTransitionSnapRotation : MonoBehaviour
{
	// Token: 0x060001BF RID: 447 RVA: 0x0001990C File Offset: 0x00017B0C
	private void Start()
	{
		this._cameraToLookAt = GameObject.Find("Main Camera").GetComponentInChildren<Camera>();
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, this._cameraToLookAt.transform.eulerAngles.y + 180f, base.transform.eulerAngles.z);
	}

	// Token: 0x040001B5 RID: 437
	private Camera _cameraToLookAt;
}
