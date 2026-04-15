using System;
using UnityEngine;

// Token: 0x02000042 RID: 66
public class RotateAtSpeedOnYAxis : MonoBehaviour
{
	// Token: 0x060001C1 RID: 449 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x000034DE File Offset: 0x000016DE
	private void Update()
	{
		base.gameObject.transform.Rotate(new Vector3(0f, Time.deltaTime * this.rotateSpeed, 0f));
	}

	// Token: 0x040001B6 RID: 438
	public float rotateSpeed = 1f;
}
