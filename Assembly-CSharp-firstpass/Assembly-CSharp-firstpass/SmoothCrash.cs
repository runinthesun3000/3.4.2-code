using System;
using EB;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class SmoothCrash : EZAnimation
{
	// Token: 0x06000135 RID: 309 RVA: 0x00005CD7 File Offset: 0x00003ED7
	public SmoothCrash()
	{
		this.type = EZAnimation.ANIM_TYPE.SmoothCrash;
		this.pingPong = false;
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00005CED File Offset: 0x00003EED
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00005CF5 File Offset: 0x00003EF5
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00016AAC File Offset: 0x00014CAC
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
		}
		this.factor = this.timeElapsed / this.interval;
		this.invFactor = 1f - this.factor;
		this.factor *= 6.28318548f;
		this.temp.x = this.start.x + Mathf.Sin(this.factor * this.oscillations.x) * this.magnitude.x * this.invFactor;
		this.temp.y = this.start.y + Mathf.Sin(this.factor * this.oscillations.y) * this.magnitude.y * this.invFactor;
		this.temp.z = this.start.z + Mathf.Sin(this.factor * this.oscillations.z) * this.magnitude.z * this.invFactor;
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00016BDC File Offset: 0x00014DDC
	public static SmoothCrash Do(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		SmoothCrash smoothCrash = (SmoothCrash)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.SmoothCrash);
		smoothCrash.Start(sub, mag, oscill, dur, delay, startDel, del);
		return smoothCrash;
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00016C0C File Offset: 0x00014E0C
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.vec2, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00016C7C File Offset: 0x00014E7C
	public void Start(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00016CA8 File Offset: 0x00014EA8
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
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
		if (oscill.x < 0f)
		{
			oscill.x = global::UnityEngine.Random.Range(1f, -oscill.x);
		}
		if (oscill.y < 0f)
		{
			oscill.y = global::UnityEngine.Random.Range(1f, -oscill.y);
		}
		if (oscill.z < 0f)
		{
			oscill.z = global::UnityEngine.Random.Range(1f, -oscill.z);
		}
		this.oscillations = oscill;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x040000C4 RID: 196
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000C5 RID: 197
	protected Vector3 start;

	// Token: 0x040000C6 RID: 198
	protected Vector3 magnitude;

	// Token: 0x040000C7 RID: 199
	protected Vector3 oscillations;

	// Token: 0x040000C8 RID: 200
	protected GameObject subject;

	// Token: 0x040000C9 RID: 201
	protected Transform subTrans;

	// Token: 0x040000CA RID: 202
	protected Vector3 temp;

	// Token: 0x040000CB RID: 203
	protected float factor;

	// Token: 0x040000CC RID: 204
	protected float invFactor;
}
