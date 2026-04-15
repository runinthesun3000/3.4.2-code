using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000171 RID: 369
public class RaceManager : MonoBehaviour
{
	// Token: 0x17000152 RID: 338
	// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00007E4F File Offset: 0x0000604F
	// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00007E56 File Offset: 0x00006056
	public static RaceManager Instance { get; set; }

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00007E5E File Offset: 0x0000605E
	// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00007E66 File Offset: 0x00006066
	public bool IsOnlineOpponent { get; set; }

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00007E6F File Offset: 0x0000606F
	// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00007E77 File Offset: 0x00006077
	public SequenceAction_HudManager HUDManager
	{
		get
		{
			return this._hudManager;
		}
		set
		{
			this._hudManager = value;
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00007E80 File Offset: 0x00006080
	// (set) Token: 0x060007AA RID: 1962 RVA: 0x00007E88 File Offset: 0x00006088
	public CarDB.Recipe PlayerCarRecipe
	{
		get
		{
			return this._playerCarRecipe;
		}
		set
		{
			this._playerCarRecipe = value;
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x060007AB RID: 1963 RVA: 0x00007E91 File Offset: 0x00006091
	// (set) Token: 0x060007AC RID: 1964 RVA: 0x00007E99 File Offset: 0x00006099
	public CarDB.Recipe AiCarRecipe
	{
		get
		{
			return this._aiCarRecipe;
		}
		set
		{
			this._aiCarRecipe = value;
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x060007AD RID: 1965 RVA: 0x00007EA2 File Offset: 0x000060A2
	// (set) Token: 0x060007AE RID: 1966 RVA: 0x00007EAA File Offset: 0x000060AA
	public string AiName
	{
		get
		{
			return this._aiName;
		}
		set
		{
			this._aiName = value;
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x060007AF RID: 1967 RVA: 0x00007EB3 File Offset: 0x000060B3
	// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00034C5C File Offset: 0x00032E5C
	public GameObject AiCarGameObject
	{
		get
		{
			return this._aiCarGameObj;
		}
		set
		{
			this._aiCarGameObj = value;
			if (this._aiCarGameObj != null)
			{
				this._aiCarEngine = this._aiCarGameObj.GetComponent<CarEngine>();
				this._aiCarController = this._aiCarGameObj.GetComponent<CarController>();
				this._aiPlayerController = this._aiCarGameObj.GetComponent<PlayerController>();
				AiDragDriver aiDragDriver = this._aiCarGameObj.AddComponent(typeof(AiDragDriver)) as AiDragDriver;
				AiDriftDriver aiDriftDriver = this._aiCarGameObj.AddComponent(typeof(AiDriftDriver)) as AiDriftDriver;
				this._aiLaunchController = this._aiCarGameObj.AddComponent<LaunchController>();
				if (this._raceData.raceMode == RaceDB.RACE_MODE.ONLINE)
				{
					UserSettings.DIFFICULTY curOnlineRaceAiDifficulty = OnlineRaceManager.Instance.GetCurOnlineRaceAiDifficulty(this._raceData.raceClass);
					aiDragDriver.Difficulty = curOnlineRaceAiDifficulty;
					aiDriftDriver.Difficulty = curOnlineRaceAiDifficulty;
					this._aiLaunchController.Difficulty = curOnlineRaceAiDifficulty;
				}
				else if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					UserSettings.DIFFICULTY opponentDiff = RaceWarsManager.Instance.CurrentOpponent.opponentDiff;
					aiDragDriver.Difficulty = opponentDiff;
					aiDriftDriver.Difficulty = opponentDiff;
					this._aiLaunchController.Difficulty = opponentDiff;
				}
				else
				{
					aiDragDriver.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).ShiftDifficulty;
					aiDriftDriver.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).DriftDifficulty;
					this._aiLaunchController.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).LaunchDifficulty;
				}
				this._aiDriftCarController = this._aiCarGameObj.AddComponent<DriftCarController>();
			}
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00007EBB File Offset: 0x000060BB
	public CarController AiCarController
	{
		get
		{
			return this._aiCarController;
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00007EC3 File Offset: 0x000060C3
	public PlayerController AiPlayerController
	{
		get
		{
			return this._aiPlayerController;
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00007ECB File Offset: 0x000060CB
	// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00034DE8 File Offset: 0x00032FE8
	public GameObject PlayerCarGameObject
	{
		get
		{
			return this._playerCarGameObj;
		}
		set
		{
			this._playerCarGameObj = value;
			this._localPlayerCarEngine = this._playerCarGameObj.GetComponent<CarEngine>();
			this._localCarController = this._playerCarGameObj.GetComponent<CarController>();
			this._localPlayerController = this._playerCarGameObj.GetComponent<PlayerController>();
			this._localPlayerLaunchController = this._playerCarGameObj.AddComponent<LaunchController>();
			this._localPlayerDriftCarController = this._playerCarGameObj.AddComponent<DriftCarController>();
		}
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00007ED3 File Offset: 0x000060D3
	public CarEngine LocalPlayerCarEngine
	{
		get
		{
			return this._localPlayerCarEngine;
		}
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00007EDB File Offset: 0x000060DB
	public CarController LocalCarController
	{
		get
		{
			return this._localCarController;
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00007EE3 File Offset: 0x000060E3
	public PlayerController LocalPlayerController
	{
		get
		{
			return this._localPlayerController;
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00007EEB File Offset: 0x000060EB
	// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00007EF3 File Offset: 0x000060F3
	public SequenceVariable_RaceTrack.RaceTrackInfo RaceTrackInfo
	{
		get
		{
			return this._raceTrackInfo;
		}
		set
		{
			this._raceTrackInfo = value;
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x060007BA RID: 1978 RVA: 0x00007EFC File Offset: 0x000060FC
	// (set) Token: 0x060007BB RID: 1979 RVA: 0x00007F04 File Offset: 0x00006104
	public RaceDB.RaceData RaceData
	{
		get
		{
			return this._raceData;
		}
		set
		{
			this._raceData = value;
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x060007BC RID: 1980 RVA: 0x00007F0D File Offset: 0x0000610D
	// (set) Token: 0x060007BD RID: 1981 RVA: 0x00007F1A File Offset: 0x0000611A
	public bool EnableDoubleNOS
	{
		get
		{
			return this._enableDoubleNos;
		}
		set
		{
			this._enableDoubleNos = value;
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x060007BE RID: 1982 RVA: 0x00007F28 File Offset: 0x00006128
	// (set) Token: 0x060007BF RID: 1983 RVA: 0x00007F35 File Offset: 0x00006135
	public bool EnableAiDoubleNOS
	{
		get
		{
			return this._enableAiDoubleNos;
		}
		set
		{
			this._enableAiDoubleNos = value;
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00007F43 File Offset: 0x00006143
	// (set) Token: 0x060007C1 RID: 1985 RVA: 0x00007F50 File Offset: 0x00006150
	public bool UsedDoubleNOS
	{
		get
		{
			return this._usedDoubleNOS;
		}
		set
		{
			this._usedDoubleNOS = value;
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00007F5E File Offset: 0x0000615E
	// (set) Token: 0x060007C3 RID: 1987 RVA: 0x00007F6B File Offset: 0x0000616B
	public bool UsedSuperNOS
	{
		get
		{
			return this._usedSuperNOS;
		}
		set
		{
			this._usedSuperNOS = value;
		}
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00007F79 File Offset: 0x00006179
	private void Awake()
	{
		RaceManager.Instance = this;
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00034E54 File Offset: 0x00033054
	private IEnumerator Start()
	{
		if (Setup.Instance == null)
		{
			yield return 1;
		}
		while (!Setup.Instance._isReady)
		{
			yield return 1;
		}
		yield break;
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00034E68 File Offset: 0x00033068
	public void StartRace()
	{
		global::EB.Debug.Log("START RACE CALLED FROM RACEMANAGER", new object[0]);
		UserGuideManager.Instance.CanDisplay = true;
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType != RaceDB.RACE_TYPE.DRAG)
		{
			int num = 1 << LayerMask.NameToLayer("blur");
			GameObject.Find("DC").camera.cullingMask &= ~num;
		}
		base.StartCoroutine("PreloadScreen");
		this._raceStarted = true;
		this._playerWon = false;
		PlayerController.START_SHIFT_QUALITY start_SHIFT_QUALITY;
		if (this._aiPlayerController != null)
		{
			this._aiPlayerController.RaceState = PlayerController.RACE_STATE.STARTED;
			this._aiLaunchController.StartRace();
			start_SHIFT_QUALITY = this._aiPlayerController.StartShiftQuality;
			if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.PERFECT)
			{
				if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.LATE)
				{
					this._aiCarEngine.StartRace(2f);
				}
			}
			else
			{
				this._aiCarEngine.StartRace(2f, this._aiCarEngine.PerfectShiftRPM);
			}
		}
		this._localPlayerController.RaceState = PlayerController.RACE_STATE.STARTED;
		this._localPlayerLaunchController.StartRace();
		start_SHIFT_QUALITY = this._localPlayerController.StartShiftQuality;
		if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.PERFECT)
		{
			if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.LATE)
			{
				this._localPlayerCarEngine.StartRace(2f);
			}
		}
		else
		{
			this._localPlayerCarEngine.StartRace(2f, this._localPlayerCarEngine.PerfectShiftRPM);
		}
		if (this._raceTrackInfo != null)
		{
			this._localPlayerController.CurHeistGateTotalTime = this._raceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed];
			this._localPlayerController.TotalHeistGates = this._raceTrackInfo._heistGateTimeList.Count;
		}
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00035038 File Offset: 0x00033238
	private IEnumerator PreloadScreen()
	{
		GameObject screen = null;
		global::EB.Debug.Log("LOADING PRERESULTSUI ASYNC", new object[0]);
		yield return Assets.LoadAsync("UI/PreResultsUI", typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			screen = (GameObject)asset;
		});
		if (screen == null)
		{
			global::EB.Debug.Log("PRERESULTSUI DID NOT PRELOAD PROPERLY", new object[0]);
		}
		else
		{
			global::EB.Debug.Log("PRERESULTSUI PRELOADED SUCCESSFULLY", new object[0]);
		}
		yield break;
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00007F81 File Offset: 0x00006181
	public bool RaceStarted
	{
		get
		{
			return this._raceStarted;
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00007F89 File Offset: 0x00006189
	public bool RaceEnded
	{
		get
		{
			return this._raceEnded;
		}
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x0003504C File Offset: 0x0003324C
	public void ForceEndRace()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER").GetComponentInChildren<CarEngine>().gameObject;
		gameObject.GetComponent<PlayerController>().RaceState = PlayerController.RACE_STATE.FINISHED;
		gameObject.GetComponent<CarEngine>().Brake(false);
		this.EndRace(gameObject);
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x00035090 File Offset: 0x00033290
	public void EndRace(GameObject carFinishingRace)
	{
		bool flag = carFinishingRace.transform.root.tag == "AI";
		this._raceEnded = true;
		DebugSettings.DemoRaceType = DebugSettings.DEBUG_SETTING_NONE;
		global::EB.Debug.Log(carFinishingRace.transform.root.name, new object[0]);
		global::EB.Debug.Log(carFinishingRace.name, new object[0]);
		if (DebugSettings.InSimulation)
		{
			global::EB.Debug.Log("Gate Times: " + DebugSettings.GateTimeString, new object[0]);
			DebugSettings.GateTimeString = string.Empty;
			DebugSettings.InSimulation = false;
		}
		this.EnableDoubleNOS = false;
		this.EnableAiDoubleNOS = false;
		if (!flag)
		{
			FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
			this._localPlayerDriftCarController.ResetDriftState();
			this._localPlayerController.RaceState = PlayerController.RACE_STATE.FINISHED;
			if (this._raceData.RaceType != RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				bool flag2 = this._raceData.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP && this._localPlayerController.SuperNosUsed;
				this._localPlayerCarEngine.Brake(flag2);
			}
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED);
			StatManager.Instance.IncrementStatByValue(StatManager.STAT_TYPE.TOTAL_DISTANCE_DRIVEN, this.LocalCarController.DistanceTravelled);
			switch (this._raceData.raceClass)
			{
			case MapManager.Class.ONE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_ONE);
				break;
			case MapManager.Class.TWO:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_TWO);
				break;
			case MapManager.Class.THREE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_THREE);
				break;
			case MapManager.Class.FOUR:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FOUR);
				break;
			case MapManager.Class.FIVE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FIVE);
				break;
			case MapManager.Class.SIX:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_SIX);
				break;
			}
			if (this._raceData.RaceType == RaceDB.RACE_TYPE.DRAG || this._raceData.RaceType == RaceDB.RACE_TYPE.DRIFT || this._raceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				global::EB.Debug.Log("Player Finish Time: " + this._localPlayerController.FinishTime, new object[0]);
				global::EB.Debug.Log("AI Finish Time: " + this._aiPlayerController.FinishTime, new object[0]);
				float finishTime = this._localPlayerController.FinishTime;
				float finishTime2 = this._aiPlayerController.FinishTime;
				if (finishTime > finishTime2 && !Mathf.Approximately(this._aiPlayerController.FinishTime, 0f))
				{
					global::EB.Debug.Log("PLAYER LOST!", new object[0]);
					if (float.Parse(this._localPlayerController.FinishTime.ToString("0.000")).Equals(float.Parse(this._aiPlayerController.FinishTime.ToString("0.000"))))
					{
						this._localPlayerController.FinishTime = this._aiPlayerController.FinishTime + 0.001f;
					}
				}
				else if (finishTime < finishTime2 || Mathf.Approximately(this._aiPlayerController.FinishTime, 0f))
				{
					this._playerWon = true;
					global::EB.Debug.Log("PLAYER WON!", new object[0]);
					if (float.Parse(this._localPlayerController.FinishTime.ToString("0.000")).Equals(float.Parse(this._aiPlayerController.FinishTime.ToString("0.000"))))
					{
						this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
					}
				}
				else if (finishTime == finishTime2)
				{
					global::EB.Debug.Log("FINISHED AT SAME TIME! CHECKING BASED ON DISTANCE!", new object[0]);
					GameObject objectExactMatch = Util.GetObjectExactMatch(this._localCarController.transform.root.gameObject, "Collider");
					if (this._aiPlayerController != null)
					{
						GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._aiCarController.transform.root.gameObject, "Collider");
						if (objectExactMatch != null && objectExactMatch2 != null)
						{
							global::UnityEngine.Debug.Log("AI COLLIDER POSITION RELATIVE TO PLAYER: " + objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z);
							global::UnityEngine.Debug.Log("AI COLLIDER LENGTH (/2): " + objectExactMatch2.transform.localScale.z * 0.5f);
							global::UnityEngine.Debug.Log("AI POSITION TOTAL: " + (objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z + objectExactMatch2.transform.localScale.z * 0.5f));
							global::UnityEngine.Debug.Log("PLAYER COLLIDER LENGTH (/2): " + objectExactMatch.transform.localScale.z * 0.5f);
							float num = objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z + (objectExactMatch2.transform.localScale.z * 0.5f - objectExactMatch.transform.localScale.z * 0.5f);
							global::EB.Debug.Log("AI POSITION RELATIVE TO PLAYER: " + num, new object[0]);
							if (num < 0f)
							{
								global::EB.Debug.Log("PLAYER LOST!", new object[0]);
								this._localPlayerController.FinishTime = this._aiPlayerController.FinishTime + 0.001f;
							}
							else if (num > 0f)
							{
								this._playerWon = true;
								global::EB.Debug.Log("PLAYER WON!", new object[0]);
								this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
							}
							else
							{
								this._playerWon = true;
								global::EB.Debug.Log("PLAYER WON!", new object[0]);
								this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
							}
						}
					}
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				global::EB.Debug.Log("_localPlayerController.FinishTime: " + this._localPlayerController.FinishTime, new object[0]);
				global::EB.Debug.Log("RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0]: " + RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0], new object[0]);
				if (this._localPlayerController.FinishTime <= RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0])
				{
					this._playerWon = true;
					global::EB.Debug.Log("TARGET TIME BEAT!", new object[0]);
				}
				else
				{
					global::EB.Debug.Log("TARGET TIME MISSED!", new object[0]);
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.HEIST)
			{
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"GATE WITH TIME: ",
					RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1],
					" --- PASSED AT TIME: ",
					this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1]
				}), new object[0]);
				if (this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1] < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1] && this._localPlayerController.TotalHeistGates == this._localPlayerController.TotalHeistGatesPassed)
				{
					global::EB.Debug.Log("JOB SUCCESSFUL!", new object[0]);
					this._playerWon = true;
					for (int i = 0; i < this._localPlayerController.HeistGateTimes.Count; i++)
					{
						if (this._localPlayerController.HeistGateTimes[i] > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i])
						{
							float num2 = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i] - global::UnityEngine.Random.Range(0f, 0.01f);
							global::EB.Debug.Log(string.Concat(new object[]
							{
								"FIXING GATE TIME - Target Time: ",
								RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i],
								" - Player Time: ",
								this._localPlayerController.HeistGateTimes[i],
								" - SETTING NEW GATE TIME: ",
								num2
							}), new object[0]);
							this._localPlayerController.HeistGateTimes[i] = num2;
						}
					}
				}
				else
				{
					global::EB.Debug.Log("JOB FAILED!", new object[0]);
					for (int j = 0; j < this._localPlayerController.HeistGateTimes.Count - 1; j++)
					{
						if (this._localPlayerController.HeistGateTimes[j + 1] == 0f)
						{
							break;
						}
						if (this._localPlayerController.HeistGateTimes[j] > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j])
						{
							float num3 = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j] - global::UnityEngine.Random.Range(0f, 0.01f);
							global::EB.Debug.Log(string.Concat(new object[]
							{
								"FIXING GATE TIME - Target Time: ",
								RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j],
								" - Player Time: ",
								this._localPlayerController.HeistGateTimes[j],
								" - SETTING NEW GATE TIME: ",
								num3
							}), new object[0]);
							this._localPlayerController.HeistGateTimes[j] = num3;
						}
					}
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.LAP)
			{
				if (this._localPlayerController.CurrentLap == RaceManager.Instance._raceData.heistGateTimes.Length && this._localPlayerController.TotalRaceTime <= RaceManager.Instance._raceData.heistGateTimes[RaceManager.Instance._raceData.heistGateTimes.Length - 1])
				{
					global::EB.Debug.Log("Player wins!", new object[0]);
					this._playerWon = true;
				}
				else
				{
					global::EB.Debug.Log("Player loses", new object[0]);
					this._playerWon = false;
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				float num4 = Mathf.Round(RaceManager.Instance.LocalPlayerController.SpeedTrapTopSpeed);
				float num5 = (float)GameHud.GetTargetSpeedInPreferredUnits();
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"Player finished race with speed: ",
					num4,
					(!Options.UseImperial) ? " KMH" : " MPH",
					" vs Target speed: ",
					num5,
					(!Options.UseImperial) ? " KMH" : " MPH"
				}), new object[0]);
				if (num4 >= num5)
				{
					global::EB.Debug.Log("Player wins!", new object[0]);
					this._playerWon = true;
				}
				else
				{
					global::EB.Debug.Log("Player loses", new object[0]);
					this._playerWon = false;
				}
			}
			if (this._raceData.raceMode == RaceDB.RACE_MODE.ONLINE)
			{
				if (this._playerWon)
				{
					OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.WON;
					OnlineRaceManager.Instance.AddOnlineRaceStreak(RaceDB.GetClass(this._raceData.raceID));
				}
				else
				{
					OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
				}
			}
			if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
			{
				if (this._playerWon)
				{
					RaceWarsManager.Instance.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
				}
				else
				{
					RaceWarsManager.Instance.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.LOST;
				}
			}
			if (this.RaceData.raceID != "tutorial_02")
			{
				ScreenManager.Instance.OpenScreen("PreResultsUI", false);
			}
		}
		else
		{
			this._aiDriftCarController.ResetDriftState();
			this._aiPlayerController.RaceState = PlayerController.RACE_STATE.FINISHED;
			this._aiCarEngine.Brake(false);
			this._aiPlayerController.SetFinishTime();
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x060007CC RID: 1996 RVA: 0x00007F91 File Offset: 0x00006191
	// (set) Token: 0x060007CD RID: 1997 RVA: 0x00007F99 File Offset: 0x00006199
	public bool FlipCarFail
	{
		get
		{
			return this._flipCarFail;
		}
		set
		{
			this._flipCarFail = value;
		}
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x00007FA2 File Offset: 0x000061A2
	public bool HasPlayerWon()
	{
		return this._playerWon;
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00007FAA File Offset: 0x000061AA
	public void ResetRace()
	{
		this._raceStarted = false;
		this._raceEnded = false;
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x00035D28 File Offset: 0x00033F28
	public void IncrementTotalGatesPassed()
	{
		if (this._raceTrackInfo == null || this._localPlayerController == null)
		{
			return;
		}
		this._localPlayerController.IncrementTotalHeistGatesPassed();
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"GATE WITH TIME: ",
			RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1],
			" --- PASSED AT TIME: ",
			this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1]
		}), new object[0]);
		if (this._localPlayerController.TotalHeistGatesPassed > this._raceTrackInfo._heistGateTimeList.Count - 1)
		{
			global::EB.Debug.Log("RACE ENDED", new object[0]);
			if (this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1] < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1])
			{
				this._playerWon = true;
			}
			else
			{
				this._playerWon = false;
			}
			return;
		}
		this._localPlayerController.CurHeistGateTotalTime = this._raceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed] - this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1];
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00007FC3 File Offset: 0x000061C3
	// (set) Token: 0x060007D1 RID: 2001 RVA: 0x00007FBA File Offset: 0x000061BA
	public List<GateHeist> GateHeistList
	{
		get
		{
			return this._gateHeistList;
		}
		set
		{
			this._gateHeistList = value;
		}
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x00035EA0 File Offset: 0x000340A0
	public static void EnablePlayerEngine(bool enable)
	{
		GameObject playerCarGameObject = RaceManager.Instance.PlayerCarGameObject;
		RaceManager.EnableEngine(playerCarGameObject, enable);
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x00035EC0 File Offset: 0x000340C0
	public static void EnableAIEngine(bool enable)
	{
		GameObject aiCarGameObject = RaceManager.Instance.AiCarGameObject;
		RaceManager.EnableEngine(aiCarGameObject, enable);
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x00035EE0 File Offset: 0x000340E0
	private static void EnableEngine(GameObject engineObject, bool enable)
	{
		if (engineObject != null)
		{
			CarEngine component = engineObject.GetComponent<CarEngine>();
			if (component != null)
			{
				component.ToggleEngineOn(enable);
			}
		}
	}

	// Token: 0x040007BD RID: 1981
	private bool _playerWon;

	// Token: 0x040007BE RID: 1982
	private PlayerController _aiPlayerController;

	// Token: 0x040007BF RID: 1983
	private PlayerController _localPlayerController;

	// Token: 0x040007C0 RID: 1984
	private GameObject _aiCarGameObj;

	// Token: 0x040007C1 RID: 1985
	private GameObject _playerCarGameObj;

	// Token: 0x040007C2 RID: 1986
	private CarEngine _aiCarEngine;

	// Token: 0x040007C3 RID: 1987
	private CarEngine _localPlayerCarEngine;

	// Token: 0x040007C4 RID: 1988
	private CarController _aiCarController;

	// Token: 0x040007C5 RID: 1989
	private CarController _localCarController;

	// Token: 0x040007C6 RID: 1990
	private SequenceAction_HudManager _hudManager;

	// Token: 0x040007C7 RID: 1991
	private CarDB.Recipe _aiCarRecipe;

	// Token: 0x040007C8 RID: 1992
	private CarDB.Recipe _playerCarRecipe;

	// Token: 0x040007C9 RID: 1993
	private bool _raceStarted;

	// Token: 0x040007CA RID: 1994
	private bool _raceEnded;

	// Token: 0x040007CB RID: 1995
	private bool _flipCarFail;

	// Token: 0x040007CC RID: 1996
	private RaceDB.RaceData _raceData;

	// Token: 0x040007CD RID: 1997
	private SequenceVariable_RaceTrack.RaceTrackInfo _raceTrackInfo;

	// Token: 0x040007CE RID: 1998
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x040007CF RID: 1999
	private LaunchController _localPlayerLaunchController;

	// Token: 0x040007D0 RID: 2000
	private LaunchController _aiLaunchController;

	// Token: 0x040007D1 RID: 2001
	private DriftCarController _localPlayerDriftCarController;

	// Token: 0x040007D2 RID: 2002
	private DriftCarController _aiDriftCarController;

	// Token: 0x040007D3 RID: 2003
	private string _aiName;

	// Token: 0x040007D4 RID: 2004
	private SafeBool _enableDoubleNos;

	// Token: 0x040007D5 RID: 2005
	private SafeBool _enableAiDoubleNos;

	// Token: 0x040007D6 RID: 2006
	private SafeBool _usedDoubleNOS = false;

	// Token: 0x040007D7 RID: 2007
	private SafeBool _usedSuperNOS = false;

	// Token: 0x040007D8 RID: 2008
	private bool _isOnlineOpponent;
}
