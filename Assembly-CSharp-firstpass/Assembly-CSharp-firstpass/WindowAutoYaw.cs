using System;
using UnityEngine;

// Token: 0x0200023A RID: 570
[AddComponentMenu("NGUI/Examples/Window Auto-Yaw")]
public class WindowAutoYaw : MonoBehaviour
{
	// Token: 0x06000EA0 RID: 3744 RVA: 0x0000E228 File Offset: 0x0000C428
	private void OnDisable()
	{
		this.mTrans.localRotation = Quaternion.identity;
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00043554 File Offset: 0x00041754
	private void Start()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mTrans = base.transform;
		UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x000435AC File Offset: 0x000417AC
	private void CoroutineUpdate(float delta)
	{
		if (this.uiCamera != null)
		{
			Vector3 vector = this.uiCamera.WorldToViewportPoint(this.mTrans.position);
			this.mTrans.localRotation = Quaternion.Euler(0f, (vector.x * 2f - 1f) * this.yawAmount, 0f);
		}
	}

	// Token: 0x040009E5 RID: 2533
	public int updateOrder;

	// Token: 0x040009E6 RID: 2534
	public Camera uiCamera;

	// Token: 0x040009E7 RID: 2535
	public float yawAmount = 20f;

	// Token: 0x040009E8 RID: 2536
	private Transform mTrans;
}
