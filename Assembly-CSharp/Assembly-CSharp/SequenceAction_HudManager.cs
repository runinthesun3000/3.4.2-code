using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B4 RID: 180
[MenuItem(Path = "Actions/Hud Manager")]
public class SequenceAction_HudManager : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000498 RID: 1176 RVA: 0x000292F0 File Offset: 0x000274F0
	[Entry]
	public void ShowHud()
	{
		this._gameHud = GameObject.Find("HudUI").GetComponent<GameHud>();
		this._gameHud.CallbackHudManager = this;
		GameObject gameObject = this._AiCar.Value as GameObject;
		if (gameObject != null)
		{
			this._aiCar = gameObject.GetComponent<CarEngine>();
			this._aiCarController = gameObject.GetComponent<CarController>();
			this._aiPlayerController = gameObject.GetComponent<PlayerController>();
			this._aiPlayerLaunchController = gameObject.GetComponent<LaunchController>();
			this._aiPlayerLaunchController.CountdownStarted = false;
		}
		GameObject gameObject2 = this._PlayerCar.Value as GameObject;
		this._localPlayerCar = gameObject2.GetComponent<CarEngine>();
		this._localCarController = gameObject2.GetComponent<CarController>();
		this._localPlayerController = gameObject2.GetComponent<PlayerController>();
		this._localPlayerLaunchController = gameObject2.GetComponent<LaunchController>();
		this._localPlayerLaunchController.CountdownStarted = false;
		this._localPlayerDriftCarController = gameObject2.GetComponent<DriftCarController>();
		this._isHeist = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.HEIST;
		RaceManager.Instance.HUDManager = this;
		this.ResetHud();
		this.Activate();
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x000053D0 File Offset: 0x000035D0
	[Entry]
	public void AnimateIn()
	{
		this._gameHud.AnimateIn();
		this._HudAnimatedIn.Invoke();
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x000053E8 File Offset: 0x000035E8
	[Entry]
	public void ShowTrafficArrows()
	{
		this._gameHud.ShowTrafficArrows();
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x000053F5 File Offset: 0x000035F5
	[Entry]
	public void EnableSwipeInput()
	{
		this._gameHud.ShowOnComingTrafficTransition();
		this._gameHud.EnableSwipeInput();
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x0000540D File Offset: 0x0000360D
	[Entry]
	public void CheckForSwipeInput()
	{
		this._gameHud.CheckForSwipeInput();
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x00029408 File Offset: 0x00027608
	public override bool Update()
	{
		if (this._localPlayerCar == null)
		{
			return true;
		}
		if (!this._raceStarted)
		{
			if (!this._countdownStarted && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || FastGamepad.ActivateButtonPressed()) && TutorialManager.Instance.IsTutorialCompleted() && this._gameHud._raceType != RaceDB.RACE_TYPE.HEIST && this._gameHud._canSkipIntro && (this._gameHud.InfoPanelsOpened || this._gameHud._raceType == RaceDB.RACE_TYPE.LAP || this._gameHud._raceType == RaceDB.RACE_TYPE.SPEED_TRAP))
			{
				global::EB.Sequence.Component.Activate(null, "OnOpeningCinematicSkipped", typeof(SequenceEvent_GameEvent));
				this._gameHud.OnInfoPanelsClear();
				this.AnimateIn();
			}
			this.UpdateCountDown();
		}
		else if (this._localPlayerCar.Gear == 0)
		{
			this._autoLaunchTimer += global::UnityEngine.Time.deltaTime;
			if (this._autoLaunchTimer > Tuning.Instance.AutoLaunchTime)
			{
				this._gameHud.OnLaunchButtonPressed();
			}
		}
		this._gameHud.RPM = Mathf.Clamp(this._localPlayerCar.RPM, 0f, this._localPlayerCar.CarTorque.MaxRPM);
		this._gameHud.Speed = this._localPlayerController.Speed;
		this._gameHud.Torque = this._localPlayerCar.Torque;
		this._gameHud.Gear = this._localPlayerCar.Gear;
		this._gameHud.Acceleration = this._localPlayerCar.Acceleration;
		this._gameHud.TotalTime = this._localPlayerController.TotalRaceTime;
		this._gameHud.TiresSkidding = this._localPlayerCar.TiresSkidding;
		this._gameHud.PlayerDistance = this._localCarController.DistanceTravelled;
		this._gameHud.SetNOSMask(this._localPlayerCar.CarNOS.NosPercentageUsed);
		this._gameHud.SetDoubleNOSMask(this._localPlayerCar.CarNOS.DoubleNosPercentageUsed);
		if (this._aiCarController != null)
		{
			this._gameHud.OpponentDistance = this._aiCarController.DistanceTravelled;
			if (this._gameHud._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				this.UpdateLapInfo();
			}
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.HEIST && this._raceStarted)
		{
			this.UpdateHeistTimer();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this.UpdateHeistTimer();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this.UpdateLapInfo();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this.UpdateSpeedTrapInfo();
		}
		return true;
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x0000541A File Offset: 0x0000361A
	[Entry]
	public void EndRace()
	{
		this._gameHud.EndRace();
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00005427 File Offset: 0x00003627
	[Entry]
	public void StartRace()
	{
		this._raceStarted = true;
		this._gameHud.ToggleEnableNOS(true);
		this._gameHud.ToggleEnableDoubleNOS(true);
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x00005448 File Offset: 0x00003648
	[Entry]
	public void OnEnableGear()
	{
		this._gameHud.ToggleEnableGear(true);
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x00005456 File Offset: 0x00003656
	[Entry]
	public void OnDisableGear()
	{
		this._gameHud.ToggleEnableGear(false);
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x00005464 File Offset: 0x00003664
	[Entry]
	public void OnDisableLaunchBtn()
	{
		this._gameHud.ToggleEnableLaunchBtn(false);
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x00005472 File Offset: 0x00003672
	[Entry]
	public void OnEnableLaunchBtn()
	{
		this._gameHud.ToggleEnableLaunchBtn(true);
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x00005480 File Offset: 0x00003680
	[Entry]
	public void OnEnableNOS()
	{
		this._gameHud.ToggleEnableNOS(true);
		this._gameHud.ToggleEnableDoubleNOS(true);
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x0000549A File Offset: 0x0000369A
	[Entry]
	public void OnDisableNOS()
	{
		this._gameHud.ToggleEnableNOS(false);
		this._gameHud.ToggleEnableDoubleNOS(false);
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x000054B4 File Offset: 0x000036B4
	[Entry]
	public void OnEnableBrake()
	{
		this._gameHud.ToggleEnableBrake(true);
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x000054C2 File Offset: 0x000036C2
	[Entry]
	public void OnDisableBrake()
	{
		this._gameHud.ToggleEnableBrake(false);
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x000054D0 File Offset: 0x000036D0
	[Entry]
	public void OnGateFailed()
	{
		this._gameHud.CurrentGateCleared(false);
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x000054DE File Offset: 0x000036DE
	[Entry]
	public void OnGateCleared()
	{
		this._gameHud.CurrentGateCleared(true);
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x000054EC File Offset: 0x000036EC
	[Entry]
	public void OnDriftLeadUp()
	{
		this._gameHud.OnDriftLeadUp();
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x000054F9 File Offset: 0x000036F9
	[Entry]
	public void OnDrifting()
	{
		this._gameHud.OnDrifting();
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x00005506 File Offset: 0x00003706
	[Entry]
	public void OnDriftExitPerfectStart()
	{
		this._gameHud.OnDriftExitPerfectStart();
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x00005513 File Offset: 0x00003713
	[Entry]
	public void OnDriftExitPerfectEnd()
	{
		this._gameHud.OnDriftExitPerfectEnd();
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x00005520 File Offset: 0x00003720
	[Entry]
	public void OnDriftExit()
	{
		this._gameHud.EndDrift();
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x0000552D File Offset: 0x0000372D
	[Entry]
	public void StartRevving()
	{
		this._localPlayerCar.ToggleEngineOn(true);
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x0000553B File Offset: 0x0000373B
	[Entry]
	public void EnableDriftTutorial()
	{
		this._gameHud.ToggleDriftTutorial(true);
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x00005549 File Offset: 0x00003749
	[Entry]
	public void DisableDriftTutorial()
	{
		this._gameHud.ToggleDriftTutorial(false);
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x00005557 File Offset: 0x00003757
	[Entry]
	public void ShowGateClearedFeedback()
	{
		this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GATE_CLEARED", this._gameHud._perfect, 1f, 0, false, null);
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x000296F0 File Offset: 0x000278F0
	[Entry]
	public void ShowBlownManifold()
	{
		this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_BLOWN_MANIFOLD", this._gameHud._miss, 5f, 0, false, null);
		this._gameHud._feedbackColorBar_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
		this._gameHud._feedbackGreyBar_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
		this._gameHud._feedbackText_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0000557C File Offset: 0x0000377C
	[Entry]
	public void OnDriftModeEnter()
	{
		this._gameHud.OnDriftModeEnter();
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x00005589 File Offset: 0x00003789
	[Entry]
	public void OnInfoPanelsOpen()
	{
		this._gameHud.OnInfoPanelsOpen();
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x00005596 File Offset: 0x00003796
	[Entry]
	public void OnInfoPanelsClear()
	{
		this._gameHud.OnInfoPanelsClear();
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x000055A3 File Offset: 0x000037A3
	[Entry]
	public void OnGameplayResume()
	{
		this._gameHud.OnGameplayResume();
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x000055B0 File Offset: 0x000037B0
	[Entry]
	public void OnTutorialPause()
	{
		this._gameHud.OnTutorialPause();
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x000055BD File Offset: 0x000037BD
	[Entry]
	public void OnTutorialResume()
	{
		this._gameHud.OnTutorialResume();
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x000055CA File Offset: 0x000037CA
	[Entry]
	public void LapComplete()
	{
		this._gameHud.LapComplete();
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x0002979C File Offset: 0x0002799C
	public void OnGasPedalPressed(bool pressed)
	{
		if (this._raceStarted && this._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			return;
		}
		if (this._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			if (!this._countdownStarted && pressed)
			{
				this._OnStartCountdown.Invoke();
			}
			if (pressed)
			{
				this._localPlayerCar.RevEngine(this._localPlayerCar.CarTorque._revRPMIncAmount, this._localPlayerCar.CarTorque._minRPM, this._localPlayerCar.CarTorque._maxRPM);
				this._revvingEngine = true;
			}
			else
			{
				this._revvingEngine = false;
			}
		}
		else if (pressed)
		{
			this._revvingEngine = true;
		}
		else
		{
			this._revvingEngine = false;
		}
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x000055D7 File Offset: 0x000037D7
	public void OnBrakeTouched()
	{
		if (this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			this._localPlayerCar.Brake(false);
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060004BD RID: 1213 RVA: 0x000055F6 File Offset: 0x000037F6
	public bool Skidding
	{
		get
		{
			return this._localPlayerLaunchController.Skidding;
		}
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x00005603 File Offset: 0x00003803
	public void EBrakeAndStop()
	{
		this._localPlayerCar.ApplyEBrake(true, 15f);
		this._localPlayerCar.Brake(false);
		this.TurnLeft();
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x00005628 File Offset: 0x00003828
	public void EBrake(float eBrakeMultiplier)
	{
		if (eBrakeMultiplier > 0f)
		{
			this._localPlayerCar.ApplyEBrake(true, eBrakeMultiplier);
		}
		else
		{
			this._localPlayerCar.ApplyEBrake(false, 0f);
		}
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x00005658 File Offset: 0x00003858
	public void ResetCarPosition()
	{
		this._localCarController.DistanceTravelled = 0f;
		this._localPlayerController.DriftState = PlayerController.DRIFT_STATE.NONE;
		this._localPlayerCar.DebugRelocateCar(Vector3.zero);
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x00029864 File Offset: 0x00027A64
	public void OnShiftUpTouched()
	{
		if (!this._raceStarted)
		{
			return;
		}
		bool flag = true;
		if (this._localPlayerCar.Gear < 10 && this._shiftChecks[this._localPlayerCar.Gear] > 0)
		{
			flag = false;
		}
		this._shiftChecks[this._localPlayerCar.Gear]++;
		if (this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED && !this._localPlayerCar.AutoShift)
		{
			if (this._localPlayerCar.Gear == 1)
			{
				if (this._localPlayerCar.RPM > 1f * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_SHIFT", this._gameHud._miss, 1f, 0, false, this._gameHud._badShift);
					if (flag)
					{
						this._localPlayerController.NumShiftLate++;
					}
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_SHIFT", this._gameHud._perfect, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, this._gameHud._perfectShift);
					if (flag)
					{
						this._localPlayerController.NumShiftPerfect++;
					}
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 2f) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_SHIFT", this._gameHud._great, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, null);
					if (flag)
					{
						this._localPlayerController.NumShiftGreat++;
					}
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 3f) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_SHIFT", this._gameHud._good, 1f, 0, false, null);
					if (flag)
					{
						this._localPlayerController.NumShiftGood++;
					}
				}
				else
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_SHIFT", this._gameHud._early, 1f, 0, false, this._gameHud._badShift);
					if (flag)
					{
						this._localPlayerController.NumShiftEarly++;
					}
				}
			}
			else if (this._localPlayerCar.RPM > 1f * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_SHIFT", this._gameHud._miss, 1f, 0, false, this._gameHud._badShift);
				if (flag)
				{
					this._localPlayerController.NumShiftLate++;
				}
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 1f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_SHIFT", this._gameHud._perfect, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, this._gameHud._perfectShift);
				if (flag)
				{
					this._localPlayerController.NumShiftPerfect++;
				}
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 2f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_SHIFT", this._gameHud._great, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, null);
				if (flag)
				{
					this._localPlayerController.NumShiftGreat++;
				}
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 3f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_SHIFT", this._gameHud._good, 1f, 0, false, null);
				if (flag)
				{
					this._localPlayerController.NumShiftGood++;
				}
			}
			else
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_SHIFT", this._gameHud._early, 1f, 0, false, this._gameHud._badShift);
				if (flag)
				{
					this._localPlayerController.NumShiftEarly++;
				}
			}
			this._localPlayerCar.ShiftUp();
		}
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x00005686 File Offset: 0x00003886
	public void ClearShiftChecks()
	{
		this._shiftChecks = new int[9];
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00029E18 File Offset: 0x00028018
	public void OnShiftDownTouched()
	{
		if (this._localPlayerController.RaceState == PlayerController.RACE_STATE.FINISHED)
		{
			return;
		}
		int num = this._localPlayerCar.ShiftDown();
		if (!this._raceStarted && num == 0)
		{
			this._localPlayerCar.ForceToggleSkidding(false);
			this._localPlayerCar.ToggleAdditionalBrakingForce(true);
			this._localPlayerCar.AdditionalBrakingForceMultiplier = 900f;
		}
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x00029E7C File Offset: 0x0002807C
	public void OnNOSButtonPressed()
	{
		if (this._localPlayerCar.CarNOS.NosPercentageUsed == 0f && this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			global::EB.Sequence.Component.Activate(null, "OnNOSUsed", typeof(SequenceEvent_GameEvent));
			this._localPlayerController.NosUsed = true;
			this._localPlayerCar.ApplyNOS();
			this._localPlayerController.NosGear = this._localPlayerCar.Gear;
			this._localPlayerController.SetNosTime();
		}
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x00029F04 File Offset: 0x00028104
	public void OnDoubleNOSButtonPressed()
	{
		if (this._localPlayerCar.CarNOS.DoubleNosPercentageUsed == 0f && this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			global::EB.Sequence.Component.Activate(null, "OnNOSUsed", typeof(SequenceEvent_GameEvent));
			this._localPlayerCar.ApplyDoubleNOS();
			this._localPlayerController.DoubleNosUsed = true;
			this._localPlayerController.DoubleNosGear = this._localPlayerCar.Gear;
			this._localPlayerController.SetDoubleNosTime();
		}
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x00029F8C File Offset: 0x0002818C
	public bool OnLaunchButtonPressed()
	{
		if (this._localPlayerLaunchController.Launch(this._RaceCountDown.GetValue<float>()))
		{
			switch (this._localPlayerController.StartShiftQuality)
			{
			case PlayerController.START_SHIFT_QUALITY.EARLY:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_LAUNCH", this._gameHud._early, 1f, 0, false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.GOOD:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_LAUNCH", this._gameHud._good, 1f, 0, false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.GREAT:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_LAUNCH", this._gameHud._great, 1f, (int)((float)Tuning.Instance.StartBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.PERFECT:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_LAUNCH", this._gameHud._perfect, 1f, (int)((float)Tuning.Instance.StartBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), false, null);
				if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRAG)
				{
					char[] array = new char[] { '&' };
					string[] array2 = Tuning.Instance.CarsThatWheelie.Split(array, StringSplitOptions.RemoveEmptyEntries);
					foreach (string text in array2)
					{
						if (this._localPlayerCar.GetComponent<CarData>().FriendlyName.Equals(text) && (this._localPlayerCar.name.ToLower().Contains("ff6") || this._localPlayerCar.name.ToLower().Contains("ff4")) && RaceManager.Instance.PlayerCarRecipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE) >= 4)
						{
							global::EB.Debug.Log("PLAY WHEELIE ANIMATION!", new object[0]);
							global::EB.Sequence.Component.Activate(this._localPlayerCar.gameObject, "PlayWheelieAnimation", typeof(SequenceEvent_GameEvent));
						}
					}
				}
				break;
			case PlayerController.START_SHIFT_QUALITY.LATE:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_POOR_LAUNCH", this._gameHud._miss, 1f, 0, false, null);
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x00005695 File Offset: 0x00003895
	public void OnApplyPitchForceClicked()
	{
		this._localPlayerCar.ApplyPitchForceClicked();
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x000056A2 File Offset: 0x000038A2
	public void OnApplyRollForceClicked()
	{
		this._localPlayerCar.ApplyRollForceClicked();
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x000056AF File Offset: 0x000038AF
	public void TurnRight()
	{
		this._localPlayerCar.WheelTurnAngle = 10f;
		this._localPlayerCar.TurnRight(CarEngine.TURN_ANGLE.TURN_90);
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x000056CE File Offset: 0x000038CE
	public void TurnLeft()
	{
		this._localPlayerCar.WheelTurnAngle = 10f;
		this._localPlayerCar.TurnLeft(CarEngine.TURN_ANGLE.TURN_180);
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x060004CB RID: 1227 RVA: 0x000056F0 File Offset: 0x000038F0
	public bool RaceStarted
	{
		get
		{
			return this._raceStarted;
		}
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x000056F8 File Offset: 0x000038F8
	public void UpdateLapInfo()
	{
		this._gameHud.SetLapInfo();
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x00002A75 File Offset: 0x00000C75
	public void UpdateSpeedTrapInfo()
	{
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0002A1E8 File Offset: 0x000283E8
	public void UpdateHeistTimer()
	{
		this._gameHud.SetHeistTimer(1f - this._localPlayerController.CurPlayerHeistGateTime / this._localPlayerController.CurHeistGateTotalTime, this._localPlayerController.CurHeistGateTotalTime - this._localPlayerController.CurPlayerHeistGateTime, false);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x00005705 File Offset: 0x00003905
	public void CheckTargetTime()
	{
		if (this._localPlayerController.TotalRaceTime > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0])
		{
			this._gameHud._targetTimeLbl.color = Color.red;
		}
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x00005741 File Offset: 0x00003941
	public bool CanUseSuperNOS()
	{
		return this._localPlayerCar.CarNOS.CanUseSuperNOS();
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x00005753 File Offset: 0x00003953
	public bool CountdownStarted()
	{
		return this._countdownStarted;
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x0002A238 File Offset: 0x00028438
	private void UpdateCountDown()
	{
		float num = this._RaceCountDown.GetValue<float>();
		if (this._aiPlayerLaunchController != null)
		{
			this._aiPlayerLaunchController.UpdateCountdown(num);
		}
		this._localPlayerLaunchController.UpdateCountdown(num);
		if (num <= 0f && !this._countdownStarted)
		{
			return;
		}
		if (!this._countdownStarted)
		{
			this._countdownStarted = true;
			this._localPlayerLaunchController.CountdownStarted = true;
			if (this._aiPlayerLaunchController != null)
			{
				this._aiPlayerLaunchController.CountdownStarted = true;
			}
		}
		if (this._isHeist)
		{
			this._gameHud.SetHeistTimer(num / this._TotalTime.GetValue<float>(), num, true);
			num -= global::UnityEngine.Time.deltaTime;
		}
		int num2 = Mathf.CeilToInt(num - 0.4f);
		if (num2 == this._countdownCurTime)
		{
			return;
		}
		float num3 = 0f;
		this._countdownCurTime = num2;
		if (num2 == 0)
		{
			this._gameHud.SetStartFeedbackGO(num3);
		}
		else if (num2 == 3)
		{
			num3 = 3f - (num - 0.4f);
			this._gameHud.SetStartFeedback3(num3);
		}
		else if (num2 == 2)
		{
			num3 = 2f - (num - 0.4f);
			this._gameHud.SetStartFeedback2(num3);
		}
		else if (num2 == 1)
		{
			num3 = 1f - (num - 0.4f);
			this._gameHud.SetStartFeedback1(num3);
		}
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x0000575B File Offset: 0x0000395B
	private void ResetHud()
	{
		this._gameHud.ToggleTimer(true);
		this._countdownStarted = false;
		this._revvingEngine = false;
		this._raceStarted = false;
		this._autoLaunchTimer = 0f;
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x00005789 File Offset: 0x00003989
	public void UnloadHud()
	{
		this._gameHud = null;
	}

	// Token: 0x040004BC RID: 1212
	private const int MAX_NUMBER_OF_GEARS = 10;

	// Token: 0x040004BD RID: 1213
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x040004BE RID: 1214
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;

	// Token: 0x040004BF RID: 1215
	[Variable(ExpectedType = typeof(float))]
	public Variable _RaceCountDown = Variable.Null;

	// Token: 0x040004C0 RID: 1216
	[Variable(ExpectedType = typeof(float))]
	public Variable _TotalTime = Variable.Null;

	// Token: 0x040004C1 RID: 1217
	[Variable(ExpectedType = typeof(SequenceEvent_HudMessage.HudMessageSETarget))]
	public Variable _HudMessage = Variable.Null;

	// Token: 0x040004C2 RID: 1218
	[Variable(ExpectedType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget))]
	public Variable _DriftQualityMessage = Variable.Null;

	// Token: 0x040004C3 RID: 1219
	[Trigger]
	public Trigger _OnStartCountdown = new Trigger();

	// Token: 0x040004C4 RID: 1220
	[Trigger]
	public Trigger _HudAnimatedIn = new Trigger();

	// Token: 0x040004C5 RID: 1221
	public GameHud _gameHud;

	// Token: 0x040004C6 RID: 1222
	public CarEngine _aiCar;

	// Token: 0x040004C7 RID: 1223
	public CarEngine _localPlayerCar;

	// Token: 0x040004C8 RID: 1224
	public CarController _aiCarController;

	// Token: 0x040004C9 RID: 1225
	public CarController _localCarController;

	// Token: 0x040004CA RID: 1226
	public PlayerController _aiPlayerController;

	// Token: 0x040004CB RID: 1227
	public PlayerController _localPlayerController;

	// Token: 0x040004CC RID: 1228
	private LaunchController _localPlayerLaunchController;

	// Token: 0x040004CD RID: 1229
	private LaunchController _aiPlayerLaunchController;

	// Token: 0x040004CE RID: 1230
	public DriftCarController _localPlayerDriftCarController;

	// Token: 0x040004CF RID: 1231
	public DriftCarController _aiPlayerDriftCarControllerr;

	// Token: 0x040004D0 RID: 1232
	private bool _raceStarted;

	// Token: 0x040004D1 RID: 1233
	private bool _countdownStarted;

	// Token: 0x040004D2 RID: 1234
	private bool _revvingEngine;

	// Token: 0x040004D3 RID: 1235
	private bool _isHeist;

	// Token: 0x040004D4 RID: 1236
	private int _countdownCurTime;

	// Token: 0x040004D5 RID: 1237
	private float _timeToStopSkidding;

	// Token: 0x040004D6 RID: 1238
	private float _autoLaunchTimer;

	// Token: 0x040004D7 RID: 1239
	private int[] _shiftChecks = new int[10];
}
