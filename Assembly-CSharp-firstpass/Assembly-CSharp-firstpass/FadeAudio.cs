using System;
using EB;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class FadeAudio : EZAnimation
{
	// Token: 0x0600015C RID: 348 RVA: 0x00005E1E File Offset: 0x0000401E
	public FadeAudio()
	{
		this.type = EZAnimation.ANIM_TYPE.FadeAudio;
		this.pingPong = false;
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00005E35 File Offset: 0x00004035
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00005E3D File Offset: 0x0000403D
	public override void _end()
	{
		if (this.subject != null)
		{
			this.subject.volume = this.end;
		}
		base._end();
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00005E67 File Offset: 0x00004067
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06000160 RID: 352 RVA: 0x000178FC File Offset: 0x00015AFC
	protected override void DoAnim()
	{
		if (this.subject == null)
		{
			base._stop();
		}
		this.subject.volume = this.interpolator(this.timeElapsed, this.start, this.delta, this.interval);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00017950 File Offset: 0x00015B50
	public static FadeAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		FadeAudio fadeAudio = (FadeAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.FadeAudio);
		fadeAudio.Start(audio, mode, begin, dest, interp, dur, delay, startDel, del);
		return fadeAudio;
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00017984 File Offset: 0x00015B84
	public static FadeAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		FadeAudio fadeAudio = (FadeAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.FadeAudio);
		fadeAudio.Start(audio, mode, dest, interp, dur, delay, startDel, del);
		return fadeAudio;
	}

	// Token: 0x06000163 RID: 355 RVA: 0x000179B8 File Offset: 0x00015BB8
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.subject = (AudioSource)sub.GetComponent(typeof(AudioSource));
		if (this.subject == null)
		{
			return false;
		}
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		if (parms.mode == EZAnimation.ANIM_MODE.FromTo)
		{
			this.Start(this.subject, parms.mode, parms.floatVal, parms.floatVal2, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		else
		{
			this.Start(this.subject, parms.mode, this.subject.volume, parms.floatVal, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00017ABC File Offset: 0x00015CBC
	public void Start(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(audio, mode, audio.volume, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00017AE4 File Offset: 0x00015CE4
	public void Start(AudioSource sub, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.start = begin;
		this.m_mode = mode;
		if (mode == EZAnimation.ANIM_MODE.By)
		{
			this.delta = dest;
		}
		else
		{
			this.delta = dest - this.start;
		}
		this.end = this.start + this.delta;
		this.interpolator = interp;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.Stop(this.subject, this.type, mode == EZAnimation.ANIM_MODE.By);
		EZAnimator.instance.AddAnimation(this);
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subject.volume = this.start;
		}
	}

	// Token: 0x040000EB RID: 235
	protected float start;

	// Token: 0x040000EC RID: 236
	protected AudioSource subject;

	// Token: 0x040000ED RID: 237
	protected float delta;

	// Token: 0x040000EE RID: 238
	protected float end;
}
