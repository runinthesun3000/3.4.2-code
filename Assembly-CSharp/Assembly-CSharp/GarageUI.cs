using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using Gpg;
using UnityEngine;

// Token: 0x020002AE RID: 686
public class GarageUI : MonoBehaviour
{
	// Token: 0x06001149 RID: 4425 RVA: 0x0006E444 File Offset: 0x0006C644
	private void Awake()
	{
		ScreenManager.Instance.AddPersistentScreen("TopBarUI", 0f);
		AudioControl.EnableJukebox(true);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TrialPay_btn");
		this._trialSliderGameObj = Util.GetObjectExactMatch(objectExactMatch, "Content");
		this._trialSliderGameObj.transform.localPosition = this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.HIDE];
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		this._gachaIconTexture = Util.GetObjectExactMatch(objectExactMatch2, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_btn");
		this._trayMenuIconTexture = Util.GetObjectExactMatch(objectExactMatch3, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "MainBadgeHolder");
		this._mainTrayBadge = Util.FindComponent<NotificationBadge>(objectExactMatch4);
		this._motdIconTexture = Util.GetObjectExactMatch(objectExactMatch3, "Motd_icon").GetComponent<UITexture>();
		this._tournamentButton = Util.GetObjectExactMatch(objectExactMatch3, "Tournment_btn").GetComponent<UIButton>();
		this._tournamentIconTexture = Util.GetObjectExactMatch(objectExactMatch3, "Tournment_icon").GetComponent<UITexture>();
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "TournmentBadgeHolder");
		this._tournmentBadge = Util.FindComponent<NotificationBadge>(objectExactMatch5);
		this._prizeButton = Util.GetObjectExactMatch(objectExactMatch3, "Prize_btn").GetComponent<UIButton>();
		this._prizeIconTexture = Util.GetObjectExactMatch(objectExactMatch3, "Prize_icon").GetComponent<UITexture>();
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "PrizeBadgeHolder");
		this._prizeBadge = Util.FindComponent<NotificationBadge>(objectExactMatch6);
		this._messageButton = Util.GetObjectExactMatch(objectExactMatch3, "Message_btn").GetComponent<UIButton>();
		this._messageIconTexture = Util.GetObjectExactMatch(objectExactMatch3, "Message_icon").GetComponent<UITexture>();
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "MessageBadgeHolder");
		this._messageBadge = Util.FindComponent<NotificationBadge>(objectExactMatch7);
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_btn");
		this._gamecenterIconTexture = Util.GetObjectExactMatch(objectExactMatch8, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "Leaderboards_btn");
		this._leaderboardsIconTexture = Util.GetObjectExactMatch(objectExactMatch9, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "Achievements_btn");
		this._achievementsIconTexture = Util.GetObjectExactMatch(objectExactMatch10, "Background").GetComponent<UITexture>();
		GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "Challenges_btn");
		this._challengesIconTexture = Util.GetObjectExactMatch(objectExactMatch11, "Background").GetComponent<UITexture>();
		NGUITools.SetActive(objectExactMatch8, false);
		this._banner = Util.GetObjectExactMatch(base.gameObject, "Banner");
		this._begginerSaleContainer = Util.GetObjectExactMatch(this._banner, "BeginnerSale");
		this._begginerSaleTimerLabel = Util.GetObjectExactMatch(this._begginerSaleContainer, "LabelTimer").GetComponent<UILabel>();
		this._premiumAccountContainer = Util.GetObjectExactMatch(this._banner, "PremiumAccount");
		this.InitializeBanner();
		if (this.possiblyShowMotd())
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
			ScreenManager.Instance.EnableQueue = false;
		}
		if (!GarageUI.motdAvailable)
		{
			this._motdIconTexture.gameObject.collider.enabled = false;
			this._motdIconTexture.alpha = 0.3f;
		}
		if (!Profile.Instance.ShowedControlsUI && EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE)
		{
			this.ShowGamepadControls();
			Profile.Instance.ShowedControlsUI = true;
			Profile.Instance.Save();
		}
		RaceWarsManager.Instance.Refresh();
		if (TutorialManager.Instance.IsTutorialCompleted() && !UnlocksManager.Instance.IsUnlocked("hol_dec"))
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-1444774063));
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-1444774062));
			UnlocksManager.Instance.Unlock("hol_dec");
		}
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x0000CD2E File Offset: 0x0000AF2E
	private void OnOffersFetched()
	{
		this.InitializeBanner();
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x0006E828 File Offset: 0x0006CA28
	private void InitializeBanner()
	{
		if (this._banner != null)
		{
			NGUITools.SetActive(this._banner, false);
			string text = string.Empty;
			if (!BeginnerSaleManager.Instance.IsBeginnerSale && Profile.Instance.LastCompletedTutorialId == 16 && Tuning.Instance.PremiumAccountOn)
			{
				NGUITools.SetActive(this._banner, true);
				NGUITools.SetActive(this._premiumAccountContainer, true);
				NGUITools.SetActive(this._begginerSaleContainer, false);
				text = "ui_misc/VIP_SmIcon";
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._premiumAccountContainer, "ClockIcon");
				NGUITools.SetActive(objectExactMatch, false);
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._premiumAccountContainer, "HCIcon");
				NGUITools.SetActive(objectExactMatch2, false);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._premiumAccountContainer, "LabelDescription");
				GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._premiumAccountContainer, "LabelTimerValue");
				if (PremiumAccountManager.Instance.IsMember())
				{
					NGUITools.SetActive(objectExactMatch2, false);
					NGUITools.SetActive(objectExactMatch, true);
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
					string empty = string.Empty;
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelDescription", empty);
					int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
					int num = timeRemaining / 86400;
					string text2 = Localizer.FormatTime(timeRemaining % 86400, true);
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num, text2 }));
				}
				else if (PremiumAccountManager.Instance.IsOffer())
				{
					NGUITools.SetActive(objectExactMatch2, false);
					NGUITools.SetActive(objectExactMatch, false);
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
					string text3 = Localizer.Format("ID_UI_PREMIUM_ACCOUNT_BANNER_RENEW", new object[0]);
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelDescription", text3);
					int offerTimeRemaining = PremiumAccountManager.Instance.GetOfferTimeRemaining();
					string text4 = Localizer.FormatTime(offerTimeRemaining % 86400, true);
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_RENEW_TIME", new object[] { text4 }));
				}
				else
				{
					if (PremiumAccountManager.Instance.UseRealMoney())
					{
						NGUITools.SetActive(objectExactMatch2, false);
						UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTimerValue", PremiumAccountManager.Instance.GetLocalizedCost());
					}
					else
					{
						NGUITools.SetActive(objectExactMatch2, true);
						UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTimerValue", Tuning.Instance.PremiumAccountCost.ToString());
					}
					NGUITools.SetActive(objectExactMatch, false);
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTitle", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_TITLE", new object[0]));
					string text5 = Localizer.Format("ID_UI_PREMIUM_ACCOUNT_BANNER_JOIN", new object[0]);
					UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelDescription", text5);
				}
			}
			else if (BeginnerSaleManager.Instance.IsBeginnerSale)
			{
				NGUITools.SetActive(this._banner, true);
				NGUITools.SetActive(this._begginerSaleContainer, true);
				NGUITools.SetActive(this._premiumAccountContainer, false);
				text = BeginnerSaleManager.Instance.BeginnerSaleSmallArtName;
				this._bannerTimerText = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_TITLE", new object[] { BeginnerSaleUI.GetSaleTime() });
				UIUtils.SetLabelContents(this._begginerSaleContainer, "LabelTimer", this._bannerTimerText);
				string text6 = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_FREE", new object[] { BeginnerSaleManager.Instance.BeginnerSaleMinValue });
				UIUtils.SetLabelContents(this._begginerSaleContainer, "LabelDescription", text6);
			}
			else
			{
				NGUITools.SetActive(this._banner, false);
			}
			if (!string.IsNullOrEmpty(text))
			{
				this._bannerInitialized = true;
				this.texturesLoaded.Add(text);
				TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
				UIEventListener.Get(this._banner).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
				UIUtils.ResizeLabelForText(this._begginerSaleTimerLabel);
			}
		}
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x0006EC18 File Offset: 0x0006CE18
	private void OnCarTextureLoaded(Texture2D texture)
	{
		global::UnityEngine.Debug.Log("OnCarTextureLoaded");
		if (texture != null)
		{
			global::UnityEngine.Debug.Log("banner thumbnail loaded");
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._banner, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				global::UnityEngine.Debug.Log("Setting main texture");
				uitexture.mainTexture = texture;
				if (!Profile.Instance.IsBeginnerSaleAvailable())
				{
					uitexture.MakePixelPerfect();
					GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._banner, "BeforeLoading");
					if (objectExactMatch2 != null)
					{
						NGUITools.SetActive(objectExactMatch2, false);
					}
				}
			}
		}
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x0006ECB4 File Offset: 0x0006CEB4
	private void Start()
	{
		if (GarageUI._initialLoad)
		{
			base.StartCoroutine(this.OpenTrayOnFirstLoad());
		}
		this._raceWarsInfoTab = Util.GetObjectExactMatch(base.gameObject, "RaceWarsInfoTab");
		this._raceWarsTimerObj = Util.GetObjectExactMatch(base.gameObject, "RaceWarsChallengeTimer");
		Profile.Instance.GrantAllCachedRewards();
		RaceManager.Instance.IsOnlineOpponent = false;
		ScreenManager.Instance.BroadcastMessage("ShowBackButton", false, SendMessageOptions.DontRequireReceiver);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Options_btn");
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnOptionsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Parts_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnPartsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Style_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnStyleClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Cars_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnCarsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnNextClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Cars_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnCarsClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnGachaClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TrialPay_btn");
		if (this.ShouldShowTrialPay())
		{
			if (CheckForSale.SaleOn())
			{
				AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.SHOW_SALE_ON], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
			}
			else
			{
				AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.SHOW], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
			}
		}
		else
		{
			AnimatePosition.Do(this._trialSliderGameObj, EZAnimation.ANIM_MODE.To, this._trialTabLocations[GarageUI.TRIAL_PLAY_STATUS.HIDE], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 1f, null, null);
		}
		if (Device.MobilePlatform != "amazonapp")
		{
			gameObject = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_btn");
			uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
			uibuttonTextureOnClick.onButtonClick += this.OnGameCenterClicked;
			NGUITools.SetActive(gameObject, true);
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Achievements_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnAchievementClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Leaderboards_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnLeaderboardClicked;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Challenges_btn");
		NGUITools.SetActive(gameObject, false);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		this._badgeObj = Util.GetObjectExactMatch(base.gameObject, "badge");
		NGUITools.SetActive(this._badgeObj, false);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_btn");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(gameObject);
		uibuttonTextureOnClick.onButtonClick += this.OnTrayMenuClicked;
		MapManager.Instance.ShowMap(false);
		if (Hub.Instance.LoginManager.LoginState == LoginState.Disconnected)
		{
			Setup.Instance.Login(false);
		}
		else if (!Hub.Instance.LoginManager.LocalUser.HasName && Profile.Instance.LastCompletedTutorialId >= 16)
		{
			Hub.Instance.LoginManager.ChangeName();
		}
		global::UnityEngine.Debug.Log("isActive = " + base.gameObject.activeSelf);
		base.StartCoroutine(this.CheckUpgrades());
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageStart", typeof(SequenceEvent_GameEvent));
		UserGuideManager.Instance.StartGuideInGarage();
		this.LoadMiscTextures();
		string text = "ui_gacha/Gacha_Box_3";
		this.texturesLoaded.Add(text);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGachaTextureLoaded));
		if (this.ShouldShowChartboost())
		{
			ChartboostPlugin.Instance.ShowInterstitial(string.Empty);
		}
		GarageUI._initialLoad = false;
		if (RaceWarsManager.Instance.ShouldDisplayInfoTab())
		{
			NGUITools.SetActive(this._raceWarsInfoTab, true);
			if (!RaceWarsManager.Instance.RWChallengeInfo.shouldDisplayChallenge)
			{
				RaceWarsManager.Instance.RWChallengeInfo.SetShouldDisplayChallenge();
			}
			if (RaceWarsManager.Instance.RWChallengeInfo.shouldDisplayChallenge)
			{
				base.StartCoroutine(RaceWarsManager.Instance.PrepareRaceWarsChallenge());
			}
			if (RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime != 0)
			{
				NGUITools.SetActive(this._raceWarsTimerObj, true);
			}
			else
			{
				NGUITools.SetActive(this._raceWarsTimerObj, false);
			}
		}
		else
		{
			NGUITools.SetActive(this._raceWarsInfoTab, false);
			NGUITools.SetActive(this._raceWarsTimerObj, false);
		}
		if (Profile.Instance.NumOfLevelUpPopups > 0 && !ScreenManager.Instance.PopupQueued)
		{
			ScreenManager.Instance.QueuePopup("LevelUpUI", true, null);
		}
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x0000CD36 File Offset: 0x0000AF36
	private void Update()
	{
		this.UpdateBannerTimer();
		this.ManageRWChallengeTimeOut();
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0006F214 File Offset: 0x0006D414
	private void UpdateBannerTimer()
	{
		if (this._banner != null && this._banner.activeSelf)
		{
			if (Profile.Instance.IsBeginnerSaleAvailable())
			{
				string text = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_TITLE", new object[] { BeginnerSaleUI.GetSaleTime() });
				if (text != this._bannerTimerText)
				{
					this._bannerTimerText = text;
					this._begginerSaleTimerLabel.text = this._bannerTimerText;
					UIUtils.ResizeLabelForText(this._begginerSaleTimerLabel);
				}
			}
			else if (PremiumAccountManager.Instance.IsMember())
			{
				int timeRemaining = PremiumAccountManager.Instance.GetTimeRemaining();
				int num = timeRemaining / 86400;
				string text2 = Localizer.FormatTime(timeRemaining % 86400, true);
				UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num, text2 }));
				UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelDescription", string.Empty);
			}
			else if (PremiumAccountManager.Instance.IsOffer())
			{
				int offerTimeRemaining = PremiumAccountManager.Instance.GetOfferTimeRemaining();
				string text3 = Localizer.FormatTime(offerTimeRemaining % 86400, true);
				UIUtils.SetLabelContents(this._premiumAccountContainer, "LabelTimerValue", Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_RENEW_TIME", new object[] { text3 }));
			}
		}
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0006F36C File Offset: 0x0006D56C
	private void ManageRWChallengeTimeOut()
	{
		if (!Tuning.Instance.RaceWarsToggle || !RaceWarsManager.Instance.RaceWarsOn)
		{
			return;
		}
		if ((float)RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() < 0f && !RaceWarsTimeExpiredPopupUI._timeoutOpen && RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime != 0)
		{
			RaceWarsTimeExpiredPopupUI._timeoutOpen = true;
			ScreenManager.Instance.OpenPopup("RaceWarsTimeExpiredPopupUI", true);
			NGUITools.SetActive(this._raceWarsTimerObj, false);
		}
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0006F3F4 File Offset: 0x0006D5F4
	private void LoadMiscTextures()
	{
		string text = ((TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.isTestTrackEvent) ? "ui_misc/tournament_icon" : "ui_misc/test_track_banner_icon");
		string text2 = "ui_misc/prize_icon";
		string text3 = "ui_misc/message_icon";
		string text4 = "ui_misc/motd_icon";
		string text5 = "ui_misc/tray_icon";
		string text6 = string.Empty;
		string text7 = "ui_misc/gc_leaderboards";
		string text8 = "ui_misc/gc_achievements";
		this.texturesLoaded.Add(text);
		this.texturesLoaded.Add(text2);
		this.texturesLoaded.Add(text3);
		this.texturesLoaded.Add(text4);
		this.texturesLoaded.Add(text5);
		this.texturesLoaded.Add(text8);
		this.texturesLoaded.Add(text7);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTournamentIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnPrizeIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text3, this, new global::EB.Action<Texture2D>(this.OnMessageIconTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text4, this, new global::EB.Action<Texture2D>(this.OnMessageOfTheDayTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text5, this, new global::EB.Action<Texture2D>(this.OnTrayMenuTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text7, this, new global::EB.Action<Texture2D>(this.OnLeaderboardsTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text8, this, new global::EB.Action<Texture2D>(this.OnAchievementsTextureLoaded));
		text6 = "ui_misc/googleplay_icon";
		this.texturesLoaded.Add(text6);
		TexturePoolManager.Instance.LoadTexture(text6, this, new global::EB.Action<Texture2D>(this.OnGamecenterTextureLoaded));
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x0006F598 File Offset: 0x0006D798
	private void OnTournamentIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.isTestTrackEvent)
			{
				this._tournamentIconTexture.gameObject.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
				this._tournamentIconTexture.gameObject.transform.localScale = new Vector3(52f, 52f, 1f);
			}
			this._tournamentIconTexture.mainTexture = texture;
			this.CheckShowPopupMessage();
		}
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x0000CD44 File Offset: 0x0000AF44
	private void OnPrizeIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._prizeIconTexture.mainTexture = texture;
			this._prizeIconTexture.transform.localScale = new Vector3(112f, 112f, 1f);
		}
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x0000CD82 File Offset: 0x0000AF82
	private void OnMessageIconTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._messageIconTexture.mainTexture = texture;
			this._messageIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x0000CDA7 File Offset: 0x0000AFA7
	private void OnMessageOfTheDayTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._motdIconTexture.mainTexture = texture;
			this._motdIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x0000CDCC File Offset: 0x0000AFCC
	private void OnTrayMenuTextureLoaded(Texture2D texture)
	{
		this._trayMenuIconTexture.mainTexture = texture;
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x0000CDDA File Offset: 0x0000AFDA
	private void OnGamecenterTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gamecenterIconTexture.mainTexture = texture;
			this._gamecenterIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x0000CDFF File Offset: 0x0000AFFF
	private void OnLeaderboardsTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._leaderboardsIconTexture.mainTexture = texture;
			this._leaderboardsIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x0000CE24 File Offset: 0x0000B024
	private void OnAchievementsTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._achievementsIconTexture.mainTexture = texture;
			this._achievementsIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x0000CE49 File Offset: 0x0000B049
	private void OnChallengesTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._challengesIconTexture.mainTexture = texture;
			this._challengesIconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x0000CE6E File Offset: 0x0000B06E
	private void OnGachaTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaIconTexture.mainTexture = texture;
		}
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x0006F640 File Offset: 0x0006D840
	private void OnOpenScreen()
	{
		ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false, SendMessageOptions.DontRequireReceiver);
		base.gameObject.BroadcastMessage("Init");
		global::UnityEngine.Debug.Log("isActive = " + base.gameObject.activeSelf);
		if (OnlineRaceManager.Instance.ShouldDisplayWhileAwayRewardScreen())
		{
			ScreenManager.Instance.QueuePopup("OnlineRaceWhileAwayUI", true, null);
		}
		else
		{
			OnlineRaceManager.Instance.SetWhileAwayRewardScreenDisplayed();
		}
		if (this.ShouldOpenAndroidRewardScreen())
		{
			ScreenManager.Instance.QueuePopup("AndroidRewardUI", true, null);
		}
		GameCenterChallengeManager.Instance.RefreshReceivedChallenges();
		GameCenterChallengeManager.Instance.GameCenterChallengeDisplayUI();
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x0006F704 File Offset: 0x0006D904
	private IEnumerator CheckUpgrades()
	{
		for (;;)
		{
			bool noPopupOpen = ScreenManager.Instance.GetActivePopup() == null;
			if (noPopupOpen && !this.possiblyShowMotd())
			{
				Profile.Instance.Recipe.savingUpgrades();
			}
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x0006F720 File Offset: 0x0006D920
	private void OnNextClicked(GameObject caller)
	{
		if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters("ID_UI_UNLOCK_REQUIRED_TITLE", "ID_UI_UNLOCK_REQUIRED_BODY", PopupScript.POPUP_TYPE.OK, "ID_UI_COMMON_OK", string.Empty, null);
			}
		}
		else
		{
			ScreenManager.Instance.OpenScreen("MapUI", false);
			UICameraController.Instance.SendMessage("NextSelected");
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGarageNextClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x00006DAA File Offset: 0x00004FAA
	private bool ShouldOpenAndroidRewardScreen()
	{
		return false;
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0000CE88 File Offset: 0x0000B088
	private void OnBackClicked()
	{
		ScreenManager.Instance.OpenPopup("BackConfirmationUI", true);
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0000CE9B File Offset: 0x0000B09B
	private void OnBeginnerSaleUsed()
	{
		if (this._banner != null)
		{
			NGUITools.SetActive(this._banner, false);
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0000CEBA File Offset: 0x0000B0BA
	private void OnCameraClicked()
	{
		ScreenManager.Instance.OpenScreen("CameraUI", false);
		UICameraController.Instance.SelectionMade("CAMERA");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x0000CEF1 File Offset: 0x0000B0F1
	private void OnStyleClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("VisualUpgradeUI", false);
		UICameraController.Instance.SelectionMade("VISUAL");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0006F7E0 File Offset: 0x0006D9E0
	private void OnPartsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		UICameraController.Instance.SelectionMade("PERFORMANCE");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGaragePartsClicked", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0000CF28 File Offset: 0x0000B128
	private void OnCarsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("MyCarsUI", false);
		UICameraController.Instance.SelectionMade("MY_CARS");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0000CF5F File Offset: 0x0000B15F
	private void OnGachaClicked(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(null, "OnGachaClicked", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.OpenScreen("GachaUI", false);
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0006F83C File Offset: 0x0006DA3C
	private void OnMotdClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		ScreenManager.Instance.EnableQueue = false;
		this._motdOnDemand = true;
		Hub.Instance.GetManager<MessengerManager>().LoadMotd(SafeAction.Wrap<Hashtable>(this, delegate(Hashtable motd)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (motd != null)
			{
				string text = Dot.String("uri", motd, string.Empty);
				string text2 = Dot.String("title", motd, string.Empty);
				WebViewPopupUI.SetupPopup(ScreenManager.PopupType.Message, text2.ToUpper(), "ID_UI_COMMON_OK", false, text);
				ScreenManager.Instance.OpenPopup("WebViewPopupUI", true);
			}
			else
			{
				global::UnityEngine.Debug.Log("motd is null!");
				this._motdOnDemand = false;
				this._motdIconTexture.gameObject.collider.enabled = false;
				this._motdIconTexture.alpha = 0.3f;
			}
			int num = global::EB.Time.Now / 86400;
			GarageUI.LastSeenMOTD = num;
			ScreenManager.Instance.EnableQueue = true;
		}));
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x0006F8A8 File Offset: 0x0006DAA8
	private void OnTrialPayClicked(GameObject caller)
	{
		string text = "TrialPay_Android";
		Hub.Instance.WalletManager.GetOfferUrl(text, delegate(string err, string url)
		{
			if (!string.IsNullOrEmpty(url))
			{
				Application.OpenURL(url);
			}
		});
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x0000CF9C File Offset: 0x0000B19C
	private void OnOptionsClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenScreen("OptionsUI", false);
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x0006F8E8 File Offset: 0x0006DAE8
	private void OnTrayMenuClicked(GameObject caller)
	{
		this._trayMenuOpen = !this._trayMenuOpen;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Tray_menu");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TrayMenu_arrow");
		float num = this.trayMenuDeltaY;
		if (objectExactMatch != null)
		{
			LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch);
			if (!lerpAnimation.IsAnimating())
			{
				lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
				lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
				lerpAnimation.BeginAnimation();
			}
		}
		if (objectExactMatch2 != null)
		{
			LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch2);
			if (!lerpRotationAnimation.IsAnimating())
			{
				lerpRotationAnimation.startPoint = objectExactMatch2.transform.eulerAngles;
				lerpRotationAnimation.endPoint = objectExactMatch2.transform.eulerAngles - new Vector3(0f, 0f, 180f);
				lerpRotationAnimation.BeginAnimation();
			}
		}
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x0006F9E4 File Offset: 0x0006DBE4
	private void OnGameCenterClicked(GameObject caller)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_options");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Gamecenter_arrow");
		float num = this.gameCenterDeltaY_Android;
		if (objectExactMatch != null)
		{
			LerpAnimation lerpAnimation = Util.FindComponent<LerpAnimation>(objectExactMatch);
			if (!lerpAnimation.IsAnimating())
			{
				lerpAnimation.startPoint.y = lerpAnimation.endPoint.y;
				lerpAnimation.endPoint.y = -lerpAnimation.startPoint.y + num;
				lerpAnimation.BeginAnimation();
			}
		}
		if (objectExactMatch2 != null)
		{
			LerpRotationAnimation lerpRotationAnimation = Util.FindComponent<LerpRotationAnimation>(objectExactMatch2);
			if (!lerpRotationAnimation.IsAnimating())
			{
				lerpRotationAnimation.startPoint = objectExactMatch2.transform.eulerAngles;
				lerpRotationAnimation.endPoint = objectExactMatch2.transform.eulerAngles - new Vector3(0f, 0f, 180f);
				lerpRotationAnimation.BeginAnimation();
			}
		}
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
	private void OnAchievementClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.ShowAchievementsUI();
		if (!global::Gpg.Game.IsConnected)
		{
			global::Gpg.Game.Connect();
			global::Gpg.Game.SignIn();
		}
		else if (global::Gpg.Game.IsConnected)
		{
			global::Gpg.Game.ShowAchievements();
			global::Gpg.Game.SignIn();
		}
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0000D002 File Offset: 0x0000B202
	private void OnChallengeClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.DisplayGcChallengeUI();
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0000D013 File Offset: 0x0000B213
	private void OnLeaderboardClicked(GameObject caller)
	{
		Hub.Instance.GameCenterManager.ShowLeaderboardUI();
		if (!global::Gpg.Game.IsConnected)
		{
			global::Gpg.Game.Connect();
			global::Gpg.Game.SignIn();
		}
		else if (global::Gpg.Game.IsConnected)
		{
			global::Gpg.Game.ShowLeaderboards();
			global::Gpg.Game.SignIn();
		}
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x0006FAD8 File Offset: 0x0006DCD8
	private bool possiblyShowMotd()
	{
		int num = global::EB.Time.Now / 86400;
		return TutorialManager.Instance.IsTutorialCompleted() && GarageUI.LastSeenMOTD != num && !this._motdOnDemand;
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x0006FB18 File Offset: 0x0006DD18
	private void CheckShowPopupMessage()
	{
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			this._motdIconTexture.gameObject.collider.enabled = false;
			this._motdIconTexture.alpha = 0.3f;
			return;
		}
		Hub.Instance.GetManager<MessengerManager>().LoadMotd(SafeAction.Wrap<Hashtable>(this, delegate(Hashtable motd)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			int num = global::EB.Time.Now / 86400;
			if (motd != null && GarageUI.LastSeenMOTD != num)
			{
				string text = Dot.String("uri", motd, string.Empty);
				string text2 = Dot.String("title", motd, string.Empty);
				WebViewPopupUI.SetupPopup(ScreenManager.PopupType.Message, text2.ToUpper(), "ID_UI_COMMON_OK", false, text);
				ScreenManager.Instance.OpenPopup("WebViewPopupUI", true);
			}
			else
			{
				this.SetTournmentIcon();
			}
			if (motd == null)
			{
				GarageUI.motdAvailable = false;
				this._motdIconTexture.gameObject.collider.enabled = false;
				this._motdIconTexture.alpha = 0.3f;
			}
			GarageUI.LastSeenMOTD = num;
			ScreenManager.Instance.EnableQueue = true;
		}));
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x0006FB7C File Offset: 0x0006DD7C
	private bool WillShowNewTournamentPopup()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest == null)
		{
			return false;
		}
		int num = latest.ends - global::EB.Time.Now;
		return num > 0 && latest.SeenStatus == TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.NOT_SEEN;
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x0006FBC0 File Offset: 0x0006DDC0
	private GarageUI.TOURNAMENT_STATUS GetTournamentStatus()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest == null)
		{
			return GarageUI.TOURNAMENT_STATUS.NONE;
		}
		int num = latest.ends - global::EB.Time.Now;
		if (num > 0)
		{
			if (latest.SeenStatus == TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.NOT_SEEN)
			{
				WebViewPopupUI.SetupPopup(ScreenManager.PopupType.TournamentStarted, "ID_UI_TOURNAMENT_IS_LIVE", "ID_UI_CHECK_OUT_THE_STORE", false, string.Empty);
				ScreenManager.Instance.QueuePopup("WebViewPopupUI", true, null);
				latest.SeenStatus = TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.SEEN_NEW_TOURNAMENT;
			}
			return GarageUI.TOURNAMENT_STATUS.LIVE;
		}
		if (!latest.ended)
		{
			return GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS;
		}
		if (latest.rank == -1)
		{
			return GarageUI.TOURNAMENT_STATUS.ENDED;
		}
		if (latest.SeenStatus != TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.SEEN_RESULTS)
		{
			WebViewPopupUI.SetupPopup(ScreenManager.PopupType.TournamentEnded, "ID_UI_TOURNAMENT_ENDED", (!latest.prize) ? "ID_UI_COMMON_OK" : "ID_UI_COLLECT_PRIZE", latest.prize, string.Empty);
			ScreenManager.Instance.QueuePopup("WebViewPopupUI", true, null);
			latest.SeenStatus = TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.SEEN_RESULTS;
		}
		return GarageUI.TOURNAMENT_STATUS.ENDED;
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x0006FCA4 File Offset: 0x0006DEA4
	private void UpdateTournamentCounter()
	{
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest != null)
		{
			int num = Mathf.Max(0, latest.ends - global::EB.Time.Now);
			this._tournamentDescLabel.text = Localizer.FormatTime(num, true);
		}
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x0000D051 File Offset: 0x0000B251
	private GarageUI.MESSAGE_STATUS GetMessageStatus()
	{
		if (TournamentManager.Instance.MessageCount > 0)
		{
			return GarageUI.MESSAGE_STATUS.MESSAGE;
		}
		return GarageUI.MESSAGE_STATUS.NONE;
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x0006FCE8 File Offset: 0x0006DEE8
	private void SetPrizeIcon()
	{
		GarageUI.PRIZE_STATUS status = GarageUI.PRIZE_STATUS.NONE;
		this._forceUpdate = true;
		TournamentManager.Instance.FetchPrizes(this._forceUpdate, SafeAction.Wrap(this, delegate
		{
			if (TournamentManager.Instance.PrizeCount > 0)
			{
				status = GarageUI.PRIZE_STATUS.PRIZE;
			}
			if (status == GarageUI.PRIZE_STATUS.PRIZE)
			{
				this._prizeBadge.Notifications = TournamentManager.Instance.PrizeCount;
				this._prizeIconTexture.alpha = 1f;
				this._prizeIconTexture.gameObject.collider.enabled = true;
			}
			else
			{
				this._prizeBadge.Notifications = 0;
				this._prizeIconTexture.alpha = 0.3f;
				this._prizeIconTexture.gameObject.collider.enabled = false;
			}
			this.SetMessageIcon();
			this.SetTrayNotifications();
		}));
		this._forceUpdate = false;
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x0006FD3C File Offset: 0x0006DF3C
	private void SetMessageIcon()
	{
		GarageUI.MESSAGE_STATUS messageStatus = this.GetMessageStatus();
		if (messageStatus == GarageUI.MESSAGE_STATUS.MESSAGE)
		{
			this._messageIconTexture.alpha = 1f;
			this._messageIconTexture.gameObject.collider.enabled = true;
		}
		else
		{
			this._messageIconTexture.alpha = 0.3f;
			this._messageIconTexture.gameObject.collider.enabled = false;
		}
		this._messageBadge.Notifications = TournamentManager.Instance.MessageCount;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x0000D066 File Offset: 0x0000B266
	private void OnWebViewClosed()
	{
		global::UnityEngine.Debug.Log("OnWebViewClosed");
		this._forceUpdate = true;
		this.CheckShowPopupMessage();
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0000D07F File Offset: 0x0000B27F
	private void MOTDClosed()
	{
		if (!this.WillShowNewTournamentPopup() && !this._motdOnDemand)
		{
			this.SetTournmentIcon();
		}
		this._motdOnDemand = false;
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x0000D0A4 File Offset: 0x0000B2A4
	private void SetTournmentIcon()
	{
		TournamentManager.Instance.Fetch(this._forceUpdate, SafeAction.Wrap(this, delegate
		{
			Coroutines.ClearInterval(GarageUI._tournamentUpdate);
			GarageUI.TOURNAMENT_STATUS tournamentStatus = this.GetTournamentStatus();
			if (GarageUI._tournmentStatus != tournamentStatus)
			{
				GarageUI._tournmentStatus = tournamentStatus;
				switch (GarageUI._tournmentStatus)
				{
				case GarageUI.TOURNAMENT_STATUS.NONE:
					this._tournmentBadge.Notifications = 0;
					this._tournamentIconTexture.gameObject.collider.enabled = false;
					this._tournamentIconTexture.alpha = 0.3f;
					break;
				case GarageUI.TOURNAMENT_STATUS.LIVE:
					this._tournmentBadge.Notifications = 1;
					this._tournamentIconTexture.gameObject.collider.enabled = true;
					this._tournamentIconTexture.alpha = 1f;
					break;
				case GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS:
					this._tournmentBadge.Notifications = 1;
					this._tournamentIconTexture.gameObject.collider.enabled = true;
					this._tournamentIconTexture.alpha = 1f;
					break;
				case GarageUI.TOURNAMENT_STATUS.ENDED:
					this._tournmentBadge.Notifications = 0;
					this._tournamentIconTexture.gameObject.collider.enabled = true;
					this._tournamentIconTexture.alpha = 1f;
					break;
				}
			}
			this.SetPrizeIcon();
		}));
		this._forceUpdate = false;
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x0000D0CF File Offset: 0x0000B2CF
	private void OnTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, false);
		this._tournmentBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x0000D100 File Offset: 0x0000B300
	private void OnPrizeTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.Prizes, false);
		this._prizeBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x0000D131 File Offset: 0x0000B331
	private void OnMessageTabClicked(GameObject caller)
	{
		this.EnableGlow(caller.transform.parent.gameObject);
		ScreenManager.OpenWebView(ScreenManager.PageType.Messages, false);
		this._messageBadge.Notifications = 0;
		this.SetTrayNotifications();
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x0000D162 File Offset: 0x0000B362
	private void OnRaceWarsChallengeClosed()
	{
		NGUITools.SetActive(this._raceWarsTimerObj, true);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x0006FDC0 File Offset: 0x0006DFC0
	private void ReleaseTexture()
	{
		foreach (string text in this.texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x0000D170 File Offset: 0x0000B370
	private void OnDestroy()
	{
		Coroutines.ClearInterval(GarageUI._tournamentUpdate);
		this.ReleaseTexture();
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x0000D182 File Offset: 0x0000B382
	private void OnClickBanner(GameObject button)
	{
		if (Profile.Instance.IsBeginnerSaleAvailable())
		{
			ScreenManager.Instance.OpenPopup("BeginnerSaleUI", true);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("PremiumAccountUI", true);
		}
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x0006FE20 File Offset: 0x0006E020
	private void UpdateMessageBadge()
	{
		int num = GameCenterChallengeManager.Instance.ActiveChallengeData.Count;
		if (num > 0)
		{
			NGUITools.SetActive(this._badgeObj, true);
			num = Mathf.Min(99, num);
			UIUtils.SetLabelContents(this._badgeObj, "label_circle", num.ToString());
		}
		else
		{
			NGUITools.SetActive(this._badgeObj, false);
		}
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x0000D1BA File Offset: 0x0000B3BA
	private void OnInboxClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("GameCenterChallengeActiveChallengesUI", true);
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x0006FE84 File Offset: 0x0006E084
	private bool ShouldShowTrialPay()
	{
		return (Tuning.Instance.EnableTrialPay && this.TrialPayCheckRevenue() && this.TrialPayCheckCohortDate() && this.TrialPayCheckCountry() && !Profile.Instance.IsBeginnerSaleAvailable()) || GarageUI.debugForceShowTrialPay;
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x0000D1CD File Offset: 0x0000B3CD
	private void ShowGamepadControls()
	{
		ScreenManager.Instance.OpenPopup("ControlsUI", true);
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
	private bool TrialPayCheckRevenue()
	{
		return Hub.Instance.LoginManager.LocalUser.Revenue == 0;
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0006FEE0 File Offset: 0x0006E0E0
	private bool TrialPayCheckCountry()
	{
		string text = global::EB.Version.GetCountry().ToString().ToLower();
		char[] array = new char[] { ',' };
		string[] array2 = Tuning.Instance.TrialPayCountries.Split(array, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text2 in array2)
		{
			if (text2.ToLower().Equals("all") || text2.ToLower().Equals(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0000D1F9 File Offset: 0x0000B3F9
	private bool TrialPayCheckCohortDate()
	{
		return global::EB.Time.Now - Hub.Instance.LoginManager.LocalUser.CohortDate > Tuning.Instance.TrialPayTime;
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x0000D221 File Offset: 0x0000B421
	private bool ShouldShowChartboost()
	{
		return Tuning.Instance.EnableChartboost && !GarageUI._initialLoad;
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0000CD2E File Offset: 0x0000AF2E
	private void OnBannerStateChange()
	{
		this.InitializeBanner();
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x0000D23D File Offset: 0x0000B43D
	private void SetTrayNotifications()
	{
		this._mainTrayBadge.Notifications = this._messageBadge.Notifications + this._prizeBadge.Notifications + this._tournmentBadge.Notifications;
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0006FF6C File Offset: 0x0006E16C
	private IEnumerator OpenTrayOnFirstLoad()
	{
		this.OnTrayMenuClicked(base.gameObject);
		yield return new WaitForSeconds(Tuning.Instance.GarageTrayOpenSeconds);
		if (this._trayMenuOpen)
		{
			this.OnTrayMenuClicked(base.gameObject);
		}
		yield break;
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0006FF88 File Offset: 0x0006E188
	private void EnableGlow(GameObject parent)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(parent, "glow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, true);
		}
		base.StartCoroutine(this.DisableAfterSeconds(objectExactMatch, 1f));
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0006FFC8 File Offset: 0x0006E1C8
	private IEnumerator DisableAfterSeconds(GameObject aGameObject, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (aGameObject != null)
		{
			NGUITools.SetActive(aGameObject, false);
		}
		yield break;
	}

	// Token: 0x0400124F RID: 4687
	private const int HOLIDAY_HOOD_DECAL_HASH = -1444774063;

	// Token: 0x04001250 RID: 4688
	private const int HOLIDAY_BODY_DECAL_HASH = -1444774062;

	// Token: 0x04001251 RID: 4689
	private const int secondsInDay = 86400;

	// Token: 0x04001252 RID: 4690
	private Dictionary<GarageUI.TOURNAMENT_STATUS, Vector3> _tournamentTabLocations = new Dictionary<GarageUI.TOURNAMENT_STATUS, Vector3>
	{
		{
			GarageUI.TOURNAMENT_STATUS.NONE,
			new Vector3(210f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.LIVE,
			new Vector3(-35f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.CALCULATING_RESULTS,
			new Vector3(-156f, 36f, 0f)
		},
		{
			GarageUI.TOURNAMENT_STATUS.ENDED,
			new Vector3(70f, 36f, 0f)
		}
	};

	// Token: 0x04001253 RID: 4691
	private GameObject _tournamentSliderGameObj;

	// Token: 0x04001254 RID: 4692
	private GameObject _tournamentTabGameObj;

	// Token: 0x04001255 RID: 4693
	private GameObject _trialSliderGameObj;

	// Token: 0x04001256 RID: 4694
	private UIButton _tournamentButton;

	// Token: 0x04001257 RID: 4695
	private UITexture _tournamentBgTexture;

	// Token: 0x04001258 RID: 4696
	private UITexture _tournamentIconTexture;

	// Token: 0x04001259 RID: 4697
	private UILabel _tournamentTitleLabel;

	// Token: 0x0400125A RID: 4698
	private UILabel _tournamentDescLabel;

	// Token: 0x0400125B RID: 4699
	private Dictionary<GarageUI.PRIZE_STATUS, Vector3> _prizeTabLocations = new Dictionary<GarageUI.PRIZE_STATUS, Vector3>
	{
		{
			GarageUI.PRIZE_STATUS.NONE,
			new Vector3(210f, 110f, 0f)
		},
		{
			GarageUI.PRIZE_STATUS.PRIZE,
			new Vector3(70f, 110f, 0f)
		}
	};

	// Token: 0x0400125C RID: 4700
	private Dictionary<GarageUI.MESSAGE_STATUS, Vector3> _messageTabLocations = new Dictionary<GarageUI.MESSAGE_STATUS, Vector3>
	{
		{
			GarageUI.MESSAGE_STATUS.NONE,
			new Vector3(210f, 184f, 0f)
		},
		{
			GarageUI.MESSAGE_STATUS.MESSAGE,
			new Vector3(70f, 184f, 0f)
		}
	};

	// Token: 0x0400125D RID: 4701
	private Dictionary<GarageUI.TRIAL_PLAY_STATUS, Vector3> _trialTabLocations = new Dictionary<GarageUI.TRIAL_PLAY_STATUS, Vector3>
	{
		{
			GarageUI.TRIAL_PLAY_STATUS.HIDE,
			new Vector3(220f, 0f, 0f)
		},
		{
			GarageUI.TRIAL_PLAY_STATUS.SHOW,
			new Vector3(-95f, 0f, 0f)
		},
		{
			GarageUI.TRIAL_PLAY_STATUS.SHOW_SALE_ON,
			new Vector3(-95f, -45f, 0f)
		}
	};

	// Token: 0x0400125E RID: 4702
	private UIButton _prizeButton;

	// Token: 0x0400125F RID: 4703
	private UITexture _prizeIconTexture;

	// Token: 0x04001260 RID: 4704
	private UIButton _messageButton;

	// Token: 0x04001261 RID: 4705
	private UITexture _messageIconTexture;

	// Token: 0x04001262 RID: 4706
	private UITexture _motdIconTexture;

	// Token: 0x04001263 RID: 4707
	private UITexture _gamecenterIconTexture;

	// Token: 0x04001264 RID: 4708
	private UITexture _leaderboardsIconTexture;

	// Token: 0x04001265 RID: 4709
	private UITexture _achievementsIconTexture;

	// Token: 0x04001266 RID: 4710
	private UITexture _challengesIconTexture;

	// Token: 0x04001267 RID: 4711
	private UITexture _gachaIconTexture;

	// Token: 0x04001268 RID: 4712
	private UITexture _trayMenuIconTexture;

	// Token: 0x04001269 RID: 4713
	private GameObject _banner;

	// Token: 0x0400126A RID: 4714
	private GameObject _begginerSaleContainer;

	// Token: 0x0400126B RID: 4715
	private GameObject _premiumAccountContainer;

	// Token: 0x0400126C RID: 4716
	private string _bannerTimerText;

	// Token: 0x0400126D RID: 4717
	private UILabel _begginerSaleTimerLabel;

	// Token: 0x0400126E RID: 4718
	private bool _bannerInitialized;

	// Token: 0x0400126F RID: 4719
	private GameObject _badgeObj;

	// Token: 0x04001270 RID: 4720
	private GameObject _raceWarsInfoTab;

	// Token: 0x04001271 RID: 4721
	private GameObject _raceWarsTimerObj;

	// Token: 0x04001272 RID: 4722
	private bool _trayMenuOpen;

	// Token: 0x04001273 RID: 4723
	private NotificationBadge _messageBadge;

	// Token: 0x04001274 RID: 4724
	private NotificationBadge _prizeBadge;

	// Token: 0x04001275 RID: 4725
	private NotificationBadge _tournmentBadge;

	// Token: 0x04001276 RID: 4726
	private NotificationBadge _mainTrayBadge;

	// Token: 0x04001277 RID: 4727
	private List<string> texturesLoaded = new List<string>();

	// Token: 0x04001278 RID: 4728
	private bool _motdOnDemand;

	// Token: 0x04001279 RID: 4729
	public static bool debugForceShowTrialPay;

	// Token: 0x0400127A RID: 4730
	private static bool _initialLoad = true;

	// Token: 0x0400127B RID: 4731
	private static GarageUI.TOURNAMENT_STATUS _tournmentStatus;

	// Token: 0x0400127C RID: 4732
	public float trayMenuDeltaY = 430f;

	// Token: 0x0400127D RID: 4733
	public float gameCenterDeltaY_iOS = 290f;

	// Token: 0x0400127E RID: 4734
	public float gameCenterDeltaY_Android = 220f;

	// Token: 0x0400127F RID: 4735
	private static int LastSeenMOTD;

	// Token: 0x04001280 RID: 4736
	private static bool motdAvailable = true;

	// Token: 0x04001281 RID: 4737
	private static object _tournamentUpdate;

	// Token: 0x04001282 RID: 4738
	private bool _forceUpdate;

	// Token: 0x020002AF RID: 687
	public enum TOURNAMENT_STATUS
	{
		// Token: 0x04001285 RID: 4741
		NONE,
		// Token: 0x04001286 RID: 4742
		LIVE,
		// Token: 0x04001287 RID: 4743
		CALCULATING_RESULTS,
		// Token: 0x04001288 RID: 4744
		ENDED
	}

	// Token: 0x020002B0 RID: 688
	public enum PRIZE_STATUS
	{
		// Token: 0x0400128A RID: 4746
		NONE,
		// Token: 0x0400128B RID: 4747
		PRIZE
	}

	// Token: 0x020002B1 RID: 689
	public enum MESSAGE_STATUS
	{
		// Token: 0x0400128D RID: 4749
		NONE,
		// Token: 0x0400128E RID: 4750
		MESSAGE
	}

	// Token: 0x020002B2 RID: 690
	public enum TRIAL_PLAY_STATUS
	{
		// Token: 0x04001290 RID: 4752
		HIDE,
		// Token: 0x04001291 RID: 4753
		SHOW,
		// Token: 0x04001292 RID: 4754
		SHOW_SALE_ON
	}
}
