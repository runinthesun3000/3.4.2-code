using System;
using UnityEngine;

// Token: 0x0200029E RID: 670
[AddComponentMenu("NGUI/Tween/Position")]
public class TweenPosition : UITweener
{
	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06001124 RID: 4388 RVA: 0x0001017F File Offset: 0x0000E37F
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

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06001125 RID: 4389 RVA: 0x000101A4 File Offset: 0x0000E3A4
	// (set) Token: 0x06001126 RID: 4390 RVA: 0x000101B1 File Offset: 0x0000E3B1
	public Vector3 position
	{
		get
		{
			return this.cachedTransform.localPosition;
		}
		set
		{
			this.cachedTransform.localPosition = value;
		}
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x000101BF File Offset: 0x0000E3BF
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localPosition = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x0004E7A0 File Offset: 0x0004C9A0
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration);
		tweenPosition.from = tweenPosition.position;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x04000BFA RID: 3066
	public Vector3 from;

	// Token: 0x04000BFB RID: 3067
	public Vector3 to;

	// Token: 0x04000BFC RID: 3068
	private Transform mTrans;
}
