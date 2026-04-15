using System;
using EB;
using UnityEngine;

// Token: 0x020003B8 RID: 952
public class LoopingScaleAnimation : MonoBehaviour
{
	// Token: 0x06001939 RID: 6457 RVA: 0x00010E02 File Offset: 0x0000F002
	private void Start()
	{
		this.AnimatePulse(null);
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x00010E0B File Offset: 0x0000F00B
	private void StartAnimation()
	{
		this._animating = true;
		this.AnimatePulse(null);
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x00010E1B File Offset: 0x0000F01B
	private void StopAnimation()
	{
		this._animating = false;
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x00010E24 File Offset: 0x0000F024
	private void ForceStopAnimation()
	{
		this._animating = false;
		this._growing = true;
		if (this._curAnimation != null)
		{
			this._curAnimation.End();
		}
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x00010E4A File Offset: 0x0000F04A
	public void TogglePause(bool paused)
	{
		if (paused)
		{
			this.ForceStopAnimation();
		}
		else
		{
			this.StartAnimation();
		}
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x000A9BD8 File Offset: 0x000A7DD8
	private void AnimatePulse(EZAnimation anim)
	{
		if (!this._animating)
		{
			return;
		}
		this._growing = !this._growing;
		if (this._growing)
		{
			this._curAnimation = AnimateScale.Do(base.gameObject, this._animMode, this._smallScale, this._largeScale, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimatePulse));
		}
		else
		{
			this._curAnimation = AnimateScale.Do(base.gameObject, this._animMode, this._largeScale, this._smallScale, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimatePulse));
		}
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x00010E63 File Offset: 0x0000F063
	private void OnDestroy()
	{
		this.ForceStopAnimation();
	}

	// Token: 0x04001B99 RID: 7065
	private EZAnimation.ANIM_MODE _animMode = EZAnimation.ANIM_MODE.FromTo;

	// Token: 0x04001B9A RID: 7066
	public EZAnimation.Interpolator _animationType = new EZAnimation.Interpolator(EZAnimation.sinusInOut);

	// Token: 0x04001B9B RID: 7067
	public Vector3 _smallScale = new Vector3(0.9f, 0.9f, 0.9f);

	// Token: 0x04001B9C RID: 7068
	public Vector3 _largeScale = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x04001B9D RID: 7069
	public float _duration = 1f;

	// Token: 0x04001B9E RID: 7070
	public float _delay;

	// Token: 0x04001B9F RID: 7071
	private bool _growing = true;

	// Token: 0x04001BA0 RID: 7072
	private bool _animating = true;

	// Token: 0x04001BA1 RID: 7073
	private AnimateScale _curAnimation;
}
