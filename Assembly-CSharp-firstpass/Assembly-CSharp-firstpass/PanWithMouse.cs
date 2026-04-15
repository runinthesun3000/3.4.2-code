using System;
using UnityEngine;

// Token: 0x02000233 RID: 563
[AddComponentMenu("NGUI/Examples/Pan With Mouse")]
public class PanWithMouse : IgnoreTimeScale
{
	// Token: 0x06000E8B RID: 3723 RVA: 0x0000E127 File Offset: 0x0000C327
	private void Start()
	{
		this.mTrans = base.transform;
		this.mStart = this.mTrans.localRotation;
	}

	// Token: 0x06000E8C RID: 3724 RVA: 0x00042BE0 File Offset: 0x00040DE0
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		Vector3 mousePosition = Input.mousePosition;
		float num2 = (float)Screen.width * 0.5f;
		float num3 = (float)Screen.height * 0.5f;
		if (this.range < 0.1f)
		{
			this.range = 0.1f;
		}
		float num4 = Mathf.Clamp((mousePosition.x - num2) / num2 / this.range, -1f, 1f);
		float num5 = Mathf.Clamp((mousePosition.y - num3) / num3 / this.range, -1f, 1f);
		this.mRot = Vector2.Lerp(this.mRot, new Vector2(num4, num5), num * 5f);
		this.mTrans.localRotation = this.mStart * Quaternion.Euler(-this.mRot.y * this.degrees.y, this.mRot.x * this.degrees.x, 0f);
	}

	// Token: 0x040009CB RID: 2507
	public Vector2 degrees = new Vector2(5f, 3f);

	// Token: 0x040009CC RID: 2508
	public float range = 1f;

	// Token: 0x040009CD RID: 2509
	private Transform mTrans;

	// Token: 0x040009CE RID: 2510
	private Quaternion mStart;

	// Token: 0x040009CF RID: 2511
	private Vector2 mRot = Vector2.zero;
}
