using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200017D RID: 381
public class GameHud : MonoBehaviour
{
	// Token: 0x06000825 RID: 2085 RVA: 0x000383D0 File Offset: 0x000365D0
	public void Start()
	{
		ControllerCursor.Enable(true, true);
		Camera componentInChildren = base.transform.root.GetComponentInChildren<Camera>();
		foreach (UIAnchor uianchor in base.gameObject.GetComponentsInChildren<UIAnchor>())
		{
			if (uianchor != null)
			{
				uianchor.uiCamera = componentInChildren;
			}
		}
		this.TogglePitchBtns(false);
		this.ToggleShiftBtns(false);
		this.ToggleEngineInfo(false);
		this.ToggleTurnBtns(false);
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		this._raceType = raceDB.RaceType;
		if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
		{
			NGUITools.SetActive(this._topBar_DragDrift, true);
			NGUITools.SetActive(this._topBar_Solo, false);
			NGUITools.SetActive(this._topBar_Heist, false);
			this._activeTopBar = this._topBar_DragDrift;
			UILabel component = Util.GetObjectExactMatch(this._activeTopBar, "Opponent_Label").GetComponent<UILabel>();
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
			{
				User user = Hub.Instance.UserManager.GetUser(RaceWarsManager.Instance.CurrentOpponent.carRecord.ToHashtable() as Hashtable);
				if (user != null && user.HasName)
				{
					component.text = user.Name.ToUpper();
				}
			}
			else
			{
				component.text = RaceManager.Instance.AiName.ToUpper();
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			NGUITools.SetActive(this._topBar_DragDrift, false);
			NGUITools.SetActive(this._topBar_Solo, true);
			NGUITools.SetActive(this._topBar_Heist, false);
			this._activeTopBar = this._topBar_Solo;
		}
		else if (this._raceType == RaceDB.RACE_TYPE.HEIST || this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			NGUITools.SetActive(this._topBar_DragDrift, false);
			NGUITools.SetActive(this._topBar_Solo, false);
			NGUITools.SetActive(this._topBar_Heist, true);
			this._activeTopBar = this._topBar_Heist;
			this._numLaps = raceDB.heistGateTimes.Length;
		}
		this._bonusFeedback = Util.GetObjectExactMatch(base.gameObject, "BonusFeedback");
		this._bonusFeedbackAmountLbl = Util.GetObjectExactMatch(this._bonusFeedback, "Bonus_Amount_Label").GetComponent<UILabel>();
		this._bonusFeedbackLbl = Util.GetObjectExactMatch(this._bonusFeedback, "Bonus_Label").GetComponent<UILabel>();
		this._bonusFeedbackBG = Util.GetObjectExactMatch(this._bonusFeedback, "BG").GetComponent<UISprite>();
		this._bonusFeedbackCoin = Util.GetObjectExactMatch(this._bonusFeedback, "Coin_Icon").GetComponent<UISprite>();
		this._bonusFeedbackEdgeTop = Util.GetObjectExactMatch(this._bonusFeedback, "edge_top").GetComponent<UISprite>();
		this._bonusFeedbackEdgeBottom = Util.GetObjectExactMatch(this._bonusFeedback, "edge_bottom").GetComponent<UISprite>();
		this._bonusFeedbackAdditive = Util.GetObjectExactMatch(this._bonusFeedback, "additive");
		string text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
		if (string.IsNullOrEmpty(text))
		{
			text = "ID_UI_INFO_PANEL_YOU".ToUpper();
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._activeTopBar, "You_Label");
		if (objectExactMatch != null)
		{
			UILabel component2 = objectExactMatch.GetComponent<UILabel>();
			component2.text = text;
		}
		if (Profile.Instance.CurrentRaceId != "tutorial_01")
		{
			this._infoPlayer_panel = Util.GetObjectExactMatch(base.gameObject, "InfoPanel_Player");
			this._infoPlayer_BG = Util.GetObjectExactMatch(this._infoPlayer_panel, "BG");
			this._infoPlayer_carNameLbl = Util.GetObjectExactMatch(this._infoPlayer_panel, "CarNameLabel").GetComponent<UILabel>();
			this._infoPlayer_driverNameLbl = Util.GetObjectExactMatch(this._infoPlayer_panel, "PlayerNameLabel").GetComponent<UILabel>();
			this._infoPlayer_logo = Util.GetObjectExactMatch(this._infoPlayer_panel, "Logo").GetComponent<UISprite>();
			this._infoPlayer_PIicon = Util.GetObjectExactMatch(this._infoPlayer_panel, "PI_Icon").GetComponent<UISprite>();
			this._infoPlayer_PILbl = Util.GetObjectExactMatch(this._infoPlayer_panel, "PILabel").GetComponent<UILabel>();
			this._infoPlayer_ribbon = Util.GetObjectExactMatch(this._infoPlayer_panel, "FlagBG");
			this._infoPlayer_whiteBG = Util.GetObjectExactMatch(this._infoPlayer_panel, "WhiteBG");
			this._infoPlayer_whiteBG_2 = Util.GetObjectExactMatch(this._infoPlayer_panel, "WhiteBG_2");
			this._infoAI_panel = Util.GetObjectExactMatch(base.gameObject, "InfoPanel_AI");
			this._infoAI_BG = Util.GetObjectExactMatch(this._infoAI_panel, "BG");
			this._infoAI_carNameLbl = Util.GetObjectExactMatch(this._infoAI_panel, "CarNameLabel").GetComponent<UILabel>();
			this._infoAI_driverNameLbl = Util.GetObjectExactMatch(this._infoAI_panel, "PlayerNameLabel").GetComponent<UILabel>();
			this._infoAI_logo = Util.GetObjectExactMatch(this._infoAI_panel, "Logo").GetComponent<UISprite>();
			this._infoAI_PIicon = Util.GetObjectExactMatch(this._infoAI_panel, "PI_Icon").GetComponent<UISprite>();
			this._infoAI_PILbl = Util.GetObjectExactMatch(this._infoAI_panel, "PILabel").GetComponent<UILabel>();
			this._infoAI_ribbon = Util.GetObjectExactMatch(this._infoAI_panel, "FlagBG");
			this._infoAI_whiteBG = Util.GetObjectExactMatch(this._infoAI_panel, "WhiteBG");
			this._infoAI_whiteBG_2 = Util.GetObjectExactMatch(this._infoAI_panel, "WhiteBG_2");
			this._info_carNameLbl_origScale = this._infoAI_carNameLbl.transform.localScale;
			this._info_ribbon_origScale = this._infoAI_ribbon.transform.localScale;
			this._info_pi_icon_origScale = this._infoAI_PIicon.transform.localScale;
			this._info_piLbl_origScale = this._infoAI_PILbl.transform.localScale;
			this._info_username_origScale = this._infoAI_driverNameLbl.transform.localScale;
			this._info_whiteBG_origScale = this._infoAI_whiteBG.transform.localScale;
			this._info_whiteBG_2_origScale = this._infoAI_whiteBG_2.transform.localScale;
			NGUITools.SetActive(this._infoPlayer_panel, true);
			this._infoPlayer_panel.transform.parent = this._callBackHudManager._localPlayerCar.transform;
			this._infoPlayer_panel.transform.localPosition = new Vector3(0f, 1.7f, 0f);
			this._infoPlayer_panel.transform.position = new Vector3(this._infoPlayer_panel.transform.position.x, this._infoPlayer_panel.transform.position.y, -2f);
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceManager.Instance.PlayerCarRecipe.hash);
			string text2 = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			if (string.IsNullOrEmpty(text2))
			{
				this._infoPlayer_driverNameLbl.text = "ID_UI_INFO_PANEL_YOU".ToUpper();
			}
			else
			{
				this._infoPlayer_driverNameLbl.text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			}
			this._infoPlayer_carNameLbl.text = carMetaData.friendlyName;
			this._infoPlayer_logo.spriteName = carMetaData.logoSpriteName;
			this._infoPlayer_logo.MakePixelPerfect();
			this._info_logo_origScale = Vector3.Scale(this._infoPlayer_logo.transform.localScale, new Vector3(1.5f, 1.5f, 1.5f));
			this._infoPlayer_PILbl.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(RaceManager.Instance.PlayerCarRecipe).ToString();
			if (RaceManager.Instance.AiPlayerController != null)
			{
				NGUITools.SetActive(this._infoAI_panel, true);
				this._infoAI_panel.transform.parent = this._callBackHudManager._aiCar.transform;
				this._infoAI_panel.transform.localPosition = new Vector3(0f, 1.7f, 0f);
				this._infoAI_panel.transform.position = new Vector3(this._infoAI_panel.transform.position.x, this._infoAI_panel.transform.position.y, -2f);
				CarDB.CarMetaData carMetaData2 = CarDB.GetCarMetaData(RaceManager.Instance.AiCarRecipe.hash);
				if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
				{
					User user2 = Hub.Instance.UserManager.GetUser(RaceWarsManager.Instance.CurrentOpponent.carRecord.ToHashtable() as Hashtable);
					if (user2 != null && user2.HasName)
					{
						this._infoAI_driverNameLbl.text = user2.Name.ToUpper();
					}
				}
				else
				{
					this._infoAI_driverNameLbl.text = RaceManager.Instance.AiName.ToUpper();
				}
				this._infoAI_carNameLbl.text = carMetaData2.friendlyName;
				this._infoAI_logo.spriteName = carMetaData2.logoSpriteName;
				this._infoAI_logo.MakePixelPerfect();
				this._info_logo_origScale_ai = Vector3.Scale(this._infoAI_logo.transform.localScale, new Vector3(1.5f, 1.5f, 1.5f));
				this._infoAI_PILbl.text = CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(RaceManager.Instance.AiCarRecipe, RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId)).ToString();
				CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(RaceManager.Instance.AiCarRecipe, RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId)).ToString();
			}
			this._infoPlayer_BG.transform.localScale = Vector3.zero;
			this._infoPlayer_ribbon.transform.localScale = Vector3.zero;
			this._infoPlayer_whiteBG.transform.localScale = Vector3.Scale(this._infoPlayer_whiteBG.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoPlayer_whiteBG_2.transform.localScale = Vector3.Scale(this._infoPlayer_whiteBG_2.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoPlayer_carNameLbl.enabled = false;
			this._infoPlayer_driverNameLbl.enabled = false;
			this._infoPlayer_logo.enabled = false;
			this._infoPlayer_PIicon.enabled = false;
			this._infoPlayer_PILbl.enabled = false;
			this._infoAI_BG.transform.localScale = Vector3.zero;
			this._infoAI_ribbon.transform.localScale = Vector3.zero;
			this._infoAI_whiteBG.transform.localScale = Vector3.Scale(this._infoAI_whiteBG.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoAI_whiteBG_2.transform.localScale = Vector3.Scale(this._infoAI_whiteBG_2.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoAI_carNameLbl.enabled = false;
			this._infoAI_driverNameLbl.enabled = false;
			this._infoAI_logo.enabled = false;
			this._infoAI_PIicon.enabled = false;
			this._infoAI_PILbl.enabled = false;
		}
		this._bonusFeedbackCoinOrigScale = this._bonusFeedbackCoin.transform.localScale;
		this._bonusFeedbackLblOrigScale = this._bonusFeedbackLbl.transform.localScale;
		this._bonusFeedbackAmountLblOrigScale = this._bonusFeedbackAmountLbl.transform.localScale;
		this._bonusFeedbackBGOrigScale = this._bonusFeedbackBG.transform.localScale;
		this._bonusFeedbackEdgeTopOrigScale = this._bonusFeedbackEdgeTop.transform.localScale;
		this._bonusFeedbackEdgeBottomOrigScale = this._bonusFeedbackEdgeBottom.transform.localScale;
		this._bonusFeedbackAdditiveOrigScale = this._bonusFeedbackAdditive.transform.localScale;
		this._countdownTextOrigScale = this._countdownText.gameObject.transform.localScale;
		this._countdownBGOrigScale = this._countdownBG.gameObject.transform.localScale;
		this._countdownGlowOrigScale = this._countdownGlow.gameObject.transform.localScale;
		this._countdownAdditiveOrigScale = this._countdownAdditive.transform.localScale;
		this._countdownFlareOrigScale = this._countdownFlare.transform.localScale;
		this._feedbackTextOrigScale = this._feedbackText.gameObject.transform.localScale;
		this._feedbackGreyBarOrigScale = this._feedbackGreyBar.gameObject.transform.localScale;
		this._feedbackColorBarOrigScale = this._feedbackColorBar.gameObject.transform.localScale;
		this._feedbackTextOrigScale_Small = this._feedbackText_Small.gameObject.transform.localScale;
		this._feedbackGreyBarOrigScale_Small = this._feedbackGreyBar_Small.gameObject.transform.localScale;
		this._feedbackColorBarOrigScale_Small = this._feedbackColorBar_Small.gameObject.transform.localScale;
		this._modeChange_Text_OrigScale = this._modeChange_Text.gameObject.transform.localScale;
		this._modeChange_Grey_OrigScale = this._modeChange_Grey.gameObject.transform.localScale;
		this._modeChange_Color_OrigScale = this._modeChange_Color.gameObject.transform.localScale;
		this._lapComplete_Text_OrigScale = this._lapComplete_Text.gameObject.transform.localScale;
		this._lapComplete_Text2_OrigScale = this._lapComplete_Text2.gameObject.transform.localScale;
		this._lapComplete_Grey_OrigScale = this._lapComplete_Grey.gameObject.transform.localScale;
		this._lapComplete_Color_OrigScale = this._lapComplete_Color.gameObject.transform.localScale;
		this._bonusFeedbackCoin.transform.localScale = Vector3.zero;
		this._bonusFeedbackLbl.transform.localScale = Vector3.zero;
		this._bonusFeedbackAmountLbl.transform.localScale = Vector3.zero;
		this._bonusFeedbackBG.transform.localScale = Vector3.zero;
		this._bonusFeedbackAdditive.transform.localScale = Vector3.zero;
		this._bonusFeedbackEdgeTop.transform.localScale = Vector3.zero;
		this._bonusFeedbackEdgeBottom.transform.localScale = Vector3.zero;
		this._countdownText.gameObject.transform.localScale = Vector3.zero;
		this._countdownBG.gameObject.transform.localScale = new Vector3(this._countdownBG.gameObject.transform.localScale.x, 0f, 1f);
		this._countdownGlow.gameObject.transform.localScale = new Vector3(this._countdownGlow.gameObject.transform.localScale.x, 0f, 1f);
		this._countdownFlare.transform.localScale = Vector3.zero;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 0f);
		this._feedbackText.gameObject.transform.localScale = Vector3.zero;
		this._feedbackGreyBar.gameObject.transform.localScale = new Vector3(this._feedbackGreyBar.gameObject.transform.localScale.x, 0f, 1f);
		this._feedbackColorBar.gameObject.transform.localScale = new Vector3(this._feedbackColorBar.gameObject.transform.localScale.x, 0f, 1f);
		this._feedbackText_Small.gameObject.transform.localScale = Vector3.zero;
		this._feedbackGreyBar_Small.gameObject.transform.localScale = new Vector3(this._feedbackGreyBar_Small.gameObject.transform.localScale.x, 0f, 1f);
		this._feedbackColorBar_Small.gameObject.transform.localScale = new Vector3(this._feedbackColorBar_Small.gameObject.transform.localScale.x, 0f, 1f);
		this._modeChange_Text.gameObject.transform.localPosition = new Vector3(-1000f, this._modeChange_Text.gameObject.transform.localPosition.y, this._modeChange_Text.gameObject.transform.localPosition.z);
		this._modeChange_Stripe1.gameObject.transform.localPosition = new Vector3(-1800f, this._modeChange_Stripe1.gameObject.transform.localPosition.y, this._modeChange_Stripe1.gameObject.transform.localPosition.z);
		this._modeChange_Stripe2.gameObject.transform.localPosition = new Vector3(1800f, this._modeChange_Stripe2.gameObject.transform.localPosition.y, this._modeChange_Stripe2.gameObject.transform.localPosition.z);
		this._modeChange_Grey.gameObject.transform.localScale = new Vector3(this._modeChange_Grey.gameObject.transform.localScale.x, 0f, 1f);
		this._modeChange_Color.gameObject.transform.localScale = new Vector3(this._modeChange_Color.gameObject.transform.localScale.x, 0f, 1f);
		this.MAX_TACH_RPM = this._callBackHudManager._localPlayerCar.CarTorque.MaxDisplayedRPM;
		this._speedNeedleAngleMultiplier = Mathf.Abs(this.MAX_SPEED_NEEDLE_ANGLE - this.MIN_SPEED_NEEDLE_ANGLE) / this.MAX_TACH_RPM;
		this._speedNeedleOrigAngle = this._speedNeedle.transform.localEulerAngles;
		this._debugEngineInfo = Util.GetObject(base.gameObject, "DebugEngineInfo", true);
		this._debugPitchBtns = Util.GetObject(base.gameObject, "DebugPitchBtns", true);
		this._debugShiftBtns = Util.GetObject(base.gameObject, "DebugShiftBtns", true);
		this._debugTurnBtns = Util.GetObject(base.gameObject, "DebugTurnBtns", true);
		this.TogglePitchBtns(DebugSettings.HudApplyPitchBtn);
		this.ToggleShiftBtns(DebugSettings.HudGearShiftDownBtn);
		this.ToggleEngineInfo(DebugSettings.HudEngineInfo);
		this.ToggleTurnBtns(DebugSettings.HudTurnBtn);
		this._feedbackState = 0;
		this.Position = 1;
		this._gearLabelPositions = new Vector3[this._gearLabels.Length];
		this._gearLabelSizes = new Vector3[this._gearLabels.Length];
		this._gearLabelColors = new Color[this._gearLabels.Length];
		this._lastGear = this._callBackHudManager._localPlayerCar.Gear;
		for (int j = 0; j < this._gearLabels.Length; j++)
		{
			this._gearLabelPositions[j] = this._gearLabels[j].transform.localPosition;
			this._gearLabelSizes[j] = this._gearLabels[j].transform.localScale;
			this._gearLabelColors[j] = this._gearLabels[j].color;
		}
		this._gearLabels[0].text = " ";
		this._gearLabels[1].text = " ";
		this._gearLabels[2].text = "0";
		this._gearLabels[3].text = "1";
		this._gearLabels[4].text = "2";
		this._swipeThreshold = (float)Screen.width * 0.025f;
		this.ShowButtonImmediate(this._eBrake, false);
		this.ToggleClearShiftPrompts();
		this._boostFeedbackTextOrigScale = this._boostFeedbackText.transform.localScale;
		this._boostFeedbackGreyBarOrigScale = this._boostFeedbackGreyBar.transform.localScale;
		this._boostFeedbackColorBarOrigScale = this._boostFeedbackColorBar.transform.localScale;
		this._boostFeedbackLeftFlareOrigLoc = this._boostFeedbackLeftFlare.transform.localPosition;
		this._boostFeedbackRightFlareOrigLoc = this._boostFeedbackRightFlare.transform.localPosition;
		this._boostFeedbackText.transform.localScale = Vector3.zero;
		this._boostFeedbackGreyBar.transform.localScale = Vector3.zero;
		this._boostFeedbackColorBar.transform.localScale = Vector3.zero;
		foreach (GameObject gameObject in this._boostFeedbackFlames)
		{
			if (gameObject != null)
			{
				gameObject.renderer.material.SetColor("_Color", new Color(1f, 1f, 1f, 0f));
			}
		}
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this.EnableButtonImmediate(this._launchBtn, false);
		this.EnableButtonImmediate(this._shiftArrows, false);
		this.EnableButtonImmediate(this._activeTopBar, false);
		this.EnableButtonImmediate(this._tachometer, false);
		this.EnableButtonImmediate(this._shifter, false);
		this.EnableButtonImmediate(this._eBrake, false);
		this.EnableButtonImmediate(this._nosButton, false);
		this.EnableButtonImmediate(this._doubleNosButton, false);
		if (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS())
		{
			this._doubleNosButton.GetComponent<NOSButton>().ToggleNOSButton(false);
		}
		if (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.HasNOS())
		{
			this._nosButton.GetComponent<NOSButton>().ToggleNOSButton(false);
		}
		this._colorOriginal = this._driftGlow.renderer.material.GetColor("_Color");
		this._colorAlpha = new Color(this._colorOriginal.r, this._colorOriginal.g, this._colorOriginal.b, 0f);
		this._speedLblType.text = ((!Options.UseImperial) ? "ID_UI_HUD_SPDTYPE_KMH" : "ID_UI_HUD_SPDTYPE_MPH");
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x000081E5 File Offset: 0x000063E5
	private void OnDisconnect()
	{
		this._enabled = false;
		base.StopAllCoroutines();
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x00039A6C File Offset: 0x00037C6C
	public void FixedUpdate()
	{
		if (!this._initialized && this._callBackHudManager != null)
		{
			this.Initialize();
		}
		if (this._messageQueue.Count != 0 && this._canDisplayNewMessage)
		{
			this._canDisplayNewMessage = false;
			base.StopCoroutine("AnimateFeedbackLbl");
			base.StartCoroutine("AnimateFeedbackLbl");
		}
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x00039AD0 File Offset: 0x00037CD0
	private void Update()
	{
		if (this._approachingDrift)
		{
			this.UpdateCurrentDriftApproachPercent();
		}
		else if (this._callBackHudManager != null && this._callBackHudManager._localPlayerController.DriftState != PlayerController.DRIFT_STATE.NONE)
		{
			this.Drift();
		}
		if (this._nosEnabled && FastGamepad.Instance.NitrousPressed())
		{
			this.OnNOSButtonPressed();
		}
		if (this._doubleNosEnabled && FastGamepad.Instance.DoubleNitrousPressed())
		{
			this.OnDoubleNOSButtonPressed();
		}
		if (this._launchBtnEnabled && FastGamepad.Instance.LaunchPressed())
		{
			this.OnLaunchButtonPressed();
		}
		if (this._driftBtnEnabled && FastGamepad.Instance.DriftPressed())
		{
			this.OnDriftTurnPressed();
		}
		if (this._driftBtnEnabled && FastGamepad.Instance.DriftReleased())
		{
			this.OnDriftTurnReleased();
		}
	}

	// Token: 0x17000173 RID: 371
	// (set) Token: 0x06000829 RID: 2089 RVA: 0x000081F4 File Offset: 0x000063F4
	public SequenceAction_HudManager CallbackHudManager
	{
		set
		{
			this._callBackHudManager = value;
		}
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x00039BBC File Offset: 0x00037DBC
	private void Initialize()
	{
		this._totalTrackDistance = RaceManager.Instance.RaceTrackInfo._totalTrackLength;
		this._totalTrackDistanceAI = RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI;
		this._initialized = true;
		int num = 0;
		if (this._raceType == RaceDB.RACE_TYPE.HEIST)
		{
			NGUITools.SetActive(this._topBar_DragDrift, false);
			NGUITools.SetActive(this._topBar_Solo, false);
			NGUITools.SetActive(this._topBar_Heist, true);
			foreach (GateHeist gateHeist in RaceManager.Instance.GateHeistList)
			{
				if (gateHeist == null)
				{
					return;
				}
				if (this._totalTrackDistance == 0f)
				{
					return;
				}
				float num2 = gateHeist.DistanceFromStartLine / this._totalTrackDistance;
				UIAnchor component = this._gates[num].GetComponent<UIAnchor>();
				if (component != null)
				{
					component.relativeOffset = new Vector2(-0.5f + num2, 0f);
				}
				if (this._gates[num] != null)
				{
					this._gates[num].color = this._great;
				}
				num++;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this._targetTimeLbl.text = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0].ToString("0:00.000");
		}
		else if (this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this.SetupLapMarkers();
			this._lapLabel.text = Localizer.FormatNumber(1f, true) + " / " + Localizer.FormatNumber((float)this._numLaps, true);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Stage_Time_Label_Heist");
			objectExactMatch.GetComponent<UILabel>().text = "ID_UI_HUD_TIME_LEFT";
			objectExactMatch.transform.localPosition = new Vector3(-47f, objectExactMatch.transform.localPosition.y, objectExactMatch.transform.localPosition.z);
			this._youDistance_Heist.transform.parent.localScale = new Vector3(1.38f, this._youDistance_Heist.transform.parent.localScale.y, this._youDistance_Heist.transform.parent.localScale.z);
		}
		else if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._lapLabel.text = Localizer.FormatNumber(1f, true) + " / " + Localizer.FormatNumber((float)this._numLaps, true);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Stage_Time_Label_Heist");
			this._youDistance_Heist.SetActive(false);
			this._distanceBarBG_Heist.SetActive(false);
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._topBar_Heist, "You_Arrow");
			if (objectExactMatch3 != null)
			{
				objectExactMatch3.SetActive(false);
			}
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._topBar_Heist, "You_Label");
			if (objectExactMatch4 != null)
			{
				objectExactMatch4.SetActive(false);
			}
			UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._topBar_Heist, "You_Label_DLP"));
			string text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			if (string.IsNullOrEmpty(text))
			{
				uilabel.text = "ID_UI_INFO_PANEL_YOU".ToUpper();
			}
			else
			{
				uilabel.text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			}
			UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._topBar_Heist, "Opponent_Label_DLP"));
			User user = Hub.Instance.UserManager.GetUser(RaceWarsManager.Instance.CurrentOpponent.carRecord.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				uilabel2.text = user.Name.ToUpper();
			}
			else
			{
				uilabel2.text = "ID_UI_HUD_OPPONENT";
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			Util.GetObjectExactMatch(base.gameObject, "Stage_Time_Label_Heist").GetComponent<UILabel>().text = "ID_UI_HUD_TARGET_SPEED";
			this._totalTimeLbl_Heist.font = this._targetSpeedFontBase;
			this._totalTimeLbl_Heist.pivot = UIWidget.Pivot.TopRight;
			this._totalTimeLbl_Heist.transform.localScale = new Vector3(30f, 30f, 1f);
			this._totalTimeLbl_Heist.text = ((!Options.UseImperial) ? "ID_UI_HUD_SPDTYPE_KMH" : "ID_UI_HUD_SPDTYPE_MPH");
			this._totalTimeLbl_Heist.text = GameHud.GetTargetSpeedInPreferredUnits() + " " + this._totalTimeLbl_Heist.text;
			this._totalTimeLbl_Heist.transform.localPosition = new Vector3(-32f, -30f, -132f);
			Vector3 localScale = this._speedTargetPrompt.transform.localScale;
			this._speedTargetPrompt.transform.localScale = new Vector3(this._speedTargetPrompt.transform.localScale.x, 0f, 1f);
			this._speedTargetPrompt.SetActive(true);
			this._speedTargetPrompt_Label.text = ((!Options.UseImperial) ? "ID_UI_HUD_SPDTYPE_KMH" : "ID_UI_HUD_SPDTYPE_MPH");
			this._speedTargetPrompt_Label.text = GameHud.GetTargetSpeedInPreferredUnits().ToString() + " " + this._speedTargetPrompt_Label.text;
			AnimateScale.Do(this._speedTargetPrompt, EZAnimation.ANIM_MODE.To, localScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0.5f, null, null);
		}
		base.StartCoroutine("WaitToEnableSkipping");
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x0003A1AC File Offset: 0x000383AC
	private void SetupLapMarkers()
	{
		for (int i = 1; i < this._numLaps; i++)
		{
			float num = (float)i / (float)this._numLaps;
			UIAnchor component = this._gates[i - 1].GetComponent<UIAnchor>();
			if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				component.widgetContainer = this._distanceBarBG.GetComponent<UIWidget>();
			}
			component.enabled = true;
			if (component != null)
			{
				component.relativeOffset = new Vector2(-0.5f + num, 0f);
				this._gates[i - 1].color = this._great;
				global::UnityEngine.Debug.Log("Setting Gate: " + this._gates[i - 1].name + " to color: " + this._great.ToString());
				if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this._gates[i - 1].gameObject, this._gates[i - 1].transform.position, this._gates[i - 1].transform.rotation);
					gameObject.transform.parent = this._gates[i - 1].transform.parent;
					gameObject.transform.localScale = this._gates[i - 1].transform.localScale;
					gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, this._opponentDistance.transform.localPosition.y, gameObject.transform.localPosition.z);
					UIAnchor component2 = gameObject.GetComponent<UIAnchor>();
					component2.relativeOffset = new Vector2(component2.relativeOffset.x, 1.7f);
				}
			}
		}
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x000081FD File Offset: 0x000063FD
	public static int GetTargetSpeedInPreferredUnits()
	{
		return Mathf.FloorToInt((!Options.UseImperial) ? RaceManager.Instance.RaceData.heistGateTimes[0] : (RaceManager.Instance.RaceData.heistGateTimes[0] / 1.6f));
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x0003A378 File Offset: 0x00038578
	private IEnumerator WaitToEnableSkipping()
	{
		yield return new WaitForSeconds(1f);
		this._canSkipIntro = true;
		yield break;
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x0000823B File Offset: 0x0000643B
	public void AnimateIn()
	{
		if (this._animateIn == null)
		{
			this._animateIn = base.StartCoroutine("DoAnimateIn");
		}
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x0003A394 File Offset: 0x00038594
	private IEnumerator DoAnimateIn()
	{
		yield return new WaitForEndOfFrame();
		this._launchOrigLoc = this._launchBtn.transform.localPosition;
		this._nosOrigLoc = this._nosButton.transform.localPosition;
		this._doubleNosOrigLoc = this._doubleNosButton.transform.localPosition;
		this._eBrakeOrigLoc = this._eBrake.transform.localPosition;
		this._shifterOrigLoc = this._shifter.transform.localPosition;
		this._shiftArrowsOrigLoc = this._shiftArrows.transform.localPosition;
		yield return new WaitForEndOfFrame();
		this.EnableButtonImmediate(this._launchBtn, true);
		this.EnableButtonImmediate(this._shiftArrows, true);
		this.EnableButtonImmediate(this._activeTopBar, true);
		this.EnableButtonImmediate(this._tachometer, true);
		this.EnableButtonImmediate(this._shifter, true);
		if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.HasNOS())
		{
			this.EnableButtonImmediate(this._nosButton, true);
		}
		else
		{
			this._nosButton.GetComponent<NOSButton>().ToggleNOSButton(true);
		}
		if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS())
		{
			this.EnableButtonImmediate(this._doubleNosButton, true);
		}
		if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			GameObject driftLapProgressBars = Util.GetObjectExactMatch(this._topBar_Heist, "Drift_Lap_Progress_Bars");
			driftLapProgressBars.SetActive(true);
			this._youDistance = Util.GetObjectExactMatch(driftLapProgressBars, "You_bar_DLP");
			this._opponentDistance = Util.GetObjectExactMatch(driftLapProgressBars, "Opponent_bar_DLP");
			this._distanceBarBG = Util.GetObjectExactMatch(driftLapProgressBars, "You_bg_DLP");
			this.SetupLapMarkers();
		}
		else if (this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this.SetupLapMarkers();
		}
		foreach (UIAnchor anchor in base.gameObject.GetComponentsInChildren<UIAnchor>())
		{
			if (anchor != null && !anchor.gameObject.name.Contains("Gate"))
			{
				anchor.enabled = false;
			}
		}
		if (this._activeTopBar != null)
		{
			Vector3 topBarOrigLoc = this._activeTopBar.transform.localPosition;
			AnimatePosition.Do(this._activeTopBar, EZAnimation.ANIM_MODE.FromTo, topBarOrigLoc + new Vector3(0f, 200f, 0f), topBarOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
			{
				this._hasCompletedIntroAnim = true;
			}));
		}
		this._tachometerOrigLoc = this._tachometer.transform.localPosition;
		AnimatePosition.Do(this._tachometer, EZAnimation.ANIM_MODE.FromTo, this._tachometerOrigLoc + new Vector3(0f, -500f, 0f), this._tachometerOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._launchBtn, EZAnimation.ANIM_MODE.FromTo, this._launchOrigLoc + new Vector3(250f, 0f, 0f), this._launchOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._shifter, EZAnimation.ANIM_MODE.FromTo, this._shifterOrigLoc + new Vector3(250f, 0f, 0f), this._shifterOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._nosButton, EZAnimation.ANIM_MODE.FromTo, this._nosOrigLoc + new Vector3(-250f, 0f, 0f), this._nosOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._doubleNosButton, EZAnimation.ANIM_MODE.FromTo, this._doubleNosOrigLoc + new Vector3(250f, 0f, 0f), this._doubleNosOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._eBrake, EZAnimation.ANIM_MODE.FromTo, this._eBrakeOrigLoc + new Vector3(250f, 0f, 0f), this._eBrakeOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._shiftArrows, EZAnimation.ANIM_MODE.FromTo, this._shiftArrowsOrigLoc + new Vector3(250f, 0f, 0f), this._shiftArrowsOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		base.StartCoroutine("SetUpTachometer");
		if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.LAP || RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._lapsLabel.SetActive(true);
			this._lapsDivider.SetActive(true);
			this._lapLabel.gameObject.SetActive(true);
		}
		this.ToggleEnableGear(false);
		this.ToggleEnableBrake(false);
		this.ToggleEnableNOS(false);
		this.ToggleEnableDoubleNOS(false);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnHudDisplayed", typeof(SequenceEvent_GameEvent));
		yield break;
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x0003A3B0 File Offset: 0x000385B0
	private IEnumerator SetUpTachometer()
	{
		this._tachBG.GetComponent<UISprite>().color = new Color(0.25f, 0.25f, 0.25f, 1f);
		this._speedNeedle.GetComponent<UISprite>().color = new Color(0.25f, 0.25f, 0.25f, 1f);
		this._redLineFill.fillAmount = 0f;
		this._redLineFill.depth = 0;
		yield return new WaitForSeconds(0.5f);
		TweenColor.Begin(this._speedNeedle, 0.15f, Color.white);
		yield return new WaitForSeconds(0.15f);
		TweenColor.Begin(this._tachBG, 0.15f, Color.white);
		yield return new WaitForSeconds(0.15f);
		int numTeeth = (int)(this._callBackHudManager._localPlayerCar.CarTorque._maxDisplayedRPM / 1000f) * 2 + 1;
		for (int i = 0; i < numTeeth; i++)
		{
			float angle = 0f;
			GameObject newTooth;
			if (i % 2 == 0)
			{
				newTooth = new GameObject(i.ToString("00") + "_tooth_big");
				newTooth.transform.parent = this._tachometer.transform;
				newTooth.transform.localPosition = Vector3.zero;
				newTooth.transform.localScale = Vector3.one;
				GameObject bigTooth = new GameObject("BigTooth");
				bigTooth.transform.parent = newTooth.transform;
				bigTooth.transform.localPosition = new Vector3(0f, 126f, 0f);
				bigTooth.transform.localScale = new Vector3(23f, 27f, 1f);
				bigTooth.layer = LayerMask.NameToLayer("GUI");
				UISprite sprite = bigTooth.AddComponent<UISprite>();
				sprite.atlas = this._hudAtlas;
				sprite.spriteName = "blue_pin";
				sprite.pivot = UIWidget.Pivot.Top;
				sprite.depth = 5;
				this._tachometerTeeth.Add(sprite);
				GameObject number = new GameObject("Number");
				number.transform.parent = newTooth.transform;
				number.transform.localPosition = new Vector3(0f, 105f, -1f);
				number.transform.localScale = new Vector3((float)this._rpmNumberSize, (float)this._rpmNumberSize, 1f);
				number.layer = LayerMask.NameToLayer("GUI");
				UILabel label = number.AddComponent<UILabel>();
				label.font = this._rpmNumberFontBase;
				label.text = (i / 2).ToString();
				label.color = new Color(1f, 1f, 1f, 0f);
				label.depth = 5;
				this._tachometerNumbers.Add(label);
				angle = (float)i / (float)(numTeeth - 1) * 208f;
				TachometerColorChanger tcc = number.AddComponent<TachometerColorChanger>();
				tcc.Angle = angle;
				TachometerColorChanger tcc2 = bigTooth.AddComponent<TachometerColorChanger>();
				tcc2.Angle = angle;
			}
			else
			{
				newTooth = new GameObject(i.ToString("00") + "_tooth_small");
				newTooth.transform.parent = this._tachometer.transform;
				newTooth.transform.localPosition = Vector3.zero;
				newTooth.transform.localScale = Vector3.one;
				GameObject smallTooth = new GameObject("SmallTooth");
				smallTooth.transform.parent = newTooth.transform;
				smallTooth.transform.localPosition = new Vector3(0f, 126f, 0f);
				smallTooth.transform.localScale = new Vector3(25f, 27f, 1f);
				smallTooth.layer = LayerMask.NameToLayer("GUI");
				UISprite sprite2 = smallTooth.AddComponent<UISprite>();
				sprite2.atlas = this._hudAtlas;
				sprite2.spriteName = "blue_pin_long";
				sprite2.pivot = UIWidget.Pivot.Top;
				sprite2.depth = 5;
				this._tachometerTeeth.Add(sprite2);
				angle = (float)i / (float)(numTeeth - 1) * 208f;
				TachometerColorChanger tcc3 = smallTooth.AddComponent<TachometerColorChanger>();
				tcc3.Angle = angle;
			}
			newTooth.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
			AnimateRotation.Do(newTooth, EZAnimation.ANIM_MODE.To, new Vector3(0f, 0f, 104f - angle), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, (float)i * 0.04f, null, null);
		}
		yield return new WaitForSeconds(0.4f);
		foreach (UILabel lab in this._tachometerNumbers)
		{
			if (lab != null)
			{
				lab.transform.eulerAngles = Vector3.zero;
				lab.color = new Color(0.7411765f, 0.980392158f, 1f, 1f);
				TachometerColorChanger tcc4 = lab.GetComponent<TachometerColorChanger>();
				if (tcc4 != null)
				{
					tcc4.OriginalColor = lab.color;
				}
				yield return new WaitForSeconds(0.08f);
			}
		}
		float redLineFillValue = (1f - this._callBackHudManager._localPlayerCar.CarTorque.RedZone / this._callBackHudManager._localPlayerCar.CarTorque.MaxDisplayedRPM) * 208f / 90f + 0.1f;
		float timer = 0f;
		while (timer < redLineFillValue)
		{
			timer += global::UnityEngine.Time.deltaTime;
			if (timer > redLineFillValue)
			{
				this._redLineFill.fillAmount = redLineFillValue;
			}
			else
			{
				this._redLineFill.fillAmount = timer;
			}
			foreach (UISprite tooth in this._tachometerTeeth)
			{
				if (tooth != null)
				{
					TachometerColorChanger tcc5 = tooth.GetComponent<TachometerColorChanger>();
					if (tcc5 != null)
					{
						tcc5.UpdateTint(Color.red, 217f - 90f * timer, 208f);
						tcc5.OriginalSpriteName = tooth.spriteName;
					}
				}
			}
			foreach (UILabel number2 in this._tachometerNumbers)
			{
				if (number2 != null)
				{
					TachometerColorChanger tcc6 = number2.GetComponent<TachometerColorChanger>();
					if (tcc6 != null)
					{
						tcc6.UpdateTint(Color.red, 217f - 90f * timer, 208f);
						tcc6.OriginalColor = number2.color;
					}
				}
			}
			yield return new WaitForEndOfFrame();
			GameObject staticPanel = Util.GetObjectExactMatch(base.gameObject, "StaticPanel");
			if (staticPanel != null)
			{
				staticPanel.isStatic = true;
				staticPanel.GetComponent<UIPanel>().widgetsAreStatic = true;
			}
			GameObject topStaticPanel = Util.GetObjectExactMatch(this._activeTopBar, "BG_Panel");
			if (topStaticPanel != null)
			{
				topStaticPanel.isStatic = true;
				topStaticPanel.GetComponent<UIPanel>().widgetsAreStatic = true;
			}
		}
		yield break;
	}

	// Token: 0x17000174 RID: 372
	// (set) Token: 0x06000831 RID: 2097 RVA: 0x0003A3CC File Offset: 0x000385CC
	public float RPM
	{
		set
		{
			if (!this._enabled || !this._callBackHudManager._localPlayerCar.EngineOn || this._callBackHudManager == null)
			{
				return;
			}
			if (this._callBackHudManager._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE && !this._approachingDrift && !this._callBackHudManager.Skidding)
			{
				if (this._callBackHudManager._localPlayerCar.Speed > 5f)
				{
					if (this._callBackHudManager._localPlayerCar.Gear == 1)
					{
						if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.75f)
						{
							this.ToggleShiftFeedback(0);
						}
						else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.95f)
						{
							this.ToggleShiftFeedback(1);
						}
						else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1f)
						{
							this.ToggleShiftFeedback(2);
						}
						else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1.02f)
						{
							this.ToggleShiftFeedback(3);
							this.UpdateShiftArrowWarning();
							global::EB.Sequence.Component.Activate(base.gameObject, "OnRedlining", typeof(SequenceEvent_GameEvent));
						}
						else
						{
							this.UpdateShiftArrowWarning();
						}
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.925f)
					{
						this.ToggleShiftFeedback(0);
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.975f)
					{
						this.ToggleShiftFeedback(1);
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1f)
					{
						this.ToggleShiftFeedback(2);
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1.02f)
					{
						this.ToggleShiftFeedback(3);
						this.UpdateShiftArrowWarning();
						global::EB.Sequence.Component.Activate(base.gameObject, "OnRedlining", typeof(SequenceEvent_GameEvent));
					}
					else
					{
						this.UpdateShiftArrowWarning();
					}
				}
				else
				{
					this.ToggleShiftFeedback(0);
				}
			}
			else
			{
				this.ToggleShiftFeedback(0);
			}
			if (this._rpmLbl != null)
			{
				this._rpmLbl.text = string.Format("RPM: {0:0.00}", value.ToString());
			}
			if (!this._speedNeedleAnimating)
			{
				this._curSpeedNeedleAngle = Mathf.Clamp(this.MIN_SPEED_NEEDLE_ANGLE - this._speedNeedleAngleMultiplier * value, this.MAX_SPEED_NEEDLE_ANGLE, this.MIN_SPEED_NEEDLE_ANGLE);
				if (Mathf.Abs(this._prevSpeedNeedleAngle - this._curSpeedNeedleAngle) > this.MIN_DELTA_RPM_TO_ANIMATE && this.RaceStarted())
				{
					this._speedNeedleAnimating = true;
					base.StopCoroutine("AnimateNeedle");
					base.StartCoroutine("AnimateNeedle");
				}
				else
				{
					this._prevSpeedNeedleAngle = this._curSpeedNeedleAngle;
					if (this._speedNeedle != null)
					{
						this._speedNeedle.transform.localRotation = Quaternion.Euler(new Vector3(this._speedNeedleOrigAngle.x, this._speedNeedleOrigAngle.y, this._curSpeedNeedleAngle));
					}
				}
			}
		}
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x00008259 File Offset: 0x00006459
	public void OnInfoPanelsOpen()
	{
		if (Profile.Instance.CurrentRaceId != "tutorial_01")
		{
			base.StartCoroutine("ShowInfoPanels");
		}
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x0003A70C File Offset: 0x0003890C
	private IEnumerator ShowInfoPanels()
	{
		if (!this._callBackHudManager.CountdownStarted())
		{
			RaceDB.RaceData _raceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			this._raceType = _raceData.RaceType;
			if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
			{
				yield return new WaitForSeconds(2f);
			}
			else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				this._infoPlayer_panel.transform.localPosition = new Vector3(0f, 1.7f, -1.8f);
				this._infoPlayer_panel.transform.localEulerAngles += new Vector3(0f, 180f, 0f);
				yield return new WaitForSeconds(1.5f);
			}
			else if (this._raceType == RaceDB.RACE_TYPE.HEIST)
			{
				yield return new WaitForSeconds(4.25f);
			}
		}
		float delay = 0f;
		if (!this._callBackHudManager.CountdownStarted())
		{
			if (RaceManager.Instance.AiCarController != null)
			{
				if (this._raceType != RaceDB.RACE_TYPE.LAP && this._raceType != RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					delay = 2.25f;
				}
				this._infoAI_driverNameLbl.transform.localScale = this._info_username_origScale;
				this._infoAI_carNameLbl.transform.localScale = this._info_carNameLbl_origScale;
				this._infoAI_PIicon.transform.localScale = this._info_pi_icon_origScale;
				this._infoAI_PILbl.transform.localScale = this._info_piLbl_origScale;
				this._infoAI_logo.transform.localScale = this._info_logo_origScale_ai;
				AnimateScale.Do(this._infoAI_BG.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(1f, 25.5f, 80f), new Vector3(378f, 25.5f, 80f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.1f, 0f, null, null);
				AnimateScale.Do(this._infoAI_whiteBG.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.1f, null, null);
				AnimateScale.Do(this._infoAI_whiteBG_2.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_2_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_2_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.2f, null, null);
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_driverNameLbl, 0.2f));
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_carNameLbl, 0.2f));
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_PIicon, 0.2f));
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_PILbl, 0.2f));
				AnimateScale.Do(this._infoAI_ribbon.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_ribbon_origScale, new Vector3(1f, 0f, 0f)), this._info_ribbon_origScale, new EZAnimation.Interpolator(EZAnimation.bounceOut), 0.8f, 0.5f, null, null);
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_logo, 1f));
			}
			this._infoPlayer_driverNameLbl.transform.localScale = this._info_username_origScale;
			this._infoPlayer_carNameLbl.transform.localScale = this._info_carNameLbl_origScale;
			this._infoPlayer_PIicon.transform.localScale = this._info_pi_icon_origScale;
			this._infoPlayer_PILbl.transform.localScale = this._info_piLbl_origScale;
			this._infoPlayer_logo.transform.localScale = this._info_logo_origScale;
			AnimateScale.Do(this._infoPlayer_BG.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(1f, 25.5f, 80f), new Vector3(378f, 25.5f, 80f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.1f, 0f + delay, null, null);
			AnimateScale.Do(this._infoPlayer_whiteBG.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.1f + delay, null, null);
			AnimateScale.Do(this._infoPlayer_whiteBG_2.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_2_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_2_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.2f + delay, null, null);
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_driverNameLbl, 0.2f + delay));
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_carNameLbl, 0.2f + delay));
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_PIicon, 0.2f + delay));
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_PILbl, 0.2f + delay));
			AnimateScale.Do(this._infoPlayer_ribbon.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_ribbon_origScale, new Vector3(1f, 0f, 0f)), this._info_ribbon_origScale, new EZAnimation.Interpolator(EZAnimation.bounceOut), 0.8f, 0.5f + delay, null, null);
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_logo, 1.1f + delay));
			this._infoPanelsOpened = true;
		}
		yield break;
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000834 RID: 2100 RVA: 0x00008280 File Offset: 0x00006480
	public bool InfoPanelsOpened
	{
		get
		{
			return this._infoPanelsOpened;
		}
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x0003A728 File Offset: 0x00038928
	private IEnumerator BlinkOnUIObject(UISprite spr, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (!this._callBackHudManager.CountdownStarted())
		{
			for (int i = 0; i < 2; i++)
			{
				if (spr != null)
				{
					spr.enabled = true;
					yield return new WaitForSeconds(0.05f);
				}
				if (spr != null)
				{
					spr.enabled = false;
					yield return new WaitForSeconds(0.05f);
				}
			}
			if (!this._callBackHudManager.CountdownStarted())
			{
				yield return new WaitForSeconds(0.05f);
				if (spr != null)
				{
					spr.enabled = true;
				}
			}
		}
		yield break;
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x0003A760 File Offset: 0x00038960
	private IEnumerator BlinkOnUIObject(UILabel spr, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (!this._callBackHudManager.CountdownStarted())
		{
			for (int i = 0; i < 2; i++)
			{
				if (!this._callBackHudManager.CountdownStarted())
				{
					if (spr != null)
					{
						spr.enabled = true;
					}
					yield return new WaitForSeconds(0.05f);
					if (spr != null)
					{
						spr.enabled = false;
					}
					yield return new WaitForSeconds(0.05f);
				}
			}
			if (!this._callBackHudManager.CountdownStarted())
			{
				yield return new WaitForSeconds(0.05f);
				if (spr != null)
				{
					spr.enabled = true;
				}
			}
		}
		yield break;
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x0003A798 File Offset: 0x00038998
	public void OnInfoPanelsClear()
	{
		if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			AnimateScale.Do(this._speedTargetPrompt, EZAnimation.ANIM_MODE.To, new Vector3(this._speedTargetPrompt.transform.localScale.x, 0f, 1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		}
		base.StopCoroutine("ShowInfoPanels");
		if (this._infoAI_panel != null)
		{
			global::UnityEngine.Object.Destroy(this._infoAI_panel);
		}
		if (this._infoPlayer_panel != null)
		{
			global::UnityEngine.Object.Destroy(this._infoPlayer_panel);
		}
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x00008288 File Offset: 0x00006488
	public void OnTutorialPause()
	{
		this._tutorialPaused = true;
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00008291 File Offset: 0x00006491
	public void OnTutorialResume()
	{
		this._tutorialPaused = false;
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x0003A84C File Offset: 0x00038A4C
	public void LapComplete()
	{
		if (this._callBackHudManager._localPlayerController.CurrentLap == RaceManager.Instance.RaceData.heistGateTimes.Length - 1)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_FINAL_LAP";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 1)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_2";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 2)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_3";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 3)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_4";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 4)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_5";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 5)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_6";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 6)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_7";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 7)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_8";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 8)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_9";
		}
		if (this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this._lapComplete_Text2.text = "ID_UI_RESULTS_UNIT_SECS";
			this._lapComplete_Text2.text = this._lapComplete_Text2.text.ToUpper();
			this._lapComplete_Text2.text = string.Concat(new object[]
			{
				"+",
				(int)(RaceManager.Instance.RaceData.heistGateTimes[this._callBackHudManager._localPlayerController.CurrentLap] - this._callBackHudManager._localPlayerController.TotalRaceTime) - (int)(RaceManager.Instance.RaceData.heistGateTimes[this._callBackHudManager._localPlayerController.CurrentLap - 1] - this._callBackHudManager._localPlayerController.TotalRaceTime),
				"  ",
				this._lapComplete_Text2.text
			});
		}
		else
		{
			this._lapComplete_Text2.text = "ID_UI_RESULTS_UNIT_SECS";
			this._lapComplete_Text2.text = this._lapComplete_Text2.text.ToUpper();
			float num = 0f;
			if (this._callBackHudManager._localPlayerController.LastDistanceMeasured > this._callBackHudManager._aiPlayerController.LastDistanceMeasured)
			{
				num = this._callBackHudManager._aiPlayerController.LastDistanceMeasured;
			}
			else if (this._callBackHudManager._localPlayerController.LastDistanceMeasured < this._callBackHudManager._aiPlayerController.LastDistanceMeasured)
			{
				num = this._callBackHudManager._localPlayerController.LastDistanceMeasured;
			}
			float num2 = this._callBackHudManager._localPlayerController.TimeAtDistance[num] - this._callBackHudManager._aiPlayerController.TimeAtDistance[num];
			this._lapComplete_Text2.text = ((num2 <= 0f) ? string.Empty : "+") + num2.ToString("0.000") + " " + this._lapComplete_Text2.text;
		}
		this.AnimateLapCompleteLbl();
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x0600083B RID: 2107 RVA: 0x0000829A File Offset: 0x0000649A
	public bool Resuming
	{
		get
		{
			return this._resuming;
		}
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x000082A2 File Offset: 0x000064A2
	public void OnGameplayResume()
	{
		this._resuming = true;
		base.StopCoroutine("ResumeGameplay");
		base.StartCoroutine("ResumeGameplay");
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x0003ABE4 File Offset: 0x00038DE4
	private IEnumerator ResumeGameplay()
	{
		CameraShake cs = GameObject.Find("DC").GetComponent<CameraShake>();
		cs.Enable(false);
		global::UnityEngine.Time.timeScale = 1f;
		base.StopCoroutine("AnimateCountdown3");
		base.StopCoroutine("AnimateCountdown2");
		base.StopCoroutine("AnimateCountdown1");
		base.StopCoroutine("AnimateCountdownGO");
		this.ShowButton(this._shifter, false, false);
		this.ShowButton(this._shiftArrows, false, false);
		this.ShowButton(this._driftGlow.transform.parent.gameObject, false, false);
		this.ShowButton(this._nosButton, false, false);
		this.ShowButton(this._doubleNosButton, false, false);
		if ((!this._driftTutorialPaused || !this._driftTutorialOn) && !this._tutorialPaused)
		{
			float remainingTime = 3.2f;
			float _countdownCurTime = 4f;
			while (remainingTime > 0f)
			{
				remainingTime += -global::UnityEngine.Time.deltaTime;
				int time = Mathf.CeilToInt(remainingTime);
				if ((float)time != _countdownCurTime)
				{
					_countdownCurTime = (float)time;
					float timeDiff = 0f;
					if (time == 0)
					{
						this.SetStartFeedbackGO(timeDiff);
					}
					else if (time == 3)
					{
						timeDiff = 3f - remainingTime;
						this.SetStartFeedback3(timeDiff);
					}
					else if (time == 2)
					{
						timeDiff = 2f - remainingTime;
						this.SetStartFeedback2(timeDiff);
					}
					else if (time == 1)
					{
						timeDiff = 1f - remainingTime;
						this.SetStartFeedback1(timeDiff);
					}
				}
				yield return new WaitForEndOfFrame();
			}
		}
		this.ShowButton(this._shifter, true, false);
		this.ShowButton(this._shiftArrows, true, false);
		this.ShowButton(this._nosButton, true, false);
		this.ShowButton(this._doubleNosButton, true, false);
		if (this._driftBtnEnabled)
		{
			this.ShowButton(this._driftGlow.transform.parent.gameObject, true, false);
		}
		foreach (GameObject dir in GameObject.FindGameObjectsWithTag("Director"))
		{
			if (dir != null)
			{
				Director director = dir.GetComponent<Director>();
				if (director != null)
				{
					director.Resume();
				}
			}
		}
		RaceManager.EnablePlayerEngine(true);
		RaceManager.EnableAIEngine(true);
		AudioControl.Mute(false);
		PauseManager.ResumeAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		cs.Enable(true);
		global::EB.Sequence.Component.Activate(base.gameObject, "GameplayResumed", typeof(SequenceEvent_GameEvent));
		this._resuming = false;
		yield break;
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x0003AC00 File Offset: 0x00038E00
	private void OnBackClicked()
	{
		if (Profile.Instance.LastCompletedTutorialId < 16)
		{
			return;
		}
		if (!this._hasCompletedIntroAnim)
		{
			return;
		}
		if (this._activeTopBar != null)
		{
			GameObject[] objects = Util.GetObjects(this._activeTopBar, "PauseButton");
			GameObject[] array = objects;
			int num = 0;
			if (num < array.Length)
			{
				GameObject gameObject = array[num];
				PauseButton pauseButton = Util.FindComponent<PauseButton>(gameObject);
				pauseButton.ButtonHit();
				return;
			}
		}
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x0003AC78 File Offset: 0x00038E78
	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			if (this._resuming)
			{
				base.StopCoroutine("ResumeGameplay");
			}
		}
		else if (this._driftTutorialOn && this._callBackHudManager != null && this._callBackHudManager._localPlayerController.DriftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			this.OnDriftTurnReleased();
		}
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x0003ACD8 File Offset: 0x00038ED8
	public void StartShiftMode()
	{
		global::EB.Sequence.Component.Activate(null, "OnShiftModeStarted", typeof(SequenceEvent_GameEvent));
		global::EB.Sequence.Component.Activate(null, "ResetSpecialNumberCamera", typeof(SequenceEvent_GameEvent));
		global::EB.Sequence.Component.Activate(null, "NextDirector", typeof(SequenceEvent_GameEvent));
		this._callBackHudManager._localPlayerController.CurrentGameMode = PlayerController.GAME_MODE.SHIFTING;
		this.EnableButtonImmediate(this._eBrake, false);
		this.ToggleEnableNOS(true);
		this.ToggleEnableDoubleNOS(true);
		this.EnableButtonImmediate(this._shifter, true);
		this.EnableButtonImmediate(this._shiftArrows, true);
		this._callBackHudManager._localPlayerCar.AutoShift = false;
		base.StartCoroutine("WaitToTurnShiftingOn");
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			GameObject gameObject = GameObject.Find("Flip Car");
			if (gameObject != null)
			{
				gameObject.transform.root.gameObject.SendMessage("OnStraightaway");
			}
		}
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x0003ADD4 File Offset: 0x00038FD4
	public void StartDriftMode()
	{
		this.EnableButtonImmediate(this._shifter, false);
		this.EnableButtonImmediate(this._shiftArrows, false);
		this.AnimateModeChangeLbl();
		this._callBackHudManager._localPlayerCar.AutoShift = true;
		global::EB.Sequence.Component.Activate(null, "OnDriftModeStarted", typeof(SequenceEvent_GameEvent));
		if (this._callBackHudManager._localPlayerCar.RPM > this._callBackHudManager._localPlayerCar.PerfectShiftRPM)
		{
			this.OnShiftUpTouched();
		}
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x0003AE54 File Offset: 0x00039054
	public void UpdateCurrentDriftApproachPercent()
	{
		if (this._callBackHudManager == null || this._callBackHudManager._localPlayerController == null || this._callBackHudManager._localPlayerController.DriftStartTrigger == null)
		{
			return;
		}
		float num = this._callBackHudManager._localPlayerCar.transform.InverseTransformPoint(this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.position).z - this._callBackHudManager._localPlayerController.HalfCarLength;
		this._currentDriftApproachPercent = Mathf.Clamp((1f - num / (this._callBackHudManager._localPlayerController.DriftStartDistance - this._callBackHudManager._localPlayerController.HalfCarLength)) * 100f, 0f, 101f);
		if (this._currentDriftApproachPercent > 95f && !this._driftApproachPerfectFired)
		{
			global::EB.Debug.Log("GameHud - UpdateCurrentDriftApproachPercent: _currentDriftApproachPercent > 95", new object[0]);
			this._driftApproachPerfectFired = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "DriftApproachPerfect", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x0003AF78 File Offset: 0x00039178
	public void Drift()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager._localPlayerDriftCarController.UpdateDriftApproach();
		if (this._driftTurnPressed && !this._driftTutorialPaused && this._callBackHudManager._localPlayerCar.EngineOn && this._callBackHudManager._localPlayerController.DriftTimeSinceCompletion < 110f)
		{
			if (this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.L90 || this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.R90)
			{
				this._bonusAmt += (float)Tuning.Instance.DriftBonus90 * 0.01f * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass] * this._callBackHudManager._localPlayerController.DriftDeltaTurnProgress;
			}
			else
			{
				this._bonusAmt += (float)Tuning.Instance.DriftBonus180 * 0.01f * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass] * this._callBackHudManager._localPlayerController.DriftDeltaTurnProgress;
			}
			this._bonusFeedbackAmountLbl.text = ((int)this._bonusAmt).ToString();
		}
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x0003B0C4 File Offset: 0x000392C4
	private IEnumerator FailDriftBonusFeedback()
	{
		yield return new WaitForEndOfFrame();
		this._bonusAmt = 0f;
		this._bonusFeedbackAmountLbl.text = ((int)this._bonusAmt).ToString();
		if (this._bonusFeedbackEdgeTop.color.a > 0f && this._bonusFeedbackEdgeTop.transform.localScale.x > 0f)
		{
			this._bonusFeedbackEdgeTop.color = this._missHighlight;
		}
		if (this._bonusFeedbackEdgeBottom.color.a > 0f && this._bonusFeedbackEdgeBottom.transform.localScale.x > 0f)
		{
			this._bonusFeedbackEdgeBottom.color = this._missHighlight;
		}
		if (this._bonusFeedbackAdditive.renderer.material.color.a > 0f && this._bonusFeedbackAdditive.transform.localScale.x > 0f)
		{
			this._bonusFeedbackAdditive.renderer.material.color = this._missHighlight;
		}
		if (this._bonusFeedbackBG.color.a > 0f && this._bonusFeedbackBG.transform.localScale.y > 0f)
		{
			this._bonusFeedbackBG.color = this._missHighlight;
		}
		base.StopCoroutine("AnimateBonusFeedbackCoroutine");
		base.StopCoroutine("BlinkBonusLabels");
		base.StopCoroutine("BlinkBonusLabelsUntilStopped");
		TweenColor tc = this._bonusFeedbackEdgeTop.GetComponent<TweenColor>();
		if (tc != null)
		{
			tc.from = this._bonusFeedbackEdgeTop.color;
			tc.to = new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 0f);
			tc.duration = 0.25f;
			tc.Reset();
			tc.Play(true);
		}
		TweenColor tc2 = this._bonusFeedbackEdgeBottom.GetComponent<TweenColor>();
		if (tc2 != null)
		{
			tc2.from = this._bonusFeedbackEdgeBottom.color;
			tc2.to = new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 0f);
			tc2.duration = 0.25f;
			tc2.Reset();
			tc2.Play(true);
		}
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), 0.1f, 0f);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackCoin.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 53f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-29f, 53f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackAmountLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(29f, 53f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(3f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0.2f, null, null);
		yield return new WaitForSeconds(0.2f);
		TweenColor tc3 = this._bonusFeedbackCoin.GetComponent<TweenColor>();
		if (tc3 != null)
		{
			tc3.from = this._bonusFeedbackCoin.color;
			tc3.to = new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 0f);
			tc3.duration = 0.25f;
			tc3.Reset();
			tc3.Play(true);
		}
		TweenColor.Begin(this._bonusFeedbackBG.gameObject, 0.25f, new Color(this._bonusFeedbackBG.color.r, this._bonusFeedbackBG.color.g, this._bonusFeedbackBG.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.25f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.25f, new Color(this._bonusFeedbackAmountLbl.color.r, this._bonusFeedbackAmountLbl.color.g, this._bonusFeedbackAmountLbl.color.b, 0f));
		yield return new WaitForSeconds(0.5f);
		this._animatingBonusFeedback = false;
		this._canDisplayNewMessage = true;
		yield break;
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x0003B0E0 File Offset: 0x000392E0
	private void ShowBoostSuccessFeedback()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._boostChecked = true;
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("ExitCornerSuccessfully");
		int carClass = (int)RaceManager.Instance.PlayerCarRecipe.CarClass;
		this._callBackHudManager._localPlayerCar.CarNOS.ApplyBoost(Tuning.Instance.PerfectLaunchBoostDuration, Tuning.Instance.PerfectDriftBoostTorque[carClass] + Tuning.Instance.PerfectDriftBoostTorque[carClass] * this._callBackHudManager._localPlayerCar.CarNOS.PerfectLaunchBoostIncPercentage);
		this._callBackHudManager._localPlayerController.NumDriftBoost++;
		base.StartCoroutine("BoostSuccess");
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x000082C2 File Offset: 0x000064C2
	private void ShowBoostFailFeedback()
	{
		this._boostChecked = true;
		base.StartCoroutine("FailDriftBonusFeedback");
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x0003B1A8 File Offset: 0x000393A8
	private IEnumerator BoostSuccess()
	{
		this._boostFeedbackText.color = Color.white;
		this._boostFeedbackGreyBar.transform.localScale = Vector3.zero;
		this._boostFeedbackText.transform.localScale = Vector3.zero;
		this._boostFeedbackText.text = "ID_UI_HUD_DRIFT_METER_BOOST_TEXT";
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 0f, 1f)), Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1.5f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, null);
		AnimateScale.Do(this._boostFeedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackGreyBarOrigScale, new Vector3(1f, 0f, 1f)), this._boostFeedbackGreyBarOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0.2f, null, null);
		AnimateScale.Do(this._boostFeedbackText.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.zero, this._boostFeedbackTextOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		this._boostFeedbackText.color = Color.white;
		FadeRenderer.Do(this._boostFeedbackText.gameObject, Color.white, new Color(1f, 1f, 1f, 0.5f), 0.1f, 0.2f);
		FadeRenderer.Do(this._boostFeedbackText.gameObject, new Color(1f, 1f, 1f, 0.3f), Color.white, 0.2f, 0.4f);
		AnimatePosition.Do(this._boostFeedbackLeftFlare, EZAnimation.ANIM_MODE.FromTo, new Vector3(-1500f, this._boostFeedbackLeftFlareOrigLoc.y, this._boostFeedbackLeftFlareOrigLoc.z), new Vector3(1500f, this._boostFeedbackLeftFlareOrigLoc.y, this._boostFeedbackLeftFlareOrigLoc.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.6f, 0f, null, null);
		AnimatePosition.Do(this._boostFeedbackRightFlare, EZAnimation.ANIM_MODE.FromTo, new Vector3(1500f, this._boostFeedbackRightFlareOrigLoc.y, this._boostFeedbackRightFlareOrigLoc.z), new Vector3(-1500f, this._boostFeedbackRightFlareOrigLoc.y, this._boostFeedbackRightFlareOrigLoc.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.6f, 0f, null, null);
		foreach (GameObject flame in this._boostFeedbackFlames)
		{
			if (flame != null)
			{
				FadeRenderer.Do(flame, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.5f), 0.1f, 0.1f);
			}
		}
		yield return new WaitForSeconds(0.2f);
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 2f, 1f)), Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.1f, 0.1f, null, null);
		yield return new WaitForSeconds(0.2f);
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1f, 1f)), Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1.25f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		FadeRenderer.Do(this._boostFeedbackText.gameObject, Color.white, new Color(1f, 1f, 1f, 0.5f), 0.2f, 0f);
		FadeRenderer.Do(this._boostFeedbackText.gameObject, new Color(1f, 1f, 1f, 0.3f), Color.white, 0.2f, 0.2f);
		yield return new WaitForSeconds(1f);
		foreach (GameObject flame2 in this._boostFeedbackFlames)
		{
			if (flame2 != null)
			{
				FadeRenderer.Do(flame2, new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f), 0.1f, 0f);
			}
		}
		TweenColor.Begin(this._boostFeedbackText.gameObject, 0.1f, new Color(1f, 1f, 1f, 0f));
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0.1f, null, null);
		AnimateScale.Do(this._boostFeedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._boostFeedbackGreyBarOrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0.1f, null, null);
		this._driftTutorialOn = false;
		yield break;
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x0003B1C4 File Offset: 0x000393C4
	private void FailDrift()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = 0.8f;
		this.SetFeedback("ID_UI_HUD_FEEDBACK_MISSED_DRIFT_ENTRY", this._good, 1f, 0, false, this._badDrift);
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("FailCorner");
		global::EB.Sequence.Component.Activate(null, "OnDriftMiss", typeof(SequenceEvent_GameEvent));
		TweenColor.Begin(this._driftButtonLight.gameObject, 0.2f, this._good);
		this._callBackHudManager._localPlayerController.NumDriftEarly++;
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("EnterCornerEarly");
		this._callBackHudManager._localPlayerController.PressedDriftType = PlayerController.DRIFT_TYPE.NO_BUTTON_PRESS;
		this._driftExitPerfectFired = false;
		this.ToggleEnableBrake(false);
		this.ToggleClearShiftPrompts();
		this._boostChecked = false;
		this._callBackHudManager._localPlayerController.ResetDriftValues();
		this._callBackHudManager._localPlayerController.DriftBonuses.Add(0);
		this._approachingDrift = false;
		this._driftAttempted = true;
		if (this._callBackHudManager._localPlayerController != null)
		{
			this._callBackHudManager._localPlayerController.DriftBonuses.Add(0);
		}
		else
		{
			global::EB.Debug.LogError("_callBackHudManager._localPlayerController is null!!!", new object[0]);
		}
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x0003B350 File Offset: 0x00039550
	private void EarlyExit()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._boostChecked)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.R180 || this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.R90)
		{
			global::EB.Sequence.Component.Activate(null, "OnDriftRightExit", typeof(SequenceEvent_GameEvent));
		}
		else if (this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.L90)
		{
			global::EB.Sequence.Component.Activate(null, "OnDriftLeftExit", typeof(SequenceEvent_GameEvent));
		}
		this.ToggleEnableBrake(false);
		if (this._callBackHudManager._localPlayerController.DriftTotalTurnProgress < 50f)
		{
			this.SetFeedback("ID_UI_HUD_FEEDBACK_HOLD_DRIFT_BUTTON", this._miss, 3f, 0, false, this._badDrift);
		}
		else
		{
			this.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_DRIFT_EXIT", this._miss, 2f, 0, false, this._badDrift);
		}
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("FailCorner");
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x0003B46C File Offset: 0x0003966C
	private void LateExit()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._driftButtonLight.color != new Color(1f, 1f, 1f, 0f))
		{
			this.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_DRIFT_EXIT", this._miss, 2f, 0, false, this._badDrift);
			this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("FailCorner");
		}
		this.ToggleEnableBrake(false);
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x0003B4FC File Offset: 0x000396FC
	public void ShowDriftEntranceFeedback()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		global::UnityEngine.Debug.Log("Current Drift Approach Percent: " + this._currentDriftApproachPercent);
		if (this._currentDriftApproachPercent > 87.5f)
		{
			this._callBackHudManager._localPlayerController.PressedDriftType = PlayerController.DRIFT_TYPE.PERFECT;
			this.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_DRIFT_ENTRY", this._perfect, 1f, (int)((float)Tuning.Instance.DriftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), true, this._perfectDrift);
			TweenColor.Begin(this._driftButtonLight.gameObject, 0.2f, this._perfect);
			this._callBackHudManager._localPlayerController.NumDriftPerfect++;
			this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("EnterCornerPerfect");
		}
		else
		{
			this._callBackHudManager._localPlayerController.PressedDriftType = PlayerController.DRIFT_TYPE.GOOD;
			this.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_DRIFT_ENTRY", this._good, 1f, 0, false, this._badDrift);
			TweenColor.Begin(this._driftButtonLight.gameObject, 0.2f, this._good);
			this._callBackHudManager._localPlayerController.NumDriftEarly++;
			this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("EnterCornerEarly");
		}
		this._driftExitPerfectFired = false;
		this.ToggleClearShiftPrompts();
		this._boostChecked = false;
		this._callBackHudManager._localPlayerController.ResetDriftValues();
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x000082D7 File Offset: 0x000064D7
	public void ToggleDriftTutorial(bool isTutorial)
	{
		this._driftTutorialOn = isTutorial;
		global::UnityEngine.Debug.LogWarning("WE'RE SETTING THIS DRIFT TUTORIAL THINGY TO: " + isTutorial);
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x000082F5 File Offset: 0x000064F5
	public void OnDriftExitPerfectStart()
	{
		this._inDriftExitPerfectZone = true;
		global::EB.Sequence.Component.Activate(base.gameObject, "DriftExitPerfect", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x0003B69C File Offset: 0x0003989C
	public void OnDriftExitPerfectEnd()
	{
		this._inDriftExitPerfectZone = false;
		if (!this._awardDriftBonus)
		{
			this._awardDriftBonus = false;
			this._showBonusFeedback = false;
		}
		if (this._driftTurnPressed || !this._boostChecked)
		{
			this.ShowBoostFailFeedback();
			this.OnDriftTurnReleased();
			this._driftTurnPressed = false;
			global::EB.Sequence.Component.Activate(null, "OnDriftCameraExit", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x0003B708 File Offset: 0x00039908
	private void OnDriftTurnPressed()
	{
		if (this._resuming)
		{
			this._driftTurnPressed = true;
		}
		if (this._driftTutorialPaused)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "TutorialDriftResumed", typeof(SequenceEvent_GameEvent));
			this._driftTutorialPaused = false;
			if (!this._inDriftExitPerfectZone)
			{
				return;
			}
		}
		if (this._callBackHudManager == null || this._driftAttempted)
		{
			return;
		}
		if (this._currentDriftApproachPercent < 100f || this._driftTutorialOn)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftTurnPressed", typeof(SequenceEvent_GameEvent));
			this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = this._currentDriftApproachPercent;
			this.ShowDriftEntranceFeedback();
			this._driftAttempted = true;
			this._driftTurnPressed = true;
			this._approachingDrift = false;
			this._callBackHudManager._localPlayerController.DriftValue = 1f;
			return;
		}
		this.FailDrift();
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x0003B800 File Offset: 0x00039A00
	private void OnDriftTurnReleased()
	{
		if (this._driftTutorialOn && !this._inDriftExitPerfectZone)
		{
			this._driftTutorialPaused = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "TutorialDriftPaused", typeof(SequenceEvent_GameEvent));
			return;
		}
		if (this._callBackHudManager == null || this._callBackHudManager._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			return;
		}
		this._callBackHudManager._localPlayerController.DriftValue = 1f;
		this.ToggleEnableBrake(false);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftTurnReleased", typeof(SequenceEvent_GameEvent));
		this._driftTurnPressed = false;
		global::EB.Debug.LogWarning("PRESSED DRIFT TYPE = " + this._callBackHudManager._localPlayerController.PressedDriftType, new object[0]);
		if (this._callBackHudManager._localPlayerController.PressedDriftType != PlayerController.DRIFT_TYPE.NO_BUTTON_PRESS)
		{
			global::EB.Debug.LogWarning("_inDriftExitPerfectZone = {0}, _driftTutorialOn = {1}", new object[] { this._inDriftExitPerfectZone, this._driftTutorialOn });
			if (this._inDriftExitPerfectZone)
			{
				this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("ExitCornerSuccessfully");
				this._awardDriftBonus = true;
				this._showBonusFeedback = false;
				this.ShowBoostSuccessFeedback();
			}
			else
			{
				if (this._callBackHudManager._localPlayerController.DriftTotalTurnProgress < 100f)
				{
					this.EarlyExit();
				}
				else
				{
					this.LateExit();
				}
				this._awardDriftBonus = false;
				this._showBonusFeedback = false;
				this.ShowBoostFailFeedback();
			}
		}
		if (this._callBackHudManager._localPlayerController.OnLastCorner && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.LAP && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._callBackHudManager.ClearShiftChecks();
			this.StartShiftMode();
		}
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x00008318 File Offset: 0x00006518
	public void OnDriftModeEnter()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerController.CurrentGameMode == PlayerController.GAME_MODE.SHIFTING)
		{
			this.StartDriftMode();
		}
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x0003B9E8 File Offset: 0x00039BE8
	public void OnDriftLeadUp()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager._localPlayerCar.InitializeAngles();
		this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = 0f;
		this.EnableButtonImmediate(this._eBrake, true);
		this.ToggleEnableBrake(true);
		global::EB.Sequence.Component.Activate(null, "OnDriftButtonShown", typeof(SequenceEvent_GameEvent));
		this._approachingDrift = true;
		this._currentDriftApproachPercent = 0f;
		this._bonusAmt = 0f;
		this._driftAttempted = false;
		this._awardDriftBonus = false;
		this._showBonusFeedback = false;
		this.ToggleShiftFeedback(0);
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x0003BA88 File Offset: 0x00039C88
	public void OnDrifting()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._driftTutorialOn && !this._driftTurnPressed)
		{
			this.OnDriftTurnPressed();
		}
		else if (this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent == 0f && !this._driftAttempted && !this._driftTurnPressed)
		{
			this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = 0.8f;
			this.FailDrift();
		}
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x0003BB10 File Offset: 0x00039D10
	private IEnumerator DoThis()
	{
		yield return new WaitForEndOfFrame();
		this.OnDriftTurnPressed();
		yield break;
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x0003BB2C File Offset: 0x00039D2C
	public void EndDrift()
	{
		this._inDriftExitPerfectZone = false;
		if (!this._boostChecked)
		{
			this.ShowBoostFailFeedback();
		}
		this.ToggleEnableBrake(false);
		this._driftTurnPressed = false;
		this._bonusAmt = 0f;
		if (this._callBackHudManager != null && this._callBackHudManager._localPlayerController.OnLastCorner && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.LAP && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.StartShiftMode();
		}
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x0003BBBC File Offset: 0x00039DBC
	private IEnumerator WaitToTurnShiftingOn()
	{
		if (this._callBackHudManager != null)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this._callBackHudManager._localPlayerCar.RPM > this._callBackHudManager._localPlayerCar.PerfectShiftRPM)
				{
					this._callBackHudManager._localPlayerCar.ShiftUp();
				}
				yield return new WaitForSeconds(0.1f);
			}
		}
		this.ToggleEnableGear(true);
		yield break;
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x0003BBD8 File Offset: 0x00039DD8
	public void ShowOnComingTrafficTransition()
	{
		this._driftTransitionArrow.depth = -13;
		this._driftTransitionBG.depth = -14;
		this._driftTransitionArrow.spriteName = "shift_feedback_arrow";
		this._driftTransitionArrow.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		base.StartCoroutine("OncomingTrafficTransition");
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x0003BC40 File Offset: 0x00039E40
	private IEnumerator OncomingTrafficTransition()
	{
		AnimatePosition.Do(this._driftTransition, EZAnimation.ANIM_MODE.FromTo, Vector3.zero, new Vector3(0f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.3f);
		this._driftTransitionArrow.depth = 7;
		this._driftTransitionBG.depth = 6;
		for (int i = 0; i < 2; i++)
		{
			TweenColor.Begin(this._driftTransitionBG.gameObject, 0.1f, new Color(1f, 1f, 1f, 0f));
			TweenColor.Begin(this._driftTransitionArrow.gameObject, 0.1f, new Color(1f, 1f, 1f, 0f));
			yield return new WaitForSeconds(0.1f);
			TweenColor.Begin(this._driftTransitionBG.gameObject, 0.1f, new Color(1f, 1f, 1f, 1f));
			TweenColor.Begin(this._driftTransitionArrow.gameObject, 0.1f, new Color(1f, 1f, 1f, 1f));
			yield return new WaitForSeconds(0.1f);
		}
		AnimatePosition.Do(this._driftTransition, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 350f, 0f), Vector3.zero, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		TweenColor.Begin(this._driftTransitionBG.gameObject, 0.3f, new Color(0.498039216f, 0.870588243f, 0.164705887f, 0f));
		TweenColor.Begin(this._driftTransitionArrow.gameObject, 0.3f, new Color(0.498039216f, 0.870588243f, 0.164705887f, 0f));
		yield return new WaitForSeconds(0.2f);
		yield break;
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x0003BC5C File Offset: 0x00039E5C
	private void ListenForTrafficSwipe()
	{
		if ((Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android) && Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Began)
			{
				this._touchStartPosition = Input.GetTouch(0).position;
			}
			if (Input.GetTouch(0).phase == TouchPhase.Moved)
			{
				float num = Input.GetTouch(0).position.x - this._touchStartPosition.x;
				global::EB.Debug.Log("INPUTDELTA FOR IPHONE: " + num, new object[0]);
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"START X: ",
					this._touchStartPosition.x,
					", CURRENT X: ",
					Input.GetTouch(0).position.x
				}), new object[0]);
				if (Mathf.Abs(num) > this._swipeThreshold)
				{
					global::EB.Debug.Log("InputDelta iOS: " + num, new object[0]);
					if (num > 0f)
					{
						global::EB.Debug.Log("Setting Swipe to: " + GameHud.Swipe.Right.ToString(), new object[0]);
						this._currentSwipe = GameHud.Swipe.Right;
						this._callBackHudManager._localPlayerController.CurrentSwerveType = PlayerController.SWERVE_TYPE.RIGHT;
					}
					else if (num < 0f)
					{
						global::EB.Debug.Log("Setting Swipe to: " + GameHud.Swipe.Left.ToString(), new object[0]);
						this._currentSwipe = GameHud.Swipe.Left;
						this._callBackHudManager._localPlayerController.CurrentSwerveType = PlayerController.SWERVE_TYPE.LEFT;
					}
					this._listenForTrafficSwipe = false;
					this.CheckForSwipeInput();
				}
			}
		}
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x00008341 File Offset: 0x00006541
	public void EnableSwipeInput()
	{
		this._listenForTrafficSwipe = true;
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x0003BE24 File Offset: 0x0003A024
	public void CheckForSwipeInput()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "AnimNode");
		if (this._callBackHudManager._localPlayerController.CollisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			global::EB.Debug.Log("PLAYER SHOULD SWERVE RIGHT", new object[0]);
			if (this._currentSwipe == GameHud.Swipe.Right)
			{
				global::EB.Debug.Log("PLAYER SWERVED RIGHT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Right_Success");
				foreach (object obj in objectExactMatch.animation)
				{
					AnimationState animationState = (AnimationState)obj;
					if (animationState != null)
					{
						animationState.speed = 2f;
					}
				}
			}
			else if (this._currentSwipe == GameHud.Swipe.Left)
			{
				global::EB.Debug.Log("PLAYER SWERVED LEFT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Left_Fail");
			}
			else
			{
				global::EB.Debug.Log("PLAYER DID NOT SWERVE", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.Log("PLAYER SHOULD SWERVE LEFT", new object[0]);
			if (this._currentSwipe == GameHud.Swipe.Left)
			{
				global::EB.Debug.Log("PLAYER SWERVED LEFT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Left_Success");
				foreach (object obj2 in objectExactMatch.animation)
				{
					AnimationState animationState2 = (AnimationState)obj2;
					if (animationState2 != null)
					{
						animationState2.speed = 2f;
					}
				}
			}
			else if (this._currentSwipe == GameHud.Swipe.Right)
			{
				global::EB.Debug.Log("PLAYER SWERVED RIGHT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Right_Fail");
			}
			else
			{
				global::EB.Debug.Log("PLAYER DID NOT SWERVE", new object[0]);
			}
		}
		this._listenForTrafficSwipe = false;
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x0003C044 File Offset: 0x0003A244
	public void ShowTrafficArrows()
	{
		this._touchStartPosition = Vector2.zero;
		if (this._callBackHudManager._localPlayerController.CollisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			this._oncomingTrafficArrow.transform.eulerAngles = Vector3.zero;
			this._oncomingTrafficArrow.transform.localPosition = new Vector3(-160f, 350f, 0f);
			this._oncomingTrafficArrow.GetComponent<UISprite>().color = new Color(1f, 1f, 1f, 1f);
			base.StartCoroutine(this.AnimateTrafficArrows(1));
		}
		else
		{
			this._oncomingTrafficArrow.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this._oncomingTrafficArrow.transform.localPosition = new Vector3(160f, 35f, 0f);
			this._oncomingTrafficArrow.GetComponent<UISprite>().color = new Color(1f, 1f, 1f, 1f);
			base.StartCoroutine(this.AnimateTrafficArrows(-1));
		}
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x0003C168 File Offset: 0x0003A368
	private IEnumerator AnimateTrafficArrows(int direction)
	{
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		this._oncomingTrafficArrow.GetComponent<UISprite>().color = new Color(1f, 1f, 1f, 0f);
		this._listenForTrafficSwipe = false;
		yield break;
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0003C194 File Offset: 0x0003A394
	private IEnumerator AnimateNeedle()
	{
		int direction = 1;
		float incrementValue = this.SPEED_NEEDLE_ANIMATION_SPEED * global::UnityEngine.Time.deltaTime;
		if (this._prevSpeedNeedleAngle > this._curSpeedNeedleAngle)
		{
			direction = -1;
		}
		while (Mathf.Abs(this._curSpeedNeedleAngle - this._prevSpeedNeedleAngle) > incrementValue)
		{
			this._prevSpeedNeedleAngle += incrementValue * (float)direction;
			this._prevSpeedNeedleAngle = Mathf.Clamp(this._prevSpeedNeedleAngle, this.MAX_SPEED_NEEDLE_ANGLE, this.MIN_SPEED_NEEDLE_ANGLE);
			this._speedNeedle.transform.localRotation = Quaternion.Euler(new Vector3(this._speedNeedleOrigAngle.x, this._speedNeedleOrigAngle.y, this._prevSpeedNeedleAngle));
			yield return null;
		}
		this._speedNeedleAnimating = false;
		yield break;
	}

	// Token: 0x17000177 RID: 375
	// (set) Token: 0x0600085F RID: 2143 RVA: 0x0000834A File Offset: 0x0000654A
	public float Speed
	{
		set
		{
			this._speedLbl.text = string.Format("{0:0}", value);
			this._speedDebugLbl.text = string.Format("Speed: {0:00}", value);
		}
	}

	// Token: 0x17000178 RID: 376
	// (set) Token: 0x06000860 RID: 2144 RVA: 0x0003C1B0 File Offset: 0x0003A3B0
	public float PlayerDistance
	{
		set
		{
			if (this._initialized && this._enabled)
			{
				if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
				{
					this._youDistance.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistance * (this._distanceBarBG.transform.localScale.x + 13f), 0f, this._distanceBarBG.transform.localScale.x + 13f), this._youDistance.transform.localScale.y, this._youDistance.transform.localScale.z);
				}
				else if (this._raceType == RaceDB.RACE_TYPE.HEIST || this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
				{
					this._youDistance_Heist.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistance * (this._distanceBarBG_Heist.transform.localScale.x + 13f), 0f, this._distanceBarBG_Heist.transform.localScale.x + 13f), this._youDistance_Heist.transform.localScale.y, this._youDistance_Heist.transform.localScale.z);
				}
				else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
				{
					this._youDistance_Solo.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistance * (this._distanceBarBG_Solo.transform.localScale.x + 13f), 0f, this._distanceBarBG_Solo.transform.localScale.x + 13f), this._youDistance_Solo.transform.localScale.y, this._youDistance_Solo.transform.localScale.z);
				}
				else if (this._raceType == RaceDB.RACE_TYPE.LAP)
				{
					if (this._callBackHudManager._localPlayerController.CurrentLap == 0)
					{
						float num = Mathf.Clamp01(value / (this._totalTrackDistance - 66f)) * (1f / (float)this._numLaps + 0.02f);
						this._youDistance_Heist.transform.localScale = new Vector3(num * (this._distanceBarBG_Heist.transform.localScale.x + 13f), 24f, this._youDistance_Heist.transform.localScale.z);
					}
					else
					{
						float num2 = 1f / (float)this._numLaps + 0.02f + Mathf.Clamp01((value - (this._totalTrackDistance - 66f)) / (this._totalTrackDistance * (float)(this._numLaps - 1))) * (1f - (1f / (float)this._numLaps + 0.02f));
						this._youDistance_Heist.transform.localScale = new Vector3(num2 * (this._distanceBarBG_Heist.transform.localScale.x + 13f), 24f, this._youDistance_Heist.transform.localScale.z);
					}
				}
				else if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					if (this._callBackHudManager._localPlayerController.CurrentLap == 0)
					{
						float num3 = Mathf.Clamp01(value / (this._totalTrackDistance - 66f)) * (1f / (float)this._numLaps + 0.02f);
						this._youDistance.transform.localScale = new Vector3(num3 * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._youDistance.transform.localScale.z);
					}
					else
					{
						float num4 = 1f / (float)this._numLaps + 0.02f + Mathf.Clamp01((value - (this._totalTrackDistance - 66f)) / (this._totalTrackDistance * (float)(this._numLaps - 1))) * (1f - (1f / (float)this._numLaps + 0.02f));
						this._youDistance.transform.localScale = new Vector3(num4 * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._youDistance.transform.localScale.z);
					}
				}
				if (this._position == 1 && value / RaceManager.Instance.RaceTrackInfo._totalTrackLength < this._opponentDistanceValue / RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI)
				{
					this.Position = 2;
				}
				else if (this._position == 2 && value / RaceManager.Instance.RaceTrackInfo._totalTrackLength > this._opponentDistanceValue / RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI)
				{
					this.Position = 1;
				}
			}
		}
	}

	// Token: 0x17000179 RID: 377
	// (set) Token: 0x06000861 RID: 2145 RVA: 0x0003C700 File Offset: 0x0003A900
	public float OpponentDistance
	{
		set
		{
			if (this._initialized && this._enabled && this._opponentDistance != null)
			{
				if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					if (this._callBackHudManager._aiPlayerController.CurrentLap == 0)
					{
						float num = Mathf.Clamp01(value / (this._totalTrackDistance - 66f)) * (1f / (float)this._numLaps + 0.02f);
						this._opponentDistance.transform.localScale = new Vector3(num * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._opponentDistance.transform.localScale.z);
					}
					else
					{
						float num2 = 1f / (float)this._numLaps + 0.02f + Mathf.Clamp01((value - (this._totalTrackDistance - 66f)) / (this._totalTrackDistance * (float)(this._numLaps - 1))) * (1f - (1f / (float)this._numLaps + 0.02f));
						this._opponentDistance.transform.localScale = new Vector3(num2 * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._opponentDistance.transform.localScale.z);
					}
				}
				else
				{
					this._opponentDistance.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistanceAI * (this._distanceBarBG.transform.localScale.x + 13f), 0f, this._distanceBarBG.transform.localScale.x + 13f), this._opponentDistance.transform.localScale.y, this._opponentDistance.transform.localScale.z);
				}
				this._opponentDistanceValue = value;
			}
		}
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x06000863 RID: 2147 RVA: 0x00008382 File Offset: 0x00006582
	// (set) Token: 0x06000862 RID: 2146 RVA: 0x0003C920 File Offset: 0x0003AB20
	public int Position
	{
		get
		{
			return this._position;
		}
		set
		{
			if (!this._enabled)
			{
				return;
			}
			if (value == 1)
			{
				this._positionNumberLbl.text = "1";
				this._positionSuffixLbl.text = "ID_UI_HUD_POSITION_SUFFIX_1";
			}
			else if (value == 2)
			{
				this._positionNumberLbl.text = "2";
				this._positionSuffixLbl.text = "ID_UI_HUD_POSITION_SUFFIX_2";
			}
			this._position = value;
		}
	}

	// Token: 0x1700017B RID: 379
	// (set) Token: 0x06000864 RID: 2148 RVA: 0x0000838A File Offset: 0x0000658A
	public float Torque
	{
		set
		{
			if (this._enabled)
			{
				this._torqueLbl.text = string.Format("Torque Lb-ft: {0:0.00}", value);
			}
		}
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x0003C994 File Offset: 0x0003AB94
	public void UpdateShiftArrowWarning()
	{
		this._shiftArrowWarningTimer += global::UnityEngine.Time.deltaTime;
		if (this._turningRed)
		{
			if (this._shiftArrowWarningTimer < this.halfBlinkTime)
			{
				this._shiftUpArrowFull.color = Color.Lerp(this._shiftUpArrowFull.color, new Color(1f, 0f, 0f, 1f), this._shiftArrowWarningTimer / this.halfBlinkTime);
			}
			else
			{
				this._shiftArrowWarningTimer = 0f;
				this._turningRed = false;
			}
		}
		else if (this._shiftArrowWarningTimer < this.halfBlinkTime)
		{
			this._shiftUpArrowFull.color = Color.Lerp(this._shiftUpArrowFull.color, new Color(1f, 0f, 0f, 0f), this._shiftArrowWarningTimer / this.halfBlinkTime);
		}
		else
		{
			this._shiftArrowWarningTimer = 0f;
			this._turningRed = true;
		}
	}

	// Token: 0x1700017C RID: 380
	// (set) Token: 0x06000866 RID: 2150 RVA: 0x000083B2 File Offset: 0x000065B2
	public int Gear
	{
		set
		{
			if (value != this._lastGear)
			{
				if (!this._changingGearLabel)
				{
					base.StartCoroutine(this.AnimateGearLabel(value));
				}
				else
				{
					this.WaitToChangeGearLabel(value);
				}
			}
		}
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x0003CA98 File Offset: 0x0003AC98
	private IEnumerator WaitToChangeGearLabel(int newGear)
	{
		while (this._changingGearLabel)
		{
			yield return new WaitForEndOfFrame();
		}
		base.StartCoroutine(this.AnimateGearLabel(newGear));
		yield break;
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x0003CAC4 File Offset: 0x0003ACC4
	private IEnumerator AnimateGearLabel(int target)
	{
		this._changingGearLabel = true;
		while (target != this._lastGear)
		{
			if (target > this._lastGear)
			{
				for (int i = 1; i < this._gearLabels.Length; i++)
				{
					AnimateScale.Do(this._gearLabels[i].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelSizes[i - 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
					AnimatePosition.Do(this._gearLabels[i].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelPositions[i - 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
				}
				for (int j = 1; j < this._gearLabels.Length; j++)
				{
					this._gearLabels[j].color = this._gearLabelColors[j - 1];
				}
				this._gearLabels[0].transform.localPosition = this._gearLabelPositions[this._gearLabels.Length - 1];
				this._lastGear++;
				UILabel[] tempLabels = new UILabel[5];
				for (int k = 0; k < this._gearLabels.Length - 1; k++)
				{
					tempLabels[k] = this._gearLabels[k + 1];
				}
				tempLabels[this._gearLabels.Length - 1] = this._gearLabels[0];
				this._gearLabels = tempLabels;
			}
			else if (target < this._lastGear)
			{
				if (this._lastGear - 2 >= 0)
				{
					this._gearLabels[0].text = (this._lastGear - 1).ToString();
					this._gearLabels[0].color = this._gearLabelColors[1];
				}
				else
				{
					this._gearLabels[0].text = " ";
				}
				for (int l = 0; l < this._gearLabels.Length - 1; l++)
				{
					AnimateScale.Do(this._gearLabels[l].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelSizes[l + 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
					AnimatePosition.Do(this._gearLabels[l].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelPositions[l + 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
				}
				for (int m = 1; m < this._gearLabels.Length - 1; m++)
				{
					this._gearLabels[m].color = this._gearLabelColors[m + 1];
				}
				this._gearLabels[this._gearLabels.Length - 1].transform.localPosition = this._gearLabelPositions[0];
				this._lastGear--;
				UILabel[] tempLabels2 = new UILabel[5];
				for (int n = 1; n < this._gearLabels.Length; n++)
				{
					tempLabels2[n] = this._gearLabels[n - 1];
				}
				tempLabels2[0] = this._gearLabels[this._gearLabels.Length - 1];
				this._gearLabels = tempLabels2;
			}
			for (int i2 = 0; i2 < this._gearLabels.Length; i2++)
			{
				string newLabel = string.Empty;
				if (this._lastGear + i2 - 2 < 0)
				{
					newLabel = string.Empty;
				}
				else if (this._lastGear + i2 - 2 <= this._callBackHudManager._localPlayerCar.CarTorque._perfectShiftRPM.Length - 1)
				{
					newLabel = (this._lastGear + i2 - 2).ToString();
				}
				this._gearLabels[i2].text = newLabel;
			}
			yield return 0;
		}
		this._changingGearLabel = false;
		yield break;
	}

	// Token: 0x1700017D RID: 381
	// (set) Token: 0x06000869 RID: 2153 RVA: 0x000083E6 File Offset: 0x000065E6
	public float Acceleration
	{
		set
		{
			this._accelerationLbl.text = string.Format("Accel: {0:0.00}", value);
		}
	}

	// Token: 0x1700017E RID: 382
	// (set) Token: 0x0600086A RID: 2154 RVA: 0x0003CAF0 File Offset: 0x0003ACF0
	public float TotalTime
	{
		set
		{
			if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
			{
				this._totalTimeLbl.text = value.ToString("0:00.000");
			}
			else if (this._raceType == RaceDB.RACE_TYPE.HEIST || this._raceType == RaceDB.RACE_TYPE.LAP)
			{
				this._totalTimeLbl_Heist.text = value.ToString("0:00.000");
			}
			else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				this._totalTimeLbl_Solo.text = value.ToString("0:00.000");
			}
			else if (this._raceType != RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					this._totalTimeLbl_Heist.text = value.ToString("0:00.000");
				}
			}
		}
	}

	// Token: 0x1700017F RID: 383
	// (set) Token: 0x0600086B RID: 2155 RVA: 0x00008403 File Offset: 0x00006603
	public bool TiresSkidding
	{
		set
		{
			if (value)
			{
				this._wheelSpin.spriteName = "wheelspin_on";
			}
			else
			{
				this._wheelSpin.spriteName = "wheelspin_off";
			}
		}
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x00008430 File Offset: 0x00006630
	public void SetNOSMask(float amount)
	{
		this._nosButton.GetComponent<NOSButton>().SetFillBarAmount(amount);
		if (amount == 1f)
		{
			this.ToggleEnableNOS(false);
		}
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x00008455 File Offset: 0x00006655
	public void SetDoubleNOSMask(float amount)
	{
		this._doubleNosButton.GetComponent<NOSButton>().SetFillBarAmount(amount);
		if (amount == 1f)
		{
			this.ToggleEnableDoubleNOS(false);
		}
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x0003CBC0 File Offset: 0x0003ADC0
	public void SetFeedback(string message, Color color, float displayTime, int bonusAmt, bool isDrift, AudioEvent audioFeedback)
	{
		GameHud.FeedbackMessage feedbackMessage = new GameHud.FeedbackMessage(message, color, displayTime, bonusAmt, isDrift, audioFeedback);
		this._messageQueue.Enqueue(feedbackMessage);
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x0000847A File Offset: 0x0000667A
	public void SetStartFeedback3(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdown3(timeDiff));
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x0000848A File Offset: 0x0000668A
	public void SetStartFeedback2(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdown2(timeDiff));
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0000849A File Offset: 0x0000669A
	public void SetStartFeedback1(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdown1(timeDiff));
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x000084AA File Offset: 0x000066AA
	public void SetStartFeedbackGO(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdownGO(timeDiff));
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x0003CBEC File Offset: 0x0003ADEC
	private IEnumerator AnimateCountdownGO(float timeDiff)
	{
		base.StopCoroutine("AnimateCountdown1");
		this._audioEmitter.Play(this._raceGO);
		this._countdownText.text = "ID_UI_HUD_FEEDBACK_GO";
		this._countdownText.color = Color.green;
		this._countdownGlow.color = Color.green;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = new Color(0.6f, 1f, 0f, 1f);
		this._countdownAdditive.renderer.material.color = new Color(0.5f, 1f, 0.5f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = Vector3.Scale(this._countdownTextOrigScale, new Vector3(0.5f, 0.5f, 0.5f));
		this._countdownText.transform.localPosition = new Vector3(0f, 8f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownFlareOrigScale, this._countdownAdditiveOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 1f), new Color(0.5f, 1f, 0.5f, 0f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 0f), new Color(0.5f, 1f, 0.5f, 0.5f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 1f), new Color(0.5f, 1f, 0.5f, 0f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 0f), new Color(0.5f, 1f, 0.5f, 0.5f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 1f), new Color(0.5f, 1f, 0.5f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.3f);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x0003CC08 File Offset: 0x0003AE08
	private IEnumerator AnimateCountdown3(float timeDiff)
	{
		this._audioEmitter.Play(this._raceCountdown);
		this._countdownText.text = "3";
		this._countdownText.color = Color.red;
		this._countdownGlow.color = Color.red;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = Color.red;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = this._countdownTextOrigScale;
		this._countdownText.transform.localPosition = new Vector3(-1f, 14f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownAdditiveOrigScale, this._countdownFlareOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.5f - timeDiff);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x0003CC34 File Offset: 0x0003AE34
	private IEnumerator AnimateCountdown2(float timeDiff)
	{
		base.StopCoroutine("AnimateCountdown3");
		this._audioEmitter.Play(this._raceCountdown);
		this._countdownText.text = "2";
		this._countdownText.color = Color.red;
		this._countdownGlow.color = Color.red;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = Color.red;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = this._countdownTextOrigScale;
		this._countdownText.transform.localPosition = new Vector3(-1f, 14f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownAdditiveOrigScale, this._countdownFlareOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.5f - timeDiff);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x0003CC60 File Offset: 0x0003AE60
	private IEnumerator AnimateCountdown1(float timeDiff)
	{
		base.StopCoroutine("AnimateCountdown2");
		this._audioEmitter.Play(this._raceCountdown);
		this._countdownText.text = "1";
		this._countdownText.color = Color.red;
		this._countdownGlow.color = Color.red;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = Color.red;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = this._countdownTextOrigScale;
		this._countdownText.transform.localPosition = new Vector3(-1f, 14f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownAdditiveOrigScale, this._countdownFlareOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.5f - timeDiff);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x000084BA File Offset: 0x000066BA
	public void SetFeedbackSmall(string message, Color color)
	{
		this.AnimateFeedbackSmallLbl(message, color);
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0003CC8C File Offset: 0x0003AE8C
	public void ToggleEnableBrake(bool enabled)
	{
		if (enabled)
		{
			this._driftButtonLight.color = Color.white;
		}
		else
		{
			this._driftButtonLight.color = new Color(1f, 1f, 1f, 0f);
		}
		this._driftBtnEnabled = enabled;
		this.ShowButton(this._eBrake, enabled, false);
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x0003CCF0 File Offset: 0x0003AEF0
	public void ToggleEnableGear(bool enableGear)
	{
		this._shiftingEnabled = enableGear;
		this.ShowButton(this._shifter, enableGear, false);
		this._shiftUpArrowFull.color = new Color(1f, 1f, 1f, 0f);
		this._shiftDownArrowFull.color = new Color(1f, 1f, 1f, 0f);
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x000084C4 File Offset: 0x000066C4
	public void FadeLaunchBtn(bool enable)
	{
		this.ShowButton(this._launchBtn, enable, false);
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x000084D4 File Offset: 0x000066D4
	public void ToggleEnableLaunchBtn(bool enable)
	{
		this._launchBtnEnabled = enable;
		if (enable)
		{
			this.ShowButtonImmediate(this._launchBtn, enable);
		}
		else
		{
			this.ShowButton(this._launchBtn, enable, true);
		}
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x0003CD5C File Offset: 0x0003AF5C
	public void ToggleEnableNOS(bool enabled)
	{
		if (enabled)
		{
			if (this._callBackHudManager._localPlayerCar.CarNOS.HasNOS() || this._callBackHudManager.CanUseSuperNOS())
			{
				this._nosEnabled = enabled;
				this.ShowButton(this._nosButton, enabled, false);
			}
		}
		else
		{
			this._nosEnabled = enabled;
			this.ShowButton(this._nosButton, enabled, false);
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x0003CDC8 File Offset: 0x0003AFC8
	public void ToggleEnableDoubleNOS(bool enabled)
	{
		if (enabled)
		{
			if (this._callBackHudManager._localPlayerCar.CarNOS.CanUseDoubleNOS() && this._callBackHudManager._localPlayerCar.CarNOS.HasNOS())
			{
				this._doubleNosEnabled = enabled;
				this.ShowButton(this._doubleNosButton, enabled, false);
			}
		}
		else
		{
			this._doubleNosEnabled = enabled;
			this.ShowButton(this._doubleNosButton, enabled, false);
		}
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x0003CE40 File Offset: 0x0003B040
	private void EnableButtonImmediate(GameObject go, bool show)
	{
		if (go != null)
		{
			foreach (UILabel uilabel in go.GetComponentsInChildren<UILabel>())
			{
				if (uilabel != null)
				{
					uilabel.enabled = show;
				}
			}
			foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>())
			{
				if (renderer != null)
				{
					renderer.enabled = show;
				}
			}
			foreach (UISprite uisprite in go.GetComponentsInChildren<UISprite>())
			{
				if (uisprite != null)
				{
					uisprite.enabled = show;
				}
			}
			foreach (UISlicedSprite uislicedSprite in go.GetComponentsInChildren<UISlicedSprite>())
			{
				if (uislicedSprite != null)
				{
					uislicedSprite.enabled = show;
				}
			}
			foreach (UIFilledSprite uifilledSprite in go.GetComponentsInChildren<UIFilledSprite>())
			{
				if (uifilledSprite != null)
				{
					uifilledSprite.enabled = show;
				}
			}
			foreach (UILabel uilabel2 in go.GetComponentsInChildren<UILabel>())
			{
				if (uilabel2 != null)
				{
					uilabel2.enabled = show;
				}
			}
			foreach (Collider collider in go.GetComponentsInChildren<Collider>())
			{
				if (collider != null)
				{
					collider.enabled = show;
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot show button on hud. GameObject is null!", new object[0]);
		}
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x0003D00C File Offset: 0x0003B20C
	private void ShowButtonImmediate(GameObject go, bool show)
	{
		if (go != null)
		{
			if (show)
			{
				foreach (UILabel uilabel in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel != null)
					{
						uilabel.color = new Color(uilabel.color.r, uilabel.color.g, uilabel.color.b, 1f);
					}
				}
				foreach (UISprite uisprite in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite != null)
					{
						uisprite.color = new Color(uisprite.color.r, uisprite.color.g, uisprite.color.b, 1f);
					}
				}
				foreach (UISlicedSprite uislicedSprite in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite != null)
					{
						uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					}
				}
				foreach (UIFilledSprite uifilledSprite in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite != null)
					{
						uifilledSprite.color = new Color(uifilledSprite.color.r, uifilledSprite.color.g, uifilledSprite.color.b, 1f);
					}
				}
				foreach (UILabel uilabel2 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel2 != null)
					{
						uilabel2.color = new Color(uilabel2.color.r, uilabel2.color.g, uilabel2.color.b, 1f);
					}
				}
				foreach (Collider collider in go.GetComponentsInChildren<Collider>())
				{
					if (collider != null)
					{
						collider.enabled = true;
					}
				}
			}
			else
			{
				foreach (UILabel uilabel3 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel3 != null)
					{
						uilabel3.color = new Color(uilabel3.color.r, uilabel3.color.g, uilabel3.color.b, 0.25f);
					}
				}
				foreach (UISprite uisprite2 in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite2 != null)
					{
						uisprite2.color = new Color(uisprite2.color.r, uisprite2.color.g, uisprite2.color.b, 0.25f);
					}
				}
				foreach (UISlicedSprite uislicedSprite2 in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite2 != null)
					{
						uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 0.25f);
					}
				}
				foreach (UIFilledSprite uifilledSprite2 in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite2 != null)
					{
						uifilledSprite2.color = new Color(uifilledSprite2.color.r, uifilledSprite2.color.g, uifilledSprite2.color.b, 0.25f);
					}
				}
				foreach (UILabel uilabel4 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel4 != null)
					{
						uilabel4.color = new Color(uilabel4.color.r, uilabel4.color.g, uilabel4.color.b, 0.25f);
					}
				}
				foreach (Collider collider2 in go.GetComponentsInChildren<Collider>())
				{
					if (collider2 != null)
					{
						collider2.enabled = false;
					}
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot show button on hud. GameObject is null!", new object[0]);
		}
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x0003D548 File Offset: 0x0003B748
	private void ShowButton(GameObject go, bool show, bool fadeOutCompletely)
	{
		if (go != null)
		{
			if (show)
			{
				foreach (UILabel uilabel in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel != null)
					{
						TweenColor.Begin(uilabel.gameObject, 0.25f, new Color(uilabel.color.r, uilabel.color.g, uilabel.color.b, 1f));
					}
				}
				foreach (UISprite uisprite in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite != null)
					{
						TweenColor.Begin(uisprite.gameObject, 0.25f, new Color(uisprite.color.r, uisprite.color.g, uisprite.color.b, 1f));
					}
				}
				foreach (UISlicedSprite uislicedSprite in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite != null)
					{
						TweenColor.Begin(uislicedSprite.gameObject, 0.25f, new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f));
					}
				}
				foreach (UIFilledSprite uifilledSprite in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite != null)
					{
						TweenColor.Begin(uifilledSprite.gameObject, 0.25f, new Color(uifilledSprite.color.r, uifilledSprite.color.g, uifilledSprite.color.b, 1f));
					}
				}
				foreach (UILabel uilabel2 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel2 != null)
					{
						TweenColor.Begin(uilabel2.gameObject, 0.25f, new Color(uilabel2.color.r, uilabel2.color.g, uilabel2.color.b, 1f));
					}
				}
				foreach (Collider collider in go.GetComponentsInChildren<Collider>())
				{
					if (collider != null)
					{
						collider.enabled = true;
					}
				}
			}
			else if (fadeOutCompletely)
			{
				foreach (UILabel uilabel3 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel3 != null)
					{
						TweenColor.Begin(uilabel3.gameObject, 0.25f, new Color(uilabel3.color.r, uilabel3.color.g, uilabel3.color.b, 0f));
					}
				}
				foreach (UISprite uisprite2 in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite2 != null)
					{
						TweenColor.Begin(uisprite2.gameObject, 0.25f, new Color(uisprite2.color.r, uisprite2.color.g, uisprite2.color.b, 0f));
					}
				}
				foreach (UISlicedSprite uislicedSprite2 in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite2 != null)
					{
						TweenColor.Begin(uislicedSprite2.gameObject, 0.25f, new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 0f));
					}
				}
				foreach (UIFilledSprite uifilledSprite2 in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite2 != null)
					{
						TweenColor.Begin(uifilledSprite2.gameObject, 0.25f, new Color(uifilledSprite2.color.r, uifilledSprite2.color.g, uifilledSprite2.color.b, 0f));
					}
				}
				foreach (UILabel uilabel4 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel4 != null)
					{
						TweenColor.Begin(uilabel4.gameObject, 0.25f, new Color(uilabel4.color.r, uilabel4.color.g, uilabel4.color.b, 0f));
					}
				}
				foreach (Collider collider2 in go.GetComponentsInChildren<Collider>())
				{
					if (collider2 != null)
					{
						collider2.enabled = false;
					}
				}
			}
			else
			{
				foreach (UILabel uilabel5 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel5 != null)
					{
						TweenColor.Begin(uilabel5.gameObject, 0.25f, new Color(uilabel5.color.r, uilabel5.color.g, uilabel5.color.b, 0.25f));
					}
				}
				foreach (UISprite uisprite3 in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite3 != null)
					{
						TweenColor.Begin(uisprite3.gameObject, 0.25f, new Color(uisprite3.color.r, uisprite3.color.g, uisprite3.color.b, 0.25f));
					}
				}
				foreach (UISlicedSprite uislicedSprite3 in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite3 != null)
					{
						TweenColor.Begin(uislicedSprite3.gameObject, 0.25f, new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 0.25f));
					}
				}
				foreach (UIFilledSprite uifilledSprite3 in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite3 != null)
					{
						TweenColor.Begin(uifilledSprite3.gameObject, 0.25f, new Color(uifilledSprite3.color.r, uifilledSprite3.color.g, uifilledSprite3.color.b, 0.25f));
					}
				}
				foreach (UILabel uilabel6 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel6 != null)
					{
						TweenColor.Begin(uilabel6.gameObject, 0.25f, new Color(uilabel6.color.r, uilabel6.color.g, uilabel6.color.b, 0.25f));
					}
				}
				foreach (Collider collider3 in go.GetComponentsInChildren<Collider>())
				{
					if (collider3 != null)
					{
						collider3.enabled = false;
					}
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot show button on hud. GameObject is null!", new object[0]);
		}
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x00008503 File Offset: 0x00006703
	public void ToggleTimer(bool visible)
	{
		this.ToggleObject(visible, this._totalTimeLbl.gameObject, ref this._timerOriginalLocation);
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x0000851D File Offset: 0x0000671D
	public void ToggleEngineInfo(bool visible)
	{
		this.ToggleObject(visible, this._debugEngineInfo, ref this._engineInfoOrigLoc);
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x00008532 File Offset: 0x00006732
	public void TogglePitchBtns(bool visible)
	{
		this.ToggleObject(visible, this._debugPitchBtns, ref this._pitchBtnsOrigLoc);
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x00008547 File Offset: 0x00006747
	public void ToggleShiftBtns(bool visible)
	{
		this.ToggleObject(visible, this._debugShiftBtns, ref this._shiftBtnsOrigLoc);
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x0000855C File Offset: 0x0000675C
	public void ToggleTurnBtns(bool visible)
	{
		this.ToggleObject(visible, this._debugTurnBtns, ref this._turnBtnsOrigLoc);
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x00008571 File Offset: 0x00006771
	public void ToggleShifter(bool visible)
	{
		this.ToggleObject(visible, this._shifter, ref this._shifterOrigLoc);
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0003DDC0 File Offset: 0x0003BFC0
	public void ToggleTach(bool visible)
	{
		if (visible)
		{
			AnimatePosition.Do(this._tachometer, EZAnimation.ANIM_MODE.To, this._tachometerOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._tachometer, EZAnimation.ANIM_MODE.To, this._tachometerOrigLoc + new Vector3(0f, -500f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0f, null, null);
		}
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0003DE48 File Offset: 0x0003C048
	private IEnumerator WaitAndTryAgain(string message, bool flag, float delay)
	{
		yield return new WaitForSeconds(delay);
		base.gameObject.SendMessage(message, flag);
		yield break;
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0003DE90 File Offset: 0x0003C090
	public void ToggleShiftFeedback(int state)
	{
		if (state == this._feedbackState)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerCar.AutoShift || this._callBackHudManager._localPlayerCar.Gear == this._callBackHudManager._localPlayerCar.CarGear.GetTotalGears())
		{
			this.ToggleClearShiftPrompts();
			return;
		}
		this._feedbackState = state;
		if (this._feedbackState == 0)
		{
			this.ToggleClearShiftPrompts();
		}
		else if (this._feedbackState == 1)
		{
			this.ToggleGetReady();
		}
		else if (this._feedbackState == 2)
		{
			this.ToggleShiftNow();
		}
		else if (this._feedbackState == 3)
		{
			this.ToggleLate();
		}
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x00008586 File Offset: 0x00006786
	public void ToggleClearShiftPrompts()
	{
		this.SetFeedbackSmall(string.Empty, Color.clear);
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x00008598 File Offset: 0x00006798
	public void ToggleGetReady()
	{
		this.SetFeedbackSmall("ID_UI_HUD_FEEDBACK_SHIFT_GET_READY", this._getReady);
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x000085AB File Offset: 0x000067AB
	public void ToggleShiftNow()
	{
		this.SetFeedbackSmall("ID_UI_HUD_FEEDBACK_SHIFT_NOW", this._perfect);
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x000085BE File Offset: 0x000067BE
	public void ToggleLate()
	{
		this.SetFeedbackSmall("ID_UI_HUD_FEEDBACK_SHIFT_NOW", this._miss);
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x000085D1 File Offset: 0x000067D1
	private void ToggleObject(bool visible, GameObject gameObject, ref Vector3 originalLocation)
	{
		if (gameObject == null)
		{
			return;
		}
		NGUITools.SetActive(gameObject, visible);
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x0003DF50 File Offset: 0x0003C150
	private IEnumerator AnimateFeedbackLbl()
	{
		if (this._feedbackText == null || this._feedbackColorBar == null || this._feedbackGreyBar == null)
		{
			yield return false;
		}
		this._animatingFeedback = true;
		this._feedbackColorBar.gameObject.SetActive(true);
		this._feedbackText.gameObject.SetActive(true);
		this._feedbackGreyBar.gameObject.SetActive(true);
		GameHud.FeedbackMessage message = this._messageQueue.Dequeue();
		if (message.bonusAmount > 0)
		{
			base.StartCoroutine(this.AnimateBonusFeedbackCoroutine((float)message.bonusAmount, message.color, message.stayOn));
		}
		if (message.audioEvent != null)
		{
			this._audioEmitter.Play(message.audioEvent);
		}
		this._feedbackText.text = message.massage;
		this._feedbackText.color = Color.white;
		this._feedbackColorBar.color = message.color;
		if (this._feedbackColorBar.color == this._perfect)
		{
			this._feedbackColorBar.color = Color.white;
			this._feedbackColorBar.spriteName = "boost_glow_feedback";
		}
		else
		{
			this._feedbackColorBar.spriteName = "feedback_bg_color";
		}
		this._feedbackTotalDisplayTime = message.displayTime;
		this._feedbackAnims[0] = AnimateScale.Do(this._feedbackColorBar.gameObject, EZAnimation.ANIM_MODE.To, this._feedbackColorBarOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		this._feedbackAnims[1] = AnimateScale.Do(this._feedbackText.gameObject, EZAnimation.ANIM_MODE.To, this._feedbackTextOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0.1f, null, null);
		this._feedbackAnims[2] = AnimateScale.Do(this._feedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.To, this._feedbackGreyBarOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.15f, 0.2f, null, null);
		yield return new WaitForSeconds(this._feedbackTotalDisplayTime);
		this._feedbackAnims[0] = AnimateScale.Do(this._feedbackColorBar.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._feedbackColorBar.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f, 0f, null, null);
		this._feedbackAnims[1] = AnimateScale.Do(this._feedbackText.gameObject, EZAnimation.ANIM_MODE.To, Vector3.zero, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f, 0f, null, null);
		this._feedbackAnims[2] = AnimateScale.Do(this._feedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._feedbackGreyBar.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f, 0f, null, null);
		yield return new WaitForSeconds(0.25f);
		if (message.bonusAmount == 0)
		{
			this._canDisplayNewMessage = true;
		}
		this._animatingFeedback = false;
		yield break;
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0003DF6C File Offset: 0x0003C16C
	public void CloseFeedbackLbl()
	{
		if (this._animatingFeedback)
		{
			this.CloseBonusFeedbackLbl();
			base.StopCoroutine("AnimateFeedbackLbl");
			this._feedbackColorBar.gameObject.SetActive(false);
			this._feedbackText.gameObject.SetActive(false);
			this._feedbackGreyBar.gameObject.SetActive(false);
			this._animatingFeedback = false;
			this._canDisplayNewMessage = true;
		}
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x000085E7 File Offset: 0x000067E7
	public void AnimateBonusFeedback(float amt, Color color, bool stayOn)
	{
		base.StartCoroutine(this.AnimateBonusFeedbackCoroutine(amt, color, stayOn));
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0003DFD8 File Offset: 0x0003C1D8
	private IEnumerator AnimateBonusFeedbackCoroutine(float amt, Color color, bool stayOn)
	{
		if (this._bonusFeedbackBG == null || this._bonusFeedbackAmountLbl == null || this._bonusFeedbackLbl == null || this._bonusFeedbackCoin == null || this._bonusFeedbackAdditive == null || this._bonusFeedbackEdgeTop == null || this._bonusFeedbackEdgeBottom == null)
		{
			yield return 0;
		}
		this._animatingBonusFeedback = true;
		this._showBonusFeedback = stayOn;
		if (this._bonusFeedbackBG.GetComponent<TweenColor>() != null)
		{
			global::UnityEngine.Object.Destroy(this._bonusFeedbackBG.GetComponent<TweenColor>());
		}
		this._bonusFeedbackBG.gameObject.SetActive(true);
		this._bonusFeedbackAmountLbl.gameObject.SetActive(true);
		this._bonusFeedbackLbl.gameObject.SetActive(true);
		this._bonusFeedbackCoin.gameObject.SetActive(true);
		this._bonusFeedbackAdditive.gameObject.SetActive(true);
		this._bonusFeedbackEdgeTop.gameObject.SetActive(true);
		this._bonusFeedbackEdgeBottom.gameObject.SetActive(true);
		this._bonusAmt = (float)((int)amt);
		this._bonusFeedbackAmountLbl.text = this._bonusAmt.ToString();
		this._bonusFeedbackBG.color = color;
		if (color == this._perfect)
		{
			this._bonusFeedbackEdgeTop.color = this._perfectHighlight;
			this._bonusFeedbackEdgeBottom.color = this._perfectHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._perfectHighlight;
		}
		else if (color == this._great)
		{
			this._bonusFeedbackEdgeTop.color = this._greatHighlight;
			this._bonusFeedbackEdgeBottom.color = this._greatHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._greatHighlight;
		}
		else if (color == this._good)
		{
			this._bonusFeedbackEdgeTop.color = this._goodHighlight;
			this._bonusFeedbackEdgeBottom.color = this._goodHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._goodHighlight;
		}
		else if (color == this._early)
		{
			this._bonusFeedbackEdgeTop.color = this._earlyHighlight;
			this._bonusFeedbackEdgeBottom.color = this._earlyHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._earlyHighlight;
		}
		else if (color == this._miss)
		{
			this._bonusFeedbackEdgeTop.color = this._missHighlight;
			this._bonusFeedbackEdgeBottom.color = this._missHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._missHighlight;
		}
		this._bonusFeedbackBG.transform.localScale = Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(5f, 1f, 1f));
		this._bonusFeedbackEdgeTop.transform.localScale = Vector3.Scale(this._bonusFeedbackEdgeTopOrigScale, new Vector3(2f, 1f, 1f));
		this._bonusFeedbackEdgeBottom.transform.localScale = Vector3.Scale(this._bonusFeedbackEdgeBottomOrigScale, new Vector3(2f, 1f, 1f));
		this._bonusFeedbackCoin.transform.localScale = Vector3.Scale(this._bonusFeedbackCoinOrigScale, new Vector3(3f, 3f, 1f));
		this._bonusFeedbackAmountLbl.transform.localScale = this._bonusFeedbackAmountLblOrigScale;
		this._bonusFeedbackLbl.transform.localScale = this._bonusFeedbackLblOrigScale;
		this._bonusFeedbackAdditive.transform.localScale = this._bonusFeedbackAdditiveOrigScale;
		this._bonusFeedbackBG.color = new Color(this._bonusFeedbackBG.color.r, this._bonusFeedbackBG.color.g, this._bonusFeedbackBG.color.b, 1f);
		this._bonusFeedbackEdgeTop.color = new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 0f);
		this._bonusFeedbackEdgeBottom.color = new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 0f);
		this._bonusFeedbackCoin.color = new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 0f);
		this._bonusFeedbackAmountLbl.color = new Color(this._bonusFeedbackAmountLbl.color.r, this._bonusFeedbackAmountLbl.color.g, this._bonusFeedbackAmountLbl.color.b, 0f);
		this._bonusFeedbackLbl.color = new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0f);
		this._bonusFeedbackBG.transform.localPosition = new Vector3(0f, 97f, 0f);
		this._bonusFeedbackEdgeTop.transform.localPosition = new Vector3(360f, 118f, -1f);
		this._bonusFeedbackEdgeBottom.transform.localPosition = new Vector3(-360f, 75f, -1f);
		this._bonusFeedbackCoin.transform.localPosition = new Vector3(0f, 97f, -1f);
		this._bonusFeedbackAmountLbl.transform.localPosition = new Vector3(29f, 100f, -1f);
		this._bonusFeedbackLbl.transform.localPosition = new Vector3(-29f, 100f, -1f);
		this._bonusFeedbackAdditive.transform.localPosition = new Vector3(0f, 97f, -40f);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(364f, 64f, 1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(364f, 64f, 1f), Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(1.2f, 1f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0.5f, null, null);
		AnimateScale.Do(this._bonusFeedbackCoin.gameObject, EZAnimation.ANIM_MODE.To, this._bonusFeedbackCoinOrigScale, new EZAnimation.Interpolator(EZAnimation.bounceOut), 0.5f, 0.3f, null, null);
		AnimateScale.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, this._bonusFeedbackEdgeTopOrigScale, new EZAnimation.Interpolator(EZAnimation.linear), 0.5f, 0.3f, null, null);
		AnimateScale.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, this._bonusFeedbackEdgeBottomOrigScale, new EZAnimation.Interpolator(EZAnimation.linear), 0.5f, 0.3f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 118f, -1f), new EZAnimation.Interpolator(EZAnimation.backOut), 0.5f, 0.3f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 75f, -1f), new EZAnimation.Interpolator(EZAnimation.backOut), 0.5f, 0.3f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 118f, -1f), new Vector3(-30f, 118f, -1f), new EZAnimation.Interpolator(EZAnimation.quadraticOut), 2f, 0.8f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 75f, -1f), new Vector3(-30f, 75f, -1f), new EZAnimation.Interpolator(EZAnimation.quadraticOut), 2f, 0.8f, null, null);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 1f), 0.1f, 0f);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), 0.1f, 0.1f);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 1f), 0.1f, 0.2f);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), 0.1f, 0.3f);
		if (!stayOn)
		{
			base.StartCoroutine("BlinkBonusLabels");
		}
		else
		{
			base.StartCoroutine("BlinkBonusLabelsUntilStopped");
		}
		yield return new WaitForSeconds(0.3f);
		if (stayOn && !this._showBonusFeedback)
		{
			yield break;
		}
		TweenColor.Begin(this._bonusFeedbackCoin.gameObject, 0.5f, new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 1f));
		TweenColor.Begin(this._bonusFeedbackEdgeTop.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 1f));
		TweenColor.Begin(this._bonusFeedbackEdgeBottom.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 1f));
		bool driftBonus = false;
		if (stayOn)
		{
			driftBonus = true;
			while (this._showBonusFeedback)
			{
				yield return new WaitForEndOfFrame();
			}
			this._canDisplayNewMessage = true;
			if (!this._awardDriftBonus)
			{
				base.StopCoroutine("BlinkBonusLabels");
				base.StopCoroutine("BlinkBonusLabelsUntilStopped");
				this._callBackHudManager._localPlayerController.DriftBonuses.Add(0);
				yield break;
			}
			this._callBackHudManager._localPlayerController.DriftBonuses.Add(this._bonusAmt);
			yield return new WaitForSeconds(0.25f);
		}
		if (!driftBonus)
		{
			yield return new WaitForSeconds(this._feedbackTotalDisplayTime * 0.8f);
		}
		base.StopCoroutine("BlinkBonusLabels");
		base.StopCoroutine("BlinkBonusLabelsUntilStopped");
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), 0.1f, 0f);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackCoin.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 140f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-29f, 140f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackAmountLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(29f, 140f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(3f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0.2f, null, null);
		TweenColor.Begin(this._bonusFeedbackEdgeTop.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackEdgeBottom.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 0f));
		yield return new WaitForSeconds(0.2f);
		TweenColor.Begin(this._bonusFeedbackBG.gameObject, 0.25f, new Color(this._bonusFeedbackBG.color.r, this._bonusFeedbackBG.color.g, this._bonusFeedbackBG.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackCoin.gameObject, 0.25f, new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.25f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.25f, new Color(this._bonusFeedbackAmountLbl.color.r, this._bonusFeedbackAmountLbl.color.g, this._bonusFeedbackAmountLbl.color.b, 0f));
		yield return new WaitForSeconds(0.25f);
		this._canDisplayNewMessage = true;
		this._animatingBonusFeedback = false;
		yield break;
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0003E020 File Offset: 0x0003C220
	private IEnumerator BlinkBonusLabels()
	{
		int totalBlinks = (int)(this._feedbackTotalDisplayTime * 5f);
		for (int i = 0; i < totalBlinks; i++)
		{
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				yield return new WaitForSeconds(0.1f);
			}
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				yield return new WaitForSeconds(0.1f);
			}
		}
		yield break;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0003E03C File Offset: 0x0003C23C
	private IEnumerator BlinkBonusLabelsUntilStopped()
	{
		for (;;)
		{
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				yield return new WaitForSeconds(0.1f);
			}
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				yield return new WaitForSeconds(0.1f);
			}
		}
		yield break;
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0003E058 File Offset: 0x0003C258
	public void CloseBonusFeedbackLbl()
	{
		if (this._animatingBonusFeedback)
		{
			base.StopCoroutine("AnimateBonusFeedbackCoroutine");
			base.StopCoroutine("BlinkBonusLabels");
			this._bonusFeedbackBG.gameObject.SetActive(false);
			this._bonusFeedbackAmountLbl.gameObject.SetActive(false);
			this._bonusFeedbackLbl.gameObject.SetActive(false);
			this._bonusFeedbackCoin.gameObject.SetActive(false);
			this._bonusFeedbackAdditive.gameObject.SetActive(false);
			this._bonusFeedbackEdgeTop.gameObject.SetActive(false);
			this._bonusFeedbackEdgeBottom.gameObject.SetActive(false);
			this._animatingBonusFeedback = false;
		}
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x0003E104 File Offset: 0x0003C304
	private void AnimateFeedbackSmallLbl(string message, Color color)
	{
		if (this._feedbackColorBar_Small == null || this._feedbackText_Small == null || this._feedbackGreyBar_Small == null)
		{
			return;
		}
		if (message == string.Empty)
		{
			this._feedbackColorBar_Small.transform.localScale = Vector3.zero;
			this._feedbackText_Small.transform.localScale = Vector3.zero;
			this._feedbackGreyBar_Small.transform.localScale = Vector3.zero;
		}
		else
		{
			this._feedbackText_Small.text = message;
			this._feedbackText_Small.color = Color.white;
			this._feedbackColorBar_Small.color = color;
			this._feedbackColorBar_Small.transform.localScale = this._feedbackColorBarOrigScale_Small;
			this._feedbackText_Small.transform.localScale = this._feedbackTextOrigScale_Small;
			this._feedbackGreyBar_Small.transform.localScale = this._feedbackGreyBarOrigScale_Small;
		}
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0003E204 File Offset: 0x0003C404
	private void AnimateLapCompleteLbl()
	{
		if (this._animatingFeedback)
		{
			this.CloseFeedbackLbl();
		}
		if (!this._lapComplete_Color.transform.parent.gameObject.activeSelf)
		{
			this._lapComplete_Color.transform.parent.gameObject.SetActive(true);
		}
		this._lapComplete_Color.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._lapComplete_Color_OrigScale);
		this._lapComplete_Grey.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._lapComplete_Grey_OrigScale);
		this._lapComplete_Text.transform.localPosition = new Vector3(-1800f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z);
		this._lapComplete_Text2.transform.localPosition = new Vector3(1800f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z);
		AnimateScale.DoRT(this._lapComplete_Color.gameObject, EZAnimation.ANIM_MODE.To, this._lapComplete_Color_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.2f, 0.1f, null, null);
		AnimateScale.DoRT(this._lapComplete_Grey.gameObject, EZAnimation.ANIM_MODE.To, this._lapComplete_Grey_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.1f, 0f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text2.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		base.StartCoroutine("BlinkDriftModeText");
		AnimatePosition.DoRT(this._lapComplete_Text.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new Vector3(60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.7f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new Vector3(-60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.7f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new Vector3(1800f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 1.61f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new Vector3(-1800f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 1.61f, null, null);
		AnimateScale.DoRT(this._lapComplete_Color.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Color_OrigScale, Vector3.Scale(this._modeChange_Color_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.7f, null, null);
		AnimateScale.DoRT(this._lapComplete_Grey.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Grey_OrigScale, Vector3.Scale(this._modeChange_Grey_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.9f, null, null);
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0003E7AC File Offset: 0x0003C9AC
	private void AnimateModeChangeLbl()
	{
		if (this._animatingFeedback)
		{
			this.CloseFeedbackLbl();
		}
		this._modeChange_Color.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._modeChange_Color_OrigScale);
		this._modeChange_Grey.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._modeChange_Grey_OrigScale);
		this._modeChange_Stripe1.transform.localPosition = new Vector3(-1800f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z);
		this._modeChange_Stripe2.transform.localPosition = new Vector3(1800f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z);
		this._modeChange_Text.transform.localPosition = new Vector3(-1800f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z);
		this._modeChange_Text.text = "ID_UI_HUD_START_DRIFT_MODE";
		AnimateScale.DoRT(this._modeChange_Color.gameObject, EZAnimation.ANIM_MODE.To, this._modeChange_Color_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.2f, 0.1f, null, null);
		AnimateScale.DoRT(this._modeChange_Grey.gameObject, EZAnimation.ANIM_MODE.To, this._modeChange_Grey_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.1f, 0f, null, null);
		AnimatePosition.DoRT(this._modeChange_Text.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quadraticOut), 0.2f, 0.3f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe1.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe2.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		base.StartCoroutine("BlinkDriftModeText");
		AnimatePosition.DoRT(this._modeChange_Stripe1.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new Vector3(200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 1.3f, 0.7f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new Vector3(-200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 1.3f, 0.7f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe1.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new Vector3(1800f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.3f, 2f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new Vector3(-1800f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.3f, 2f, null, null);
		AnimatePosition.DoRT(this._modeChange_Text.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z), new Vector3(1800f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticIn), 0.2f, 1.7f, null, null);
		AnimateScale.DoRT(this._modeChange_Color.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Color_OrigScale, Vector3.Scale(this._modeChange_Color_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.7f, null, null);
		AnimateScale.DoRT(this._modeChange_Grey.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Grey_OrigScale, Vector3.Scale(this._modeChange_Grey_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.9f, null, null);
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0003EE80 File Offset: 0x0003D080
	private IEnumerator BlinkDriftModeText()
	{
		if (this._modeChange_Text == null)
		{
			yield return 0;
		}
		float timer = 0f;
		bool fadeIn = false;
		Color lastColor = this._modeChange_Text.color;
		int blink = 0;
		int numBlinks = 10;
		bool initialDelayComplete = false;
		while (blink < numBlinks)
		{
			if (global::UnityEngine.Time.timeScale > 0f)
			{
				timer += global::UnityEngine.Time.deltaTime / global::UnityEngine.Time.timeScale;
				if (timer < 0.5f && !initialDelayComplete)
				{
					yield return new WaitForEndOfFrame();
				}
				else if (!initialDelayComplete)
				{
					initialDelayComplete = true;
				}
				Color targetColor = ((!fadeIn) ? Color.white : new Color(0.23137255f, 0.235294119f, 0.235294119f, 1f));
				if (this._modeChange_Text != null)
				{
					this._modeChange_Text.color = Color.Lerp(lastColor, targetColor, timer / 0.1f);
				}
				if (timer > 0.1f)
				{
					if (this._modeChange_Text != null)
					{
						this._modeChange_Text.color = targetColor;
					}
					lastColor = targetColor;
					fadeIn = !fadeIn;
					timer = 0f;
					blink++;
				}
			}
			else
			{
				yield return new WaitForEndOfFrame();
			}
		}
		yield break;
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0003EE9C File Offset: 0x0003D09C
	private IEnumerator AnimateClearHUD()
	{
		NGUITools.SetActive(this._topBar_DragDrift, false);
		NGUITools.SetActive(this._tachometer, false);
		NGUITools.SetActive(this._nosButton, false);
		NGUITools.SetActive(this._doubleNosButton, false);
		yield return new WaitForSeconds(0.15f);
		yield break;
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x000085F9 File Offset: 0x000067F9
	public void OnBrakeTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnBrakeTouched();
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x00008612 File Offset: 0x00006812
	public void OnResetPosition()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.ResetCarPosition();
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0000862B File Offset: 0x0000682B
	public void OnDebugEbrake()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.EBrake(0.5f);
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x00008649 File Offset: 0x00006849
	public void OnDebugStopEbrake()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.EBrake(0f);
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x00008667 File Offset: 0x00006867
	public void OnEBrakeAndStop()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.EBrakeAndStop();
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0003EEB8 File Offset: 0x0003D0B8
	public void OnShiftUpTouched()
	{
		if (!this._shiftingEnabled || this._resuming)
		{
			return;
		}
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerCar == null)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerCar.CarTorque == null)
		{
			return;
		}
		this._shiftUpArrowFull.color = new Color(1f, 1f, 1f, 1f);
		TweenColor.Begin(this._shiftUpArrowFull.gameObject, 0.2f, new Color(1f, 1f, 1f, 0f));
		if (this._callBackHudManager._localPlayerCar.Gear < this._callBackHudManager._localPlayerCar.CarTorque._perfectShiftRPM.Length - 1)
		{
			GameObject gameObject = GameObject.Find("CameraContainer");
			if (gameObject != null)
			{
				DragCameraController componentInChildren = gameObject.GetComponentInChildren<DragCameraController>();
				if (componentInChildren != null)
				{
					componentInChildren.ShiftEffect();
				}
			}
			this.ToggleShiftFeedback(0);
			this._callBackHudManager.OnShiftUpTouched();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnShiftUpTouched", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00008680 File Offset: 0x00006880
	public void OnEBrakeTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x0003EFF8 File Offset: 0x0003D1F8
	public void OnShiftDownTouched()
	{
		if (!this._shiftingEnabled || this._resuming)
		{
			return;
		}
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._shiftDownArrowFull.color = new Color(1f, 1f, 1f, 1f);
		TweenColor.Begin(this._shiftDownArrowFull.gameObject, 0.2f, new Color(1f, 1f, 1f, 0f));
		this._callBackHudManager.OnShiftDownTouched();
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x0003F088 File Offset: 0x0003D288
	public void OnNOSButtonPressed()
	{
		if (!this._nosEnabled || this._resuming)
		{
			return;
		}
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnNOSButtonPressed();
		if (this._callBackHudManager.CanUseSuperNOS())
		{
			this._nosButton.GetComponent<NOSButton>().ShowSuperFlames();
		}
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0003F0E4 File Offset: 0x0003D2E4
	public void OnDoubleNOSButtonPressed()
	{
		if (!this._doubleNosEnabled || this._resuming)
		{
			global::UnityEngine.Debug.LogError("doublenos not enabled");
			return;
		}
		if (this._callBackHudManager == null)
		{
			global::UnityEngine.Debug.LogError("hudmanager is null");
			return;
		}
		this._callBackHudManager.OnDoubleNOSButtonPressed();
		if (this._callBackHudManager.CanUseSuperNOS())
		{
			this._doubleNosButton.GetComponent<NOSButton>().ShowSuperFlames();
		}
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x0003F154 File Offset: 0x0003D354
	public void OnLaunchButtonPressed()
	{
		if (this._callBackHudManager == null || !this._launchBtnEnabled)
		{
			return;
		}
		if (this._callBackHudManager.OnLaunchButtonPressed())
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLaunchButtonPressed", typeof(SequenceEvent_GameEvent));
			if (this._launchBtn != null)
			{
				this._launchBtn.collider.enabled = false;
				this.ToggleEnableLaunchBtn(false);
				this.offStageLaunchButtonBG.SetActive(true);
				this.offStageLaunchButtonGlow.SetActive(true);
				this.ShowButton(this.offStageLaunchButtonBG, false, true);
				this.ShowButton(this.offStageLaunchButtonGlow, false, true);
			}
			if (TutorialManager.Instance.CurrentTutorialId != 1 && TutorialManager.Instance.CurrentTutorialId != 2)
			{
				this.ToggleEnableGear(true);
			}
		}
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x0003F228 File Offset: 0x0003D428
	public void SetLapInfo()
	{
		if (this._callBackHudManager._localPlayerController.CurrentLap < this._numLaps)
		{
			this._lapLabel.text = Localizer.FormatNumber((float)(this._callBackHudManager._localPlayerController.CurrentLap + 1), true) + " / " + Localizer.FormatNumber((float)this._numLaps, true);
			if (this._raceType == RaceDB.RACE_TYPE.LAP)
			{
				this.TotalTime = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._callBackHudManager._localPlayerController.CurrentLap] - this._callBackHudManager._localPlayerController.TotalRaceTime;
			}
		}
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x0003F2D4 File Offset: 0x0003D4D4
	public void SetHeistTimer(float scale, float timeRemaining, bool isStart)
	{
		this._gateTimerFilledSprite.fillAmount = scale;
		this._gateTimer.text = Mathf.Clamp(Mathf.CeilToInt((float)((int)timeRemaining)), 0, 99).ToString();
		if (!isStart)
		{
			if (timeRemaining < 3f)
			{
				this._gateTimerFilledSprite.color = Color.red;
				this._gateTimer.color = Color.red;
			}
			else if (timeRemaining < 5f)
			{
				this._gateTimerFilledSprite.color = Color.yellow;
				this._gateTimer.color = Color.yellow;
			}
			else
			{
				this._gateTimerFilledSprite.color = Color.white;
				this._gateTimer.color = Color.white;
			}
		}
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x0003F398 File Offset: 0x0003D598
	public void CurrentGateCleared(bool isCleared)
	{
		global::EB.Debug.Log("GATE WAS CLEARED: " + isCleared, new object[0]);
		if (isCleared)
		{
			if (this._gates[this._currentGate] != null)
			{
				this._gates[this._currentGate].color = Color.green;
			}
		}
		else if (this._gates[this._currentGate] != null)
		{
			this._gates[this._currentGate].color = Color.red;
		}
		this._currentGate++;
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x0000868E File Offset: 0x0000688E
	private void OnApplyPitchForceClicked()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnApplyPitchForceClicked();
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x000086A7 File Offset: 0x000068A7
	private void OnApplyRollForceClicked()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnApplyRollForceClicked();
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x000086C0 File Offset: 0x000068C0
	private void OnTurnRightTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.TurnRight();
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x000086D9 File Offset: 0x000068D9
	private void OnTurnLeftTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.TurnLeft();
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x000086F2 File Offset: 0x000068F2
	public bool RaceStarted()
	{
		return this._callBackHudManager != null && this._callBackHudManager.RaceStarted;
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x0000870C File Offset: 0x0000690C
	public void EndRace()
	{
		if (this._callBackHudManager != null)
		{
			this._callBackHudManager._localPlayerCar.AutoShift = false;
		}
		base.StartCoroutine("AnimateClearHUD");
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x00008736 File Offset: 0x00006936
	private void OnDestroy()
	{
		this._callBackHudManager.UnloadHud();
	}

	// Token: 0x04000849 RID: 2121
	private float MIN_SPEED_NEEDLE_ANGLE = 104f;

	// Token: 0x0400084A RID: 2122
	private float MAX_SPEED_NEEDLE_ANGLE = -104f;

	// Token: 0x0400084B RID: 2123
	private float SPEED_NEEDLE_ANIMATION_SPEED = 550f;

	// Token: 0x0400084C RID: 2124
	private float MIN_DELTA_RPM_TO_ANIMATE = 20f;

	// Token: 0x0400084D RID: 2125
	private float MAX_TACH_RPM = 8000f;

	// Token: 0x0400084E RID: 2126
	public UIAtlas _hudAtlas;

	// Token: 0x0400084F RID: 2127
	public UIFontBase _rpmNumberFontBase;

	// Token: 0x04000850 RID: 2128
	public UIFontBase _targetSpeedFontBase;

	// Token: 0x04000851 RID: 2129
	public int _rpmNumberSize;

	// Token: 0x04000852 RID: 2130
	public UILabel _rpmLbl;

	// Token: 0x04000853 RID: 2131
	public UILabel _speedLbl;

	// Token: 0x04000854 RID: 2132
	public UILabel _speedLblType;

	// Token: 0x04000855 RID: 2133
	public UILabel _speedDebugLbl;

	// Token: 0x04000856 RID: 2134
	public UILabel[] _gearLabels;

	// Token: 0x04000857 RID: 2135
	public UILabel _torqueLbl;

	// Token: 0x04000858 RID: 2136
	public UILabel _totalTimeLbl;

	// Token: 0x04000859 RID: 2137
	public UILabel _totalTimeLbl_Solo;

	// Token: 0x0400085A RID: 2138
	public UILabel _targetTimeLbl;

	// Token: 0x0400085B RID: 2139
	public UILabel _totalTimeLbl_Heist;

	// Token: 0x0400085C RID: 2140
	public UILabel _accelerationLbl;

	// Token: 0x0400085D RID: 2141
	public UILabel _positionNumberLbl;

	// Token: 0x0400085E RID: 2142
	public UILabel _positionSuffixLbl;

	// Token: 0x0400085F RID: 2143
	public UISprite _wheelSpin;

	// Token: 0x04000860 RID: 2144
	private GameObject _activeTopBar;

	// Token: 0x04000861 RID: 2145
	public GameObject _topBar_DragDrift;

	// Token: 0x04000862 RID: 2146
	public GameObject _topBar_Solo;

	// Token: 0x04000863 RID: 2147
	public GameObject _topBar_Heist;

	// Token: 0x04000864 RID: 2148
	public GameObject _tachometer;

	// Token: 0x04000865 RID: 2149
	public GameObject _tachBG;

	// Token: 0x04000866 RID: 2150
	public UIFilledSprite _redLineFill;

	// Token: 0x04000867 RID: 2151
	public GameObject _speedNeedle;

	// Token: 0x04000868 RID: 2152
	public GameObject _nosButton;

	// Token: 0x04000869 RID: 2153
	public GameObject _doubleNosButton;

	// Token: 0x0400086A RID: 2154
	public UIFilledSprite _nosBar;

	// Token: 0x0400086B RID: 2155
	public UIFilledSprite _doubleNosBar;

	// Token: 0x0400086C RID: 2156
	public GameObject _eBrake;

	// Token: 0x0400086D RID: 2157
	public UISprite _driftButtonLight;

	// Token: 0x0400086E RID: 2158
	public GameObject _shifter;

	// Token: 0x0400086F RID: 2159
	public GameObject _shiftArrows;

	// Token: 0x04000870 RID: 2160
	public UISprite _shiftUpArrow;

	// Token: 0x04000871 RID: 2161
	public UISprite _shiftUpArrowFull;

	// Token: 0x04000872 RID: 2162
	public UISprite _shiftDownArrow;

	// Token: 0x04000873 RID: 2163
	public UISprite _shiftDownArrowFull;

	// Token: 0x04000874 RID: 2164
	public UILabel _feedbackText;

	// Token: 0x04000875 RID: 2165
	public UISprite _feedbackGreyBar;

	// Token: 0x04000876 RID: 2166
	public UISprite _feedbackColorBar;

	// Token: 0x04000877 RID: 2167
	public UILabel _feedbackText_Small;

	// Token: 0x04000878 RID: 2168
	public UISprite _feedbackGreyBar_Small;

	// Token: 0x04000879 RID: 2169
	public UISprite _feedbackColorBar_Small;

	// Token: 0x0400087A RID: 2170
	public GameObject _speedTargetPrompt;

	// Token: 0x0400087B RID: 2171
	public UILabel _speedTargetPrompt_Label;

	// Token: 0x0400087C RID: 2172
	public UILabel _modeChange_Text;

	// Token: 0x0400087D RID: 2173
	public UISprite _modeChange_Grey;

	// Token: 0x0400087E RID: 2174
	public GameObject _modeChange_Color;

	// Token: 0x0400087F RID: 2175
	public UISprite _modeChange_Stripe1;

	// Token: 0x04000880 RID: 2176
	public UISprite _modeChange_Stripe2;

	// Token: 0x04000881 RID: 2177
	public UILabel _lapComplete_Text;

	// Token: 0x04000882 RID: 2178
	public UILabel _lapComplete_Text2;

	// Token: 0x04000883 RID: 2179
	public UISprite _lapComplete_Grey;

	// Token: 0x04000884 RID: 2180
	public GameObject _lapComplete_Color;

	// Token: 0x04000885 RID: 2181
	public UISprite _countdownBG;

	// Token: 0x04000886 RID: 2182
	public UISprite _countdownGlow;

	// Token: 0x04000887 RID: 2183
	public UILabel _countdownText;

	// Token: 0x04000888 RID: 2184
	public GameObject _countdownAdditive;

	// Token: 0x04000889 RID: 2185
	public GameObject _countdownFlare;

	// Token: 0x0400088A RID: 2186
	public GameObject _opponentDistance;

	// Token: 0x0400088B RID: 2187
	public GameObject _youDistance;

	// Token: 0x0400088C RID: 2188
	public GameObject _youDistance_Solo;

	// Token: 0x0400088D RID: 2189
	public GameObject _youDistance_Heist;

	// Token: 0x0400088E RID: 2190
	public GameObject _lapsLabel;

	// Token: 0x0400088F RID: 2191
	public GameObject _lapsDivider;

	// Token: 0x04000890 RID: 2192
	public UILabel _lapLabel;

	// Token: 0x04000891 RID: 2193
	public GameObject _distanceBarBG;

	// Token: 0x04000892 RID: 2194
	public GameObject _distanceBarBG_Solo;

	// Token: 0x04000893 RID: 2195
	public GameObject _distanceBarBG_Heist;

	// Token: 0x04000894 RID: 2196
	public UILabel _gateTimer;

	// Token: 0x04000895 RID: 2197
	public UIFilledSprite _gateTimerFilledSprite;

	// Token: 0x04000896 RID: 2198
	public UISprite[] _gates = new UISprite[6];

	// Token: 0x04000897 RID: 2199
	public Color _offColor;

	// Token: 0x04000898 RID: 2200
	public Color _fullWhite;

	// Token: 0x04000899 RID: 2201
	public Color _early;

	// Token: 0x0400089A RID: 2202
	public Color _good;

	// Token: 0x0400089B RID: 2203
	public Color _great;

	// Token: 0x0400089C RID: 2204
	public Color _perfect;

	// Token: 0x0400089D RID: 2205
	public Color _miss;

	// Token: 0x0400089E RID: 2206
	public Color _getReady;

	// Token: 0x0400089F RID: 2207
	public Color _earlyHighlight;

	// Token: 0x040008A0 RID: 2208
	public Color _goodHighlight;

	// Token: 0x040008A1 RID: 2209
	public Color _greatHighlight;

	// Token: 0x040008A2 RID: 2210
	public Color _perfectHighlight;

	// Token: 0x040008A3 RID: 2211
	public Color _missHighlight;

	// Token: 0x040008A4 RID: 2212
	public GameObject offStageLaunchButtonGlow;

	// Token: 0x040008A5 RID: 2213
	public GameObject offStageLaunchButtonBG;

	// Token: 0x040008A6 RID: 2214
	public bool _hasCompletedIntroAnim;

	// Token: 0x040008A7 RID: 2215
	public bool _canSkipIntro;

	// Token: 0x040008A8 RID: 2216
	private GameObject _infoPlayer_panel;

	// Token: 0x040008A9 RID: 2217
	private UILabel _infoPlayer_carNameLbl;

	// Token: 0x040008AA RID: 2218
	private UILabel _infoPlayer_driverNameLbl;

	// Token: 0x040008AB RID: 2219
	private UILabel _infoPlayer_PILbl;

	// Token: 0x040008AC RID: 2220
	private UISprite _infoPlayer_PIicon;

	// Token: 0x040008AD RID: 2221
	private GameObject _infoPlayer_BG;

	// Token: 0x040008AE RID: 2222
	private GameObject _infoPlayer_whiteBG;

	// Token: 0x040008AF RID: 2223
	private GameObject _infoPlayer_whiteBG_2;

	// Token: 0x040008B0 RID: 2224
	private GameObject _infoPlayer_ribbon;

	// Token: 0x040008B1 RID: 2225
	private UISprite _infoPlayer_logo;

	// Token: 0x040008B2 RID: 2226
	private bool _infoPanelsOpened;

	// Token: 0x040008B3 RID: 2227
	private GameObject _infoAI_panel;

	// Token: 0x040008B4 RID: 2228
	private UILabel _infoAI_carNameLbl;

	// Token: 0x040008B5 RID: 2229
	private UILabel _infoAI_driverNameLbl;

	// Token: 0x040008B6 RID: 2230
	private UILabel _infoAI_PILbl;

	// Token: 0x040008B7 RID: 2231
	private UISprite _infoAI_PIicon;

	// Token: 0x040008B8 RID: 2232
	private GameObject _infoAI_BG;

	// Token: 0x040008B9 RID: 2233
	private GameObject _infoAI_whiteBG;

	// Token: 0x040008BA RID: 2234
	private GameObject _infoAI_whiteBG_2;

	// Token: 0x040008BB RID: 2235
	private GameObject _infoAI_ribbon;

	// Token: 0x040008BC RID: 2236
	private UISprite _infoAI_logo;

	// Token: 0x040008BD RID: 2237
	private GameObject _bonusFeedback;

	// Token: 0x040008BE RID: 2238
	private UILabel _bonusFeedbackLbl;

	// Token: 0x040008BF RID: 2239
	private UILabel _bonusFeedbackAmountLbl;

	// Token: 0x040008C0 RID: 2240
	private UISprite _bonusFeedbackBG;

	// Token: 0x040008C1 RID: 2241
	private UISprite _bonusFeedbackCoin;

	// Token: 0x040008C2 RID: 2242
	private UISprite _bonusFeedbackEdgeTop;

	// Token: 0x040008C3 RID: 2243
	private UISprite _bonusFeedbackEdgeBottom;

	// Token: 0x040008C4 RID: 2244
	private GameObject _bonusFeedbackAdditive;

	// Token: 0x040008C5 RID: 2245
	private bool _showBonusFeedback;

	// Token: 0x040008C6 RID: 2246
	private float _bonusAmt;

	// Token: 0x040008C7 RID: 2247
	public GameObject _launchBtn;

	// Token: 0x040008C8 RID: 2248
	public UILabel _launchLabel;

	// Token: 0x040008C9 RID: 2249
	public GameObject _oncomingTrafficArrow;

	// Token: 0x040008CA RID: 2250
	private bool _listenForTrafficSwipe;

	// Token: 0x040008CB RID: 2251
	private Vector2 _touchStartPosition;

	// Token: 0x040008CC RID: 2252
	private float _swipeThreshold;

	// Token: 0x040008CD RID: 2253
	private bool _touchDown;

	// Token: 0x040008CE RID: 2254
	private GameHud.Swipe _currentSwipe;

	// Token: 0x040008CF RID: 2255
	private bool _driftAttempted;

	// Token: 0x040008D0 RID: 2256
	public GameObject _driftApproachDistanceMeter;

	// Token: 0x040008D1 RID: 2257
	private bool _approachingDrift;

	// Token: 0x040008D2 RID: 2258
	private float _currentDriftApproachPercent;

	// Token: 0x040008D3 RID: 2259
	private bool _driftApproachPerfectFired;

	// Token: 0x040008D4 RID: 2260
	private bool _driftExitPerfectFired;

	// Token: 0x040008D5 RID: 2261
	private bool _driftTutorialOn;

	// Token: 0x040008D6 RID: 2262
	private bool _driftTutorialPaused;

	// Token: 0x040008D7 RID: 2263
	private bool _tutorialPaused;

	// Token: 0x040008D8 RID: 2264
	private bool _inDriftExitPerfectZone;

	// Token: 0x040008D9 RID: 2265
	public UILabel _boostFeedbackText;

	// Token: 0x040008DA RID: 2266
	public UISprite _boostFeedbackGreyBar;

	// Token: 0x040008DB RID: 2267
	public UISprite _boostFeedbackColorBar;

	// Token: 0x040008DC RID: 2268
	public GameObject _boostFeedbackLeftFlare;

	// Token: 0x040008DD RID: 2269
	public GameObject _boostFeedbackRightFlare;

	// Token: 0x040008DE RID: 2270
	public GameObject[] _boostFeedbackFlames;

	// Token: 0x040008DF RID: 2271
	public GameObject _driftTransition;

	// Token: 0x040008E0 RID: 2272
	public UISprite _driftTransitionArrow;

	// Token: 0x040008E1 RID: 2273
	public UISprite _driftTransitionBG;

	// Token: 0x040008E2 RID: 2274
	private bool _initialized;

	// Token: 0x040008E3 RID: 2275
	private GameObject _debugEngineInfo;

	// Token: 0x040008E4 RID: 2276
	private GameObject _debugPitchBtns;

	// Token: 0x040008E5 RID: 2277
	private GameObject _debugShiftBtns;

	// Token: 0x040008E6 RID: 2278
	private GameObject _debugTurnBtns;

	// Token: 0x040008E7 RID: 2279
	private Vector3 _engineInfoOrigLoc;

	// Token: 0x040008E8 RID: 2280
	private Vector3 _pitchBtnsOrigLoc;

	// Token: 0x040008E9 RID: 2281
	private Vector3 _shiftBtnsOrigLoc;

	// Token: 0x040008EA RID: 2282
	private Vector3 _turnBtnsOrigLoc;

	// Token: 0x040008EB RID: 2283
	private Vector3 _getReadyOrigLoc;

	// Token: 0x040008EC RID: 2284
	private Vector3 _shiftNowOrigLoc;

	// Token: 0x040008ED RID: 2285
	private Vector3 _lateOrigLoc;

	// Token: 0x040008EE RID: 2286
	private Vector3 _tachometerOrigLoc;

	// Token: 0x040008EF RID: 2287
	private Vector3 _topBarOrigLoc;

	// Token: 0x040008F0 RID: 2288
	private Vector3 _shifterOrigLoc;

	// Token: 0x040008F1 RID: 2289
	private Vector3 _eBrakeOrigLoc;

	// Token: 0x040008F2 RID: 2290
	private Vector3 _nosOrigLoc;

	// Token: 0x040008F3 RID: 2291
	private Vector3 _doubleNosOrigLoc;

	// Token: 0x040008F4 RID: 2292
	private Vector3 _launchOrigLoc;

	// Token: 0x040008F5 RID: 2293
	private Vector3 _shiftArrowsOrigLoc;

	// Token: 0x040008F6 RID: 2294
	private int _feedbackState;

	// Token: 0x040008F7 RID: 2295
	private float _totalTrackDistance;

	// Token: 0x040008F8 RID: 2296
	private float _totalTrackDistanceAI;

	// Token: 0x040008F9 RID: 2297
	private Vector3 _info_carNameLbl_origScale;

	// Token: 0x040008FA RID: 2298
	private Vector3 _info_ribbon_origScale;

	// Token: 0x040008FB RID: 2299
	private Vector3 _info_logo_origScale;

	// Token: 0x040008FC RID: 2300
	private Vector3 _info_logo_origScale_ai;

	// Token: 0x040008FD RID: 2301
	private Vector3 _info_pi_icon_origScale;

	// Token: 0x040008FE RID: 2302
	private Vector3 _info_piLbl_origScale;

	// Token: 0x040008FF RID: 2303
	private Vector3 _info_username_origScale;

	// Token: 0x04000900 RID: 2304
	private Vector3 _info_whiteBG_origScale;

	// Token: 0x04000901 RID: 2305
	private Vector3 _info_whiteBG_2_origScale;

	// Token: 0x04000902 RID: 2306
	private Vector3 _bonusFeedbackCoinOrigScale;

	// Token: 0x04000903 RID: 2307
	private Vector3 _bonusFeedbackLblOrigScale;

	// Token: 0x04000904 RID: 2308
	private Vector3 _bonusFeedbackAmountLblOrigScale;

	// Token: 0x04000905 RID: 2309
	private Vector3 _bonusFeedbackBGOrigScale;

	// Token: 0x04000906 RID: 2310
	private Vector3 _bonusFeedbackEdgeTopOrigScale;

	// Token: 0x04000907 RID: 2311
	private Vector3 _bonusFeedbackEdgeBottomOrigScale;

	// Token: 0x04000908 RID: 2312
	private Vector3 _bonusFeedbackAdditiveOrigScale;

	// Token: 0x04000909 RID: 2313
	private EZAnimation[] _feedbackBonusAnims = new EZAnimation[4];

	// Token: 0x0400090A RID: 2314
	private Vector3 _countdownTextOrigScale;

	// Token: 0x0400090B RID: 2315
	private Vector3 _countdownBGOrigScale;

	// Token: 0x0400090C RID: 2316
	private Vector3 _countdownGlowOrigScale;

	// Token: 0x0400090D RID: 2317
	private Vector3 _countdownAdditiveOrigScale;

	// Token: 0x0400090E RID: 2318
	private Vector3 _countdownFlareOrigScale;

	// Token: 0x0400090F RID: 2319
	private Vector3 _boostFeedbackTextOrigScale;

	// Token: 0x04000910 RID: 2320
	private Vector3 _boostFeedbackGreyBarOrigScale;

	// Token: 0x04000911 RID: 2321
	private Vector3 _boostFeedbackColorBarOrigScale;

	// Token: 0x04000912 RID: 2322
	private Vector3 _boostFeedbackLeftFlareOrigLoc;

	// Token: 0x04000913 RID: 2323
	private Vector3 _boostFeedbackRightFlareOrigLoc;

	// Token: 0x04000914 RID: 2324
	private float _opponentDistanceValue;

	// Token: 0x04000915 RID: 2325
	private int _position = 1;

	// Token: 0x04000916 RID: 2326
	private int _numLaps = 1;

	// Token: 0x04000917 RID: 2327
	private int _lastGear;

	// Token: 0x04000918 RID: 2328
	private Vector3[] _gearLabelPositions;

	// Token: 0x04000919 RID: 2329
	private Vector3[] _gearLabelSizes;

	// Token: 0x0400091A RID: 2330
	private Color[] _gearLabelColors;

	// Token: 0x0400091B RID: 2331
	private bool _driftTurnPressed;

	// Token: 0x0400091C RID: 2332
	private bool _boostChecked;

	// Token: 0x0400091D RID: 2333
	private SequenceAction_HudManager _callBackHudManager;

	// Token: 0x0400091E RID: 2334
	private Vector3 _feedbackTextOrigScale;

	// Token: 0x0400091F RID: 2335
	private Vector3 _feedbackGreyBarOrigScale;

	// Token: 0x04000920 RID: 2336
	private Vector3 _feedbackColorBarOrigScale;

	// Token: 0x04000921 RID: 2337
	private EZAnimation[] _feedbackAnims = new EZAnimation[3];

	// Token: 0x04000922 RID: 2338
	private Vector3 _feedbackTextOrigScale_Small;

	// Token: 0x04000923 RID: 2339
	private Vector3 _feedbackGreyBarOrigScale_Small;

	// Token: 0x04000924 RID: 2340
	private Vector3 _feedbackColorBarOrigScale_Small;

	// Token: 0x04000925 RID: 2341
	private Vector3 _modeChange_Text_OrigScale;

	// Token: 0x04000926 RID: 2342
	private Vector3 _modeChange_Grey_OrigScale;

	// Token: 0x04000927 RID: 2343
	private Vector3 _modeChange_Color_OrigScale;

	// Token: 0x04000928 RID: 2344
	private Vector3 _lapComplete_Text_OrigScale;

	// Token: 0x04000929 RID: 2345
	private Vector3 _lapComplete_Text2_OrigScale;

	// Token: 0x0400092A RID: 2346
	private Vector3 _lapComplete_Grey_OrigScale;

	// Token: 0x0400092B RID: 2347
	private Vector3 _lapComplete_Color_OrigScale;

	// Token: 0x0400092C RID: 2348
	private float _feedbackTotalDisplayTime = 0.8f;

	// Token: 0x0400092D RID: 2349
	private Queue<GameHud.FeedbackMessage> _messageQueue = new Queue<GameHud.FeedbackMessage>();

	// Token: 0x0400092E RID: 2350
	private bool _canDisplayNewMessage = true;

	// Token: 0x0400092F RID: 2351
	private bool _animatingFeedback;

	// Token: 0x04000930 RID: 2352
	private bool _animatingBonusFeedback;

	// Token: 0x04000931 RID: 2353
	private bool _awardDriftBonus;

	// Token: 0x04000932 RID: 2354
	private float _speedNeedleAngleMultiplier;

	// Token: 0x04000933 RID: 2355
	private Vector3 _speedNeedleOrigAngle;

	// Token: 0x04000934 RID: 2356
	private float _prevSpeedNeedleAngle;

	// Token: 0x04000935 RID: 2357
	private float _curSpeedNeedleAngle;

	// Token: 0x04000936 RID: 2358
	private bool _speedNeedleAnimating;

	// Token: 0x04000937 RID: 2359
	private List<UILabel> _tachometerNumbers = new List<UILabel>();

	// Token: 0x04000938 RID: 2360
	private List<UISprite> _tachometerTeeth = new List<UISprite>();

	// Token: 0x04000939 RID: 2361
	private bool _changingGearLabel;

	// Token: 0x0400093A RID: 2362
	private float _shiftArrowWarningTimer;

	// Token: 0x0400093B RID: 2363
	private float halfBlinkTime = 0.2f;

	// Token: 0x0400093C RID: 2364
	private bool _turningRed = true;

	// Token: 0x0400093D RID: 2365
	private bool _shiftingEnabled;

	// Token: 0x0400093E RID: 2366
	private bool _nosEnabled;

	// Token: 0x0400093F RID: 2367
	private bool _doubleNosEnabled;

	// Token: 0x04000940 RID: 2368
	private bool _launchBtnEnabled = true;

	// Token: 0x04000941 RID: 2369
	private bool _driftBtnEnabled;

	// Token: 0x04000942 RID: 2370
	private bool _resuming;

	// Token: 0x04000943 RID: 2371
	private int _currentGate;

	// Token: 0x04000944 RID: 2372
	private Vector3 _timerOriginalLocation;

	// Token: 0x04000945 RID: 2373
	public RaceDB.RACE_TYPE _raceType;

	// Token: 0x04000946 RID: 2374
	private bool _enabled = true;

	// Token: 0x04000947 RID: 2375
	private AudioEmitter _audioEmitter;

	// Token: 0x04000948 RID: 2376
	public AudioEvent _perfectShift;

	// Token: 0x04000949 RID: 2377
	public AudioEvent _badShift;

	// Token: 0x0400094A RID: 2378
	public AudioEvent _perfectDrift;

	// Token: 0x0400094B RID: 2379
	public AudioEvent _badDrift;

	// Token: 0x0400094C RID: 2380
	public AudioEvent _missedDrift;

	// Token: 0x0400094D RID: 2381
	public AudioEvent _raceCountdown;

	// Token: 0x0400094E RID: 2382
	public AudioEvent _heistCountdown;

	// Token: 0x0400094F RID: 2383
	public AudioEvent _raceGO;

	// Token: 0x04000950 RID: 2384
	public GameObject _driftGlow;

	// Token: 0x04000951 RID: 2385
	private Color _colorOriginal;

	// Token: 0x04000952 RID: 2386
	private Color _colorAlpha;

	// Token: 0x04000953 RID: 2387
	public float _driftGlowPeriod = 0.5f;

	// Token: 0x04000954 RID: 2388
	private Coroutine _animateIn;

	// Token: 0x0200017E RID: 382
	private struct FeedbackMessage
	{
		// Token: 0x060008B0 RID: 2224 RVA: 0x00008743 File Offset: 0x00006943
		public FeedbackMessage(string messageContent, Color messageColor, float totalDisplayTime, int bonusAmt, bool isDrift, AudioEvent audioEvent)
		{
			this.massage = messageContent;
			this.color = messageColor;
			this.displayTime = totalDisplayTime;
			this.bonusAmount = bonusAmt;
			this.stayOn = isDrift;
			this.audioEvent = audioEvent;
		}

		// Token: 0x04000955 RID: 2389
		public string massage;

		// Token: 0x04000956 RID: 2390
		public Color color;

		// Token: 0x04000957 RID: 2391
		public float displayTime;

		// Token: 0x04000958 RID: 2392
		public bool stayOn;

		// Token: 0x04000959 RID: 2393
		public AudioEvent audioEvent;

		// Token: 0x0400095A RID: 2394
		public int bonusAmount;
	}

	// Token: 0x0200017F RID: 383
	public enum Swipe
	{
		// Token: 0x0400095C RID: 2396
		Null,
		// Token: 0x0400095D RID: 2397
		Left,
		// Token: 0x0400095E RID: 2398
		Right
	}
}
