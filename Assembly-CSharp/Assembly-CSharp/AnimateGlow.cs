using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020003A3 RID: 931
[RequireComponent(typeof(TweenColor))]
public class AnimateGlow : MonoBehaviour
{
	// Token: 0x060018C7 RID: 6343 RVA: 0x000A7A7C File Offset: 0x000A5C7C
	private void Start()
	{
		this.sprite = Util.FindComponent<UISlicedSprite>(base.gameObject);
		this.sprite.color = new Color(this.sprite.color.r, this.sprite.color.g, this.sprite.color.b, 0f);
		this.origPos = base.transform.localPosition;
		this.PositionToMove = new Vector3(this.origPos.x + this._distanceToTravel, this.origPos.y, this.origPos.z);
		this.Tweencolor = Util.FindComponent<TweenColor>(base.gameObject);
		this.Tweencolor.enabled = false;
		base.StartCoroutine(this.AnimateButton());
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x000A7B58 File Offset: 0x000A5D58
	private IEnumerator AnimateButton()
	{
		for (;;)
		{
			this.PositionToMove = new Vector3(this.origPos.x + this._distanceToTravel, this.origPos.y, this.origPos.z);
			this.Tweencolor.duration = this.FadeDuration;
			if (this.origPos != base.transform.localPosition)
			{
				yield return new WaitForSeconds(this.FadeDuration);
				this.Tweencolor.Play(false);
				yield return new WaitForSeconds(1f);
				base.transform.localPosition = this.origPos;
			}
			else if (this.origPos == base.transform.localPosition)
			{
				yield return new WaitForSeconds(this.CycleTime);
				if (!this.Tweencolor.enabled)
				{
					this.Tweencolor.enabled = true;
				}
				this.Tweencolor.Play(true);
				AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.FromTo, this.PositionToMove, new EZAnimation.Interpolator(EZAnimation.sinusInOut), this.GlowSpeed, 0f, null, null);
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x04001AFD RID: 6909
	public float _distanceToTravel;

	// Token: 0x04001AFE RID: 6910
	private Vector3 origPos;

	// Token: 0x04001AFF RID: 6911
	private TweenColor Tweencolor;

	// Token: 0x04001B00 RID: 6912
	private Vector3 PositionToMove;

	// Token: 0x04001B01 RID: 6913
	public float CycleTime = 10f;

	// Token: 0x04001B02 RID: 6914
	public float GlowSpeed = 0.5f;

	// Token: 0x04001B03 RID: 6915
	public float FadeDuration = 0.5f;

	// Token: 0x04001B04 RID: 6916
	private UISlicedSprite sprite;
}
