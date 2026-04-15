using System;
using UnityEngine;

// Token: 0x02000232 RID: 562
[AddComponentMenu("NGUI/Examples/Look At Target")]
public class LookAtTarget : MonoBehaviour
{
	// Token: 0x06000E88 RID: 3720 RVA: 0x0000E0E6 File Offset: 0x0000C2E6
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x00042B5C File Offset: 0x00040D5C
	private void LateUpdate()
	{
		if (this.target != null)
		{
			Vector3 vector = this.target.position - this.mTrans.position;
			float magnitude = vector.magnitude;
			if (magnitude > 0.001f)
			{
				Quaternion quaternion = Quaternion.LookRotation(vector);
				this.mTrans.rotation = Quaternion.Slerp(this.mTrans.rotation, quaternion, Mathf.Clamp01(this.speed * Time.deltaTime));
			}
		}
	}

	// Token: 0x040009C7 RID: 2503
	public int level;

	// Token: 0x040009C8 RID: 2504
	public Transform target;

	// Token: 0x040009C9 RID: 2505
	public float speed = 8f;

	// Token: 0x040009CA RID: 2506
	private Transform mTrans;
}
