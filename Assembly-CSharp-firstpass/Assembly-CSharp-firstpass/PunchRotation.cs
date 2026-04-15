using System;
using EB;
using UnityEngine;

// Token: 0x0200001D RID: 29
public class PunchRotation : EZAnimation
{
	// Token: 0x06000125 RID: 293 RVA: 0x00005C15 File Offset: 0x00003E15
	public PunchRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchRotation;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00005C25 File Offset: 0x00003E25
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00005C2D File Offset: 0x00003E2D
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00016554 File Offset: 0x00014754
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
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00016628 File Offset: 0x00014828
	public static PunchRotation Do(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		PunchRotation punchRotation = (PunchRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchRotation);
		punchRotation.Start(sub, mag, dur, delay, startDel, del);
		return punchRotation;
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00016658 File Offset: 0x00014858
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00005C57 File Offset: 0x00003E57
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, dur, delay, startDel, del);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000166C0 File Offset: 0x000148C0
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localEulerAngles = this.start;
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

	// Token: 0x040000B7 RID: 183
	protected Vector3 start;

	// Token: 0x040000B8 RID: 184
	protected Vector3 magnitude;

	// Token: 0x040000B9 RID: 185
	protected GameObject subject;

	// Token: 0x040000BA RID: 186
	protected Transform subTrans;

	// Token: 0x040000BB RID: 187
	protected Vector3 temp;

	// Token: 0x040000BC RID: 188
	protected float factor;
}
