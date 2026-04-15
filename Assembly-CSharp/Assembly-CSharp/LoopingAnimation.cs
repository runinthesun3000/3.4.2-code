using System;
using EB;
using UnityEngine;

// Token: 0x020003B7 RID: 951
public class LoopingAnimation : MonoBehaviour
{
	// Token: 0x06001932 RID: 6450 RVA: 0x00010DAE File Offset: 0x0000EFAE
	private void Start()
	{
		this.AnimateArrow(null);
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x00010DB7 File Offset: 0x0000EFB7
	private void StartAnimation()
	{
		this._animating = true;
		this.AnimateArrow(null);
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x00010DC7 File Offset: 0x0000EFC7
	private void StopAnimation()
	{
		this._animating = false;
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x00010DD0 File Offset: 0x0000EFD0
	private void ForceStopAnimation()
	{
		this._animating = false;
		this._arrowAnimDirection = 1f;
		if (this._curAnimation != null)
		{
			this._curAnimation.End();
		}
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x000A9AD8 File Offset: 0x000A7CD8
	private void AnimateArrow(EZAnimation anim)
	{
		if (!this._animating && this._arrowAnimDirection == 1f)
		{
			return;
		}
		this._curAnimation = AnimatePosition.Do(base.gameObject, this._animMode, this._destination * this._arrowAnimDirection, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimateArrow));
		this._arrowAnimDirection *= -1f;
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x00010DFA File Offset: 0x0000EFFA
	private void OnDestroy()
	{
		this.ForceStopAnimation();
	}

	// Token: 0x04001B91 RID: 7057
	public EZAnimation.ANIM_MODE _animMode;

	// Token: 0x04001B92 RID: 7058
	public EZAnimation.Interpolator _animationType = new EZAnimation.Interpolator(EZAnimation.sinusInOut);

	// Token: 0x04001B93 RID: 7059
	public Vector3 _destination = new Vector3(0f, 100f, 0f);

	// Token: 0x04001B94 RID: 7060
	public float _duration = 1f;

	// Token: 0x04001B95 RID: 7061
	public float _delay;

	// Token: 0x04001B96 RID: 7062
	private float _arrowAnimDirection = 1f;

	// Token: 0x04001B97 RID: 7063
	private bool _animating = true;

	// Token: 0x04001B98 RID: 7064
	private AnimatePosition _curAnimation;
}
