using System;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class LookAtCameraYRotationOnly : MonoBehaviour
{
	// Token: 0x060001BC RID: 444 RVA: 0x000034B8 File Offset: 0x000016B8
	private void Start()
	{
		if (RenderQualitySettings.IsSlowDevice())
		{
			base.enabled = false;
		}
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000198AC File Offset: 0x00017AAC
	private void Update()
	{
		if (BillboardTarget.Target != null)
		{
			Vector3 vector = BillboardTarget.Target.position - base.transform.position;
			vector.y = 0f;
			base.transform.LookAt(base.transform.position + vector);
		}
	}
}
