using System;
using EB;
using UnityEngine;

// Token: 0x020003B9 RID: 953
public class StampAnimation : MonoBehaviour
{
	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x06001941 RID: 6465 RVA: 0x00010E9F File Offset: 0x0000F09F
	// (set) Token: 0x06001942 RID: 6466 RVA: 0x00010EA7 File Offset: 0x0000F0A7
	public global::EB.Action<EZAnimation> OnAnimationFinishedDelegate
	{
		get
		{
			return this._onAnimationFinishedDelegate;
		}
		set
		{
			this._onAnimationFinishedDelegate = value;
		}
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x00010EB0 File Offset: 0x0000F0B0
	private void Awake()
	{
		this._initialScale = base.transform.localScale;
		base.transform.localScale *= this._initialSizeMultiplier;
		this._started = false;
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x000A9C94 File Offset: 0x000A7E94
	public void Begin(float timeScale = 1f, bool onceOnly = false)
	{
		if (!this._started)
		{
			if (onceOnly)
			{
				this._started = true;
			}
			this._timeScale = timeScale;
			base.transform.localScale *= this._initialSizeMultiplier;
			NGUITools.SetActive(base.gameObject, true);
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnMinSize);
			this._anim = AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, this._initialScale * this._minimumSizeMultiplier, new EZAnimation.Interpolator(EZAnimation.linear), this._downScaleDuration * this._timeScale, 0f, null, SafeAction.Wrap<EZAnimation>(this, action));
		}
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x00010EE6 File Offset: 0x0000F0E6
	private void OnDestroy()
	{
		if (this._anim != null)
		{
			this._anim.Stop();
		}
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x000A9D40 File Offset: 0x000A7F40
	private void OnMinSize(EZAnimation anim)
	{
		this._anim = AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, this._initialScale, new EZAnimation.Interpolator(EZAnimation.linear), this._bounceDuration * this._timeScale, 0f, null, this._onAnimationFinishedDelegate);
	}

	// Token: 0x04001BA2 RID: 7074
	public float _downScaleDuration = 0.6f;

	// Token: 0x04001BA3 RID: 7075
	public float _bounceDuration = 0.15f;

	// Token: 0x04001BA4 RID: 7076
	public float _initialSizeMultiplier = 1.5f;

	// Token: 0x04001BA5 RID: 7077
	public float _minimumSizeMultiplier = 0.95f;

	// Token: 0x04001BA6 RID: 7078
	private Vector3 _initialScale;

	// Token: 0x04001BA7 RID: 7079
	private float _timeScale;

	// Token: 0x04001BA8 RID: 7080
	private EZAnimation _anim;

	// Token: 0x04001BA9 RID: 7081
	private global::EB.Action<EZAnimation> _onAnimationFinishedDelegate;

	// Token: 0x04001BAA RID: 7082
	private bool _started;
}
