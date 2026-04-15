using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002E9 RID: 745
public class OnlineResultsUI : ResultsUI
{
	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06001338 RID: 4920 RVA: 0x0000DF7D File Offset: 0x0000C17D
	// (set) Token: 0x06001339 RID: 4921 RVA: 0x0000DF85 File Offset: 0x0000C185
	public global::EB.Action<OnlineResultsUI.ONLINE_RESULT_ACTION> Callback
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

	// Token: 0x0600133A RID: 4922 RVA: 0x0007D9E4 File Offset: 0x0007BBE4
	private void Awake()
	{
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._xpLabel = Util.GetObjectExactMatch(base.gameObject, "LabelXPVal").GetComponent<UILabel>();
		this._xpExtraLabel = Util.GetObjectExactMatch(base.gameObject, "LabelXPExtraVal").GetComponent<UILabel>();
		this._respectLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRespectVal").GetComponent<UILabel>();
		this._respectExtraLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRespectExtraVal").GetComponent<UILabel>();
		this._streakProgress = Util.GetObjectExactMatch(base.gameObject, "StreakProgress").GetComponent<StreakProgress>();
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(4, OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() - 1, Util.GetObjectExactMatch(base.gameObject, "bestStreak"), this.LostOnlineRace(), true, false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Restart_btn"), this.LostOnlineRace());
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Share_btn");
		NGUITools.SetActive(objectExactMatch, !this.LostOnlineRace());
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		NGUITools.SetActive(objectExactMatch2, false);
		base.SetupVipStamp();
		if (!this.LostOnlineRace() && !Tuning.Instance.EnableFacebookPhotoShare)
		{
			objectExactMatch.collider.enabled = false;
			UIWidget[] componentsInChildren = objectExactMatch.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = 0.2f;
			}
		}
		Util.GetObjectExactMatch(base.gameObject, "LabelBonusValue").GetComponent<UILabel>().text = Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { OnlineRaceUIHelper.GetCurrentDisplayBonus() });
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x0007DBFC File Offset: 0x0007BDFC
	private void Start()
	{
		UIUtils.SetWidgetColor(Util.GetObjectExactMatch(base.gameObject, "LabelBonusFrame"), (!this.LostOnlineRace()) ? this._bonusStampWonColor : this._bonusStampLostColor);
		UIUtils.SetWidgetColor(Util.GetObjectExactMatch(base.gameObject, "LabelBonusValue"), (!this.LostOnlineRace()) ? this._bonusStampWonColor : this._bonusStampLostColor);
		this.calculateRewards();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		NGUITools.SetActive(objectExactMatch, false);
		base.InitXpBar();
		this._menuIsSkippable = true;
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			if (this.stampAnimations[i] != null)
			{
				NGUITools.SetActive(this.stampAnimations[i].gameObject, false);
			}
		}
		this._xpLabel.text = Localizer.FormatNumber((float)this._prevXPReward, true);
		this._xpExtraLabel.text = "--";
		this._respectLabel.text = Localizer.FormatNumber((float)this._prevRespectReward, true);
		this._respectExtraLabel.text = "--";
		this.CacheOnlineRaceResults();
		this._levelLabel.text = Profile.Instance.Level.ToString();
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x0000DF8E File Offset: 0x0000C18E
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x0007DD54 File Offset: 0x0007BF54
	private void FinishAllAnimations()
	{
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._streakProgress.ForceFinishAnimations();
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountXpBonus > 0f)
		{
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus));
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label");
			UIUtils.SetLabelContents(objectExactMatch, "+" + this._xpReward);
			base.DoVipStamp();
		}
		base.CalculateNewXpAndLevel();
		base.ForceXPBar();
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
	}

	// Token: 0x0600133E RID: 4926 RVA: 0x0007DE38 File Offset: 0x0007C038
	private void calculateRewards()
	{
		this._xpReward = ((Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) <= 1) ? RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward : RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward2);
		if (!RaceManager.Instance.HasPlayerWon())
		{
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.LossXpMultiplier);
		}
		this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.RaceXpMultiplier);
		this._prevXPReward = this._xpReward;
		this._xpReward = Mathf.RoundToInt((float)this._xpReward * OnlineRaceManager.Instance.Multiplier);
		this._newXPReward = this._xpReward;
		if (RaceManager.Instance.HasPlayerWon())
		{
			int respectReward = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectReward;
			this._prevRespectReward = Mathf.RoundToInt((float)respectReward * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWin, Profile.Instance.RespectPoints));
			this._newRespectReward = Mathf.RoundToInt((float)this._prevRespectReward * OnlineRaceManager.Instance.Multiplier);
		}
		else
		{
			int respectPenalty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty;
			this._prevRespectReward = Mathf.RoundToInt((float)respectPenalty * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForLoss, Profile.Instance.RespectPoints));
			this._newRespectReward = Mathf.RoundToInt((float)this._prevRespectReward * OnlineRaceManager.Instance.Multiplier);
		}
	}

	// Token: 0x0600133F RID: 4927 RVA: 0x0007DFE0 File Offset: 0x0007C1E0
	private void CacheOnlineRaceResults()
	{
		if (!this._xpAwarded)
		{
			Profile.Instance.CacheXp("result", this._newXPReward);
			if (PremiumAccountManager.Instance.IsMember())
			{
				Profile.Instance.CacheXp("result", Mathf.RoundToInt((float)this._newXPReward * Tuning.Instance.PremiumAccountXpBonus));
			}
			this._xpAwarded = true;
		}
		Profile.Instance.CacheRespect("result", this._newRespectReward);
		this.ReportTournamentStats();
		this.ReportTelemetry();
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x0007E06C File Offset: 0x0007C26C
	private IEnumerator DoAnimations()
	{
		float delay = 0f;
		if (!this.LostOnlineRace())
		{
			this._streakProgress.AnimatePrevBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), this._animationDuration, 0f, !this.LostOnlineRace());
			delay += this._animationDuration;
			this._streakProgress.AnimateCurrentArrow(this._animationDuration, delay);
			delay += this._animationDuration;
			this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), this._animationDuration, delay);
			delay += this._animationDuration;
		}
		else
		{
			this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetCurrentDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), this._animationDuration, delay);
			delay += this._animationDuration;
		}
		this._animationStarted = true;
		yield return new WaitForSeconds(delay);
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		yield break;
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x0007E088 File Offset: 0x0007C288
	private IEnumerator StartBonusStampAnimation()
	{
		if (this._bonusAnimationStarted)
		{
			yield return null;
		}
		this._bonusAnimationStarted = true;
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			float stampTotalDelay = 0f;
			if (i < this.stampAnimationDelays.Length)
			{
				stampTotalDelay = this.stampAnimationDelays[i];
			}
			yield return new WaitForSeconds(stampTotalDelay);
			if (this.stampAnimations[i] != null)
			{
				if ((OnlineRaceManager.Instance.IsMultiplierMax && this.stampAnimations[i].name == "Animate2") || (!OnlineRaceManager.Instance.IsMultiplierMax && this.stampAnimations[i].name == "Animate1"))
				{
					this.stampAnimations[i].OnAnimationFinishedDelegate = SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation ezAnim)
					{
						AnimateText.Do(this._respectExtraLabel, 0f, (float)this._newRespectReward, (!this.LostOnlineRace()) ? "+" : string.Empty, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
						AnimateText.TextAnimation textAnimation = AnimateText.Do(this._xpExtraLabel, 0f, (float)this._newXPReward, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
						textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
						{
							base.GlowText(this._respectExtraLabel);
							base.GlowText(this._xpExtraLabel);
							base.StartCoroutine("AnimateXPBar", 0.0);
						});
					});
				}
				if (this.stampAnimations[i].name != "Animate2" || OnlineRaceManager.Instance.IsMultiplierMax)
				{
					this.stampAnimations[i].Begin(1f, false);
				}
			}
		}
		yield break;
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x0000DFAC File Offset: 0x0000C1AC
	private new void OnNextClicked()
	{
		PhotoManager.Instance.RemovePhoto("sharing");
		if (this.Callback != null)
		{
			this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x0000DFD5 File Offset: 0x0000C1D5
	private new void OnShareClicked()
	{
		ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x0007E0A4 File Offset: 0x0007C2A4
	private new void OnRestartClicked()
	{
		if (this.ShouldResetStreak())
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("StreakEndedUI", true);
			StreakEndedUI component = gameObject.GetComponent<StreakEndedUI>();
			component.SetCallback(delegate(PopupScript.CALLBACK_BUTTON cbButton)
			{
				global::UnityEngine.Debug.Log("streak ended UI callback: " + cbButton.ToString());
				if (cbButton != PopupScript.CALLBACK_BUTTON.OK)
				{
					if (cbButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
					}
				}
				else
				{
					if (this._prevRespectReward < 0)
					{
						int num = Mathf.Abs(this._newRespectReward);
						num += Mathf.Abs(this._prevRespectReward);
						Profile.Instance.AddRespectPoints(num);
						Hashtable hashtable = new Hashtable();
						hashtable["respect"] = num;
						Telemetry.Event("custom/streak_continue", 1, hashtable);
					}
					this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
				}
			});
		}
		else
		{
			this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
		}
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x0007E0F8 File Offset: 0x0007C2F8
	private new void OnBackClicked()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Restart_btn");
		if (objectExactMatch.activeInHierarchy && objectExactMatch.collider.enabled)
		{
			this.OnRestartClicked();
		}
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x0000DFE8 File Offset: 0x0000C1E8
	private bool LostOnlineRace()
	{
		return OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST;
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x0007E138 File Offset: 0x0007C338
	private bool ShouldResetStreak()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.ONLINE && OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0 && (OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now <= 0 || this.LostOnlineRace());
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x0007E190 File Offset: 0x0007C390
	private void ReportTournamentStats()
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		int num = ((!PremiumAccountManager.Instance.IsMember()) ? this._newXPReward : Mathf.RoundToInt((float)this._newXPReward * (1f + Tuning.Instance.PremiumAccountXpBonus)));
		hashtable["xp"] = num;
		hashtable["respect"] = this._newRespectReward;
		hashtable2["raceid"] = RaceManager.Instance.RaceData.raceID;
		hashtable3["recipe"] = RaceManager.Instance.PlayerCarRecipe.ToHashtable();
		hashtable3["tier"] = (int)(RaceManager.Instance.PlayerCarRecipe.CarClass + 1);
		TournamentManager.Instance.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x0007E270 File Offset: 0x0007C470
	private void ReportTelemetry()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["respect"] = this._newRespectReward;
		int num = ((!PremiumAccountManager.Instance.IsMember()) ? this._newXPReward : Mathf.RoundToInt((float)this._newXPReward * (1f + Tuning.Instance.PremiumAccountXpBonus)));
		hashtable["xp"] = num;
		hashtable["totalXp"] = Profile.Instance.XP + num;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		hashtable["ors"] = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak();
		Telemetry.Event("custom/online_race_complete", 1, hashtable);
	}

	// Token: 0x0400148D RID: 5261
	public StampAnimation[] stampAnimations;

	// Token: 0x0400148E RID: 5262
	public float[] stampAnimationDelays;

	// Token: 0x0400148F RID: 5263
	public Color _bonusStampLostColor = Color.white;

	// Token: 0x04001490 RID: 5264
	public Color _bonusStampWonColor = Color.white;

	// Token: 0x04001491 RID: 5265
	public float _animationDuration = 1f;

	// Token: 0x04001492 RID: 5266
	private global::EB.Action<OnlineResultsUI.ONLINE_RESULT_ACTION> _callback;

	// Token: 0x04001493 RID: 5267
	private StreakProgress _streakProgress;

	// Token: 0x04001494 RID: 5268
	private int _newRespectReward;

	// Token: 0x04001495 RID: 5269
	private int _prevRespectReward;

	// Token: 0x04001496 RID: 5270
	private int _newXPReward;

	// Token: 0x04001497 RID: 5271
	private int _prevXPReward;

	// Token: 0x04001498 RID: 5272
	private bool _animationStarted;

	// Token: 0x04001499 RID: 5273
	private bool _bonusAnimationStarted;

	// Token: 0x0400149A RID: 5274
	private UILabel _xpLabel;

	// Token: 0x0400149B RID: 5275
	private UILabel _xpExtraLabel;

	// Token: 0x0400149C RID: 5276
	private UILabel _respectLabel;

	// Token: 0x0400149D RID: 5277
	private UILabel _respectExtraLabel;

	// Token: 0x020002EA RID: 746
	public enum ONLINE_RESULT_ACTION
	{
		// Token: 0x0400149F RID: 5279
		NEXT,
		// Token: 0x040014A0 RID: 5280
		RESTART
	}
}
