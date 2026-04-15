using System;
using UnityEngine;

// Token: 0x020002BF RID: 703
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Orthographic Camera")]
[ExecuteInEditMode]
public class UIOrthoCamera : MonoBehaviour
{
	// Token: 0x06001212 RID: 4626 RVA: 0x00010D71 File Offset: 0x0000EF71
	private void Start()
	{
		this.mCam = base.camera;
		this.mTrans = base.transform;
		this.mCam.orthographic = true;
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x00055A9C File Offset: 0x00053C9C
	private void Update()
	{
		float num = this.mCam.rect.yMin * (float)Screen.height;
		float num2 = this.mCam.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 0.5f * this.mTrans.lossyScale.y;
		if (!Mathf.Approximately(this.mCam.orthographicSize, num3))
		{
			this.mCam.orthographicSize = num3;
		}
	}

	// Token: 0x04000CF0 RID: 3312
	private Camera mCam;

	// Token: 0x04000CF1 RID: 3313
	private Transform mTrans;
}
