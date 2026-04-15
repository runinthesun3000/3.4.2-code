using System;
using EB;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class CrashRotation : EZAnimation
{
	// Token: 0x06000145 RID: 325 RVA: 0x00005D67 File Offset: 0x00003F67
	public CrashRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.CrashRotation;
		this.pingPong = false;
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00005D7E File Offset: 0x00003F7E
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00005D86 File Offset: 0x00003F86
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06000148 RID: 328 RVA: 0x000170EC File Offset: 0x000152EC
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
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00017220 File Offset: 0x00015420
	public static CrashRotation Do(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		CrashRotation crashRotation = (CrashRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.CrashRotation);
		crashRotation.Start(sub, mag, oscill, dur, delay, startDel, del);
		return crashRotation;
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00017250 File Offset: 0x00015450
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.vec2, parms.duration, parms.delay, null, new global::EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x000172C0 File Offset: 0x000154C0
	public void Start(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x000172EC File Offset: 0x000154EC
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, Vector3 oscill, float dur, float delay, global::EB.Action<EZAnimation> startDel, global::EB.Action<EZAnimation> del)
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

	// Token: 0x040000D5 RID: 213
	protected const float PIx2 = 6.28318548f;

	// Token: 0x040000D6 RID: 214
	protected Vector3 start;

	// Token: 0x040000D7 RID: 215
	protected Vector3 magnitude;

	// Token: 0x040000D8 RID: 216
	protected Vector3 oscillations;

	// Token: 0x040000D9 RID: 217
	protected GameObject subject;

	// Token: 0x040000DA RID: 218
	protected Transform subTrans;

	// Token: 0x040000DB RID: 219
	protected Vector3 temp;

	// Token: 0x040000DC RID: 220
	protected float factor;

	// Token: 0x040000DD RID: 221
	protected float invFactor;
}
