using System;
using EB;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class AnimateScale : EZAnimation
{
	// Token: 0x06000108 RID: 264 RVA: 0x00005ADD File Offset: 0x00003CDD
	public AnimateScale()
	{
		this.type = EZAnimation.ANIM_TYPE.Scale;
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00005AED File Offset: 0x00003CED
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00005AF5 File Offset: 0x00003CF5
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localScale = this.end;
		}
		base._end();
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00005B1F File Offset: 0x00003D1F
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00015C1C File Offset: 0x00013E1C
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.temp.x = this.interpolator(this.timeElapsed, this.start.x, this.delta.x, this.interval);
		this.temp.y = this.interpolator(this.timeElapsed, this.start.y, this.delta.y, this.interval);
		this.temp.z = this.interpolator(this.timeElapsed, this.start.z, this.delta.z, this.interval);
		this.subTrans.localScale = this.temp;
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00015CFC File Offset: 0x00013EFC
	public static AnimateScale Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00015D30 File Offset: 0x00013F30
	public static AnimateScale Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00015D64 File Offset: 0x00013F64
	public static AnimateScale DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.isRT = true;
		animateScale.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00015DA0 File Offset: 0x00013FA0
	public static AnimateScale DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.isRT = true;
		animateScale.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00015DDC File Offset: 0x00013FDC
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		if (parms.mode == EZAnimation.ANIM_MODE.FromTo)
		{
			this.Start(sub, parms.mode, parms.vec, parms.vec2, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		else
		{
			this.Start(sub, parms.mode, sub.transform.localScale, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00015EA8 File Offset: 0x000140A8
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localScale, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00015ED4 File Offset: 0x000140D4
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		if (sub == null)
		{
			return;
		}
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.m_mode = mode;
		if (mode == EZAnimation.ANIM_MODE.By)
		{
			this.delta = Vector3.Scale(this.start, dest) - this.start;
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
		if (this.isRT)
		{
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subTrans.localScale = this.start;
		}
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00015FE0 File Offset: 0x000141E0
	public void Start()
	{
		if (this.subject == null)
		{
			return;
		}
		this.direction = 1f;
		this.timeElapsed = 0f;
		this.wait = this.m_wait;
		if (this.m_mode == EZAnimation.ANIM_MODE.By)
		{
			this.start = this.subject.transform.localEulerAngles;
			this.end = this.start + this.delta;
		}
		if (this.isRT)
		{
			global::UnityEngine.Debug.Log("STARTING ANIM WITH RT");
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
	}

	// Token: 0x040000A4 RID: 164
	protected Vector3 start;

	// Token: 0x040000A5 RID: 165
	protected Vector3 delta;

	// Token: 0x040000A6 RID: 166
	protected Vector3 end;

	// Token: 0x040000A7 RID: 167
	protected GameObject subject;

	// Token: 0x040000A8 RID: 168
	protected Transform subTrans;

	// Token: 0x040000A9 RID: 169
	protected Vector3 temp;

	// Token: 0x040000AA RID: 170
	public bool isRT;
}
