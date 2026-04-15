using System;
using EB;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class RunAnimClip : EZAnimation
{
	// Token: 0x06000155 RID: 341 RVA: 0x00005DF9 File Offset: 0x00003FF9
	public RunAnimClip()
	{
		this.type = EZAnimation.ANIM_TYPE.AnimClip;
		this.pingPong = false;
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00005E16 File Offset: 0x00004016
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00017698 File Offset: 0x00015898
	public override bool Step(float timeDelta)
	{
		if (this.subject == null || this.subject.animation == null)
		{
			this._end();
			return false;
		}
		if (this.wait > 0f)
		{
			this.wait -= timeDelta;
			if (this.wait >= 0f)
			{
				return true;
			}
			timeDelta -= timeDelta + this.wait;
		}
		if (!this.playedYet)
		{
			if (this.duration == 0f && this.blending == 0f)
			{
				this.subject.animation.Play(this.m_clip);
			}
			else
			{
				this.subject.animation.Blend(this.m_clip, this.blending, this.duration);
			}
			this.playedYet = true;
			return true;
		}
		AnimationState animationState = this.subject.animation[this.m_clip];
		if (animationState == null || !animationState.enabled || animationState.normalizedTime >= 0.99f)
		{
			this._end();
			return false;
		}
		return true;
	}

	// Token: 0x06000158 RID: 344 RVA: 0x000055D5 File Offset: 0x000037D5
	protected override void DoAnim()
	{
	}

	// Token: 0x06000159 RID: 345 RVA: 0x000177D0 File Offset: 0x000159D0
	public static RunAnimClip Do(GameObject sub, string clip, float blend, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		RunAnimClip runAnimClip = (RunAnimClip)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.AnimClip);
		runAnimClip.Start(sub, clip, blend, dur, delay, startDel, del);
		return runAnimClip;
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00017800 File Offset: 0x00015A00
	public override bool Start(GameObject sub, AnimParams parms)
	{
		if (sub == null || sub.animation == null)
		{
			return false;
		}
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, parms.strVal, parms.floatVal, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00017884 File Offset: 0x00015A84
	public void Start(GameObject sub, string clip, float blend, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		if (sub == null || sub.animation == null)
		{
			return;
		}
		this.playedYet = false;
		this.subject = sub;
		this.m_clip = clip;
		this.blending = blend;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000E6 RID: 230
	protected GameObject subject;

	// Token: 0x040000E7 RID: 231
	protected string m_clip;

	// Token: 0x040000E8 RID: 232
	protected bool waitForClip = true;

	// Token: 0x040000E9 RID: 233
	protected bool playedYet;

	// Token: 0x040000EA RID: 234
	protected float blending;
}
