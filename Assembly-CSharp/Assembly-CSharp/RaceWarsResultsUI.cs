using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200032C RID: 812
public class RaceWarsResultsUI : ResultsUI
{
	// Token: 0x17000363 RID: 867
	// (get) Token: 0x06001533 RID: 5427 RVA: 0x0000EF1B File Offset: 0x0000D11B
	// (set) Token: 0x06001534 RID: 5428 RVA: 0x0000EF23 File Offset: 0x0000D123
	public global::EB.Action<RaceWarsResultsUI.RACEWARS_RESULT_ACTION> Callback
	{
		get
		{
			return this._callback;
		}
		set
		{
			this._callback = value;
		}
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x0008C8A8 File Offset: 0x0008AAA8
	private void Awake()
	{
		this._streakCap = Tuning.Instance.RaceWarsStreakCap;
		this._stepBeforeFinalStreak = Tuning.Instance.RaceWarsStepBeforeFinalStreak;
		this._smallStreakSteps = Tuning.Instance.RaceWarsSmallStreakStep;
		this._bigStreakSteps = Tuning.Instance.RaceWarsBigStreakStep;
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._streak = this._playerInfo.currentStreak;
		this._eventPoints = this._playerInfo.eventPoints;
		if (RaceWarsManager.Instance.CurrentOpponent != null)
		{
			this._eventPointsGained = RaceWarsManager.Instance.CurrentOpponent.eventPointScore;
		}
		else
		{
			this._eventPointsGained = 0;
		}
		if (this._streak > this._stepBeforeFinalStreak)
		{
			this._steps = this._smallStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreak");
		}
		else if (this._streak == this._stepBeforeFinalStreak)
		{
			this._steps = this._bigStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "StreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "FinalStreak");
		}
		else
		{
			this._steps = this._bigStreakSteps;
			this._streakProgressObj = Util.GetObjectExactMatch(base.gameObject, "StreakProgress");
			this._newStreakProgressObj = Util.GetObjectExactMatch(base.gameObject, "NormalStreak");
		}
		NGUITools.SetActive(this._streakProgressObj, true);
		this._streakProgress = Util.FindComponent<StreakProgress>(this._streakProgressObj);
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(this._steps, this.IndicatorPosition(this._streak), null, false, false, false);
		this._evPointsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "EvPointsVal_Label"));
		this._totalEvPointsLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "TotalEvPointsVal_Label"));
		this._currStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "StreakVal_Label"));
		this._gachaBoxTexture = Util.GetObjectExactMatch(this._streakProgressObj, "GachaBox").GetComponent<UITexture>();
		this._newGachaBoxTexture = Util.GetObjectExactMatch(this._newStreakProgressObj, "GachaBox").GetComponent<UITexture>();
		this._rewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignNextRewards");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x0008CB7C File Offset: 0x0008AD7C
	private int IndicatorPosition(int currentStreak)
	{
		int num = 0;
		if (currentStreak == 0)
		{
			num = 0;
		}
		else if (currentStreak % this._bigStreakSteps == 0)
		{
			num = 6;
		}
		else if (currentStreak < this._bigStreakSteps * 3)
		{
			num = currentStreak - (int)(Mathf.Floor((float)(currentStreak / this._steps)) * (float)this._steps);
		}
		else if (currentStreak > this._bigStreakSteps * 3)
		{
			num = currentStreak - this._bigStreakSteps * 3;
		}
		return num - 1;
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x0000EF2C File Offset: 0x0000D12C
	private void Start()
	{
		base.StartCoroutine(this.Begin());
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x0008CBF8 File Offset: 0x0008ADF8
	private IEnumerator Begin()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		while (RaceWarsManager.Instance.Reporting)
		{
			yield return null;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		if (RaceWarsManager.Instance.ErrorReporting)
		{
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				this.OnNextClicked();
			}));
			yield break;
		}
		this.CheckMilestones();
		this.SetMileStoneLabels(this._streakProgressObj, this._streak);
		if (this._reachedStreakMStone)
		{
			int previousIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.STREAK) - 1;
			this.SetRewards(this._rewardsHolder, RaceWarsManager.Instance.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.STREAK, previousIndex));
		}
		else
		{
			this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		}
		this.ToggleNextButton(false);
		GameObject ShareButton = Util.GetObjectExactMatch(base.gameObject, "Share_btn");
		NGUITools.SetActive(ShareButton, true);
		if (!Tuning.Instance.EnableFacebookPhotoShare)
		{
			ShareButton.collider.enabled = false;
			UIWidget[] uiWidgets = ShareButton.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget widget in uiWidgets)
			{
				widget.alpha = 0.2f;
			}
		}
		this._menuIsSkippable = true;
		MapManager.Class raceClass = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaID = this.GetGachaBoxTexture(this._streak);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaID, this, new global::EB.Action<Texture2D>(this.OnGachaBoxLoaded));
		this._timerObj = Util.GetObjectExactMatch(base.gameObject, "ChallengeTimer");
		if (this._streak % 3 == 0)
		{
			NGUITools.SetActive(this._timerObj, false);
		}
		base.StartCoroutine(this.DoAnimations());
		yield break;
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0008CC14 File Offset: 0x0008AE14
	private void CheckMilestones()
	{
		if (this._streak % Tuning.Instance.RaceWarsSmallStreakStep == 0 && this._streak != 0)
		{
			this._reachedStreakMStone = true;
			if (this._streak == Tuning.Instance.RaceWarsStreakCap || this._streak % Tuning.Instance.RaceWarsBigStreakStep == 0)
			{
				this._reachedGachaMStone = true;
			}
			else
			{
				this._reachedGachaMStone = false;
			}
		}
		else
		{
			this._reachedStreakMStone = false;
			this._reachedGachaMStone = false;
		}
		if (this._playerInfo.eventPoints >= this._playerInfo.nextPtsMStone)
		{
			this._reachedPointMStone = true;
		}
		else
		{
			this._reachedPointMStone = false;
		}
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x0000EF3B File Offset: 0x0000D13B
	private void OnGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaBoxTexture.mainTexture = texture;
			this._gachaBoxTexture.transform.localScale = new Vector3(212f, 212f, 1f);
		}
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x0000EF79 File Offset: 0x0000D179
	private void OnNewGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._newGachaBoxTexture.mainTexture = texture;
			this._newGachaBoxTexture.transform.localScale = new Vector3(212f, 212f, 1f);
		}
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x0008CCD4 File Offset: 0x0008AED4
	private void SetMileStoneLabels(GameObject streakObj, int currentStreak)
	{
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(streakObj, "MileStone1"));
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(streakObj, "MileStone2"));
		if (currentStreak > this._stepBeforeFinalStreak)
		{
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE_FINAL", new object[0]);
		}
		else if (currentStreak > this._bigStreakSteps * 2)
		{
			int stepBeforeFinalStreak = this._stepBeforeFinalStreak;
			int num = this._stepBeforeFinalStreak - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { stepBeforeFinalStreak });
		}
		else if (currentStreak > this._bigStreakSteps)
		{
			int num2 = this._bigStreakSteps * 2;
			int num3 = this._bigStreakSteps * 2 - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num3 });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num2 });
		}
		else
		{
			int bigStreakSteps = this._bigStreakSteps;
			int num4 = this._bigStreakSteps - 3;
			uilabel.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { num4 });
			uilabel2.text = Localizer.Format("ID_UI_RACEWARS_RESULTS_MILESTONE", new object[] { bigStreakSteps });
		}
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x0008CE44 File Offset: 0x0008B044
	private void SetRewards(GameObject rewardsHolder, List<RaceWarsManager.MileStoneReward> rewards)
	{
		if (rewards == null)
		{
			for (int i = 0; i < this._maxRewards; i++)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Label"));
				UISprite uisprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Icon"));
				UISprite uisprite2 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_BG"));
				UITexture uitexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Texture"));
				NGUITools.SetActive(uilabel.gameObject, false);
				NGUITools.SetActive(uisprite.gameObject, false);
				NGUITools.SetActive(uitexture.gameObject, false);
				if (uisprite2 != null)
				{
					NGUITools.SetActive(uisprite2.gameObject, false);
				}
			}
			return;
		}
		if (rewardsHolder != null)
		{
			for (int j = 0; j < this._maxRewards; j++)
			{
				UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Label"));
				UISprite uisprite3 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Icon"));
				UISprite uisprite4 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_BG"));
				UITexture uitexture2 = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Texture"));
				if (j < rewards.Count)
				{
					NGUITools.SetActive(uilabel2.gameObject, true);
					if (uisprite4 != null)
					{
						NGUITools.SetActive(uisprite4.gameObject, true);
					}
					uilabel2.text = rewards[j].quantity.ToString();
					if (rewards[j].type == 2 || rewards[j].type == 3 || rewards[j].type == 9)
					{
						NGUITools.SetActive(uisprite3.gameObject, false);
						NGUITools.SetActive(uitexture2.gameObject, true);
						RewardTextureHelper rewardTextureHelper = Util.FindComponent<RewardTextureHelper>(uitexture2.gameObject);
						rewardTextureHelper.LoadTexture(rewards[j].GetRewardIconName());
						uitexture2.transform.localScale = rewards[j].GetImgScale();
					}
					else if (rewards[j].type == 8 || rewards[j].type == 7)
					{
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.atlas = this._inGameAtlas;
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
					else
					{
						uisprite3.atlas = this._screenAtlas;
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
				}
				else
				{
					NGUITools.SetActive(uilabel2.gameObject, false);
					NGUITools.SetActive(uisprite3.gameObject, false);
					NGUITools.SetActive(uitexture2.gameObject, false);
					if (uisprite4 != null)
					{
						NGUITools.SetActive(uisprite4.gameObject, false);
					}
				}
			}
		}
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x0000EFB7 File Offset: 0x0000D1B7
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
		{
			this.FinishInitalAnimations();
		}
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x0008D1E8 File Offset: 0x0008B3E8
	private IEnumerator DoAnimations()
	{
		float delay = 0f;
		this._streakProgress.AnimatePrevBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), this._animationDuration, 0f, !this.LostRaceWarsChallenge());
		delay += this._animationDuration;
		this._streakProgress.AnimateCurrentArrow(this._animationDuration, delay);
		delay += this._animationDuration;
		this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), this._animationDuration, delay);
		delay += this._animationDuration;
		this.AnimateCurrentEP();
		delay += this._animationDuration;
		this.AnimateTotalEP();
		delay += this._animationDuration;
		this.AnimateStreak();
		delay += this._animationDuration;
		this._animationStarted = true;
		yield return new WaitForSeconds(delay);
		this.FinishInitalAnimations();
		yield break;
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x0008D204 File Offset: 0x0008B404
	private void AnimateCurrentEP()
	{
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._evPointsLabel, (float)this._eventPointsGained, 0f, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._evPointsLabel);
		});
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x0008D258 File Offset: 0x0008B458
	private void AnimateTotalEP()
	{
		int num = this._playerInfo.eventPoints - this._eventPointsGained;
		global::UnityEngine.Debug.Log(num);
		int num2 = this._playerInfo.eventPoints;
		global::UnityEngine.Debug.Log(num2);
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._totalEvPointsLabel, (float)num, (float)num2, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._totalEvPointsLabel);
		});
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x0008D2E8 File Offset: 0x0008B4E8
	private void AnimateStreak()
	{
		int num = this._playerInfo.currentStreak;
		int num2 = num - 1;
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._currStreakLabel, (float)num2, (float)num, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._currStreakLabel);
		});
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x0008D344 File Offset: 0x0008B544
	private IEnumerator AnimateNewStreak()
	{
		GameObject frameHolder = Util.GetObjectExactMatch(base.gameObject, "FrameHolder");
		Animation frameAnimation = Util.FindComponent<Animation>(frameHolder);
		if (frameAnimation != null)
		{
			frameAnimation.Play();
		}
		while (frameAnimation.isPlaying)
		{
			yield return null;
		}
		NGUITools.SetActive(this._newStreakProgressObj, true);
		this.SetMileStoneLabels(this._newStreakProgressObj, this._streak + 1);
		MapManager.Class raceClass = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaID = this.GetGachaBoxTexture(this._streak + 1);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaID, this, new global::EB.Action<Texture2D>(this.OnNewGachaBoxLoaded));
		base.StartCoroutine(this.SlideInOutAnimation(this._newStreakProgressObj, this._animationDuration, this._newStreakProgressObj.transform.localPosition, this._newStreakProgressObj.transform.localPosition - new Vector3(1000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration * 1.25f);
		GameObject bottomBox = this._rewardsHolder.transform.parent.gameObject;
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		base.StartCoroutine(this.SlideInOutAnimation(this._newStreakProgressObj, this._animationDuration, this._newStreakProgressObj.transform.localPosition, this._newStreakProgressObj.transform.localPosition - new Vector3(1000f, 0f, 0f)));
		base.StartCoroutine(this.SlideInOutAnimation(this._streakProgressObj, this._animationDuration * 2f, this._streakProgressObj.transform.localPosition, this._streakProgressObj.transform.localPosition - new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		frameAnimation["RaceWarsResultFrameAnim"].wrapMode = WrapMode.Default;
		frameAnimation["RaceWarsResultFrameAnim"].speed = -1f;
		frameAnimation.Play("RaceWarsResultFrameAnim");
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, new Vector3(0f, base.transform.localPosition.y, 0f)));
		while (frameAnimation.isPlaying)
		{
			yield return null;
		}
		this.ToggleNextButton(true);
		yield break;
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x0008D360 File Offset: 0x0008B560
	private IEnumerator ReopenScreen()
	{
		global::UnityEngine.Debug.Log("Reopening");
		Vector3 endPoint = new Vector3(0f, base.transform.localPosition.y, base.transform.localPosition.z);
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, base.transform.localPosition, endPoint));
		yield return new WaitForSeconds(this._animationDuration);
		if (this._streak % Tuning.Instance.RaceWarsBigStreakStep == 0 && this._streak != 0)
		{
			base.StartCoroutine(this.AnimateNewStreak());
		}
		else if (this._streak % Tuning.Instance.RaceWarsSmallStreakStep == 0 && this._streak != Tuning.Instance.RaceWarsStreakCap)
		{
			base.StartCoroutine(this.AnimateNewRewardSet());
		}
		else
		{
			this.ToggleNextButton(true);
		}
		yield break;
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x0008D37C File Offset: 0x0008B57C
	private IEnumerator AnimateNewRewardSet()
	{
		GameObject bottomBox = this._rewardsHolder.transform.parent.gameObject;
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, bottomBox.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		this.SetRewards(this._rewardsHolder, this._playerInfo.nextStkRewards);
		base.StartCoroutine(this.SlideInOutAnimation(bottomBox, this._animationDuration, bottomBox.transform.localPosition, new Vector3(0f, base.transform.localPosition.y, 0f)));
		this.ToggleNextButton(true);
		yield break;
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x0008D398 File Offset: 0x0008B598
	private IEnumerator AlphaAnimation(GameObject objectToAnimate, float duration, float startValue, float endValue)
	{
		LerpAlphaAnimation alphaAnim = Util.FindComponent<LerpAlphaAnimation>(objectToAnimate);
		if (alphaAnim == null)
		{
			alphaAnim = objectToAnimate.AddComponent<LerpAlphaAnimation>();
		}
		alphaAnim.animationDuration = duration;
		alphaAnim.startPoint = startValue;
		alphaAnim.endPoint = endValue;
		alphaAnim.BeginAnimation();
		while (alphaAnim.IsAnimating())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x0008D3E8 File Offset: 0x0008B5E8
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint)
	{
		LerpAnimation slideAnim = Util.FindComponent<LerpAnimation>(objectToAnimate);
		if (slideAnim == null)
		{
			slideAnim = objectToAnimate.AddComponent<LerpAnimation>();
		}
		slideAnim.animationDuration = duration;
		slideAnim.startPoint = startPoint;
		slideAnim.endPoint = endPoint;
		slideAnim.BeginAnimation();
		while (slideAnim.IsAnimating())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x0008D438 File Offset: 0x0008B638
	private void FinishInitalAnimations()
	{
		base.StopCoroutine("DoAnimations");
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._streakProgress.ForceFinishAnimations();
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
		if (this.ShouldShowRewards())
		{
			base.StartCoroutine(this.ShowRewardsScreens());
		}
		else
		{
			this.ToggleNextButton(true);
		}
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0008D4B0 File Offset: 0x0008B6B0
	private IEnumerator ShowRewardsScreens()
	{
		Vector3 endPoint = base.transform.localPosition + new Vector3(-2000f, base.transform.localPosition.y, base.transform.localPosition.z);
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, base.transform.localPosition, endPoint));
		yield return new WaitForSeconds(this._animationDuration);
		base.StartCoroutine(this.ManageRewardScreens());
		yield break;
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x00006DAA File Offset: 0x00004FAA
	private bool LostRaceWarsChallenge()
	{
		return false;
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x0000EFD5 File Offset: 0x0000D1D5
	private new void OnNextClicked()
	{
		if (this._streak >= Tuning.Instance.RaceWarsStreakCap)
		{
			RaceWarsManager.Instance.ReportReset();
		}
		base.GetReadyForGarageScene();
		if (this.Callback != null)
		{
			this.Callback(RaceWarsResultsUI.RACEWARS_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x0008D4CC File Offset: 0x0008B6CC
	private void ToggleNextButton(bool enable)
	{
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._nextButton, "Background"));
		if (enable && uislicedSprite != null)
		{
			this._nextButton.collider.enabled = true;
			uislicedSprite.spriteName = "Button_Green";
		}
		else if (uislicedSprite != null)
		{
			this._nextButton.collider.enabled = false;
			uislicedSprite.spriteName = "Button_Grey";
		}
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x0000DFD5 File Offset: 0x0000C1D5
	private new void OnShareClicked()
	{
		ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x0000F013 File Offset: 0x0000D213
	private void OnRewardsCollected()
	{
		global::UnityEngine.Debug.Log("MessageReceived");
		base.StartCoroutine(this.ReopenScreen());
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x0000F02C File Offset: 0x0000D22C
	private bool ShouldShowRewards()
	{
		return this._reachedPointMStone || this._reachedStreakMStone;
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x0008D54C File Offset: 0x0008B74C
	private string GetGachaBoxTexture(int streak)
	{
		if (streak > Tuning.Instance.RaceWarsStepBeforeFinalStreak)
		{
			return "RaceWars_Bonusbox_T6";
		}
		if (streak > Tuning.Instance.RaceWarsBigStreakStep * 2)
		{
			return "RaceWars_Bonusbox_T5";
		}
		if (streak > Tuning.Instance.RaceWarsBigStreakStep)
		{
			return "RaceWars_Bonusbox_T4";
		}
		if (streak <= Tuning.Instance.RaceWarsBigStreakStep)
		{
			return "RaceWars_Bonusbox_T3";
		}
		return "RaceWars_Bonusbox_T3";
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x00002A75 File Offset: 0x00000C75
	protected override void OnBackClicked()
	{
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0008D5B8 File Offset: 0x0008B7B8
	private IEnumerator ManageRewardScreens()
	{
		if (this._streak >= Tuning.Instance.RaceWarsStreakCap)
		{
			ScreenManager.Instance.OpenPopup("RaceWarsFinalStreakPopupUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsFinalStreakPopupUI"))
			{
				yield return null;
			}
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedStreakMStone)
		{
			RaceWarsRewardsUI._rewardType = RaceWarsManager.REWARD_TYPE.STREAK;
			ScreenManager.Instance.OpenPopup("RaceWarsRewardsUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsRewardsUI"))
			{
				yield return null;
			}
			this._reachedStreakMStone = false;
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedPointMStone)
		{
			RaceWarsRewardsUI._rewardType = RaceWarsManager.REWARD_TYPE.POINT;
			ScreenManager.Instance.OpenPopup("RaceWarsRewardsUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsPopupOpen("RaceWarsRewardsUI"))
			{
				yield return null;
			}
			this._reachedStreakMStone = false;
			yield return new WaitForEndOfFrame();
		}
		if (this._reachedGachaMStone)
		{
			ScreenManager.Instance.OpenScreen("RaceWarsGachaRewardUI", true);
			yield return new WaitForEndOfFrame();
			while (ScreenManager.Instance.IsScreenOpen("RaceWarsGachaRewardUI"))
			{
				yield return null;
			}
			this._reachedGachaMStone = false;
			yield return new WaitForEndOfFrame();
		}
		base.StartCoroutine(this.ReopenScreen());
		yield break;
	}

	// Token: 0x040016A1 RID: 5793
	private const string NEXT_TEXTURE_NAME_ENABLED = "Button_Green";

	// Token: 0x040016A2 RID: 5794
	private const string NEXT_TEXTURE_NAME_DISABLED = "Button_Grey";

	// Token: 0x040016A3 RID: 5795
	public float _animationDuration = 0.5f;

	// Token: 0x040016A4 RID: 5796
	public float _animateInDelay;

	// Token: 0x040016A5 RID: 5797
	private global::EB.Action<RaceWarsResultsUI.RACEWARS_RESULT_ACTION> _callback;

	// Token: 0x040016A6 RID: 5798
	private StreakProgress _streakProgress;

	// Token: 0x040016A7 RID: 5799
	private GameObject _timerObj;

	// Token: 0x040016A8 RID: 5800
	private GameObject _streakProgressObj;

	// Token: 0x040016A9 RID: 5801
	private GameObject _newStreakProgressObj;

	// Token: 0x040016AA RID: 5802
	private GameObject _rewardsHolder;

	// Token: 0x040016AB RID: 5803
	private int _maxRewards = 3;

	// Token: 0x040016AC RID: 5804
	private int _eventPointsGained;

	// Token: 0x040016AD RID: 5805
	private int _eventPoints;

	// Token: 0x040016AE RID: 5806
	private int _streak;

	// Token: 0x040016AF RID: 5807
	private int _steps;

	// Token: 0x040016B0 RID: 5808
	private int _streakCap;

	// Token: 0x040016B1 RID: 5809
	private int _stepBeforeFinalStreak;

	// Token: 0x040016B2 RID: 5810
	private int _smallStreakSteps;

	// Token: 0x040016B3 RID: 5811
	private int _bigStreakSteps;

	// Token: 0x040016B4 RID: 5812
	private bool _animationStarted;

	// Token: 0x040016B5 RID: 5813
	private bool _bonusAnimationStarted;

	// Token: 0x040016B6 RID: 5814
	private UILabel _evPointsLabel;

	// Token: 0x040016B7 RID: 5815
	private UILabel _totalEvPointsLabel;

	// Token: 0x040016B8 RID: 5816
	private UILabel _currStreakLabel;

	// Token: 0x040016B9 RID: 5817
	private bool _reachedStreakMStone;

	// Token: 0x040016BA RID: 5818
	private bool _reachedPointMStone;

	// Token: 0x040016BB RID: 5819
	private bool _reachedGachaMStone;

	// Token: 0x040016BC RID: 5820
	private UITexture _gachaBoxTexture;

	// Token: 0x040016BD RID: 5821
	private UITexture _newGachaBoxTexture;

	// Token: 0x040016BE RID: 5822
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x040016BF RID: 5823
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x040016C0 RID: 5824
	public UIAtlas _screenAtlas;

	// Token: 0x040016C1 RID: 5825
	public UIAtlas _inGameAtlas;

	// Token: 0x0200032D RID: 813
	public enum RACEWARS_RESULT_ACTION
	{
		// Token: 0x040016C3 RID: 5827
		NEXT,
		// Token: 0x040016C4 RID: 5828
		SHARE
	}
}
