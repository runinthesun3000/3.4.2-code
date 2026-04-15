using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200033E RID: 830
public class PreResultsUI : MonoBehaviour
{
	// Token: 0x060015BB RID: 5563 RVA: 0x0000F33D File Offset: 0x0000D53D
	private void Awake()
	{
		NGUITools.SetActive(this._stampObj, false);
		this._timeScaleOverride = 0f;
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x0008F49C File Offset: 0x0008D69C
	private void Start()
	{
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this.SetupMessage();
		this._raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		this.ToggleLabels();
		this._toPlay = this._win;
		this._toPlayMusic = this._winMusic;
		if (!RaceManager.Instance.HasPlayerWon())
		{
			this.LColorBox0.gameObject.SetActive(false);
			this.LGrayBox0.gameObject.SetActive(false);
			this.LGrayBox1.gameObject.SetActive(false);
			this.RColorBox0.gameObject.SetActive(false);
			this.RColorBox1.gameObject.SetActive(false);
			this.RGrayBox0.gameObject.SetActive(false);
		}
		else
		{
			this.OrigPos = new Vector3[this.Boxes.Length];
			int num = 0;
			foreach (GameObject gameObject in this.Boxes)
			{
				this.OrigPos[num] = gameObject.transform.localPosition;
				if (gameObject.name.StartsWith("L"))
				{
					gameObject.transform.localPosition = new Vector3(-300f, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
				}
				else
				{
					gameObject.transform.localPosition = new Vector3(300f, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
				}
				num++;
			}
			base.StartCoroutine("AnimateBoxes");
		}
		if (this._raceType == RaceDB.RACE_TYPE.DRAG)
		{
			this._resultsUIToOpen = ResultsUI.ResultType.DRAG;
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_WIN";
			}
			else
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_LOSE";
				this._colorBG.color = this._failColor;
				this._dragDriftMessageLbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.DRIFT || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._resultsUIToOpen = ((!this._raceType.Equals(RaceDB.RACE_TYPE.DRIFT)) ? ResultsUI.ResultType.DRIFT_LAP : ResultsUI.ResultType.DRIFT);
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_WIN";
			}
			else
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_LOSE";
				this._colorBG.color = this._failColor;
				this._dragDriftMessageLbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.HEIST)
		{
			this._resultsUIToOpen = ResultsUI.ResultType.HEIST;
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_HEIST_WIN";
			}
			else
			{
				this._dragDriftMessageLbl.text = "ID_UI_PRERESULT_HEIST_LOSE";
				this._colorBG.color = this._failColor;
				this._dragDriftMessageLbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE || this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				this._resultsUIToOpen = ResultsUI.ResultType.WAREHOUSE;
			}
			else
			{
				this._resultsUIToOpen = ResultsUI.ResultType.LAP;
			}
			this._targetTimelbl.text = "ID_UI_PRERESULT_WH_TT";
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_WIN";
			}
			else
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_LOSE";
				this._colorBG.color = this._failColor;
				this._WHlbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "camera_flash_sprite");
			objectExactMatch.SetActive(true);
			AnimatedAlpha animatedAlpha = objectExactMatch.AddComponent<AnimatedAlpha>();
			animatedAlpha._fromAlpha = 1f;
			animatedAlpha._toAlpha = 0f;
			animatedAlpha._duration = 0.0025f;
			animatedAlpha._startDelay = 0f;
			animatedAlpha.enabled = true;
			this._resultsUIToOpen = ResultsUI.ResultType.SPEED_TRAP;
			this._targetTimelbl.text = "ID_UI_PRERESULT_ST_TT";
			if (RaceManager.Instance.HasPlayerWon())
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_WIN";
			}
			else
			{
				this._WHlbl.text = "ID_UI_PRERESULT_WH_LOSE";
				this._colorBG.color = this._failColor;
				this._WHlbl.color = this._failColor;
				this._stripeBG.color = this._failColor;
				this._topBlur.color = this._failColor;
				this._bottomBlur.color = this._failColor;
				this._dropShadow.color = this._failColor;
				this._toPlay = this._lose;
				this._toPlayMusic = this._loseMusic;
			}
		}
		base.StartCoroutine("AnimateFeedbackLbl");
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x0008FB28 File Offset: 0x0008DD28
	private void ToggleLabels()
	{
		if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE || this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this._dragDriftMessageLbl.gameObject.SetActive(false);
			this._targetTimelbl.gameObject.SetActive(true);
			this._WHlbl.gameObject.SetActive(true);
		}
		else
		{
			this._dragDriftMessageLbl.gameObject.SetActive(true);
			this._targetTimelbl.gameObject.SetActive(false);
			this._WHlbl.gameObject.SetActive(false);
		}
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x0008FBC4 File Offset: 0x0008DDC4
	private void AnimateLetterBox(GameObject letterBoxObj, Vector3 slideDirection)
	{
		Vector3 localPosition = letterBoxObj.transform.localPosition;
		Vector3 vector = localPosition + slideDirection * letterBoxObj.transform.localScale.y * -1f;
		AnimatePosition.DoRT(letterBoxObj, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._letterBoxSlideDuration * this.TimeScale, this._letterBoxSlideDelay * this.TimeScale, null, null);
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x0008FC3C File Offset: 0x0008DE3C
	private void SetupMessage()
	{
		this._animateScale1OrigScale = this._animateScale1.transform.localScale;
		this._animateScale2OrigScale = this._animateScale2.transform.localScale;
		this._animateScale1.transform.localScale = new Vector3(this._animateScale1.transform.localScale.x, 0f, 1f);
		this._animateScale2.transform.localScale = new Vector3(this._animateScale2.transform.localScale.x, 0f, 1f);
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x0008FCE4 File Offset: 0x0008DEE4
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
		this.GlowObject(this._WHlbl.gameObject);
		yield break;
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x0008FD00 File Offset: 0x0008DF00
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

	// Token: 0x060015C2 RID: 5570 RVA: 0x0008FE90 File Offset: 0x0008E090
	private IEnumerator DoGlowAnimation()
	{
		global::UnityEngine.Debug.Log("DoGlowAnimation");
		Color colEnd = this._outerFlare1.renderer.material.GetColor("_Color");
		Color colStart = new Color(colEnd.r, colEnd.g, colEnd.b, 0f);
		global::UnityEngine.Debug.Log("Setting glow colors to " + colStart.ToString());
		this._outerFlare1.renderer.material.SetColor("_Color", colStart);
		this._outerFlare2.renderer.material.SetColor("_Color", colStart);
		if (RaceManager.Instance.HasPlayerWon())
		{
			this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
			this._waitTimeDuration = this._glowTranslationDelay;
			while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
			{
				yield return new WaitForEndOfFrame();
			}
			AnimatePosition.DoRT(this._outerFlare1, EZAnimation.ANIM_MODE.By, Vector3.left * 1500f, new EZAnimation.Interpolator(EZAnimation.linear), this._glowTranslationDuration * this.TimeScale, this._glowTranslationDelay * this.TimeScale - 0.75f, null, null);
			AnimatePosition.DoRT(this._outerFlare2, EZAnimation.ANIM_MODE.By, Vector3.right * 1500f, new EZAnimation.Interpolator(EZAnimation.linear), this._glowTranslationDuration * this.TimeScale, this._glowTranslationDelay * this.TimeScale - 0.75f, null, null);
			float halfDuration = this._glowTranslationDuration * this.TimeScale / 2f;
			FadeRenderer.Do(this._outerFlare1, colStart, colEnd, halfDuration - 0.5f, this._glowTranslationDelay * this.TimeScale - 0.5f, true);
			FadeRenderer.Do(this._outerFlare2, colStart, colEnd, halfDuration - 0.5f, this._glowTranslationDelay * this.TimeScale - 0.5f, true);
			this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
			this._waitTimeDuration = this._glowTranslationDuration;
			while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
			{
				yield return new WaitForEndOfFrame();
			}
			FadeRenderer.Do(this._outerFlare1, colEnd, colStart, halfDuration - 0.3f, 0f, true);
			FadeRenderer.Do(this._outerFlare2, colEnd, colStart, halfDuration - 0.3f, 0f, true);
		}
		yield break;
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x0008FEAC File Offset: 0x0008E0AC
	private IEnumerator AnimateFeedbackLbl()
	{
		global::EB.Debug.Log("TIME TO AnimateFeedbackLbl UI: " + global::UnityEngine.Time.time, new object[0]);
		if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			yield return new WaitForSeconds(0.05f);
		}
		this._audioEmitter.Play(this._toPlay);
		this._audioEmitter.Play(this._toPlayMusic);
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
		base.StartCoroutine("DoGlowAnimation");
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 2f;
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = true;
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 7f;
		base.StartCoroutine("AnimateBoxesOut");
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration)
		{
			yield return new WaitForEndOfFrame();
		}
		this._canSkip = false;
		base.StartCoroutine("AnimateOut");
		yield break;
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x0008FEC8 File Offset: 0x0008E0C8
	private IEnumerator AnimateBoxes()
	{
		yield return new WaitForEndOfFrame();
		int i = 0;
		foreach (GameObject box in this.Boxes)
		{
			AnimatePosition.Do(box, EZAnimation.ANIM_MODE.FromTo, this.OrigPos[i], new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.5f, global::UnityEngine.Random.Range(2f, 2.75f), null, null);
			i++;
		}
		yield return new WaitForSeconds(3.15f);
		float LmovementDifference = -0.1f;
		float LOrigDifference = LmovementDifference;
		float RmovementDifference = 0.1f;
		float ROrigDifference = RmovementDifference;
		for (;;)
		{
			foreach (GameObject box2 in this.Boxes)
			{
				if (box2.name.StartsWith("L"))
				{
					RmovementDifference = ROrigDifference;
					box2.transform.localPosition += new Vector3(LmovementDifference, 0f, 0f);
					LmovementDifference += LmovementDifference / 4f;
				}
				else
				{
					LmovementDifference = LOrigDifference;
					box2.transform.localPosition += new Vector3(RmovementDifference, 0f, 0f);
					RmovementDifference += RmovementDifference / 4f;
				}
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x0008FEE4 File Offset: 0x0008E0E4
	private IEnumerator AnimateBoxesOut()
	{
		while (global::UnityEngine.Time.realtimeSinceStartup < this._waitStartTime + this._waitTimeDuration - 0.5f)
		{
			yield return new WaitForEndOfFrame();
		}
		foreach (GameObject box in this.Boxes)
		{
			UISlicedSprite sp = Util.FindComponent<UISlicedSprite>(box);
			float alpha = sp.color.a;
			AnimatedAlpha aa = box.AddComponent<AnimatedAlpha>();
			aa._fromAlpha = alpha;
			aa._toAlpha = 0f;
			aa._duration = 0.5f;
			aa._startDelay = 0f;
			aa.enabled = true;
		}
		yield break;
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x0008FF00 File Offset: 0x0008E100
	private IEnumerator AnimateOut()
	{
		float timeMultiplier = this.TimeScale;
		AnimateScale.DoRT(this._animateScale1, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale1.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0f, null, null);
		AnimateScale.DoRT(this._animateScale2, EZAnimation.ANIM_MODE.To, new Vector3(this._animateScale2.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.1f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._stampObj, EZAnimation.ANIM_MODE.To, new Vector3(this._stampObj.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f * timeMultiplier, 0.2f * timeMultiplier, null, null);
		AnimateScale.DoRT(this._greyBG.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._greyBG.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f * timeMultiplier, 0f, null, null);
		this._waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._waitTimeDuration = 0.4f;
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
		global::UnityEngine.Debug.Log("TIME TO BRING IN RESULTS UI: " + global::UnityEngine.Time.time);
		this.OpenResultsUI();
		yield break;
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x0008FF1C File Offset: 0x0008E11C
	private void OpenResultsUI()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("ResultsUI", false);
		gameObject.GetComponent<ResultsUI>().SetParameters(this._resultsUIToOpen);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOpenResultsUI", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x0000F356 File Offset: 0x0000D556
	private void OpenResultsUIImmediate()
	{
		if (!ScreenManager.Instance.IsScreenOpen("ResultsUI"))
		{
			base.StopAllCoroutines();
			this._resultsUIFromSequence = true;
			this.OpenResultsUI();
		}
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x0000F37F File Offset: 0x0000D57F
	private void SetTimeScaleOverride(float timeScale)
	{
		this._timeScaleOverride = timeScale;
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x0008FF68 File Offset: 0x0008E168
	private void Update()
	{
		if ((Input.touchCount > 0 || Input.GetMouseButtonDown(0)) && this._canSkip && !this._resultsUIFromSequence && ScreenManager.Instance.GetScreen("PauseUI") == null)
		{
			base.StopCoroutine("AnimateFeedbackLbl");
			base.StopCoroutine("DoStamp");
			base.StopCoroutine("DoGlowAnimation");
			base.StopCoroutine("AnimateBoxes");
			this._canSkip = false;
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x060015CB RID: 5579 RVA: 0x0000F388 File Offset: 0x0000D588
	private float TimeScale
	{
		get
		{
			return (this._timeScaleOverride == 0f) ? global::UnityEngine.Time.timeScale : this._timeScaleOverride;
		}
	}

	// Token: 0x0400172D RID: 5933
	public UILabel _dragDriftMessageLbl;

	// Token: 0x0400172E RID: 5934
	public UILabel _targetTimelbl;

	// Token: 0x0400172F RID: 5935
	public UILabel _WHlbl;

	// Token: 0x04001730 RID: 5936
	public UISprite _greyBG;

	// Token: 0x04001731 RID: 5937
	public UISprite _colorBG;

	// Token: 0x04001732 RID: 5938
	public UISprite _stripeBG;

	// Token: 0x04001733 RID: 5939
	public GameObject _discBG;

	// Token: 0x04001734 RID: 5940
	private Vector3 _animateScale1OrigScale;

	// Token: 0x04001735 RID: 5941
	private Vector3 _animateScale2OrigScale;

	// Token: 0x04001736 RID: 5942
	private Vector3 _messageLblOrigScale;

	// Token: 0x04001737 RID: 5943
	private Vector3 _greyBGOrigScale;

	// Token: 0x04001738 RID: 5944
	private RaceDB.RACE_TYPE _raceType;

	// Token: 0x04001739 RID: 5945
	private ResultsUI.ResultType _resultsUIToOpen;

	// Token: 0x0400173A RID: 5946
	private bool _canSkip;

	// Token: 0x0400173B RID: 5947
	public AudioEvent _win;

	// Token: 0x0400173C RID: 5948
	public AudioEvent _lose;

	// Token: 0x0400173D RID: 5949
	public AudioEvent _winMusic;

	// Token: 0x0400173E RID: 5950
	public AudioEvent _loseMusic;

	// Token: 0x0400173F RID: 5951
	private AudioEvent _toPlay;

	// Token: 0x04001740 RID: 5952
	private AudioEvent _toPlayMusic;

	// Token: 0x04001741 RID: 5953
	private AudioEmitter _audioEmitter;

	// Token: 0x04001742 RID: 5954
	private bool _resultsUIFromSequence;

	// Token: 0x04001743 RID: 5955
	public float _letterBoxSlideDuration = 2f;

	// Token: 0x04001744 RID: 5956
	public float _letterBoxSlideDelay;

	// Token: 0x04001745 RID: 5957
	public GameObject _animateScale1;

	// Token: 0x04001746 RID: 5958
	public GameObject _animateScale2;

	// Token: 0x04001747 RID: 5959
	public GameObject _stampObj;

	// Token: 0x04001748 RID: 5960
	public float _animateScale1Delay = 2f;

	// Token: 0x04001749 RID: 5961
	public float _animateScale1Duration = 0.5f;

	// Token: 0x0400174A RID: 5962
	public float _animateScale2Delay = 2.2f;

	// Token: 0x0400174B RID: 5963
	public float _animateScale2Duration = 0.5f;

	// Token: 0x0400174C RID: 5964
	public float _stampDelay = 2f;

	// Token: 0x0400174D RID: 5965
	public float _flameDelay = 4f;

	// Token: 0x0400174E RID: 5966
	public float _flameDuration = 0.5f;

	// Token: 0x0400174F RID: 5967
	public float _glowTranslationDelay = 3f;

	// Token: 0x04001750 RID: 5968
	public float _glowTranslationDuration = 1f;

	// Token: 0x04001751 RID: 5969
	public GameObject _outerFlare1;

	// Token: 0x04001752 RID: 5970
	public GameObject _outerFlare2;

	// Token: 0x04001753 RID: 5971
	public Color _failColor = Color.red;

	// Token: 0x04001754 RID: 5972
	public UISprite RColorBox0;

	// Token: 0x04001755 RID: 5973
	public UISprite RColorBox1;

	// Token: 0x04001756 RID: 5974
	public UISprite RGrayBox0;

	// Token: 0x04001757 RID: 5975
	public UISprite LColorBox0;

	// Token: 0x04001758 RID: 5976
	public UISprite LGrayBox0;

	// Token: 0x04001759 RID: 5977
	public UISprite LGrayBox1;

	// Token: 0x0400175A RID: 5978
	public UISlicedSprite _topBlur;

	// Token: 0x0400175B RID: 5979
	public UISlicedSprite _bottomBlur;

	// Token: 0x0400175C RID: 5980
	public UISlicedSprite _dropShadow;

	// Token: 0x0400175D RID: 5981
	public GameObject[] Boxes;

	// Token: 0x0400175E RID: 5982
	private Vector3[] OrigPos;

	// Token: 0x0400175F RID: 5983
	private float _timeScaleOverride;

	// Token: 0x04001760 RID: 5984
	private float _waitStartTime;

	// Token: 0x04001761 RID: 5985
	private float _waitTimeDuration;
}
