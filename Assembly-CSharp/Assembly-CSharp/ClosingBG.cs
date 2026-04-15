using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000280 RID: 640
public class ClosingBG : MonoBehaviour
{
	// Token: 0x06001005 RID: 4101 RVA: 0x00067284 File Offset: 0x00065484
	private void Awake()
	{
		this._bgAbove = Util.GetObjectExactMatch(base.gameObject, "BGAbove");
		this._bgBelow = Util.GetObjectExactMatch(base.gameObject, "BGBelow");
		this._originalPositions.Add(this._bgAbove, this._bgAbove.transform.localPosition);
		this._originalPositions.Add(this._bgBelow, this._bgBelow.transform.localPosition);
		this._bgAbove.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._bgBelow.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._emitter = base.gameObject.AddComponent<AudioEmitter>();
		this._emitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x0000C1E1 File Offset: 0x0000A3E1
	private void Start()
	{
		this.Animate();
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06001007 RID: 4103 RVA: 0x0000C1E9 File Offset: 0x0000A3E9
	public bool AnimationFinished
	{
		get
		{
			return this._animFinishedAbove && this._animFinishedBelow;
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x00067364 File Offset: 0x00065564
	public void Animate()
	{
		float num = 0f;
		this._emitter.Play(this._bounceAudio);
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove] + new Vector3(0f, 2000f, 0f), this._originalPositions[this._bgAbove], new EZAnimation.Interpolator(EZAnimation.sinusOut), this._closeAnimDuration, num, null, null));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow] + new Vector3(0f, -2000f, 0f), this._originalPositions[this._bgBelow], new EZAnimation.Interpolator(EZAnimation.sinusOut), this._closeAnimDuration, num, null, null));
		float num2 = this._bounceAnimDuration / 1.5f;
		num += this._closeAnimDuration;
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove], this._originalPositions[this._bgAbove] + new Vector3(0f, this._bounceDistance, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), num2, num, null, null));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow], this._originalPositions[this._bgBelow] + new Vector3(0f, -this._bounceDistance, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), num2, num, null, null));
		float num3 = this._bounceAnimDuration - num2;
		num += num2;
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove] + new Vector3(0f, this._bounceDistance, 0f), this._originalPositions[this._bgAbove], new EZAnimation.Interpolator(EZAnimation.sinusOut), num3, num, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._animFinishedAbove = true;
		})));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow] + new Vector3(0f, -this._bounceDistance, 0f), this._originalPositions[this._bgBelow], new EZAnimation.Interpolator(EZAnimation.sinusOut), num3, num, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._animFinishedBelow = true;
		})));
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x0006762C File Offset: 0x0006582C
	public void FinishAnimations()
	{
		foreach (AnimatePosition animatePosition in this._animations)
		{
			animatePosition.End();
		}
		this._bgAbove.transform.localPosition = this._originalPositions[this._bgAbove];
		this._bgBelow.transform.localPosition = this._originalPositions[this._bgBelow];
	}

	// Token: 0x0400111B RID: 4379
	public float _closeAnimDuration;

	// Token: 0x0400111C RID: 4380
	public float _bounceAnimDuration;

	// Token: 0x0400111D RID: 4381
	public float _bounceDistance;

	// Token: 0x0400111E RID: 4382
	public AudioEvent _bounceAudio;

	// Token: 0x0400111F RID: 4383
	private GameObject _bgAbove;

	// Token: 0x04001120 RID: 4384
	private GameObject _bgBelow;

	// Token: 0x04001121 RID: 4385
	private AudioEmitter _emitter;

	// Token: 0x04001122 RID: 4386
	private bool _animFinishedAbove;

	// Token: 0x04001123 RID: 4387
	private bool _animFinishedBelow;

	// Token: 0x04001124 RID: 4388
	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();

	// Token: 0x04001125 RID: 4389
	private List<AnimatePosition> _animations = new List<AnimatePosition>();
}
