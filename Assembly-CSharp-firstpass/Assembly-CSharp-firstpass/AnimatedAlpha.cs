using System;
using UnityEngine;

// Token: 0x02000296 RID: 662
public class AnimatedAlpha : MonoBehaviour
{
	// Token: 0x060010FD RID: 4349 RVA: 0x0004E060 File Offset: 0x0004C260
	private void Awake()
	{
		this._widget = base.GetComponent<UIWidget>();
		this._panel = base.GetComponent<UIPanel>();
		if (this._widget != null)
		{
			this._widget.alpha = this._fromAlpha;
		}
		if (this._panel != null)
		{
			this._panel.alpha = this._fromAlpha;
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0004E0CC File Offset: 0x0004C2CC
	private void Update()
	{
		if (!this._animate)
		{
			return;
		}
		if (this._startDelay > 0f && this._curDelayedTime < this._startDelay)
		{
			this._curDelayedTime += Time.deltaTime;
			return;
		}
		float num = Mathf.Clamp01(Mathf.Lerp(this._fromAlpha, this._toAlpha, this._curTime / this._duration));
		if (this._widget != null)
		{
			this._widget.alpha = num;
		}
		if (this._panel != null)
		{
			this._panel.alpha = num;
		}
		if (num == this._toAlpha)
		{
			if (this._totalLoopAnimation == 0f && !this._infinit)
			{
				this._animate = false;
			}
			else
			{
				if (!this._infinit)
				{
					this._totalLoopAnimation -= 1f;
				}
				this._curTime = 0f;
				float toAlpha = this._toAlpha;
				this._toAlpha = this._fromAlpha;
				this._fromAlpha = toAlpha;
			}
		}
		this._curTime += Time.deltaTime;
	}

	// Token: 0x04000BD3 RID: 3027
	public float _fromAlpha = 1f;

	// Token: 0x04000BD4 RID: 3028
	public float _toAlpha = 1f;

	// Token: 0x04000BD5 RID: 3029
	public float _duration = 1f;

	// Token: 0x04000BD6 RID: 3030
	public float _startDelay;

	// Token: 0x04000BD7 RID: 3031
	public float _totalLoopAnimation;

	// Token: 0x04000BD8 RID: 3032
	public bool _infinit;

	// Token: 0x04000BD9 RID: 3033
	private bool _animate = true;

	// Token: 0x04000BDA RID: 3034
	private UIWidget _widget;

	// Token: 0x04000BDB RID: 3035
	private UIPanel _panel;

	// Token: 0x04000BDC RID: 3036
	private float _curTime;

	// Token: 0x04000BDD RID: 3037
	private float _curDelayedTime;
}
