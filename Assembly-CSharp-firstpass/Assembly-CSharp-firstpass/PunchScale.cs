using System;
using EB;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class PunchScale : EZAnimation
{
	// Token: 0x0600011D RID: 285 RVA: 0x00005BB7 File Offset: 0x00003DB7
	public PunchScale()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchScale;
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00005BC7 File Offset: 0x00003DC7
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00005BCF File Offset: 0x00003DCF
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localScale = this.start;
		}
		base._end();
	}

	// Token: 0x06000120 RID: 288 RVA: 0x000162F0 File Offset: 0x000144F0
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
		this.subTrans.localScale = this.temp;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x000163C0 File Offset: 0x000145C0
	public static PunchScale Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		PunchScale punchScale = (PunchScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchScale);
		punchScale.Start(sub, mag, dur, delay, startDel, del);
		return punchScale;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x000163F0 File Offset: 0x000145F0
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localScale, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00005BF9 File Offset: 0x00003DF9
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localScale, mag, dur, delay, startDel, del);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00016458 File Offset: 0x00014658
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localScale = this.start;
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

	// Token: 0x040000B1 RID: 177
	protected Vector3 start;

	// Token: 0x040000B2 RID: 178
	protected Vector3 magnitude;

	// Token: 0x040000B3 RID: 179
	protected GameObject subject;

	// Token: 0x040000B4 RID: 180
	protected Transform subTrans;

	// Token: 0x040000B5 RID: 181
	protected Vector3 temp;

	// Token: 0x040000B6 RID: 182
	protected float factor;
}
