using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002CD RID: 717
public class MapUI : MonoBehaviour
{
	// Token: 0x17000317 RID: 791
	// (get) Token: 0x0600124A RID: 4682 RVA: 0x0000D865 File Offset: 0x0000BA65
	public static MapUI Instance
	{
		get
		{
			return MapUI._instance;
		}
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x00074B30 File Offset: 0x00072D30
	private void Awake()
	{
		MapUI._instance = this;
		this.OrigLabelColor = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[0], "Label")).color;
		this._transitioning = false;
		this._ignoreInput = false;
		this._pinkSlipRaceClicked = false;
		this._emitter = base.GetComponent<AudioEmitter>();
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x00074B8C File Offset: 0x00072D8C
	private void Start()
	{
		this._raceCompletedFlagGameObj = Util.GetObjectExactMatch(base.gameObject, "RaceCompletedFlag");
		this._BGSelected = Util.GetObjectExactMatch(this._raceSelector, "BG_Selected");
		this._heistHardRewardGameObj = Util.GetObjectExactMatch(base.gameObject, "heistHardReward");
		this._raceWarsInfoTab = Util.GetObjectExactMatch(base.gameObject, "RaceWarsInfoTab");
		this._raceWarsPopupBtn = Util.GetObjectExactMatch(base.gameObject, "RaceWarsMaximizeChallenge");
		this._rwChallengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		if (RaceWarsManager.Instance.ShouldDisplayInfoTab())
		{
			OnlineRaceManager.Instance.ResetTimer();
			NGUITools.SetActive(this._raceWarsInfoTab, true);
			if (this._rwChallengeInfo.challengeDisplayedTime != 0)
			{
				NGUITools.SetActive(this._raceWarsPopupBtn, true);
			}
			else
			{
				NGUITools.SetActive(this._raceWarsPopupBtn, false);
			}
			foreach (string text in RaceDB.GetRaceIds(RaceDB.RACE_MODE.ONLINE))
			{
				MapManager.Instance.HideOnMap(text);
			}
		}
		else
		{
			NGUITools.SetActive(this._raceWarsInfoTab, false);
			NGUITools.SetActive(this._raceWarsPopupBtn, false);
		}
		this._zoomIcon = this._zoomButton.GetComponentInChildren<UISprite>();
		global::EB.Sequence.Component.Activate(base.gameObject, "MapUIOpened", typeof(SequenceEvent_GameEvent));
		this._infoPanel.GetComponent<UIAnchor>().enabled = false;
		this._infoPanelOrigLoc = this._infoPanel.transform.localPosition;
		this._infoPanel.transform.localPosition = new Vector3(0f, -784f, 0f);
		foreach (MapIcon mapIcon in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			mapIcon.Initialize();
		}
		MapManager.Instance.LerpRegionColors(false, 1f);
		MapManager.Instance.CalculateMapBounds();
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB.raceID.StartsWith("special"))
		{
			this.UpdateNonRaceInfo(raceDB);
		}
		else
		{
			this.UpdateRaceInfo(raceDB);
		}
		NGUITools.SetActive(this._overlayPanel, false);
		NGUITools.SetActive(this._heistHardRewardGameObj, false);
		this.SetInitialColor();
		this._zoomIcon.enabled = false;
		NGUITools.SetActive(this._raceCompletedFlagGameObj, false);
		base.StartCoroutine(this.WaitToAnimateIn(2f));
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x0000D86C File Offset: 0x0000BA6C
	private void Update()
	{
		this.ManageRWChallengeTimeOut();
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00074E1C File Offset: 0x0007301C
	private void ManageRWChallengeTimeOut()
	{
		if (!Tuning.Instance.RaceWarsToggle || !RaceWarsManager.Instance.RaceWarsOn)
		{
			return;
		}
		if ((float)RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() < 0f && !RaceWarsTimeExpiredPopupUI._timeoutOpen && RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime != 0)
		{
			RaceWarsTimeExpiredPopupUI._timeoutOpen = true;
			if (ScreenManager.Instance.IsScreenOpen("RaceWarsChallengePopupUI"))
			{
				ScreenManager.Instance.CloseScreen("RaceWarsChallengePopupUI");
			}
			ScreenManager.Instance.OpenPopup("RaceWarsTimeExpiredPopupUI", true);
			NGUITools.SetActive(this._raceWarsPopupBtn, false);
		}
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00074EC8 File Offset: 0x000730C8
	private IEnumerator WaitToAnimateIn(float delay)
	{
		this._transitioning = false;
		yield return new WaitForEndOfFrame();
		foreach (MapIcon mi in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			mi.transform.localScale = Vector3.zero;
		}
		this._zoomButtonOrigLoc = this._zoomButton.transform.localPosition;
		this._zoomButton.GetComponent<UIAnchor>().enabled = false;
		this._zoomButton.transform.localPosition = new Vector3(this._zoomButtonOrigLoc.x - 300f, this._zoomButtonOrigLoc.y, this._zoomButtonOrigLoc.z);
		this._zoomIcon.enabled = true;
		this.Show(delay);
		yield return new WaitForSeconds(1f);
		this.DisplayMapElements(true);
		if (Tuning.Instance.RaceWarsToggle && RaceWarsManager.Instance.RaceWarsOn && this._rwChallengeInfo.shouldDisplayChallenge && TutorialManager.Instance.IsTutorialCompleted())
		{
			ScreenManager.Instance.OpenScreen("RaceWarsChallengePopupUI", true);
		}
		yield break;
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x00074EF4 File Offset: 0x000730F4
	public void Show(float delay)
	{
		AnimatePosition.Do(this._zoomButton, EZAnimation.ANIM_MODE.To, this._zoomButtonOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay + 0.25f, null, null);
		AnimatePosition.Do(this._infoPanel, EZAnimation.ANIM_MODE.To, this._infoPanelOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00074F58 File Offset: 0x00073158
	public void Hide(float delay)
	{
		AnimatePosition.Do(this._infoPanel, EZAnimation.ANIM_MODE.By, new Vector3(0f, -400f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
		AnimatePosition.Do(this._zoomButton, EZAnimation.ANIM_MODE.To, new Vector3(this._zoomButtonOrigLoc.x - 300f, this._zoomButtonOrigLoc.y, this._zoomButtonOrigLoc.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00074FE8 File Offset: 0x000731E8
	private void DisplayMapElements(bool show)
	{
		global::EB.Debug.LogWarning("DisplayMapElements: " + show, new object[0]);
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("MapElement"))
		{
			Vector3 vector = ((!show) ? Vector3.zero : new Vector3(150f, 150f, 0f));
			Vector3 vector2 = ((!show) ? Vector3.zero : new Vector3(150f, 150f, 0f));
			Vector3 vector3 = ((!show) ? (Vector3.up * 100f) : (Vector3.up * -100f));
			if (show)
			{
				gameObject.transform.localScale = Vector3.zero;
				if (gameObject.GetComponent<MapIcon>().IsSelected)
				{
					AnimateScale.Do(gameObject, EZAnimation.ANIM_MODE.To, vector, new EZAnimation.Interpolator(EZAnimation.quarticOut), global::UnityEngine.Random.Range(0.3f, 0.5f), global::UnityEngine.Random.Range(0f, 0.6f), null, null);
					gameObject.GetComponent<MapIcon>().Select(true);
					global::UnityEngine.Debug.LogWarning("Selected mapicon = " + gameObject.name, gameObject.gameObject);
				}
				else
				{
					AnimateScale.Do(gameObject, EZAnimation.ANIM_MODE.To, vector2, new EZAnimation.Interpolator(EZAnimation.quarticOut), global::UnityEngine.Random.Range(0.3f, 0.5f), global::UnityEngine.Random.Range(0f, 0.6f), null, null);
				}
			}
			else
			{
				gameObject.transform.localScale = new Vector3(150f, 150f, 0f);
				if (gameObject.GetComponent<MapIcon>().IsSelected)
				{
					AnimateScale.Do(gameObject, EZAnimation.ANIM_MODE.To, vector, new EZAnimation.Interpolator(EZAnimation.linear), 0.4f, 0f, null, null);
				}
				else
				{
					AnimateScale.Do(gameObject, EZAnimation.ANIM_MODE.To, vector2, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
				}
			}
		}
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x000751E4 File Offset: 0x000733E4
	private void OnRaceClicked()
	{
		if (this._ignoreInput)
		{
			return;
		}
		Telemetry.Event("map/" + this._currentMapInfo.mapId, 1, null);
		if (this._currentMapInfo.raceType == MapDBObject.RaceType.NonRaceExternalLink)
		{
			this.ProcessLink(this._currentMapInfo);
			return;
		}
		int num = (int)(Profile.Instance.Recipe.CarClass + 1);
		int @class = (int)MapManager.GetClass(this._currentMapInfo.mapId);
		bool flag = num == @class;
		bool flag2 = this._currentRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK;
		if (flag2)
		{
			if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && flag)
			{
				ScreenManager.Instance.OpenScreen("MyCarsUI", false);
				UICameraController.Instance.SelectionMade("MY_CARS");
				ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
				return;
			}
			if (!TournamentManager.Instance.Latest.IsActive())
			{
				global::EB.Debug.Log("Trials not active. Sending to race wars", new object[0]);
				return;
			}
		}
		bool flag3 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.DAILY;
		if (num != @class && !flag3)
		{
			ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format((@class != 6) ? "ID_UI_MAP_CAR_REQUIRED_DESC" : "ID_UI_MAP_PROMOTE_REQUIRED_DESC", new object[] { @class }), true, null);
		}
		else
		{
			CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(Profile.Instance.CurrentRaceId);
			if (storyCar != null && Profile.Instance.ActiveRecipeHash != storyCar.hash)
			{
				ScreenManager.Instance.ShowConfirmation("ID_UI_MAP_CAR_REQUIRED_TITLE", Localizer.Format("ID_UI_MAP_STORY_CAR_REQUIRED_DESC", new object[] { storyCar.friendlyName }), true, null);
			}
			else
			{
				bool flag4 = RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.ONLINE;
				bool flag5 = ((!flag4 || !Tuning.Instance.UseOnlineFuel) ? (Profile.Instance.Energy > 0) : (Profile.Instance.OnlineFuel > 0));
				if (!Tuning.Instance.DailyRacesCostFuel && flag3)
				{
					flag5 = true;
				}
				if (flag5)
				{
					this._ignoreInput = true;
					this.Hide(0f);
					this.DisplayMapElements(false);
					if (Hub.Instance.LoginManager.LoginState == LoginState.LoggedIn && flag4)
					{
						bool flag6 = false;
						if (OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0)
						{
							int num2 = OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now;
							flag6 = num2 <= 0 || OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST;
						}
						if (flag6)
						{
							GameObject gameObject = ScreenManager.Instance.OpenPopup("StreakEndedUI", true);
							StreakEndedUI component = gameObject.GetComponent<StreakEndedUI>();
							component.SetCallback(delegate(PopupScript.CALLBACK_BUTTON cbButton)
							{
								global::UnityEngine.Debug.Log("streak ended UI callback: " + cbButton.ToString());
								if (cbButton != PopupScript.CALLBACK_BUTTON.CLOSE)
								{
									base.StartCoroutine(this.GetOnlineRecipes());
								}
								else
								{
									this.Show(0f);
									this.DisplayMapElements(true);
									this._ignoreInput = false;
								}
							});
						}
						else
						{
							base.StartCoroutine(this.GetOnlineRecipes());
						}
					}
					else if (RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
					{
						this._pinkSlipRaceClicked = true;
						global::EB.Sequence.Component.Activate(base.gameObject, "StartBossPinkSlipSequence", typeof(SequenceEvent_GameEvent));
					}
					else
					{
						global::EB.Sequence.Component.Activate(base.gameObject, "OnMapRaceClicked", typeof(SequenceEvent_GameEvent));
						this.StartRace();
					}
				}
				else
				{
					AudioControl.PlayOutOfFuel();
					OutOfFuelUI.Source = this._currentMapInfo.mapId;
					GameObject gameObject2 = ScreenManager.Instance.OpenPopup("OutOfFuelUI", true);
					if (gameObject2 != null)
					{
						OutOfFuelUI component2 = gameObject2.GetComponent<OutOfFuelUI>();
						if (component2 != null)
						{
							OutOfFuelUI.FuelType fuelType = ((!flag4) ? OutOfFuelUI.FuelType.Energy : OutOfFuelUI.FuelType.OnlineFuel);
							component2.Init(fuelType);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x000755A4 File Offset: 0x000737A4
	private void ProcessLink(MapDBObject.MapInfo _mapInfo)
	{
		if (_mapInfo.mapId == "special_movies")
		{
			Application.OpenURL(Tuning.Instance.PROMO_URL_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_trailer")
		{
			Application.OpenURL(Tuning.Instance.URL_TRAILER_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_soundtrack")
		{
			Application.OpenURL(Tuning.Instance.URL_SOUNDTRACK_GOOGLE);
		}
		else if (_mapInfo.mapId == "special_amc")
		{
			Application.OpenURL(Tuning.Instance.URL_AMC_GOOGLE);
		}
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x00075650 File Offset: 0x00073850
	private void StartRace()
	{
		bool flag = RaceDB.GetRaceMode(this._currentMapInfo.mapId) == RaceDB.RACE_MODE.ONLINE;
		bool flag2 = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.DAILY;
		bool flag3;
		if (flag2 && !Tuning.Instance.DailyRacesCostFuel)
		{
			flag3 = true;
		}
		else if (flag)
		{
			flag3 = Profile.Instance.UseOnlineFuel(1, Profile.Instance.CurrentRaceId);
			OnlineRaceManager.Instance.ResetTimer();
			OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
			int num = Mathf.RoundToInt((float)RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForLoss, Profile.Instance.RespectPoints));
			if (num < 0)
			{
				num += Mathf.RoundToInt((float)num * OnlineRaceManager.Instance.Multiplier);
				Profile.Instance.AddFailsafeRespect(num);
			}
		}
		else
		{
			flag3 = Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId);
		}
		if (flag3)
		{
			UICameraController.Instance.RaceHit();
			ScreenManager.Instance.ClearPersistentScreens();
			if (Tuning.Instance.RaceWarsToggle && TutorialManager.Instance.IsTutorialCompleted() && Profile.Instance.IsRaceWon("e_story_06"))
			{
				this._rwChallengeInfo.racesBeforeChallenge++;
			}
		}
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x000757B0 File Offset: 0x000739B0
	private IEnumerator GetOnlineRecipes()
	{
		RaceDB.RaceData raceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		yield return OnlineRaceManager.Instance.FindCar(MapManager.GetCarClassFromRaceClass(raceData.raceClass), delegate(CarManager.CarRecord selectedRecord)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (selectedRecord != null)
			{
				selectedRecord.recipe.SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION));
				selectedRecord.recipe.SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, Profile.Instance.Recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
				selectedRecord.recipe.SanitizeRecipe();
				CarManager.Instance.OnlinePlayerRecord = selectedRecord;
				this.StartRace();
			}
			else
			{
				this._ignoreInput = false;
				global::UnityEngine.Debug.LogWarning("No player recipes found that matches quartermile times");
				ScreenManager.Instance.ShowError("ID_UI_ERROR_ONLINE_RECIPE", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					this.Show(0f);
					this.DisplayMapElements(true);
				});
			}
		});
		yield break;
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x0000D874 File Offset: 0x0000BA74
	public void LoadRace()
	{
		ScreenManager.Instance.CloseAllScreens();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x0000D89A File Offset: 0x0000BA9A
	public void UpdateInfoPanel(MapDBObject.MapInfo selectedMap)
	{
		this._currentRace = this.GetCurrentRace(selectedMap);
		if (selectedMap.raceType == MapDBObject.RaceType.NonRaceExternalLink)
		{
			this.UpdateNonRaceInfo(this._currentRace);
			return;
		}
		this.UpdateRaceInfo(this._currentRace);
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x000757CC File Offset: 0x000739CC
	public void UpdateNonRaceInfo(RaceDB.RaceData selectedRace)
	{
		global::EB.Debug.Log("UPDATING NON RACE INFO", new object[0]);
		NGUITools.SetActive(this._raceCompletedFlagGameObj, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		if (selectedRace.raceID.Equals("special_soundtrack"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_LISTEN";
		}
		else if (selectedRace.raceID.Equals("special_movies"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = Localizer.GetString(Tuning.Instance.PROMO_BUTTON);
		}
		else if (selectedRace.raceID.Equals("special_amc"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_GO";
		}
		else if (selectedRace.raceID.Equals("special_trailer"))
		{
			Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_WATCH";
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "RewardOnline"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "FLAG_scale"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "StreakEnded"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "STREAK"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		Util.GetObjectExactMatch(base.gameObject, "DETAILED_DESCRIPTION").transform.localPosition = new Vector3(-284f, 151f, 0f);
		this._selectorBack_btn.enabled = false;
		this._selectorNext_btn.enabled = false;
		this._classFlag.color = Color.clear;
		this._classTitle.text = string.Empty;
		if (selectedRace.raceID.Equals("special_movies"))
		{
			this._description.text = Localizer.GetString(Tuning.Instance.PROMO_TITLE);
			this._detailedDescription.text = Localizer.GetString(Tuning.Instance.PROMO_DESCRIPTION);
		}
		else
		{
			this._description.text = selectedRace.title;
			this._detailedDescription.text = Localizer.GetString("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION");
		}
		if (!this._usedRaceThumbnails.Contains(selectedRace.raceIcon))
		{
			this._usedRaceThumbnails.Add(selectedRace.raceIcon);
		}
		global::EB.Debug.Log("Loading thumbnail: " + selectedRace.raceIcon, new object[0]);
		TexturePoolManager.Instance.LoadTexture(selectedRace.raceIcon, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
		this._raceSelector.SetActive(false);
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = false;
		this._softReward.text = string.Empty;
		this._hardReward.text = string.Empty;
		this.SetDifficulty(0);
		this.SetClass(RaceDB.GetRaceDB(selectedRace.raceID).raceClass);
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x00075B24 File Offset: 0x00073D24
	public void UpdateRaceInfo(RaceDB.RaceData selectedRace)
	{
		if (selectedRace == null)
		{
			return;
		}
		NGUITools.SetActive(this._raceCompletedFlagGameObj, Profile.Instance.IsRaceWon(selectedRace.raceID));
		global::EB.Debug.Log("UPDATING RACE INFO", new object[0]);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_RACE";
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "RewardOnline");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "STREAK");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "StreakEnded");
		bool flag = false;
		int num = (int)(Profile.Instance.Recipe.CarClass + 1);
		int @class = (int)MapManager.GetClass(this._currentMapInfo.mapId);
		bool flag2 = num == @class;
		if (selectedRace.raceMode != RaceDB.RACE_MODE.ONLINE)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), true);
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
		}
		else
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch3, true);
			bool flag3 = (OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST || OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now <= 0) && OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0;
			NGUITools.SetActive(objectExactMatch4, flag3);
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			flag = TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId);
			this._showRaceSelector = false;
			bool flag4 = flag && TournamentManager.Instance.Latest.IsActive() && flag2;
			NGUITools.SetActive(this._raceCompletedFlagGameObj, flag4);
			if (TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.IsActive())
			{
				this.SetupClosedTestTrack();
			}
			else if (!flag || !flag2)
			{
				this.SetupActiveTestTrack(selectedRace);
			}
			else
			{
				this.SetupCompletedTestTrack();
			}
		}
		else
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		}
		if ((selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && (!flag || !flag2) && TournamentManager.Instance.Latest.IsActive()) || selectedRace.raceMode != RaceDB.RACE_MODE.TEST_TRACK)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), true);
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "FLAG_scale"), true);
		Util.GetObjectExactMatch(base.gameObject, "DETAILED_DESCRIPTION").transform.localPosition = new Vector3(-239f, 151f, 0f);
		this._selectorBack_btn.enabled = false;
		this._selectorNext_btn.enabled = false;
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorBack_btn.gameObject, "Background"));
		UISlicedSprite uislicedSprite2 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorBack_btn.gameObject, "Arrow"));
		uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 0.25f);
		uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 0.12f);
		UISlicedSprite uislicedSprite3 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Background"));
		UISlicedSprite uislicedSprite4 = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Arrow"));
		uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 0.25f);
		uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 0.12f);
		this._classFlag.color = Tuning.Instance.TierColors[Mathf.Clamp(selectedRace.raceClass - MapManager.Class.ONE, 0, 10)];
		UILabel classTitle = this._classTitle;
		int raceClass = (int)selectedRace.raceClass;
		classTitle.text = raceClass.ToString();
		this._description.text = selectedRace.title;
		CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(selectedRace.raceID);
		if (storyCar == null)
		{
			this._detailedDescription.text = Localizer.GetString("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION");
		}
		else
		{
			this._detailedDescription.text = Localizer.Format("ID_UI_" + selectedRace.raceID.ToUpper() + "_DESCRIPTION", new object[] { storyCar.friendlyName });
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && flag2)
		{
			this._detailedDescription.text = "ID_UI_MAP_SUCCESSFULLY_COMPLETED";
		}
		else if (selectedRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK && !TournamentManager.Instance.Latest.IsActive())
		{
			UIUtils.SetLabelContents(this._detailedDescription.gameObject, "ID_UI_MAP_TEST_TRACK_CLOSED");
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			if (selectedRace.raceID == "d_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_E_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "c_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_D_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "b_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_C_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "a_boss_pink_slip_01")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_B_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else if (selectedRace.raceID == "a_boss_pink_slip_02")
			{
				this._detailedDescription.text = Localizer.GetString("ID_UI_A_BOSS_PINK_SLIP_01_DESCRIPTION");
			}
			else
			{
				global::EB.Debug.LogError("Current RaceID does not match any valid pink slip race ID! RaceID = {0}", new object[] { selectedRace.raceID });
			}
		}
		if (!this._usedRaceThumbnails.Contains(selectedRace.raceIcon))
		{
			this._usedRaceThumbnails.Add(selectedRace.raceIcon);
		}
		TexturePoolManager.Instance.LoadTexture(selectedRace.raceIcon, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
		if (this._showRaceSelector)
		{
			this._raceSelector.SetActive(true);
			if (this._showRaceSelectorArrows)
			{
				if (this._currentRaceIndex == 0)
				{
					if (this._currentMapInfo.raceIDList.Count > 1 && (Profile.Instance.IsRaceWon(RaceDB.GetRaceDB(this._currentMapInfo.raceIDList[this._currentRaceIndex]).raceID) || selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE))
					{
						this._selectorNext_btn.enabled = true;
						uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 1f);
						uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 1f);
					}
				}
				else if (this._currentRaceIndex < this._currentMapInfo.raceIDList.Count - 1)
				{
					this._selectorBack_btn.enabled = true;
					uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 1f);
					if (Profile.Instance.IsRaceWon(RaceDB.GetRaceDB(this._currentMapInfo.raceIDList[this._currentRaceIndex]).raceID) || selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE)
					{
						this._selectorNext_btn.enabled = true;
						uislicedSprite3.color = new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 1f);
						uislicedSprite4.color = new Color(uislicedSprite4.color.r, uislicedSprite4.color.g, uislicedSprite4.color.b, 1f);
					}
				}
				else
				{
					this._selectorBack_btn.enabled = true;
					uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 1f);
				}
				this._prevRaceBtnColor = uislicedSprite.color;
				this._nextRaceBtnColor = uislicedSprite3.color;
			}
			else
			{
				this._selectorNext_btn.gameObject.SetActive(false);
				this._selectorBack_btn.gameObject.SetActive(false);
			}
		}
		else
		{
			this.TurnOffRaceSelector();
		}
		if (this._raceSelector.activeSelf)
		{
			if (this._currentRaceIndex == this._currentMapInfo.raceIDList.Count)
			{
				this._currentRaceIndex--;
			}
			Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[this._LastIndex], "Label")).color = this.OrigLabelColor;
			this._LastIndex = this._currentRaceIndex;
			if (this._BGSelectedAnim != null)
			{
				this._BGSelectedAnim.End();
			}
			int count = this._currentMapInfo.raceIDList.Count;
			this.newestRaceIndex = 0;
			int num2 = 0;
			for (int i = 0; i < this._raceSelectorContainers.Count; i++)
			{
				if (count < i + 1)
				{
					this._raceSelectorContainers[i].SetActive(false);
				}
				else
				{
					num2++;
					this._raceSelectorContainers[i].SetActive(true);
					if (selectedRace.raceMode == RaceDB.RACE_MODE.CHALLENGE)
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(false);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(true);
					}
					else if (this._currentRaceIndex > i)
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(false);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(true);
						this.newestRaceIndex = i + 1;
					}
					else if (!Profile.Instance.IsRaceWon(selectedRace.raceID))
					{
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Locked").SetActive(true);
						Util.GetObjectExactMatch(this._raceSelectorContainers[i], "Label").SetActive(false);
					}
				}
			}
			Util.GetObjectExactMatch(this._raceSelectorContainers[this.newestRaceIndex], "Locked").SetActive(false);
			Util.GetObjectExactMatch(this._raceSelectorContainers[this.newestRaceIndex], "Label").SetActive(true);
			int num3 = Mathf.Min(this._currentRaceIndex + 1, count);
			this._BGSelected.transform.parent = this._raceSelectorContainers[this._currentRaceIndex].transform;
			this._BGSelectedAnim = AnimatePosition.Do(this._BGSelected, EZAnimation.ANIM_MODE.FromTo, new Vector3(-1.86f, 1.4f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
			{
				Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._raceSelectorContainers[this._currentRaceIndex], "Label")).color = Color.black;
			}));
			this.PositionRaceSelector(num2);
		}
		if (selectedRace.RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			int num4 = 0;
			if (!int.TryParse(selectedRace.heistReward, out num4))
			{
				num4 = 0;
			}
			this._softReward.text = ((!Profile.Instance.IsRaceWon(selectedRace.raceID)) ? (selectedRace.softReward + num4).ToString("###,##0") : selectedRace.softReward2.ToString("###,##0"));
			int num5 = 0;
			if (!Profile.Instance.IsRaceWon(selectedRace.raceID) && int.TryParse(selectedRace.heistHardCurrencyReward, out num5))
			{
				this._hardReward.text = num5.ToString("###,##0");
			}
			NGUITools.SetActive(this._heistHardRewardGameObj, num5 != 0);
		}
		else
		{
			this._softReward.text = ((!Profile.Instance.IsRaceWon(selectedRace.raceID)) ? selectedRace.softReward.ToString("###,##0") : selectedRace.softReward2.ToString("###,##0"));
			NGUITools.SetActive(this._heistHardRewardGameObj, false);
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			UIUtils.SetLabelContents(objectExactMatch3, Localizer.Format("ID_UI_MAP_CURRENT_STREAK", new object[] { OnlineRaceManager.Instance.GetOnlineRaceTotalStreak().ToString("###,##0") }));
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch2, "Bonus"), Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { OnlineRaceUIHelper.GetDisplayBonusForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() + 1) }));
			float multiplierForStreak = OnlineRaceUIHelper.GetMultiplierForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() + 1);
			float num6 = (float)((Profile.Instance.TotalWon(selectedRace.raceID) <= 0) ? selectedRace.xpReward : selectedRace.xpReward2);
			num6 *= Tuning.Instance.RaceXpMultiplier;
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch2, "TotalXp"), Mathf.RoundToInt(num6 * multiplierForStreak).ToString("###,##0"));
			UIUtils.SetLabelContents(Util.GetObjectExactMatch(objectExactMatch2, "TotalRespect"), Mathf.RoundToInt((float)selectedRace.respectReward * multiplierForStreak).ToString("###,##0"));
		}
		this._playerQuartermileTime = Profile.Instance.QuarterMileTime;
		bool flag5 = selectedRace.AiCarType == RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS;
		int difficulty = this.GetDifficulty(selectedRace, flag5);
		this.SetDifficulty(difficulty);
		this.SetClass(RaceDB.GetRaceDB(selectedRace.raceID).raceClass);
		global::EB.Sequence.Component.Activate(base.gameObject, selectedRace.raceID, typeof(SequenceEvent_OnRaceSelected));
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x00076ACC File Offset: 0x00074CCC
	private void SetupActiveTestTrack(RaceDB.RaceData selectedRace)
	{
		this._currentRaceIndex = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TestTrackReward");
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(objectExactMatch, true);
		int count = this._currentMapInfo.raceIDList.Count;
		int carProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "ProgressDisplay");
		int epforTestTrack = TournamentManager.Instance.GetEPForTestTrack(RaceDB.GetRaceDB(selectedRace.raceID).raceClass, this._currentRaceIndex);
		UIUtils.SetLabelContents(objectExactMatch2, Localizer.FormatNumber((float)epforTestTrack, true));
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x00076B84 File Offset: 0x00074D84
	private void SetupCompletedTestTrack()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TestTrackReward");
		this.TurnOffRaceSelector();
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		NGUITools.SetActive(objectExactMatch, false);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ProgressDisplay");
		this._detailedDescription.text = "ID_UI_MAP_SUCCESSFULLY_COMPLETED";
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		Util.GetObjectExactMatch(objectExactMatch3, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_CHOOSE_CAR";
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x00076C28 File Offset: 0x00074E28
	private void SetupClosedTestTrack()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Difficulty"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TestTrackReward"), false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Reward"), false);
		UIUtils.SetLabelContents(this._detailedDescription.gameObject, "ID_UI_MAP_TEST_TRACK_CLOSED");
		this.TurnOffRaceSelector();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Race_btn");
		Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>().text = "ID_UI_MAP_INFO";
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0000D8CE File Offset: 0x0000BACE
	private void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._raceThumbnail.mainTexture = texture;
		}
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x00076CC0 File Offset: 0x00074EC0
	private void PositionRaceSelector(int visibleRaces)
	{
		int num = visibleRaces / 2;
		this._raceSelectorContainers[num].transform.localPosition = new Vector3(0f, this._raceSelectorContainers[num].transform.localPosition.y, 0f);
		Vector3 vector = this._raceSelectorContainers[num].transform.localPosition;
		for (int i = num + 1; i < visibleRaces; i++)
		{
			this._raceSelectorContainers[i].transform.localPosition = vector + new Vector3(44.1f, 0f, 0f);
			vector = this._raceSelectorContainers[i].transform.localPosition;
		}
		vector = this._raceSelectorContainers[num].transform.localPosition;
		for (int j = num - 1; j >= 0; j--)
		{
			this._raceSelectorContainers[j].transform.localPosition = vector + new Vector3(-44.1f, 0f, 0f);
			vector = this._raceSelectorContainers[j].transform.localPosition;
		}
		this._selectorBack_btn.transform.localPosition = this._raceSelectorContainers[0].transform.localPosition + new Vector3(-62.5f, 0f, 0f);
		this._selectorNext_btn.transform.localPosition = this._raceSelectorContainers[visibleRaces - 1].transform.localPosition + new Vector3(59.5f, 0f, 0f);
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._selectorNext_btn.gameObject, "Background"));
		Camera camera = Util.FindComponent<Camera>(Util.GetObjectExactMatch(base.transform.root.gameObject, "Camera"));
		Vector3 vector2 = camera.WorldToScreenPoint(this._selectorNext_btn.transform.position) + new Vector3(uislicedSprite.transform.localScale.x / 3f, 0f, 0f);
		Vector3 vector3 = camera.WorldToScreenPoint(this._selectorBack_btn.transform.position) + new Vector3(-uislicedSprite.transform.localScale.x / 3f, 0f, 0f);
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = true;
		uicameraController._mapNextButtonPositionX = vector2.x;
		uicameraController._mapPrevButtonPositionX = vector3.x;
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x00076F7C File Offset: 0x0007517C
	private int GetDifficulty(RaceDB.RaceData selectedRace, bool matchPlayer)
	{
		float num = selectedRace.aiTargetTime;
		float num2;
		if (selectedRace.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			CarClass.CAR_CLASS carClassFromMapClass = this.GetCarClassFromMapClass(selectedRace.raceClass);
			num = OnlineRaceManager.Instance.GetCurOnlineRaceAiQuarterMileTime(carClassFromMapClass);
			num2 = this._playerQuartermileTime - num;
		}
		else if (selectedRace.RaceType == RaceDB.RACE_TYPE.DRAG || selectedRace.RaceType == RaceDB.RACE_TYPE.DRIFT)
		{
			num2 = this._playerQuartermileTime - CarStatsDisplayHelper.Instance.GetAdjustedQuarterMileTime(null, selectedRace);
		}
		else
		{
			num2 = this._playerQuartermileTime - num;
		}
		int num3;
		if (num == -1f || matchPlayer)
		{
			num3 = 2;
		}
		else if (num2 < Tuning.Instance.RaceDifficultyThresholdEasy)
		{
			num3 = 1;
		}
		else if (num2 < Tuning.Instance.RaceDifficultyThresholdMedium)
		{
			num3 = 2;
		}
		else if (num2 < Tuning.Instance.RaceDifficultyThresholdHard)
		{
			num3 = 3;
		}
		else
		{
			num3 = 4;
		}
		return num3;
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x00077064 File Offset: 0x00075264
	public void SetDifficulty(int diff)
	{
		if (diff == 0)
		{
			this._difficulty[0].enabled = false;
			this._difficulty[1].enabled = false;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
		}
		else if (diff == 1)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = false;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_easy";
		}
		else if (diff == 2)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = false;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_medium";
			this._difficulty[1].spriteName = "difficulty_medium";
		}
		else if (diff == 3)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = true;
			this._difficulty[3].enabled = false;
			this._difficulty[0].spriteName = "difficulty_hard";
			this._difficulty[1].spriteName = "difficulty_hard";
			this._difficulty[2].spriteName = "difficulty_hard";
		}
		else if (diff == 4)
		{
			this._difficulty[0].enabled = true;
			this._difficulty[1].enabled = true;
			this._difficulty[2].enabled = true;
			this._difficulty[3].enabled = true;
			this._difficulty[0].spriteName = "difficulty_harder";
			this._difficulty[1].spriteName = "difficulty_harder";
			this._difficulty[2].spriteName = "difficulty_harder";
			this._difficulty[3].spriteName = "difficulty_harder";
		}
		this._difficulty[0].MakePixelPerfect();
		this._difficulty[1].MakePixelPerfect();
		this._difficulty[2].MakePixelPerfect();
		this._difficulty[3].MakePixelPerfect();
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x000772A8 File Offset: 0x000754A8
	private void OnBackClicked()
	{
		GameObject gameObject = GameObject.Find("TopBarUI");
		if (gameObject != null)
		{
			TopBarUI component = gameObject.GetComponent<TopBarUI>();
			if (component != null && !component.BackButtonEnabled)
			{
				return;
			}
		}
		if (UICameraController.Instance.CameraTransitionProgress != 1f || UICameraController.Instance.ZoomProgress != 1f)
		{
			return;
		}
		if (!this._zoomedOut)
		{
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
		else if (!this._transitioning)
		{
			MapManager.Class @class = MapManager.Class.ONE;
			if (!Profile.Instance.CurrentMapId.StartsWith("special"))
			{
				@class = MapManager.GetClass(Profile.Instance.CurrentMapId);
			}
			this.ZoomIn(@class);
		}
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x0007737C File Offset: 0x0007557C
	private void OnNextRaceClicked()
	{
		if (this._nextRaceBtnColor.a == 1f)
		{
			this._currentRaceIndex++;
			string text = this._currentMapInfo.raceIDList[this._currentRaceIndex];
			Profile.Instance.CurrentRaceId = text;
			this.UpdateRaceInfo(RaceDB.GetRaceDB(text));
		}
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x000773DC File Offset: 0x000755DC
	private void OnPrevRaceClicked()
	{
		if (this._prevRaceBtnColor.a == 1f)
		{
			this._currentRaceIndex--;
			string text = this._currentMapInfo.raceIDList[this._currentRaceIndex];
			Profile.Instance.CurrentRaceId = text;
			this.UpdateRaceInfo(RaceDB.GetRaceDB(text));
		}
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x0007743C File Offset: 0x0007563C
	private void OnRaceSelectorClicked(GameObject caller)
	{
		if (this._currentRace.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			return;
		}
		string text = caller.name.Remove(0, 9);
		int num = 0;
		if (int.TryParse(text, out num))
		{
			string text2 = this._currentMapInfo.raceIDList[num];
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text2);
			if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE || num == 0)
			{
				this.OnSetRace(num);
			}
			else
			{
				string text3 = this._currentMapInfo.raceIDList[num - 1];
				if (Profile.Instance.IsRaceWon(text3))
				{
					this.OnSetRace(num);
				}
			}
		}
		else
		{
			global::UnityEngine.Debug.LogError("Could not parse an int from the name of the button pressed to call 'OnRaceSelectorClicked'. Is it named in the format 'Container##'?");
		}
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x000774EC File Offset: 0x000756EC
	private void OnSetRace(int index)
	{
		index = Mathf.Min(index, this._currentMapInfo.raceIDList.Count - 1);
		this._currentRaceIndex = index;
		string text = this._currentMapInfo.raceIDList[this._currentRaceIndex];
		Profile.Instance.CurrentRaceId = text;
		this.UpdateRaceInfo(RaceDB.GetRaceDB(text));
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x00077548 File Offset: 0x00075748
	public RaceDB.RaceData GetCurrentRace(MapDBObject.MapInfo selectedMap)
	{
		this._currentMapInfo = selectedMap;
		this._currentRaceIndex = 0;
		string text = selectedMap.raceIDList[this._currentRaceIndex];
		this._showRaceSelector = false;
		this._showRaceSelectorArrows = false;
		switch (selectedMap.raceType)
		{
		case MapDBObject.RaceType.Ladder:
			foreach (string text2 in selectedMap.raceIDList)
			{
				if (!Profile.Instance.IsRaceWon(text2))
				{
					text = text2;
					break;
				}
				this._currentRaceIndex++;
			}
			break;
		case MapDBObject.RaceType.Story:
			this._showRaceSelector = true;
			this._showRaceSelectorArrows = true;
			foreach (string text3 in selectedMap.raceIDList)
			{
				if (!Profile.Instance.IsRaceWon(text3))
				{
					text = text3;
					break;
				}
				if (this._currentRaceIndex == selectedMap.raceIDList.Count - 1)
				{
					text = text3;
				}
				this._currentRaceIndex++;
			}
			break;
		case MapDBObject.RaceType.Challenge:
		{
			this._showRaceSelector = true;
			this._showRaceSelectorArrows = true;
			this._playerQuartermileTime = Profile.Instance.QuarterMileTime;
			for (int i = 0; i < this._currentMapInfo.raceIDList.Count; i++)
			{
				string text4 = this._currentMapInfo.raceIDList[i];
				RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text4);
				if (this.GetDifficulty(raceDB, false) < 3)
				{
					this._currentRaceIndex = i;
				}
			}
			text = selectedMap.raceIDList[this._currentRaceIndex];
			break;
		}
		case MapDBObject.RaceType.DailyRace:
			text = DailyRaceManager.Instance.GetNextDailyRace();
			this._currentRaceIndex = DailyRaceManager.Instance.GetNextDailyRaceIndex();
			break;
		case MapDBObject.RaceType.TestTrack:
			this._showRaceSelector = true;
			this._showRaceSelectorArrows = false;
			this._currentRaceIndex = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
			if (this._currentRaceIndex >= selectedMap.raceIDList.Count - 1)
			{
				this._currentRaceIndex = selectedMap.raceIDList.Count - 1;
			}
			text = selectedMap.raceIDList[this._currentRaceIndex];
			break;
		}
		Profile.Instance.CurrentRaceId = text;
		return RaceDB.GetRaceDB(text);
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x000777F8 File Offset: 0x000759F8
	private void TurnOffRaceSelector()
	{
		this._raceSelector.SetActive(false);
		this._showRaceSelector = false;
		UICameraController uicameraController = Util.FindComponent<UICameraController>(GameObject.Find("3D_UI_MANAGER(Clone)"));
		uicameraController._isRaceSelectorUp = false;
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x00077830 File Offset: 0x00075A30
	private void OnZoomOut(GameObject caller)
	{
		if (!this._transitioning)
		{
			this._zoomedOut = true;
			this._transitioning = true;
			this.Hide(0f);
			UICameraController.Instance.ZoomOut();
			this.DisplayMapElements(false);
			NGUITools.SetActive(this._overlayPanel, true);
			this.fader.GetComponent<UISlicedSprite>().color = new Color(1f, 1f, 1f, 0f);
			TweenColor.Begin(this.fader, Tuning.Instance.CameraLerpSpeed * 0.5f, new Color(1f, 1f, 1f, 0.882352948f));
			base.StartCoroutine(this.TransitionAlpha(0f, 1f, Tuning.Instance.CameraLerpSpeed, Tuning.Instance.CameraLerpSpeed * 0.75f));
			this._emitter.Play(this._zoomOut);
		}
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
	private void ZoomIn(MapManager.Class Class)
	{
		if (!this._transitioning)
		{
			this._transitioning = true;
			base.StartCoroutine(this.DoZoomIn(Class));
			this._emitter.Play(this._zoomOut);
		}
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x00077920 File Offset: 0x00075B20
	private IEnumerator DoZoomIn(MapManager.Class _class)
	{
		this.Show(Tuning.Instance.CameraLerpSpeed * 0.75f);
		UICameraController.Instance.ZoomIn(_class);
		TweenColor.Begin(this.fader, Tuning.Instance.CameraLerpSpeed * 0.5f, new Color(1f, 1f, 1f, 0f));
		yield return base.StartCoroutine(this.TransitionAlpha(1f, 0f, Tuning.Instance.CameraLerpSpeed * 0.5f, 0f));
		this._zoomedOut = false;
		NGUITools.SetActive(this._overlayPanel, false);
		this.DisplayMapElements(true);
		this._transitioning = false;
		yield break;
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x0007794C File Offset: 0x00075B4C
	private IEnumerator TransitionAlpha(float begin, float end, float duration, float delay)
	{
		UIPanel panel = this._contentPanel.GetComponent<UIPanel>();
		if (panel != null)
		{
			panel.alpha = begin;
		}
		yield return new WaitForSeconds(delay);
		if (this._overlayPanel != null && panel != null)
		{
			float timer = 0f;
			while (timer < duration)
			{
				panel.alpha = Mathf.Lerp(begin, end, timer / duration);
				timer += global::UnityEngine.Time.deltaTime;
				yield return new WaitForFixedUpdate();
			}
			panel.alpha = end;
		}
		this._transitioning = false;
		yield break;
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x0000D91C File Offset: 0x0000BB1C
	private void OnMaximizeChallengeClicked()
	{
		global::EB.Sequence.Component.Activate(null, "OnMaximizeChallengeClicked", typeof(SequenceEvent_GameEvent));
		if (Tuning.Instance.RaceWarsToggle)
		{
			ScreenManager.Instance.OpenScreen("RaceWarsChallengePopupUI", true);
		}
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x00002A75 File Offset: 0x00000C75
	public void SetClass(MapManager.Class currentClass)
	{
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x000779A4 File Offset: 0x00075BA4
	private void SetInitialColor()
	{
		MapManager.Class @class = MapManager.GetClass(Profile.Instance.CurrentMapId);
		this.SetClass(@class);
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x000779C8 File Offset: 0x00075BC8
	private void OnRaceWarsChallengeClosed()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "RaceWarsMaximizeChallenge");
		NGUITools.SetActive(objectExactMatch, true);
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x000779F0 File Offset: 0x00075BF0
	private CarClass.CAR_CLASS GetCarClassFromMapClass(MapManager.Class mapClass)
	{
		switch (mapClass)
		{
		case MapManager.Class.ONE:
			return CarClass.CAR_CLASS.ONE;
		case MapManager.Class.TWO:
			return CarClass.CAR_CLASS.TWO;
		case MapManager.Class.THREE:
			return CarClass.CAR_CLASS.THREE;
		case MapManager.Class.FOUR:
			return CarClass.CAR_CLASS.FOUR;
		case MapManager.Class.FIVE:
			return CarClass.CAR_CLASS.FIVE;
		case MapManager.Class.SIX:
			return CarClass.CAR_CLASS.SIX;
		default:
			global::EB.Debug.LogError("Map Class '{0}' has no Car Class equivalent!", new object[] { mapClass.ToString() });
			return CarClass.CAR_CLASS.ONE;
		}
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x0000D953 File Offset: 0x0000BB53
	public void OnPinkSlipChallengeCancelled()
	{
		if (this._pinkSlipRaceClicked)
		{
			this.Show(0f);
			this.DisplayMapElements(true);
			this._ignoreInput = false;
			this._pinkSlipRaceClicked = false;
		}
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06001273 RID: 4723 RVA: 0x0000D980 File Offset: 0x0000BB80
	public MapDBObject.MapInfo CurrentMapInfo
	{
		get
		{
			return this._currentMapInfo;
		}
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x00077A50 File Offset: 0x00075C50
	private void OnDestroy()
	{
		foreach (string text in this._usedRaceThumbnails)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x0400136A RID: 4970
	private const float animationTime = 0.5f;

	// Token: 0x0400136B RID: 4971
	public GameObject _loadingScreenUI;

	// Token: 0x0400136C RID: 4972
	private static MapUI _instance;

	// Token: 0x0400136D RID: 4973
	public GameObject _infoPanel;

	// Token: 0x0400136E RID: 4974
	public GameObject _zoomButton;

	// Token: 0x0400136F RID: 4975
	public UISprite _zoomIcon;

	// Token: 0x04001370 RID: 4976
	public GameObject _overlayPanel;

	// Token: 0x04001371 RID: 4977
	public GameObject fader;

	// Token: 0x04001372 RID: 4978
	public GameObject _contentPanel;

	// Token: 0x04001373 RID: 4979
	public GameObject _stripe;

	// Token: 0x04001374 RID: 4980
	public UILabel _description;

	// Token: 0x04001375 RID: 4981
	public UILabel _detailedDescription;

	// Token: 0x04001376 RID: 4982
	public GameObject _raceSequence;

	// Token: 0x04001377 RID: 4983
	public UILabel _softReward;

	// Token: 0x04001378 RID: 4984
	public UILabel _hardReward;

	// Token: 0x04001379 RID: 4985
	public UISprite[] _difficulty;

	// Token: 0x0400137A RID: 4986
	public UISprite _classFlag;

	// Token: 0x0400137B RID: 4987
	public UILabel _classTitle;

	// Token: 0x0400137C RID: 4988
	public UITexture _raceThumbnail;

	// Token: 0x0400137D RID: 4989
	private Vector3 _infoPanelStartPosition;

	// Token: 0x0400137E RID: 4990
	private RaceDB.RaceData _currentRace;

	// Token: 0x0400137F RID: 4991
	private MapDBObject.MapInfo _currentMapInfo;

	// Token: 0x04001380 RID: 4992
	private bool _showRaceSelector;

	// Token: 0x04001381 RID: 4993
	private bool _showRaceSelectorArrows;

	// Token: 0x04001382 RID: 4994
	private Vector3 _infoPanelOrigLoc;

	// Token: 0x04001383 RID: 4995
	private Vector3 _zoomButtonOrigLoc;

	// Token: 0x04001384 RID: 4996
	private int _currentRaceIndex;

	// Token: 0x04001385 RID: 4997
	private float _playerQuartermileTime = 13f;

	// Token: 0x04001386 RID: 4998
	public Vector3 ZoomOutFocusTarget = new Vector3(150f, 106f, 190f);

	// Token: 0x04001387 RID: 4999
	private bool _transitioning;

	// Token: 0x04001388 RID: 5000
	private bool _zoomedOut;

	// Token: 0x04001389 RID: 5001
	public List<GameObject> _raceSelectorContainers = new List<GameObject>();

	// Token: 0x0400138A RID: 5002
	public GameObject _raceSelector;

	// Token: 0x0400138B RID: 5003
	private GameObject _BGSelected;

	// Token: 0x0400138C RID: 5004
	public UIButton _selectorBack_btn;

	// Token: 0x0400138D RID: 5005
	public UIButton _selectorNext_btn;

	// Token: 0x0400138E RID: 5006
	private Color OrigLabelColor;

	// Token: 0x0400138F RID: 5007
	private EZAnimation _BGSelectedAnim;

	// Token: 0x04001390 RID: 5008
	private int newestRaceIndex;

	// Token: 0x04001391 RID: 5009
	private int _LastIndex;

	// Token: 0x04001392 RID: 5010
	private List<string> _usedRaceThumbnails = new List<string>();

	// Token: 0x04001393 RID: 5011
	private Color _nextRaceBtnColor;

	// Token: 0x04001394 RID: 5012
	private Color _prevRaceBtnColor;

	// Token: 0x04001395 RID: 5013
	private GameObject _raceCompletedFlagGameObj;

	// Token: 0x04001396 RID: 5014
	private GameObject _heistHardRewardGameObj;

	// Token: 0x04001397 RID: 5015
	private GameObject _raceWarsInfoTab;

	// Token: 0x04001398 RID: 5016
	private GameObject _raceWarsPopupBtn;

	// Token: 0x04001399 RID: 5017
	private RaceWarsManager.ChallengeInfo _rwChallengeInfo;

	// Token: 0x0400139A RID: 5018
	public AudioEvent _zoomOut;

	// Token: 0x0400139B RID: 5019
	public AudioEvent _zoomIn;

	// Token: 0x0400139C RID: 5020
	private AudioEmitter _emitter;

	// Token: 0x0400139D RID: 5021
	private bool _ignoreInput;

	// Token: 0x0400139E RID: 5022
	private bool _pinkSlipRaceClicked;
}
