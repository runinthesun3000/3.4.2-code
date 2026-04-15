using System;
using EB;
using UnityEngine;

// Token: 0x0200001B RID: 27
public class PunchPosition : EZAnimation
{
	// Token: 0x06000115 RID: 277 RVA: 0x00005B5A File Offset: 0x00003D5A
	public PunchPosition()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchPosition;
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00005B69 File Offset: 0x00003D69
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00005B71 File Offset: 0x00003D71
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000118 RID: 280 RVA: 0x0001608C File Offset: 0x0001428C
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = this.timeElapsed / this.interval;
		this.temp.x = this.start.x + EZAnimation.punch(this.magnitude.x, this.factor);
		this.temp.y = this.start.y + EZAnimation.punch(this.magnitude.y, this.factor);
		this.temp.z = this.start.z + EZAnimation.punch(this.magnitude.z, this.factor);
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0001615C File Offset: 0x0001435C
	public static PunchPosition Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		PunchPosition punchPosition = (PunchPosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchPosition);
		punchPosition.Start(sub, mag, dur, delay, startDel, del);
		return punchPosition;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0001618C File Offset: 0x0001438C
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00005B9B File Offset: 0x00003D9B
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, dur, delay, startDel, del);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000161F4 File Offset: 0x000143F4
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localPosition = this.start;
		if (mag.x < 0f)
		{
			mag.x = global::UnityEngine.Random.Range(1f, -mag.x);
		}
		if (mag.y < 0f)
		{
			mag.y = global::UnityEngine.Random.Range(1f, -mag.y);
		}
		if (mag.z < 0f)
		{
			mag.z = global::UnityEngine.Random.Range(1f, -mag.z);
		}
		this.magnitude = mag;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000AB RID: 171
	protected Vector3 start;

	// Token: 0x040000AC RID: 172
	protected Vector3 magnitude;

	// Token: 0x040000AD RID: 173
	protected GameObject subject;

	// Token: 0x040000AE RID: 174
	protected Transform subTrans;

	// Token: 0x040000AF RID: 175
	protected Vector3 temp;

	// Token: 0x040000B0 RID: 176
	protected float factor;
}
