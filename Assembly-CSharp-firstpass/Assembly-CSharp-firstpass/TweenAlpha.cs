using System;
using UnityEngine;

// Token: 0x0200029A RID: 666
[AddComponentMenu("NGUI/Tween/Alpha")]
public class TweenAlpha : UITweener
{
	// Token: 0x1700023E RID: 574
	// (get) Token: 0x0600110B RID: 4363 RVA: 0x0004E474 File Offset: 0x0004C674
	// (set) Token: 0x0600110C RID: 4364 RVA: 0x0004E4C0 File Offset: 0x0004C6C0
	public float alpha
	{
		get
		{
			if (this.mWidget != null)
			{
				return this.mWidget.alpha;
			}
			if (this.mPanel != null)
			{
				return this.mPanel.alpha;
			}
			return 0f;
		}
		set
		{
			if (this.mWidget != null)
			{
				this.mWidget.alpha = value;
			}
			else if (this.mPanel != null)
			{
				this.mPanel.alpha = value;
			}
		}
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x00010032 File Offset: 0x0000E232
	private void Awake()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		if (this.mPanel == null)
		{
			this.mWidget = base.GetComponentInChildren<UIWidget>();
		}
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0001005D File Offset: 0x0000E25D
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.alpha = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0004E50C File Offset: 0x0004C70C
	public static TweenAlpha Begin(GameObject go, float duration, float alpha)
	{
		TweenAlpha tweenAlpha = UITweener.Begin<TweenAlpha>(go, duration);
		tweenAlpha.from = tweenAlpha.alpha;
		tweenAlpha.to = alpha;
		if (duration <= 0f)
		{
			tweenAlpha.Sample(1f, true);
			tweenAlpha.enabled = false;
		}
		return tweenAlpha;
	}

	// Token: 0x04000BE9 RID: 3049
	public float from = 1f;

	// Token: 0x04000BEA RID: 3050
	public float to = 1f;

	// Token: 0x04000BEB RID: 3051
	private Transform mTrans;

	// Token: 0x04000BEC RID: 3052
	private UIWidget mWidget;

	// Token: 0x04000BED RID: 3053
	private UIPanel mPanel;
}
