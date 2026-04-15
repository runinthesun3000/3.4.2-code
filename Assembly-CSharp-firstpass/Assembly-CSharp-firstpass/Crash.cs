using System;
using EB;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class Crash : EZAnimation
{
	// Token: 0x0600012D RID: 301 RVA: 0x00005C73 File Offset: 0x00003E73
	public Crash()
	{
		this.type = EZAnimation.ANIM_TYPE.Crash;
		this.pingPong = false;
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00005C89 File Offset: 0x00003E89
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00005C91 File Offset: 0x00003E91
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000130 RID: 304 RVA: 0x000167BC File Offset: 0x000149BC
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = this.timeElapsed / this.interval;
		this.tempMag.x = this.magnitude.x - this.factor * this.magnitude.x;
		this.tempMag.y = this.magnitude.y - this.factor * this.magnitude.y;
		this.tempMag.z = this.magnitude.z - this.factor * this.magnitude.z;
		this.temp.x = this.start.x + global::UnityEngine.Random.Range(-this.tempMag.x, this.tempMag.x);
		this.temp.y = this.start.y + global::UnityEngine.Random.Range(-this.tempMag.y, this.tempMag.y);
		this.temp.z = this.start.z + global::UnityEngine.Random.Range(-this.tempMag.z, this.tempMag.z);
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00016918 File Offset: 0x00014B18
	public static Crash Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		Crash crash = (Crash)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Crash);
		crash.Start(sub, mag, dur, delay, startDel, del);
		return crash;
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00016948 File Offset: 0x00014B48
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00005CBB File Offset: 0x00003EBB
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, dur, delay, startDel, del);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x000169B0 File Offset: 0x00014BB0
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

	// Token: 0x040000BD RID: 189
	protected Vector3 start;

	// Token: 0x040000BE RID: 190
	protected Vector3 magnitude;

	// Token: 0x040000BF RID: 191
	protected GameObject subject;

	// Token: 0x040000C0 RID: 192
	protected Transform subTrans;

	// Token: 0x040000C1 RID: 193
	protected Vector3 tempMag;

	// Token: 0x040000C2 RID: 194
	protected Vector3 temp;

	// Token: 0x040000C3 RID: 195
	protected float factor;
}
