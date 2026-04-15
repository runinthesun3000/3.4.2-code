using System;
using EB;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class TuneAudio : EZAnimation
{
	// Token: 0x06000166 RID: 358 RVA: 0x00005E9E File Offset: 0x0000409E
	public TuneAudio()
	{
		this.type = EZAnimation.ANIM_TYPE.TuneAudio;
		this.pingPong = false;
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00005EB5 File Offset: 0x000040B5
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00005EBD File Offset: 0x000040BD
	public override void _end()
	{
		if (this.subject != null)
		{
			this.subject.volume = this.end;
		}
		base._end();
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00005EE7 File Offset: 0x000040E7
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00017BBC File Offset: 0x00015DBC
	protected override void DoAnim()
	{
		if (this.subject == null)
		{
			base._stop();
		}
		this.subject.pitch = this.interpolator(this.timeElapsed, this.start, this.delta, this.interval);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00017C10 File Offset: 0x00015E10
	public static TuneAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		TuneAudio tuneAudio = (TuneAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.TuneAudio);
		tuneAudio.Start(audio, mode, begin, dest, interp, dur, delay, startDel, del);
		return tuneAudio;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00017C44 File Offset: 0x00015E44
	public static TuneAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		TuneAudio tuneAudio = (TuneAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.TuneAudio);
		tuneAudio.Start(audio, mode, dest, interp, dur, delay, startDel, del);
		return tuneAudio;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00017C78 File Offset: 0x00015E78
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
			this.Start(this.subject, parms.mode, this.subject.pitch, parms.floatVal, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00017D7C File Offset: 0x00015F7C
	public void Start(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(audio, mode, audio.pitch, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00017DA4 File Offset: 0x00015FA4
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
			this.subject.pitch = this.start;
		}
	}

	// Token: 0x040000EF RID: 239
	protected float start;

	// Token: 0x040000F0 RID: 240
	protected AudioSource subject;

	// Token: 0x040000F1 RID: 241
	protected float delta;

	// Token: 0x040000F2 RID: 242
	protected float end;
}
