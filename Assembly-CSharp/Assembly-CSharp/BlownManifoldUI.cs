using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000273 RID: 627
public class BlownManifoldUI : MonoBehaviour
{
	// Token: 0x06000F9A RID: 3994 RVA: 0x0000BEEE File Offset: 0x0000A0EE
	private void Awake()
	{
		NGUITools.SetActive(this._stampObj, false);
		this._timeScaleOverride = 0f;
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00064FAC File Offset: 0x000631AC
	private void Start()
	{
		this.SetupMessage();
		this.ToggleLabels();
		this._dragDriftMessageLbl.text = "ID_UI_HUD_FEEDBACK_BLOWN_MANIFOLD";
		this._colorBG.color = this._failColor;
		this._dragDriftMessageLbl.color = this._failColor;
		this._stripeBG.color = this._failColor;
		this._topBlur.color = this._failColor;
		this._bottomBlur.color = this._failColor;
		this._dropShadow.color = this._failColor;
		base.StartCoroutine("AnimateFeedbackLbl");
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x0000BF07 File Offset: 0x0000A107
	private void ToggleLabels()
	{
		this._dragDriftMessageLbl.gameObject.SetActive(true);
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x00065048 File Offset: 0x00063248
	private void AnimateLetterBox(GameObject letterBoxObj, Vector3 slideDirection)
	{
		Vector3 localPosition = letterBoxObj.transform.localPosition;
		Vector3 vector = localPosition + slideDirection * letterBoxObj.transform.localScale.y * -1f;
		AnimatePosition.DoRT(letterBoxObj, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._letterBoxSlideDuration * this.TimeScale, this._letterBoxSlideDelay * this.TimeScale, null, null);
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x000650C0 File Offset: 0x000632C0
	private void SetupMessage()
	{
		this._animateScale1OrigScale = this._animateScale1.transform.localScale;
		this._animateScale2OrigScale = this._animateScale2.transform.localScale;
		this._animateScale1.transform.localScale = new Vector3(this._animateScale1.transform.localScale.x, 0f, 1f);
		this._animateScale2.transform.localScale = new Vector3(this._animateScale2.transform.localScale.x, 0f, 1f);
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x00065168 File Offset: 0x00063368
	private IEnumerator DoStamp()
	{
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = this._stampDelay;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		NGUITools.SetActive(this._stampObj, true);
		StampAnimation stampAnim = this._stampObj.GetComponent<StampAnimation>();
		if (stampAnim != null)
		{
			stampAnim.Begin(this.TimeScale, false);
		}
		yield return new WaitForSeconds(this.TimeScale);
		this.GlowObject(this._dragDriftMessageLbl.gameObject);
		yield break;
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00065184 File Offset: 0x00063384
	private void GlowObject(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		float num = 0.4f;
		float num2 = 1f;
		float num3 = 1.5f;
		float num4 = 1f;
		float num5 = 0f;
		GameObject gameObject = global::UnityEngine.Object.Instantiate(obj) as GameObject;
		gameObject.name = obj.name + "GlowClone";
		gameObject.transform.parent = obj.transform.parent;
		gameObject.transform.localPosition = obj.transform.localPosition;
		gameObject.transform.localScale = obj.transform.localScale;
		gameObject.transform.localRotation = obj.transform.localRotation;
		UITweener[] components = gameObject.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
		tweenScale.from = gameObject.transform.localScale * num2;
		tweenScale.to = gameObject.transform.localScale * num3;
		tweenScale.duration = num;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = num4;
		tweenAlpha.to = num5;
		tweenAlpha.duration = num;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x00065314 File Offset: 0x00063514
	private IEnumerator AnimateFeedbackLbl()
	{
		global::EB.Debug.Log("TIME TO AnimateFeedbackLbl UI: " + global::UnityEngine.Time.time, new object[0]);
		float timeMultiplier = this.TimeScale;
		GameObject letterBox = Util.GetObjectExactMatch(base.gameObject, "letterbox_up");
		this.AnimateLetterBox(letterBox, Vector3.down);
		letterBox = Util.GetObjectExactMatch(base.gameObject, "letterbox_down");
		this.AnimateLetterBox(letterBox, Vector3.up);
		if (RaceManager.Instance.FlipCarFail)
		{
			float timer = 0f;
			while (timer < 3f)
			{
				if (global::UnityEngine.Time.timeScale != 0f)
				{
					timer += global::UnityEngine.Time.deltaTime / global::UnityEngine.Time.timeScale;
				}
				else
				{
					timer += global::UnityEngine.Time.deltaTime;
				}
				yield return new WaitForEndOfFrame();
			}
		}
		base.StartCoroutine("DoStamp");
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, this._animateScale1OrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), this._animateScale1Duration * timeMultiplier, this._animateScale1Delay, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, this._animateScale2OrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), this._animateScale2Duration * timeMultiplier, this._animateScale2Delay, null, null);
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 2f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = true;
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 7f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = false;
		base.StartCoroutine("AnimateOut");
		yield break;
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x00065330 File Offset: 0x00063530
	private IEnumerator AnimateOut()
	{
		float timeMultiplier = this.TimeScale;
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale1.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0f, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale2.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.1f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._stampObj, EZAnimation.ANIM_MODE.To, new Vector3(this._stampObj.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.2f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._greyBG.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._greyBG.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f * timeMultiplier, 0f, null, null);
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 0.4f;
		global::EB.Sequence.Component.Activate(base.gameObject, "OnBlowManifoldFinished", typeof(SequenceEvent_GameEvent));
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 1f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x0000BF1A File Offset: 0x0000A11A
	private void SetTimeScaleOverride(float timeScale)
	{
		this._timeScaleOverride = timeScale;
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x0006534C File Offset: 0x0006354C
	private void Update()
	{
		if ((Input.touchCount > 0 || Input.GetMouseButtonDown(0)) && this._canSkip && ScreenManager.Instance.GetScreen("PauseUI") == null)
		{
			base.StopCoroutine("AnimateFeedbackLbl");
			base.StopCoroutine("DoStamp");
			base.StopCoroutine("DoGlowAnimation");
			base.StopCoroutine("AnimateBoxes");
			this._canSkip = false;
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0000BF23 File Offset: 0x0000A123
	private float TimeScale
	{
		get
		{
			return (this._timeScaleOverride == 0f) ? global::UnityEngine.Time.timeScale : this._timeScaleOverride;
		}
	}

	// Token: 0x040010BC RID: 4284
	public UILabel _dragDriftMessageLbl;

	// Token: 0x040010BD RID: 4285
	public UISprite _greyBG;

	// Token: 0x040010BE RID: 4286
	public UISprite _colorBG;

	// Token: 0x040010BF RID: 4287
	public UISprite _stripeBG;

	// Token: 0x040010C0 RID: 4288
	public GameObject _discBG;

	// Token: 0x040010C1 RID: 4289
	private Vector3 _animateScale1OrigScale;

	// Token: 0x040010C2 RID: 4290
	private Vector3 _animateScale2OrigScale;

	// Token: 0x040010C3 RID: 4291
	private Vector3 _messageLblOrigScale;

	// Token: 0x040010C4 RID: 4292
	private Vector3 _greyBGOrigScale;

	// Token: 0x040010C5 RID: 4293
	private bool _canSkip;

	// Token: 0x040010C6 RID: 4294
	public float _letterBoxSlideDuration = 2f;

	// Token: 0x040010C7 RID: 4295
	public float _letterBoxSlideDelay;

	// Token: 0x040010C8 RID: 4296
	public GameObject _animateScale1;

	// Token: 0x040010C9 RID: 4297
	public GameObject _animateScale2;

	// Token: 0x040010CA RID: 4298
	public GameObject _stampObj;

	// Token: 0x040010CB RID: 4299
	public float _animateScale1Delay = 2f;

	// Token: 0x040010CC RID: 4300
	public float _animateScale1Duration = 0.5f;

	// Token: 0x040010CD RID: 4301
	public float _animateScale2Delay = 2.2f;

	// Token: 0x040010CE RID: 4302
	public float _animateScale2Duration = 0.5f;

	// Token: 0x040010CF RID: 4303
	public float _stampDelay = 2f;

	// Token: 0x040010D0 RID: 4304
	public float _flameDelay = 4f;

	// Token: 0x040010D1 RID: 4305
	public float _flameDuration = 0.5f;

	// Token: 0x040010D2 RID: 4306
	public float _glowTranslationDelay = 3f;

	// Token: 0x040010D3 RID: 4307
	public float _glowTranslationDuration = 1f;

	// Token: 0x040010D4 RID: 4308
	public Color _failColor = Color.red;

	// Token: 0x040010D5 RID: 4309
	public UISlicedSprite _topBlur;

	// Token: 0x040010D6 RID: 4310
	public UISlicedSprite _bottomBlur;

	// Token: 0x040010D7 RID: 4311
	public UISlicedSprite _dropShadow;

	// Token: 0x040010D8 RID: 4312
	private float _timeScaleOverride;

	// Token: 0x040010D9 RID: 4313
	private float _waitStartTime;

	// Token: 0x040010DA RID: 4314
	private float _waitTimeDuration;
}
