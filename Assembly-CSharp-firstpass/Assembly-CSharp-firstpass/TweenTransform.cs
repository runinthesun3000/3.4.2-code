using System;
using UnityEngine;

// Token: 0x020002A1 RID: 673
[AddComponentMenu("NGUI/Tween/Transform")]
public class TweenTransform : UITweener
{
	// Token: 0x06001136 RID: 4406 RVA: 0x0004E918 File Offset: 0x0004CB18
	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (this.to != null)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
				this.mPos = this.mTrans.position;
				this.mRot = this.mTrans.rotation;
				this.mScale = this.mTrans.localScale;
			}
			if (this.from != null)
			{
				this.mTrans.position = this.from.position * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.from.localScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.from.rotation, this.to.rotation, factor);
			}
			else
			{
				this.mTrans.position = this.mPos * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.mScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.mRot, this.to.rotation, factor);
			}
			if (this.parentWhenFinished && isFinished)
			{
				this.mTrans.parent = this.to;
			}
		}
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x000102B6 File Offset: 0x0000E4B6
	public static TweenTransform Begin(GameObject go, float duration, Transform to)
	{
		return TweenTransform.Begin(go, duration, null, to);
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0004EAE0 File Offset: 0x0004CCE0
	public static TweenTransform Begin(GameObject go, float duration, Transform from, Transform to)
	{
		TweenTransform tweenTransform = UITweener.Begin<TweenTransform>(go, duration);
		tweenTransform.from = from;
		tweenTransform.to = to;
		if (duration <= 0f)
		{
			tweenTransform.Sample(1f, true);
			tweenTransform.enabled = false;
		}
		return tweenTransform;
	}

	// Token: 0x04000C05 RID: 3077
	public Transform from;

	// Token: 0x04000C06 RID: 3078
	public Transform to;

	// Token: 0x04000C07 RID: 3079
	public bool parentWhenFinished;

	// Token: 0x04000C08 RID: 3080
	private Transform mTrans;

	// Token: 0x04000C09 RID: 3081
	private Vector3 mPos;

	// Token: 0x04000C0A RID: 3082
	private Quaternion mRot;

	// Token: 0x04000C0B RID: 3083
	private Vector3 mScale;
}
