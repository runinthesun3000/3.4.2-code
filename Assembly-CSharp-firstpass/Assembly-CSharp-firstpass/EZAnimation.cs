using System;
using EB;
using UnityEngine;

// Token: 0x02000013 RID: 19
public abstract class EZAnimation : IEZLinkedListItem<EZAnimation>
{
	// Token: 0x17000014 RID: 20
	// (get) Token: 0x0600009F RID: 159 RVA: 0x000056A0 File Offset: 0x000038A0
	// (set) Token: 0x060000A0 RID: 160 RVA: 0x000056A8 File Offset: 0x000038A8
	public object Data
	{
		get
		{
			return this.data;
		}
		set
		{
			this.data = value;
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060000A1 RID: 161 RVA: 0x000056B1 File Offset: 0x000038B1
	public float Duration
	{
		get
		{
			return this.duration;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x060000A2 RID: 162 RVA: 0x000056B9 File Offset: 0x000038B9
	public float Wait
	{
		get
		{
			return this.wait;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x060000A3 RID: 163 RVA: 0x000056C1 File Offset: 0x000038C1
	public EZAnimation.ANIM_MODE Mode
	{
		get
		{
			return this.m_mode;
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x060000A4 RID: 164 RVA: 0x000056C9 File Offset: 0x000038C9
	// (set) Token: 0x060000A5 RID: 165 RVA: 0x000056D1 File Offset: 0x000038D1
	public global::EB.Action<EZAnimation> CompletedDelegate
	{
		get
		{
			return this.completedDelegate;
		}
		set
		{
			this.completedDelegate = value;
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x060000A6 RID: 166 RVA: 0x000056DA File Offset: 0x000038DA
	// (set) Token: 0x060000A7 RID: 167 RVA: 0x000056E2 File Offset: 0x000038E2
	public global::EB.Action<EZAnimation> StartDelegate
	{
		get
		{
			return this.startDelegate;
		}
		set
		{
			this.startDelegate = value;
		}
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000056EB File Offset: 0x000038EB
	public void Clear()
	{
		this.completedDelegate = null;
		this.startDelegate = null;
		this.data = null;
	}

	// Token: 0x060000A9 RID: 169
	public abstract bool Start(GameObject sub, AnimParams parms);

	// Token: 0x060000AA RID: 170
	protected abstract void DoAnim();

	// Token: 0x060000AB RID: 171 RVA: 0x0001450C File Offset: 0x0001270C
	public virtual bool Step(float timeDelta)
	{
		if (this.paused)
		{
			return true;
		}
		if (this.wait > 0f)
		{
			this.wait -= timeDelta;
			if (this.wait >= 0f)
			{
				return true;
			}
			if (this.startDelegate != null)
			{
				this.startDelegate(this);
			}
			timeDelta -= timeDelta + this.wait;
		}
		this.timeElapsed += timeDelta * this.direction;
		if (this.timeElapsed >= this.interval || this.timeElapsed < 0f)
		{
			if (this.duration >= 0f)
			{
				this._end();
				return false;
			}
			if (this.pingPong)
			{
				if (this.timeElapsed >= this.interval)
				{
					this.direction = -1f;
				}
				else
				{
					if (this.repeatDelay)
					{
						this.wait = this.m_wait;
					}
					else if (this.startDelegate != null)
					{
						this.startDelegate(this);
					}
					this.direction = 1f;
				}
			}
			else
			{
				if (this.repeatDelay)
				{
					this.wait = this.m_wait;
				}
				else if (this.startDelegate != null)
				{
					this.startDelegate(this);
				}
				this.LoopReset();
				this.timeElapsed -= this.interval;
			}
		}
		this.DoAnim();
		return true;
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00005702 File Offset: 0x00003902
	public virtual void Stop()
	{
		EZAnimator.instance.StopAnimation(this);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00014694 File Offset: 0x00012894
	public void _stop()
	{
		this.running = false;
		if (this.completedDelegate != null)
		{
			global::EB.Action<EZAnimation> action = this.completedDelegate;
			this.completedDelegate = null;
			action(this);
		}
	}

	// Token: 0x060000AE RID: 174 RVA: 0x0000570F File Offset: 0x0000390F
	public void End()
	{
		EZAnimator.instance.StopAnimation(this, true);
	}

	// Token: 0x060000AF RID: 175 RVA: 0x0000571D File Offset: 0x0000391D
	public void _cancel()
	{
		this.running = false;
		this.Clear();
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x0000572C File Offset: 0x0000392C
	public virtual void _end()
	{
		this._stop();
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000055D5 File Offset: 0x000037D5
	protected virtual void LoopReset()
	{
	}

	// Token: 0x060000B2 RID: 178
	public abstract object GetSubject();

	// Token: 0x060000B3 RID: 179 RVA: 0x000146C8 File Offset: 0x000128C8
	protected void StartCommon()
	{
		this.wait = this.m_wait;
		if (this.wait == 0f && this.startDelegate != null)
		{
			this.startDelegate(this);
		}
		this.interval = Mathf.Abs(this.duration);
		this.direction = 1f;
		this.timeElapsed = 0f;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00005734 File Offset: 0x00003934
	public static float linear(float time, float start, float delta, float duration)
	{
		return delta * time / duration + start;
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x0000573D File Offset: 0x0000393D
	public static float quadraticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time + start;
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x0000574B File Offset: 0x0000394B
	public static float quadraticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		return -delta * time * (time - 2f) + start;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00014730 File Offset: 0x00012930
	public static float quadraticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < duration / 2f)
		{
			return delta / 2f * time * time + start;
		}
		time -= 1f;
		return -delta / 2f * (time * (time - 2f) - 1f) + start;
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00014788 File Offset: 0x00012988
	public static float quadraticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quadraticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quadraticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00005760 File Offset: 0x00003960
	public static float cubicIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time + start;
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00005770 File Offset: 0x00003970
	public static float cubicOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * (time * time * time + 1f) + start;
	}

	// Token: 0x060000BB RID: 187 RVA: 0x000147D8 File Offset: 0x000129D8
	public static float cubicInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time + start;
		}
		time -= 2f;
		return delta / 2f * (time * time * time + 2f) + start;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0001482C File Offset: 0x00012A2C
	public static float cubicOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.cubicOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.cubicIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000BD RID: 189 RVA: 0x0000578F File Offset: 0x0000398F
	public static float quarticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time * time + start;
	}

	// Token: 0x060000BE RID: 190 RVA: 0x000057A1 File Offset: 0x000039A1
	public static float quarticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return -delta * (time * time * time * time - 1f) + start;
	}

	// Token: 0x060000BF RID: 191 RVA: 0x0001487C File Offset: 0x00012A7C
	public static float quarticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time * time + start;
		}
		time -= 2f;
		return -delta / 2f * (time * time * time * time - 2f) + start;
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x000148D4 File Offset: 0x00012AD4
	public static float quarticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quarticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quarticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x000057C3 File Offset: 0x000039C3
	public static float quinticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time * time * time + start;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x000057D7 File Offset: 0x000039D7
	public static float quinticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * (time * time * time * time * time + 1f) + start;
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00014924 File Offset: 0x00012B24
	public static float quinticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time * time * time + start;
		}
		time -= 2f;
		return delta / 2f * (time * time * time * time * time + 2f) + start;
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00014980 File Offset: 0x00012B80
	public static float quinticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quinticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quinticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x000057FA File Offset: 0x000039FA
	public static float sinusIn(float time, float start, float delta, float duration)
	{
		return -delta * Mathf.Cos(time / duration * 1.57079637f) + delta + start;
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00005811 File Offset: 0x00003A11
	public static float sinusOut(float time, float start, float delta, float duration)
	{
		return delta * Mathf.Sin(time / duration * 1.57079637f) + start;
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00005825 File Offset: 0x00003A25
	public static float sinusInOut(float time, float start, float delta, float duration)
	{
		return -delta / 2f * (Mathf.Cos(3.14159274f * time / duration) - 1f) + start;
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x000149D0 File Offset: 0x00012BD0
	public static float sinusOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.sinusOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.sinusIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00005846 File Offset: 0x00003A46
	public static float expIn(float time, float start, float delta, float duration)
	{
		return delta * Mathf.Pow(2f, 10f * (time / duration - 1f)) + start;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00005865 File Offset: 0x00003A65
	public static float expOut(float time, float start, float delta, float duration)
	{
		return delta * (-Mathf.Pow(2f, -10f * time / duration) + 1f) + start;
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00014A20 File Offset: 0x00012C20
	public static float expInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * Mathf.Pow(2f, 10f * (time - 1f)) + start;
		}
		time -= 1f;
		return delta / 2f * (-Mathf.Pow(2f, -10f * time) + 2f) + start;
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00014A90 File Offset: 0x00012C90
	public static float expOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.expOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.expIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00005885 File Offset: 0x00003A85
	public static float circIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return -delta * (Mathf.Sqrt(1f - time * time) - 1f) + start;
	}

	// Token: 0x060000CE RID: 206 RVA: 0x000058A5 File Offset: 0x00003AA5
	public static float circOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * Mathf.Sqrt(1f - time * time) + start;
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00014AE0 File Offset: 0x00012CE0
	public static float circInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return -delta / 2f * (Mathf.Sqrt(1f - time * time) - 1f) + start;
		}
		time -= 2f;
		return delta / 2f * (Mathf.Sqrt(1f - time * time) + 1f) + start;
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00014B4C File Offset: 0x00012D4C
	public static float circOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.circOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.circIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00014B9C File Offset: 0x00012D9C
	public static float punch(float amplitude, float value)
	{
		if (value == 0f)
		{
			return 0f;
		}
		if (value == 1f)
		{
			return 0f;
		}
		float num = 0.3f;
		float num2 = num / 6.28318548f * Mathf.Asin(0f);
		return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num2) * 6.28318548f / num);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00014C14 File Offset: 0x00012E14
	public static float spring(float time, float start, float delta, float duration)
	{
		float num = time / duration;
		num = Mathf.Clamp01(num);
		num = (Mathf.Sin(num * 3.14159274f * (0.2f + 2.5f * num * num * num)) * Mathf.Pow(1f - num, 2.2f) + num) * (1f + 1.2f * (1f - num));
		return start + delta * num;
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x000058C7 File Offset: 0x00003AC7
	public static float elasticIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticIn(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00014C78 File Offset: 0x00012E78
	public static float elasticIn(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration) == 1f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.28318548f * Mathf.Asin(delta / amplitude);
		}
		return -(amplitude * Mathf.Pow(2f, 10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.28318548f / period)) + start;
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000058DE File Offset: 0x00003ADE
	public static float elasticOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticOut(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00014D18 File Offset: 0x00012F18
	public static float elasticOut(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration) == 1f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.28318548f * Mathf.Asin(delta / amplitude);
		}
		return amplitude * Mathf.Pow(2f, -10f * time) * Mathf.Sin((time * duration - num) * 6.28318548f / period) + delta + start;
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000058F5 File Offset: 0x00003AF5
	public static float elasticInOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticInOut(time, start, delta, duration, 0f, duration * 0.3f * 1.5f);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00014DB0 File Offset: 0x00012FB0
	public static float elasticInOut(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration / 2f) == 2f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.28318548f * Mathf.Asin(delta / amplitude);
		}
		if (time < 1f)
		{
			return -0.5f * (amplitude * Mathf.Pow(2f, 10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.28318548f / period)) + start;
		}
		return amplitude * Mathf.Pow(2f, -10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.28318548f / period) * 0.5f + delta + start;
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00005912 File Offset: 0x00003B12
	public static float elasticOutIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticOutIn(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00014EA4 File Offset: 0x000130A4
	public static float elasticOutIn(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.elasticOut(time * 2f, start, delta / 2f, duration, amplitude, period);
		}
		return EZAnimation.elasticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration, amplitude, period);
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00005929 File Offset: 0x00003B29
	public static float backIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.backIn(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00005939 File Offset: 0x00003B39
	public static float backIn(float time, float start, float delta, float duration, float overshootAmt)
	{
		return delta * (time /= duration) * time * ((overshootAmt + 1f) * time - overshootAmt) + start;
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00005955 File Offset: 0x00003B55
	public static float backOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.backOut(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00005965 File Offset: 0x00003B65
	public static float backOut(float time, float start, float delta, float duration, float overshootAmt)
	{
		return delta * ((time = time / duration - 1f) * time * ((overshootAmt + 1f) * time + overshootAmt) + 1f) + start;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x0000598D File Offset: 0x00003B8D
	public static float backInOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.backInOut(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00014EFC File Offset: 0x000130FC
	public static float backInOut(float time, float start, float delta, float duration, float overshootAmt)
	{
		if ((time /= duration / 2f) < 1f)
		{
			return delta / 2f * (time * time * (((overshootAmt *= 1.525f) + 1f) * time - overshootAmt)) + start;
		}
		return delta / 2f * ((time -= 2f) * time * (((overshootAmt *= 1.525f) + 1f) * time + overshootAmt) + 2f) + start;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x0000599D File Offset: 0x00003B9D
	public static float backOutIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.backOutIn(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00014F78 File Offset: 0x00013178
	public static float backOutIn(float time, float start, float delta, float duration, float overshootAmt)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.backOut(time * 2f, start, delta / 2f, duration, overshootAmt);
		}
		return EZAnimation.backIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration, overshootAmt);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x000059AD File Offset: 0x00003BAD
	public static float bounceIn(float time, float start, float delta, float duration)
	{
		return delta - EZAnimation.bounceOut(duration - time, 0f, delta, duration) + start;
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00014FCC File Offset: 0x000131CC
	public static float bounceOut(float time, float start, float delta, float duration)
	{
		if ((time /= duration) < 0.363636374f)
		{
			return delta * (7.5625f * time * time) + start;
		}
		if (time < 0.727272749f)
		{
			return delta * (7.5625f * (time -= 0.545454562f) * time + 0.75f) + start;
		}
		if (time < 0.909090936f)
		{
			return delta * (7.5625f * (time -= 0.8181818f) * time + 0.9375f) + start;
		}
		return delta * (7.5625f * (time -= 0.954545438f) * time + 0.984375f) + start;
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00015064 File Offset: 0x00013264
	public static float bounceInOut(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.bounceIn(time * 2f, 0f, delta, duration) * 0.5f + start;
		}
		return EZAnimation.bounceOut(time * 2f - duration, 0f, delta, duration) * 0.5f + delta * 0.5f + start;
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000150C0 File Offset: 0x000132C0
	public static float bounceOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.bounceOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.bounceIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00015110 File Offset: 0x00013310
	public static EZAnimation.Interpolator GetInterpolator(EZAnimation.EASING_TYPE type)
	{
		switch (type)
		{
		case EZAnimation.EASING_TYPE.Linear:
			return new EZAnimation.Interpolator(EZAnimation.linear);
		case EZAnimation.EASING_TYPE.BackIn:
			return new EZAnimation.Interpolator(EZAnimation.backIn);
		case EZAnimation.EASING_TYPE.BackOut:
			return new EZAnimation.Interpolator(EZAnimation.backOut);
		case EZAnimation.EASING_TYPE.BackInOut:
			return new EZAnimation.Interpolator(EZAnimation.backInOut);
		case EZAnimation.EASING_TYPE.BackOutIn:
			return new EZAnimation.Interpolator(EZAnimation.backOutIn);
		case EZAnimation.EASING_TYPE.BounceIn:
			return new EZAnimation.Interpolator(EZAnimation.bounceIn);
		case EZAnimation.EASING_TYPE.BounceOut:
			return new EZAnimation.Interpolator(EZAnimation.bounceOut);
		case EZAnimation.EASING_TYPE.BounceInOut:
			return new EZAnimation.Interpolator(EZAnimation.bounceInOut);
		case EZAnimation.EASING_TYPE.BounceOutIn:
			return new EZAnimation.Interpolator(EZAnimation.bounceOutIn);
		case EZAnimation.EASING_TYPE.CircularIn:
			return new EZAnimation.Interpolator(EZAnimation.circIn);
		case EZAnimation.EASING_TYPE.CircularOut:
			return new EZAnimation.Interpolator(EZAnimation.circOut);
		case EZAnimation.EASING_TYPE.CircularInOut:
			return new EZAnimation.Interpolator(EZAnimation.circInOut);
		case EZAnimation.EASING_TYPE.CircularOutIn:
			return new EZAnimation.Interpolator(EZAnimation.circOutIn);
		case EZAnimation.EASING_TYPE.CubicIn:
			return new EZAnimation.Interpolator(EZAnimation.cubicIn);
		case EZAnimation.EASING_TYPE.CubicOut:
			return new EZAnimation.Interpolator(EZAnimation.cubicOut);
		case EZAnimation.EASING_TYPE.CubicInOut:
			return new EZAnimation.Interpolator(EZAnimation.cubicInOut);
		case EZAnimation.EASING_TYPE.CubicOutIn:
			return new EZAnimation.Interpolator(EZAnimation.cubicOutIn);
		case EZAnimation.EASING_TYPE.ElasticIn:
			return new EZAnimation.Interpolator(EZAnimation.elasticIn);
		case EZAnimation.EASING_TYPE.ElasticOut:
			return new EZAnimation.Interpolator(EZAnimation.elasticOut);
		case EZAnimation.EASING_TYPE.ElasticInOut:
			return new EZAnimation.Interpolator(EZAnimation.elasticInOut);
		case EZAnimation.EASING_TYPE.ElasticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.elasticOutIn);
		case EZAnimation.EASING_TYPE.ExponentialIn:
			return new EZAnimation.Interpolator(EZAnimation.expIn);
		case EZAnimation.EASING_TYPE.ExponentialOut:
			return new EZAnimation.Interpolator(EZAnimation.expOut);
		case EZAnimation.EASING_TYPE.ExponentialInOut:
			return new EZAnimation.Interpolator(EZAnimation.expInOut);
		case EZAnimation.EASING_TYPE.ExponentialOutIn:
			return new EZAnimation.Interpolator(EZAnimation.expOutIn);
		case EZAnimation.EASING_TYPE.QuadraticIn:
			return new EZAnimation.Interpolator(EZAnimation.quadraticIn);
		case EZAnimation.EASING_TYPE.QuadraticOut:
			return new EZAnimation.Interpolator(EZAnimation.quadraticOut);
		case EZAnimation.EASING_TYPE.QuadraticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quadraticInOut);
		case EZAnimation.EASING_TYPE.QuadraticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quadraticOutIn);
		case EZAnimation.EASING_TYPE.QuarticIn:
			return new EZAnimation.Interpolator(EZAnimation.quarticIn);
		case EZAnimation.EASING_TYPE.QuarticOut:
			return new EZAnimation.Interpolator(EZAnimation.quarticOut);
		case EZAnimation.EASING_TYPE.QuarticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quarticInOut);
		case EZAnimation.EASING_TYPE.QuarticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quarticOutIn);
		case EZAnimation.EASING_TYPE.QuinticIn:
			return new EZAnimation.Interpolator(EZAnimation.quinticIn);
		case EZAnimation.EASING_TYPE.QuinticOut:
			return new EZAnimation.Interpolator(EZAnimation.quinticOut);
		case EZAnimation.EASING_TYPE.QuinticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quinticInOut);
		case EZAnimation.EASING_TYPE.QuinticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quinticOutIn);
		case EZAnimation.EASING_TYPE.SinusoidalIn:
			return new EZAnimation.Interpolator(EZAnimation.sinusIn);
		case EZAnimation.EASING_TYPE.SinusoidalOut:
			return new EZAnimation.Interpolator(EZAnimation.sinusOut);
		case EZAnimation.EASING_TYPE.SinusoidalInOut:
			return new EZAnimation.Interpolator(EZAnimation.sinusInOut);
		case EZAnimation.EASING_TYPE.SinusoidalOutIn:
			return new EZAnimation.Interpolator(EZAnimation.sinusOutIn);
		case EZAnimation.EASING_TYPE.Spring:
			return new EZAnimation.Interpolator(EZAnimation.spring);
		default:
			return new EZAnimation.Interpolator(EZAnimation.linear);
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060000E8 RID: 232 RVA: 0x000059C2 File Offset: 0x00003BC2
	// (set) Token: 0x060000E9 RID: 233 RVA: 0x000059CA File Offset: 0x00003BCA
	public EZAnimation prev
	{
		get
		{
			return this.m_prev;
		}
		set
		{
			this.m_prev = value;
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x060000EA RID: 234 RVA: 0x000059D3 File Offset: 0x00003BD3
	// (set) Token: 0x060000EB RID: 235 RVA: 0x000059DB File Offset: 0x00003BDB
	public EZAnimation next
	{
		get
		{
			return this.m_next;
		}
		set
		{
			this.m_next = value;
		}
	}

	// Token: 0x04000043 RID: 67
	public EZAnimation.ANIM_TYPE type;

	// Token: 0x04000044 RID: 68
	public bool pingPong = true;

	// Token: 0x04000045 RID: 69
	public bool repeatDelay;

	// Token: 0x04000046 RID: 70
	public bool restartOnRepeat;

	// Token: 0x04000047 RID: 71
	public bool running;

	// Token: 0x04000048 RID: 72
	public bool paused;

	// Token: 0x04000049 RID: 73
	protected object data;

	// Token: 0x0400004A RID: 74
	protected EZAnimation.ANIM_MODE m_mode;

	// Token: 0x0400004B RID: 75
	protected float direction = 1f;

	// Token: 0x0400004C RID: 76
	protected float timeElapsed;

	// Token: 0x0400004D RID: 77
	protected float wait;

	// Token: 0x0400004E RID: 78
	protected float m_wait;

	// Token: 0x0400004F RID: 79
	protected float duration;

	// Token: 0x04000050 RID: 80
	protected float interval;

	// Token: 0x04000051 RID: 81
	protected global::EB.Action<EZAnimation> completedDelegate;

	// Token: 0x04000052 RID: 82
	protected global::EB.Action<EZAnimation> startDelegate;

	// Token: 0x04000053 RID: 83
	protected EZAnimation.Interpolator interpolator;

	// Token: 0x04000054 RID: 84
	protected EZAnimation m_prev;

	// Token: 0x04000055 RID: 85
	protected EZAnimation m_next;

	// Token: 0x02000014 RID: 20
	public enum ANIM_TYPE
	{
		// Token: 0x04000057 RID: 87
		AnimClip,
		// Token: 0x04000058 RID: 88
		FadeSprite,
		// Token: 0x04000059 RID: 89
		FadeMaterial,
		// Token: 0x0400005A RID: 90
		FadeText,
		// Token: 0x0400005B RID: 91
		Translate,
		// Token: 0x0400005C RID: 92
		PunchPosition,
		// Token: 0x0400005D RID: 93
		Crash,
		// Token: 0x0400005E RID: 94
		SmoothCrash,
		// Token: 0x0400005F RID: 95
		Shake,
		// Token: 0x04000060 RID: 96
		Scale,
		// Token: 0x04000061 RID: 97
		PunchScale,
		// Token: 0x04000062 RID: 98
		Rotate,
		// Token: 0x04000063 RID: 99
		PunchRotation,
		// Token: 0x04000064 RID: 100
		ShakeRotation,
		// Token: 0x04000065 RID: 101
		CrashRotation,
		// Token: 0x04000066 RID: 102
		FadeAudio,
		// Token: 0x04000067 RID: 103
		TuneAudio
	}

	// Token: 0x02000015 RID: 21
	public enum ANIM_MODE
	{
		// Token: 0x04000069 RID: 105
		By,
		// Token: 0x0400006A RID: 106
		To,
		// Token: 0x0400006B RID: 107
		FromTo
	}

	// Token: 0x02000016 RID: 22
	public enum EASING_TYPE
	{
		// Token: 0x0400006D RID: 109
		Linear,
		// Token: 0x0400006E RID: 110
		BackIn,
		// Token: 0x0400006F RID: 111
		BackOut,
		// Token: 0x04000070 RID: 112
		BackInOut,
		// Token: 0x04000071 RID: 113
		BackOutIn,
		// Token: 0x04000072 RID: 114
		BounceIn,
		// Token: 0x04000073 RID: 115
		BounceOut,
		// Token: 0x04000074 RID: 116
		BounceInOut,
		// Token: 0x04000075 RID: 117
		BounceOutIn,
		// Token: 0x04000076 RID: 118
		CircularIn,
		// Token: 0x04000077 RID: 119
		CircularOut,
		// Token: 0x04000078 RID: 120
		CircularInOut,
		// Token: 0x04000079 RID: 121
		CircularOutIn,
		// Token: 0x0400007A RID: 122
		CubicIn,
		// Token: 0x0400007B RID: 123
		CubicOut,
		// Token: 0x0400007C RID: 124
		CubicInOut,
		// Token: 0x0400007D RID: 125
		CubicOutIn,
		// Token: 0x0400007E RID: 126
		ElasticIn,
		// Token: 0x0400007F RID: 127
		ElasticOut,
		// Token: 0x04000080 RID: 128
		ElasticInOut,
		// Token: 0x04000081 RID: 129
		ElasticOutIn,
		// Token: 0x04000082 RID: 130
		ExponentialIn,
		// Token: 0x04000083 RID: 131
		ExponentialOut,
		// Token: 0x04000084 RID: 132
		ExponentialInOut,
		// Token: 0x04000085 RID: 133
		ExponentialOutIn,
		// Token: 0x04000086 RID: 134
		QuadraticIn,
		// Token: 0x04000087 RID: 135
		QuadraticOut,
		// Token: 0x04000088 RID: 136
		QuadraticInOut,
		// Token: 0x04000089 RID: 137
		QuadraticOutIn,
		// Token: 0x0400008A RID: 138
		QuarticIn,
		// Token: 0x0400008B RID: 139
		QuarticOut,
		// Token: 0x0400008C RID: 140
		QuarticInOut,
		// Token: 0x0400008D RID: 141
		QuarticOutIn,
		// Token: 0x0400008E RID: 142
		QuinticIn,
		// Token: 0x0400008F RID: 143
		QuinticOut,
		// Token: 0x04000090 RID: 144
		QuinticInOut,
		// Token: 0x04000091 RID: 145
		QuinticOutIn,
		// Token: 0x04000092 RID: 146
		SinusoidalIn,
		// Token: 0x04000093 RID: 147
		SinusoidalOut,
		// Token: 0x04000094 RID: 148
		SinusoidalInOut,
		// Token: 0x04000095 RID: 149
		SinusoidalOutIn,
		// Token: 0x04000096 RID: 150
		Spring
	}

	// Token: 0x02000017 RID: 23
	// (Invoke) Token: 0x060000ED RID: 237
	public delegate float Interpolator(float time, float start, float delta, float duration);
}
