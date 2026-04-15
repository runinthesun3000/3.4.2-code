using System;
using UnityEngine;

// Token: 0x0200023B RID: 571
[AddComponentMenu("NGUI/Examples/Window Drag Tilt")]
public class WindowDragTilt : MonoBehaviour
{
	// Token: 0x06000EA4 RID: 3748 RVA: 0x0000E254 File Offset: 0x0000C454
	private void Start()
	{
		UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x0000E26E File Offset: 0x0000C46E
	private void OnEnable()
	{
		this.mInit = true;
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x00043618 File Offset: 0x00041818
	private void CoroutineUpdate(float delta)
	{
		if (this.mInit)
		{
			this.mInit = false;
			this.mTrans = base.transform;
			this.mLastPos = this.mTrans.position;
		}
		Vector3 vector = this.mTrans.position - this.mLastPos;
		this.mLastPos = this.mTrans.position;
		this.mAngle += vector.x * this.degrees;
		this.mAngle = NGUIMath.SpringLerp(this.mAngle, 0f, 20f, delta);
		this.mTrans.localRotation = Quaternion.Euler(0f, 0f, -this.mAngle);
	}

	// Token: 0x040009E9 RID: 2537
	public int updateOrder;

	// Token: 0x040009EA RID: 2538
	public float degrees = 30f;

	// Token: 0x040009EB RID: 2539
	private Vector3 mLastPos;

	// Token: 0x040009EC RID: 2540
	private Transform mTrans;

	// Token: 0x040009ED RID: 2541
	private float mAngle;

	// Token: 0x040009EE RID: 2542
	private bool mInit = true;
}
