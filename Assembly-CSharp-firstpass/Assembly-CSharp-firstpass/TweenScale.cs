using System;
using UnityEngine;

// Token: 0x020002A0 RID: 672
[AddComponentMenu("NGUI/Tween/Scale")]
public class TweenScale : UITweener
{
	// Token: 0x17000248 RID: 584
	// (get) Token: 0x06001130 RID: 4400 RVA: 0x00010276 File Offset: 0x0000E476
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

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06001131 RID: 4401 RVA: 0x0001029B File Offset: 0x0000E49B
	// (set) Token: 0x06001132 RID: 4402 RVA: 0x000102A8 File Offset: 0x0000E4A8
	public Vector3 scale
	{
		get
		{
			return this.cachedTransform.localScale;
		}
		set
		{
			this.cachedTransform.localScale = value;
		}
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x0004E840 File Offset: 0x0004CA40
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedTransform.localScale = this.from * (1f - factor) + this.to * factor;
		if (this.updateTable)
		{
			if (this.mTable == null)
			{
				this.mTable = NGUITools.FindInParents<UITable>(base.gameObject);
				if (this.mTable == null)
				{
					this.updateTable = false;
					return;
				}
			}
			this.mTable.repositionNow = true;
		}
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x0004E8D0 File Offset: 0x0004CAD0
	public static TweenScale Begin(GameObject go, float duration, Vector3 scale)
	{
		TweenScale tweenScale = UITweener.Begin<TweenScale>(go, duration);
		tweenScale.from = tweenScale.scale;
		tweenScale.to = scale;
		if (duration <= 0f)
		{
			tweenScale.Sample(1f, true);
			tweenScale.enabled = false;
		}
		return tweenScale;
	}

	// Token: 0x04000C00 RID: 3072
	public Vector3 from = Vector3.one;

	// Token: 0x04000C01 RID: 3073
	public Vector3 to = Vector3.one;

	// Token: 0x04000C02 RID: 3074
	public bool updateTable;

	// Token: 0x04000C03 RID: 3075
	private Transform mTrans;

	// Token: 0x04000C04 RID: 3076
	private UITable mTable;
}
