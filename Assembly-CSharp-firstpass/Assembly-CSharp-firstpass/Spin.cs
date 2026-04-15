using System;
using UnityEngine;

// Token: 0x02000237 RID: 567
[AddComponentMenu("NGUI/Examples/Spin")]
public class Spin : MonoBehaviour
{
	// Token: 0x06000E95 RID: 3733 RVA: 0x0000E18E File Offset: 0x0000C38E
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRb = base.rigidbody;
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0000E1A8 File Offset: 0x0000C3A8
	private void Update()
	{
		if (this.mRb == null)
		{
			this.ApplyDelta(Time.deltaTime);
		}
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x0000E1C6 File Offset: 0x0000C3C6
	private void FixedUpdate()
	{
		if (this.mRb != null)
		{
			this.ApplyDelta(Time.deltaTime);
		}
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x000430B0 File Offset: 0x000412B0
	public void ApplyDelta(float delta)
	{
		delta *= 360f;
		Quaternion quaternion = Quaternion.Euler(this.rotationsPerSecond * delta);
		if (this.mRb == null)
		{
			this.mTrans.rotation = this.mTrans.rotation * quaternion;
		}
		else
		{
			this.mRb.MoveRotation(this.mRb.rotation * quaternion);
		}
	}

	// Token: 0x040009D8 RID: 2520
	public Vector3 rotationsPerSecond = new Vector3(0f, 0.1f, 0f);

	// Token: 0x040009D9 RID: 2521
	private Rigidbody mRb;

	// Token: 0x040009DA RID: 2522
	private Transform mTrans;
}
