using System;
using UnityEngine;

// Token: 0x020003C4 RID: 964
public class ProgressBar : MonoBehaviour
{
	// Token: 0x0600197D RID: 6525 RVA: 0x0001104E File Offset: 0x0000F24E
	public void Awake()
	{
		if (this._secondBarSprite != null)
		{
			this._secondBarSprite.gameObject.transform.localPosition = this._firstBarSprite.gameObject.transform.localPosition;
		}
	}

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x0600197E RID: 6526 RVA: 0x0001108B File Offset: 0x0000F28B
	public float FirstBarCurValue
	{
		get
		{
			return this._firstBarCurValue;
		}
	}

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x0600197F RID: 6527 RVA: 0x00011093 File Offset: 0x0000F293
	public float SecondBarCurValue
	{
		get
		{
			return this._secondBarCurValue;
		}
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x000AAE10 File Offset: 0x000A9010
	public void SetFirstBarValue(float newValue, float duration, float delay, bool animate = true)
	{
		if (newValue == this._firstBarCurValue)
		{
			return;
		}
		if (this._firstBarAnim != null)
		{
			AnimateProgressBar.Finish(this._firstBarAnim);
		}
		this._firstBarAnim = AnimateProgressBar.Do(this._firstBarSprite, this._firstBarCurValue + this.startOffset, newValue + this.startOffset, duration, delay, animate, this._emitter);
		this._firstBarCurValue = newValue;
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x000AAE78 File Offset: 0x000A9078
	public void SetSecondBarValue(float newValue, float duration, float delay, bool animate = true)
	{
		if (newValue == 0f)
		{
			this._secondBarCurValue = newValue;
			this._secondBarSprite.transform.localScale = new Vector3(0f, this._secondBarSprite.transform.localScale.y, this._secondBarSprite.transform.localScale.z);
		}
		if (newValue == this._secondBarCurValue)
		{
			return;
		}
		if (this._secondBarAnim != null)
		{
			AnimateProgressBar.Finish(this._secondBarAnim);
		}
		this._secondBarAnim = AnimateProgressBar.Do(this._secondBarSprite, this._secondBarCurValue + this.startOffset, newValue + this.startOffset, duration, delay, animate, null);
		this._secondBarCurValue = newValue;
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x000AAF38 File Offset: 0x000A9138
	public void RepositionSecondBar(float firstBarScale)
	{
		float num = this._firstBarSprite.gameObject.transform.localPosition.x + firstBarScale - this.secondBarStartOffset;
		if (num < this._firstBarSprite.gameObject.transform.localPosition.x)
		{
			num = this._firstBarSprite.gameObject.transform.localPosition.x;
		}
		this._secondBarSprite.gameObject.transform.localPosition = new Vector3(num, this._secondBarSprite.gameObject.transform.localPosition.y, this._secondBarSprite.gameObject.transform.localPosition.z);
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x0001109B File Offset: 0x0000F29B
	public void ResetAll()
	{
		this.ResetFirstBar();
		this.ResetSecondBar();
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x000110A9 File Offset: 0x0000F2A9
	public void ResetFirstBar()
	{
		this.ResetBar(ref this._firstBarSprite, ref this._firstBarCurValue);
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x000110BD File Offset: 0x0000F2BD
	public void ResetSecondBar()
	{
		this.ResetBar(ref this._secondBarSprite, ref this._secondBarCurValue);
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x000AB004 File Offset: 0x000A9204
	private void ResetBar(ref UISlicedSprite sprite, ref float currentValue)
	{
		currentValue = 0f;
		sprite.transform.localScale = new Vector3(0f, sprite.transform.localScale.y, sprite.transform.localScale.z);
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x000110D1 File Offset: 0x0000F2D1
	public void OnDestroy()
	{
		AnimateProgressBar.FinishAll();
	}

	// Token: 0x04001BEA RID: 7146
	public UISlicedSprite _firstBarSprite;

	// Token: 0x04001BEB RID: 7147
	public UISlicedSprite _secondBarSprite;

	// Token: 0x04001BEC RID: 7148
	public float startOffset = 50f;

	// Token: 0x04001BED RID: 7149
	public float secondBarStartOffset = 34f;

	// Token: 0x04001BEE RID: 7150
	private float _firstBarCurValue;

	// Token: 0x04001BEF RID: 7151
	private float _secondBarCurValue;

	// Token: 0x04001BF0 RID: 7152
	public AudioEmitter _emitter;

	// Token: 0x04001BF1 RID: 7153
	private AnimateProgressBar.ProgressBarAnimation _firstBarAnim;

	// Token: 0x04001BF2 RID: 7154
	private AnimateProgressBar.ProgressBarAnimation _secondBarAnim;
}
