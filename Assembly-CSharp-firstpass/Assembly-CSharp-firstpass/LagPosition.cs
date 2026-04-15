using System;
using UnityEngine;

// Token: 0x0200022F RID: 559
[AddComponentMenu("NGUI/Examples/Lag Position")]
public class LagPosition : MonoBehaviour
{
	// Token: 0x06000E7F RID: 3711 RVA: 0x00042924 File Offset: 0x00040B24
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localPosition;
		if (this.ignoreTimeScale)
		{
			UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
		else
		{
			UpdateManager.AddLateUpdate(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x0000E084 File Offset: 0x0000C284
	private void OnEnable()
	{
		this.mTrans = base.transform;
		this.mAbsolute = this.mTrans.position;
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x00042990 File Offset: 0x00040B90
	private void CoroutineUpdate(float delta)
	{
		Transform parent = this.mTrans.parent;
		if (parent != null)
		{
			Vector3 vector = parent.position + parent.rotation * this.mRelative;
			this.mAbsolute.x = Mathf.Lerp(this.mAbsolute.x, vector.x, Mathf.Clamp01(delta * this.speed.x));
			this.mAbsolute.y = Mathf.Lerp(this.mAbsolute.y, vector.y, Mathf.Clamp01(delta * this.speed.y));
			this.mAbsolute.z = Mathf.Lerp(this.mAbsolute.z, vector.z, Mathf.Clamp01(delta * this.speed.z));
			this.mTrans.position = this.mAbsolute;
		}
	}

	// Token: 0x040009BA RID: 2490
	public int updateOrder;

	// Token: 0x040009BB RID: 2491
	public Vector3 speed = new Vector3(10f, 10f, 10f);

	// Token: 0x040009BC RID: 2492
	public bool ignoreTimeScale;

	// Token: 0x040009BD RID: 2493
	private Transform mTrans;

	// Token: 0x040009BE RID: 2494
	private Vector3 mRelative;

	// Token: 0x040009BF RID: 2495
	private Vector3 mAbsolute;
}
