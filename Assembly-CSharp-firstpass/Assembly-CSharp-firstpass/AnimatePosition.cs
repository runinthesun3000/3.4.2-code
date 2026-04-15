using System;
using EB;
using UnityEngine;

// Token: 0x02000019 RID: 25
public class AnimatePosition : EZAnimation
{
	// Token: 0x060000FB RID: 251 RVA: 0x00005A61 File Offset: 0x00003C61
	public AnimatePosition()
	{
		this.type = EZAnimation.ANIM_TYPE.Translate;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00005A70 File Offset: 0x00003C70
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00005A78 File Offset: 0x00003C78
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.end;
		}
		base._end();
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00005AA2 File Offset: 0x00003CA2
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x060000FF RID: 255 RVA: 0x000157D0 File Offset: 0x000139D0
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
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06000100 RID: 256 RVA: 0x000158B0 File Offset: 0x00013AB0
	public static AnimatePosition Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000158E4 File Offset: 0x00013AE4
	public static AnimatePosition Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00015918 File Offset: 0x00013B18
	public static AnimatePosition DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.isRT = true;
		animatePosition.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00015954 File Offset: 0x00013B54
	public static AnimatePosition DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.isRT = true;
		animatePosition.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x0001598C File Offset: 0x00013B8C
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
			this.Start(sub, parms.mode, sub.transform.localPosition, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00015A58 File Offset: 0x00013C58
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localPosition, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00015A84 File Offset: 0x00013C84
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
			this.subTrans.localPosition = this.start;
		}
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00015B7C File Offset: 0x00013D7C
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
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
	}

	// Token: 0x0400009D RID: 157
	protected Vector3 start;

	// Token: 0x0400009E RID: 158
	protected Vector3 delta;

	// Token: 0x0400009F RID: 159
	protected Vector3 end;

	// Token: 0x040000A0 RID: 160
	protected GameObject subject;

	// Token: 0x040000A1 RID: 161
	protected Transform subTrans;

	// Token: 0x040000A2 RID: 162
	protected Vector3 temp;

	// Token: 0x040000A3 RID: 163
	public bool isRT;
}
