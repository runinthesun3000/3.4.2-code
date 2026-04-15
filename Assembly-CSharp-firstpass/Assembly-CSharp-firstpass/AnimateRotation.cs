using System;
using EB;
using UnityEngine;

// Token: 0x02000018 RID: 24
public class AnimateRotation : EZAnimation
{
	// Token: 0x060000F0 RID: 240 RVA: 0x000059E4 File Offset: 0x00003BE4
	public AnimateRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.Rotate;
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x000059F4 File Offset: 0x00003BF4
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x000059FC File Offset: 0x00003BFC
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.end;
		}
		base._end();
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00005A26 File Offset: 0x00003C26
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00015400 File Offset: 0x00013600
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
		this.subTrans.localEulerAngles = this.temp;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x000154E0 File Offset: 0x000136E0
	public static AnimateRotation Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00015514 File Offset: 0x00013714
	public static AnimateRotation Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00015548 File Offset: 0x00013748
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
			this.Start(sub, parms.mode, sub.transform.localEulerAngles, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00015614 File Offset: 0x00013814
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localEulerAngles, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00015640 File Offset: 0x00013840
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
			this.delta = dest;
		}
		else
		{
			this.delta = new Vector3(dest.x - this.start.x, dest.y - this.start.y, dest.z - this.start.z);
		}
		this.end = this.start + this.delta;
		this.interpolator = interp;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subTrans.localEulerAngles = this.start;
		}
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0001574C File Offset: 0x0001394C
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
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x04000097 RID: 151
	protected Vector3 start;

	// Token: 0x04000098 RID: 152
	protected Vector3 delta;

	// Token: 0x04000099 RID: 153
	protected Vector3 end;

	// Token: 0x0400009A RID: 154
	protected GameObject subject;

	// Token: 0x0400009B RID: 155
	protected Transform subTrans;

	// Token: 0x0400009C RID: 156
	protected Vector3 temp;
}
