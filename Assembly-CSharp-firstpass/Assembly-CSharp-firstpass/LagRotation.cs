using System;
using UnityEngine;

// Token: 0x02000230 RID: 560
[AddComponentMenu("NGUI/Examples/Lag Rotation")]
public class LagRotation : MonoBehaviour
{
	// Token: 0x06000E83 RID: 3715 RVA: 0x00042A80 File Offset: 0x00040C80
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localRotation;
		this.mAbsolute = this.mTrans.rotation;
		if (this.ignoreTimeScale)
		{
			UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
		else
		{
			UpdateManager.AddLateUpdate(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x00042AFC File Offset: 0x00040CFC
	private void CoroutineUpdate(float delta)
	{
		Transform parent = this.mTrans.parent;
		if (parent != null)
		{
			this.mAbsolute = Quaternion.Slerp(this.mAbsolute, parent.rotation * this.mRelative, delta * this.speed);
			this.mTrans.rotation = this.mAbsolute;
		}
	}

	// Token: 0x040009C0 RID: 2496
	public int updateOrder;

	// Token: 0x040009C1 RID: 2497
	public float speed = 10f;

	// Token: 0x040009C2 RID: 2498
	public bool ignoreTimeScale;

	// Token: 0x040009C3 RID: 2499
	private Transform mTrans;

	// Token: 0x040009C4 RID: 2500
	private Quaternion mRelative;

	// Token: 0x040009C5 RID: 2501
	private Quaternion mAbsolute;
}
