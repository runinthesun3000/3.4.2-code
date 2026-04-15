using System;
using EB;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class Shake : EZAnimation
{
	// Token: 0x0600013D RID: 317 RVA: 0x00005D1F File Offset: 0x00003F1F
	public Shake()
	{
		this.type = EZAnimation.ANIM_TYPE.Shake;
		this.pingPong = false;
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00005D35 File Offset: 0x00003F35
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00005D3D File Offset: 0x00003F3D
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00016E28 File Offset: 0x00015028
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = Mathf.Sin(this.timeElapsed / this.interval * 6.28318548f * this.oscillations);
		this.temp.x = this.start.x + this.factor * this.magnitude.x;
		this.temp.y = this.start.y + this.factor * this.magnitude.y;
		this.temp.z = this.start.z + this.factor * this.magnitude.z;
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00016F00 File Offset: 0x00015100
	public static Shake Do(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		Shake shake = (Shake)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Shake);
		shake.Start(sub, mag, oscill, dur, delay, startDel, del);
		return shake;
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00016F30 File Offset: 0x00015130
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.floatVal, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00016FA0 File Offset: 0x000151A0
	public void Start(GameObject sub, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00016FCC File Offset: 0x000151CC
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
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
		if (oscill < 0f)
		{
			oscill = global::UnityEngine.Random.Range(1f, -oscill);
		}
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

	// Token: 0x040000CD RID: 205
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000CE RID: 206
	protected Vector3 start;

	// Token: 0x040000CF RID: 207
	protected Vector3 magnitude;

	// Token: 0x040000D0 RID: 208
	protected float oscillations;

	// Token: 0x040000D1 RID: 209
	protected GameObject subject;

	// Token: 0x040000D2 RID: 210
	protected Transform subTrans;

	// Token: 0x040000D3 RID: 211
	protected Vector3 temp;

	// Token: 0x040000D4 RID: 212
	protected float factor;
}
