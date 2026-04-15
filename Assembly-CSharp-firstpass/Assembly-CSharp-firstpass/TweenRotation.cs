using System;
using UnityEngine;

// Token: 0x0200029F RID: 671
[AddComponentMenu("NGUI/Tween/Rotation")]
public class TweenRotation : UITweener
{
	// Token: 0x17000246 RID: 582
	// (get) Token: 0x0600112A RID: 4394 RVA: 0x000101EF File Offset: 0x0000E3EF
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x0600112B RID: 4395 RVA: 0x00010214 File Offset: 0x0000E414
	// (set) Token: 0x0600112C RID: 4396 RVA: 0x00010221 File Offset: 0x0000E421
	public Quaternion rotation
	{
		get
		{
			return this.cachedTransform.localRotation;
		}
		set
		{
			this.cachedTransform.localRotation = value;
		}
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0001022F File Offset: 0x0000E42F
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localRotation = Quaternion.Slerp(Quaternion.Euler(this.from), Quaternion.Euler(this.to), factor);
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x0004E7E8 File Offset: 0x0004C9E8
	public static TweenRotation Begin(GameObject go, float duration, Quaternion rot)
	{
		TweenRotation tweenRotation = UITweener.Begin<TweenRotation>(go, duration);
		tweenRotation.from = tweenRotation.rotation.eulerAngles;
		tweenRotation.to = rot.eulerAngles;
		if (duration <= 0f)
		{
			tweenRotation.Sample(1f, true);
			tweenRotation.enabled = false;
		}
		return tweenRotation;
	}

	// Token: 0x04000BFD RID: 3069
	public Vector3 from;

	// Token: 0x04000BFE RID: 3070
	public Vector3 to;

	// Token: 0x04000BFF RID: 3071
	private Transform mTrans;
}
