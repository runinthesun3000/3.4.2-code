using System;
using AnimationOrTween;
using EB;
using UnityEngine;

// Token: 0x020002A3 RID: 675
public abstract class UITweener : IgnoreTimeScale
{
	// Token: 0x1700024C RID: 588
	// (get) Token: 0x06001140 RID: 4416 RVA: 0x0004EC68 File Offset: 0x0004CE68
	public float amountPerDelta
	{
		get
		{
			if (this.mDuration != this.duration)
			{
				this.mDuration = this.duration;
				this.mAmountPerDelta = Mathf.Abs((this.duration <= 0f) ? 1000f : (1f / this.duration));
			}
			return this.mAmountPerDelta;
		}
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06001141 RID: 4417 RVA: 0x0001032B File Offset: 0x0000E52B
	public float tweenFactor
	{
		get
		{
			return this.mFactor;
		}
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x06001142 RID: 4418 RVA: 0x00010333 File Offset: 0x0000E533
	public Direction direction
	{
		get
		{
			return (this.mAmountPerDelta >= 0f) ? Direction.Forward : Direction.Reverse;
		}
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x0001034C File Offset: 0x0000E54C
	protected override void OnEnable()
	{
		base.OnEnable();
		this.mStartTime = global::UnityEngine.Time.realtimeSinceStartup + this.delay;
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x00010366 File Offset: 0x0000E566
	private void Start()
	{
		this.mStartTime = global::UnityEngine.Time.realtimeSinceStartup + this.delay;
		this.Update();
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x0004ECCC File Offset: 0x0004CECC
	private void Update()
	{
		float num = ((!this.ignoreTimeScale) ? global::UnityEngine.Time.deltaTime : base.UpdateRealTimeDelta());
		if (global::UnityEngine.Time.realtimeSinceStartup < this.mStartTime)
		{
			return;
		}
		this.mFactor += this.amountPerDelta * num;
		if (this.style == UITweener.Style.Loop)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor -= Mathf.Floor(this.mFactor);
			}
		}
		else if (this.style == UITweener.Style.PingPong)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor = 1f - (this.mFactor - Mathf.Floor(this.mFactor));
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
			else if (this.mFactor < 0f)
			{
				this.mFactor = -this.mFactor;
				this.mFactor -= Mathf.Floor(this.mFactor);
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
		}
		if (this.style == UITweener.Style.Once && (this.mFactor > 1f || this.mFactor < 0f))
		{
			this.mFactor = Mathf.Clamp01(this.mFactor);
			this.Sample(this.mFactor, true);
			if (this.onFinished != null)
			{
				this.onFinished(this);
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
			}
			if ((this.mFactor == 1f && this.mAmountPerDelta > 0f) || (this.mFactor == 0f && this.mAmountPerDelta < 0f))
			{
				base.enabled = false;
			}
		}
		else
		{
			this.Sample(this.mFactor, false);
		}
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x0004EED0 File Offset: 0x0004D0D0
	public void Sample(float factor, bool isFinished)
	{
		float num = Mathf.Clamp01(factor);
		if (this.method == UITweener.Method.EaseIn)
		{
			num = 1f - Mathf.Sin(1.57079637f * (1f - num));
			if (this.steeperCurves)
			{
				num *= num;
			}
		}
		else if (this.method == UITweener.Method.EaseOut)
		{
			num = Mathf.Sin(1.57079637f * num);
			if (this.steeperCurves)
			{
				num = 1f - num;
				num = 1f - num * num;
			}
		}
		else if (this.method == UITweener.Method.EaseInOut)
		{
			num -= Mathf.Sin(num * 6.28318548f) / 6.28318548f;
			if (this.steeperCurves)
			{
				num = num * 2f - 1f;
				float num2 = Mathf.Sign(num);
				num = 1f - Mathf.Abs(num);
				num = 1f - num * num;
				num = num2 * num * 0.5f + 0.5f;
			}
		}
		else if (this.method == UITweener.Method.BounceIn)
		{
			num = this.BounceLogic(num);
		}
		else if (this.method == UITweener.Method.BounceOut)
		{
			num = 1f - this.BounceLogic(1f - num);
		}
		this.OnUpdate((this.animationCurve == null) ? num : this.animationCurve.Evaluate(num), isFinished);
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x0004F024 File Offset: 0x0004D224
	private float BounceLogic(float val)
	{
		if (val < 0.363636f)
		{
			val = 7.5685f * val * val;
		}
		else if (val < 0.727272f)
		{
			val = 7.5625f * (val -= 0.545454f) * val + 0.75f;
		}
		else if (val < 0.90909f)
		{
			val = 7.5625f * (val -= 0.818181f) * val + 0.9375f;
		}
		else
		{
			val = 7.5625f * (val -= 0.9545454f) * val + 0.984375f;
		}
		return val;
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x00010380 File Offset: 0x0000E580
	public void Play(bool forward)
	{
		this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		if (!forward)
		{
			this.mAmountPerDelta = -this.mAmountPerDelta;
		}
		base.enabled = true;
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x000103AD File Offset: 0x0000E5AD
	public void Reset()
	{
		this.mFactor = ((this.mAmountPerDelta >= 0f) ? 0f : 1f);
		this.Sample(this.mFactor, false);
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x000103E1 File Offset: 0x0000E5E1
	public void Toggle()
	{
		if (this.mFactor > 0f)
		{
			this.mAmountPerDelta = -this.amountPerDelta;
		}
		else
		{
			this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		}
		base.enabled = true;
	}

	// Token: 0x0600114B RID: 4427
	protected abstract void OnUpdate(float factor, bool isFinished);

	// Token: 0x0600114C RID: 4428 RVA: 0x0004F0BC File Offset: 0x0004D2BC
	public static T Begin<T>(GameObject go, float duration) where T : UITweener
	{
		T t = go.GetComponent<T>();
		if (t == null)
		{
			t = go.AddComponent<T>();
		}
		t.duration = duration;
		t.mFactor = 0f;
		t.mAmountPerDelta = Mathf.Abs(t.mAmountPerDelta);
		t.style = UITweener.Style.Once;
		t.animationCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 0f, 1f),
			new Keyframe(1f, 1f, 1f, 0f)
		});
		t.eventReceiver = null;
		t.callWhenFinished = null;
		t.onFinished = null;
		t.enabled = true;
		return t;
	}

	// Token: 0x04000C0F RID: 3087
	public global::EB.Action<UITweener> onFinished;

	// Token: 0x04000C10 RID: 3088
	public UITweener.Method method;

	// Token: 0x04000C11 RID: 3089
	public UITweener.Style style;

	// Token: 0x04000C12 RID: 3090
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 1f),
		new Keyframe(1f, 1f, 1f, 0f)
	});

	// Token: 0x04000C13 RID: 3091
	public bool ignoreTimeScale = true;

	// Token: 0x04000C14 RID: 3092
	public float delay;

	// Token: 0x04000C15 RID: 3093
	public float duration = 1f;

	// Token: 0x04000C16 RID: 3094
	public bool steeperCurves;

	// Token: 0x04000C17 RID: 3095
	public int tweenGroup;

	// Token: 0x04000C18 RID: 3096
	public GameObject eventReceiver;

	// Token: 0x04000C19 RID: 3097
	public string callWhenFinished;

	// Token: 0x04000C1A RID: 3098
	private float mStartTime;

	// Token: 0x04000C1B RID: 3099
	private float mDuration;

	// Token: 0x04000C1C RID: 3100
	private float mAmountPerDelta = 1f;

	// Token: 0x04000C1D RID: 3101
	private float mFactor;

	// Token: 0x020002A4 RID: 676
	public enum Method
	{
		// Token: 0x04000C1F RID: 3103
		Linear,
		// Token: 0x04000C20 RID: 3104
		EaseIn,
		// Token: 0x04000C21 RID: 3105
		EaseOut,
		// Token: 0x04000C22 RID: 3106
		EaseInOut,
		// Token: 0x04000C23 RID: 3107
		BounceIn,
		// Token: 0x04000C24 RID: 3108
		BounceOut
	}

	// Token: 0x020002A5 RID: 677
	public enum Style
	{
		// Token: 0x04000C26 RID: 3110
		Once,
		// Token: 0x04000C27 RID: 3111
		Loop,
		// Token: 0x04000C28 RID: 3112
		PingPong
	}
}
