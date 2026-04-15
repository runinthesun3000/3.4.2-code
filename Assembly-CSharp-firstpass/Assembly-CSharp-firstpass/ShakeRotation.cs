using System;
using EB;
using UnityEngine;

// Token: 0x02000022 RID: 34
public class ShakeRotation : EZAnimation
{
	// Token: 0x0600014D RID: 333 RVA: 0x00005DB0 File Offset: 0x00003FB0
	public ShakeRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.ShakeRotation;
		this.pingPong = false;
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00005DC7 File Offset: 0x00003FC7
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00005DCF File Offset: 0x00003FCF
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0001746C File Offset: 0x0001566C
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.factor = Mathf.Sin(this.timeElapsed / this.interval * 6.28318548f * this.oscillations);
		this.temp.x = this.start.x + this.factor * this.magnitude.x;
		this.temp.y = this.start.y + this.factor * this.magnitude.y;
		this.temp.z = this.start.z + this.factor * this.magnitude.z;
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00017548 File Offset: 0x00015748
	public static ShakeRotation Do(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		ShakeRotation shakeRotation = (ShakeRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.ShakeRotation);
		shakeRotation.Start(sub, mag, oscill, dur, delay, startDel, del);
		return shakeRotation;
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00017578 File Offset: 0x00015778
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.floatVal, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000153 RID: 339 RVA: 0x000175E8 File Offset: 0x000157E8
	public void Start(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00017614 File Offset: 0x00015814
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localEulerAngles = this.start;
		this.magnitude = mag;
		this.oscillations = oscill;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000DE RID: 222
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000DF RID: 223
	protected Vector3 start;

	// Token: 0x040000E0 RID: 224
	protected Vector3 magnitude;

	// Token: 0x040000E1 RID: 225
	protected float oscillations;

	// Token: 0x040000E2 RID: 226
	protected GameObject subject;

	// Token: 0x040000E3 RID: 227
	protected Transform subTrans;

	// Token: 0x040000E4 RID: 228
	protected Vector3 temp;

	// Token: 0x040000E5 RID: 229
	protected float factor;
}
