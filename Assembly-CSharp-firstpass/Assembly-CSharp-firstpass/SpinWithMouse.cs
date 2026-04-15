using System;
using UnityEngine;

// Token: 0x02000238 RID: 568
[AddComponentMenu("NGUI/Examples/Spin With Mouse")]
public class SpinWithMouse : MonoBehaviour
{
	// Token: 0x06000E9A RID: 3738 RVA: 0x0000E1F7 File Offset: 0x0000C3F7
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x00043128 File Offset: 0x00041328
	private void OnDrag(Vector2 delta)
	{
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
		if (this.target != null)
		{
			this.target.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.target.localRotation;
		}
		else
		{
			this.mTrans.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.mTrans.localRotation;
		}
	}

	// Token: 0x040009DB RID: 2523
	public Transform target;

	// Token: 0x040009DC RID: 2524
	public float speed = 1f;

	// Token: 0x040009DD RID: 2525
	private Transform mTrans;
}
