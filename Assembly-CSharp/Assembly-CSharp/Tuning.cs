using System;
using System.Reflection;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000268 RID: 616
public class Tuning : MonoBehaviour
{
	// Token: 0x06000F68 RID: 3944 RVA: 0x000636C8 File Offset: 0x000618C8
	public Tuning()
	{
		float[] array = new float[4];
		array[0] = 0.6f;
		array[1] = 0.4f;
		array[2] = 0.1f;
		this.RWOpponentEasyChance = array;
		this.RWMinEBreakValues = new float[] { 0f, 0.09f, 0.18f, 0.27f, 0.36f, 0.45f, 0.54f };
		this.RWMaxEBreakValues = new float[] { 0.089f, 0.0179f, 0.269f, 0.359f, 0.449f, 0.539f, 0.625f };
		this.EventPointsPerTrack = new int[] { 1, 2, 3, 4, 5, 6 };
		this.EventPointsMultipliers = new float[] { 1f, 1.2f, 1.3f, 1.4f, 1.5f, 1.6f };
		this.UnlockMsgBlendSpeed = 1f;
		this.UnlockMsgHoldDuration = 3f;
		this.LockedPriceAlpha = 0.2f;
		this.LockedUpgradeIndex = 1000;
		this.ResultsWidth = 217;
		this.ResultsHeight = 110;
		this.CameraDistanceThreshold = 7f;
		this.ThresholdsForReallyWinning = 3f;
		this.CameraLerpSpeed = 1f;
		this.MapIconAlternateColor = Color.black;
		this.BossPinkSlipMapIconAlternateColor = new Color(0.86f, 0f, 0.1f, 1f);
		this.MapExtentBuffer = 50f;
		this.SamsungDeviceKeyName = "SAMSUNG";
		this.SamsungGalaxyDeviceKeyName = "GT-I9500&SGH-I337&SCH-I545&SPH-L720&GT-I9505&SCH-I959&SCH-R970&SGH-M919&GT-I9502&SHV-E300L&SGH-M919V&SGH-N045&SCH-R970X&GT-I9508&SHV-E300K&SC-04E&GT-I9295&SCH-R343&SHV-E300S&TST_GalaxyJ&SHV-E330K&SHV-E330L&SGH-I537&GT-I9505T&SGH-I337M&GT-I9505X&SCH-R970C&SGH-M919N&GT-I9508C&SHV-E330S";
		this.OtherLevelsChannel = "30c60394576f31d1ceec657440e72e4a";
		this.OtherLevelsAuth = "50967739f3db116faf7d7094138b5298";
		this.WheelBlurSpeed = 15f;
		this.MinLoadingScreenTime = 2f;
		this.RaceXpMultiplier = 1f;
		this.LossXpMultiplier = 0.1f;
		this.CashBonusCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.SoftCurrencyCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.HardCurrencyCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.PUSoftCurCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.PUHardCurCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.PUSoftCurDiscPerCarClass0 = 1f;
		this.PUSoftCurDiscPerCarClass1 = 1f;
		this.PUSoftCurDiscPerCarClass2 = 1f;
		this.PUSoftCurDiscPerCarClass3 = 1f;
		this.PUSoftCurDiscPerCarClass4 = 1f;
		this.PUSoftCurDiscPerCarClass5 = 1f;
		this.PUHardCurDiscPerCarClass0 = 1f;
		this.PUHardCurDiscPerCarClass1 = 1f;
		this.PUHardCurDiscPerCarClass2 = 1f;
		this.PUHardCurDiscPerCarClass3 = 1f;
		this.PUHardCurDiscPerCarClass4 = 1f;
		this.PUHardCurDiscPerCarClass5 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel0 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel1 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel2 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel3 = 1f;
		this.PUSoftCurDiscPerUpgradeLevel4 = 1f;
		this.PUHardCurDiscPerUpgradeLevel0 = 1f;
		this.PUHardCurDiscPerUpgradeLevel1 = 1f;
		this.PUHardCurDiscPerUpgradeLevel2 = 1f;
		this.PUHardCurDiscPerUpgradeLevel3 = 1f;
		this.PUHardCurDiscPerUpgradeLevel4 = 1f;
		this.ShowGachaInfoPopUp = true;
		this.BeginnerSaleFreeCarName = "car_attribute_bmw_m3_e30";
		this.BeginnerSaleDuration = 259200;
		this.BeginnerSaleNotificationTime = 86400;
		this.bigarrow_uiAmplitude = 20f;
		this.bigarrow_uiSpeed = 1f;
		this.bigarrow_uiSquish = 1f;
		this.BossPinkSlipRaceTimeLimit = 300;
		this.GarageFrontWheelAngle = 20f;
		this.GarageTrayOpenSeconds = 5f;
		this.MaxClass = MapManager.Class.SIX;
		this.PROMO_TITLE = "ID_UI_MAP_TITLE_BLU_RAY_PRERELEASE";
		this.PROMO_DESCRIPTION = "ID_UI_MAP_DESC_BLU_RAY_PRERELEASE";
		this.PROMO_BUTTON = "ID_UI_MAP_BUTTON_BLU_RAY_PRERELEASE";
		this.PROMO_URL_APPLE = "https://itunes.apple.com/movie/fast-furious-6/id689633519?uo=4&at=10lbQP";
		this.PROMO_URL_GOOGLE = "https://play.google.com/store/search?q=fast+and+furious&c=movies";
		this.URL_MOVIES = "https://itunes.apple.com/WebObjects/MZStore.woa/wa/viewMultiRoom?cc=us&fcId=652146212";
		this.URL_MOVIES_INTERNATIONAL = "https://itunes.apple.com/WebObjects/MZStore.woa/wa/viewMultiRoom?cc=gb&fcId=430376974";
		this.URL_MOVIES_GOOGLE = "https://play.google.com/store/search?q=fast+and+furious&c=movies";
		this.URL_AMC = "http://www.amctheatres.com/movies/fast-furious-6?utm_campaign=fast_furious&utm_medium=banner&utm_source=partner&utm_content=universal";
		this.URL_AMC_GOOGLE = "http://www.amctheatres.com/movies/fast-furious-6?utm_campaign=fast_furious&utm_medium=banner&utm_source=partner&utm_content=universal";
		this.URL_SOUNDTRACK = "https://itunes.apple.com/us/album/rest-my-life-feat.-usher-david/id575411295";
		this.URL_SOUNDTRACK_GOOGLE = "https://play.google.com/store/music/album/Ludacris_Rest_Of_My_Life?id=B3r46m7gbz65255uqa2pefhxgoa&feature=nav_result";
		this.URL_TRAILER = "http://www.youtube.com/watch?feature=player_embedded&v=p1QgNF6J1h0";
		this.URL_TRAILER_GOOGLE = "http://www.youtube.com/watch?feature=player_embedded&v=p1QgNF6J1h0";
		this.StartBonusPerfect = 75;
		this.StartBonusGreat = 25;
		this.ShiftBonusPerfect = 25;
		this.ShiftBonusGreat = 15;
		this.DriftBonusPerfect = 35;
		this.DriftBonusGreat = 20;
		this.DriftBonus90 = 25;
		this.DriftBonus180 = 50;
		this.SkillBonusCarClassMultiplier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.XpForSoftCurrencyMultiplier = 0.015f;
		this.XpForHardCurrencyMultiplier = 0.02f;
		this.SoftToHardCurrencyConversion = 0.02f;
		this.RaceDifficultyThresholdEasy = -0.025f;
		this.RaceDifficultyThresholdMedium = 0.05f;
		this.RaceDifficultyThresholdHard = 0.125f;
		this.DailyRaceAIAddedQMileTime = 0.3f;
		this.RandomPlayerEngineUpgrade = 3;
		this.ToggleDuration = 0.2f;
		this.SoundMaxRadius = 200f;
		this.MinAiEngineSoundModulation = 0.1f;
		this.MaxAiEngineSoundModulation = 0.4f;
		this.MinPlayerEngineSoundModulation = 1f;
		this.MaxPlayerEngineSoundModulation = 1f;
		this.MinCarSFXVolume = 0.1f;
		this.MaxCarSFXVolume = 1f;
		this.PiSuspensionUpgradeMultiplier = 1f;
		this.PiTireUpgradeMultiplier = 1f;
		this.UpgradeDeliveryStartIndex = 3;
		this.UpgradeDeliveryNowCost = 2;
		this.DeliveryCostLevel2 = 5;
		this.DeliveryCostLevel3 = 7;
		this.DeliveryCostLevel4 = 10;
		this.DeliveryCostLevel5 = 15;
		this.DeliveryTimeLevel2 = 900;
		this.DeliveryTimeLevel3 = 1800;
		this.DeliveryTimeLevel4 = 3600;
		this.DeliveryTimeLevel5 = 9000;
		this.SoftCurPrestigeXpRewardPerCarClass = new int[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.HardCurPrestigeXpRewardPerCarClass = new int[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.ForumUrl = "http://community.kabam.com/forums/forumdisplay.php?934-Fast-and-Furious-6-The-Game";
		this.AutoLaunchTime = 1f;
		this.PerfectLaunchBoostTorque = new float[] { 60f, 60f, 60f, 60f, 60f };
		this.PerfectLaunchBoostDuration = 2f;
		float[] array2 = new float[5];
		array2[0] = 0.9f;
		array2[1] = 0.7f;
		array2[2] = 0.4f;
		this.START_SHIFT_TIME_CONSTANTS = array2;
		float[] array3 = new float[5];
		array3[0] = 2.5f;
		array3[1] = 1f;
		array3[2] = 0.3f;
		this.TOTAL_SKIDDING_TIME = array3;
		this.CarsThatWheelie = "2012 DODGE CHALLENGER SRT8";
		this.Left_45_Player_Radius = -45f;
		this.Left_45_AI_Radius = -45f;
		this.Left_66_Player_Radius = -66f;
		this.Left_66_AI_Radius = -66f;
		this.Right_45_Player_Radius = 45f;
		this.Right_45_AI_Radius = 45f;
		this.Right_66_Player_Radius = 45f;
		this.Right_66_AI_Radius = 45f;
		this.Right_180_Player_Radius = 45f;
		this.Right_180_AI_Radius = 45f;
		this.DriftRequiredMinSpeed = 15f;
		this.DriftTimeSinceCompletionStage1 = 115f;
		this.DriftTimeSinceCompletionStage2 = 120f;
		this.DriftEBrakeMultiplierSpeedFactor = 0.05f;
		this.BaseBoostZoneWidth = 80f;
		this.DriftMissCornerPercentToBrake = 10f;
		this.DriftMissCornerPercentToBrake180 = 5f;
		this.DRIFT_90_MULTIPLIER = new float[] { 0.9f, 0.75f, 0.6f, 0.5f, 0.9f, 1.5f };
		this.DRIFT_180_MULTIPLIER = new float[] { 4f, 3f, 2.5f, 2f, 1f, 1.25f };
		this.PerfectDriftBoostTorque = new float[] { 60f, 60f, 60f, 60f, 60f };
		this.DifficultyNoviceShiftRPM = 1800f;
		this.DifficultyEasyShiftRPM = 1500f;
		this.DifficultyMediumShiftRPM = 1000f;
		this.DifficultyNoviceDrift = 75f;
		this.DifficultyEasyDrift = 85f;
		this.DifficultyMediumDrift = 92f;
		this.DifficultyHardDrift = 100f;
		this.FlipCarSuccessSpeedMultiplier = 0.75f;
		this.GachaHardXpRewardPerTable = new int[] { 50, 150, 300, 500 };
		this.GachaIconFadeTime = 0.4f;
		this.GachaAttractImageDisplayTime = 3f;
		this.GachaSpinAnimFastTickIcons = 7;
		this.GachaSpinAnimSlowingTickIcons = 9;
		this.GachaSpinFastTickTime = 0.025f;
		this.GachaSpinFadeTimeRatio = 0.5f;
		this.GachaSpinAnimSlowdownRatio = 1.5f;
		this.TestTrackPayoutBox_Class1 = string.Empty;
		this.TestTrackPayoutBox_Class2 = string.Empty;
		this.TestTrackPayoutBox_Class3 = string.Empty;
		this.TestTrackPayoutBox_Class4 = string.Empty;
		this.TestTrackPayoutBox_Class5 = string.Empty;
		this.TestTrackPayoutBox_Class6 = string.Empty;
		this.UserGuideAlwaysPromptUntilRaceId = "e_story_03";
		this.PremiumAccountDuration = 1209600;
		this.PremimumAccountOfferDuration = 7200;
		this.PremiumAccountCost = 10;
		this.PremiumAccountOfferCost = 5;
		this.PremiumAccountIgnoresFuel = true;
		this.PremiumAccountInstantDelivery = true;
		this.PremiumAccountDiscount = 0.1f;
		this.PremiumAccountXpBonus = 0.1f;
		this.PremiumAccountCoinsBonus = 0.1f;
		this.PremiumAccountUseOffer = true;
		this.EliteCarXPBonus = 0.1f;
		this.EliteCarCoinBonus = 0.1f;
		this.EliteCarEventPointBonus = 2f;
		this.EliteCarUpgradeDiscount = 0.1f;
		this.EliteCarTransmissionUpgradePct = new float[6];
		this.EliteRequiredLicensesPerClass = new int[5];
		this.OnlineRaceTotalTime = 86400;
		this.OnlineRaceTierStreakCap = 10;
		this.OnlineRaceMinAwayTime = 18000;
		this.OnlineRaceMaxAwayTime = 86400;
		this.OnlineRaceAvgAwayRaces = 900;
		this.OnlineRaceQMileTotalMatch = 15;
		this.OnlineRaceWinRespectReward = 10;
		this.OnlineRaceWinCurrencyReward = 250;
		this.OnlineRaceLoseRespectReward = 1;
		this.OnlineRaceLoseCurrencyReward = 25;
		this.OnlineRaceRewardMultPerTier = new float[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];
		this.OnlineRaceQMileRangeVariance = 0.05f;
		this.OnlineRaceMultiplierIncPerWin = 0.2f;
		this.OnlineRaceMultiplierMax = 5f;
		this.OnlineRaceStreakContinue = 2;
		this.OnlineRaceFindCarsRetry = 5;
		this.OnlineRaceAiDifficultyMinChanceForExpert = 0.5f;
		this.OnlineRaceAiDifficultyMaxChanceForExpert = 1f;
		this.EnableTrialPay = true;
		this.TrialPayCountries = "all";
		this.TrialPayTime = 604800;
		this.EnableChartboost = true;
		this.achievementsToChallenge = "RACE_WITH_14&RACE_WITH_12&RACE_WITH_10&OWN_BMW_5&OWN_FORD_5&OWN_HONDA_4&OWN_DODGE_5&REACH_115&REACH_130&REACH_145&REACH_165&HEIST_STORY_1&HEIST_STORY_2&HEIST_STORY_3&HEIST_STORY_4&HEIST_STORY_5";
		this.StoryRacesWithCarReq = string.Empty;
		this.StoryRacesCarReq = string.Empty;
		this.UseRandomPrestigeTotalCar = 1;
		base..ctor();
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0000BD52 File Offset: 0x00009F52
	// (set) Token: 0x06000F6A RID: 3946 RVA: 0x0000BD59 File Offset: 0x00009F59
	public static Tuning Instance { get; private set; }

	// Token: 0x06000F6B RID: 3947 RVA: 0x000644A4 File Offset: 0x000626A4
	private void Awake()
	{
		Tuning.Instance = this;
		for (int i = 0; i < this.Levels.Length; i++)
		{
			this.Levels[i].Level = i + 1;
		}
		this.Lock();
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x0000BD61 File Offset: 0x00009F61
	public Tuning.LevelInfo GetLevelInfo(int level)
	{
		level = Mathf.Clamp(level - 1, 0, this.Levels.Length - 1);
		return this.Levels[level];
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x000644E8 File Offset: 0x000626E8
	public float PUSoftCurDiscPerCarClass(int index)
	{
		switch (index)
		{
		case 0:
			return this.PUSoftCurDiscPerCarClass0;
		case 1:
			return this.PUSoftCurDiscPerCarClass1;
		case 2:
			return this.PUSoftCurDiscPerCarClass2;
		case 3:
			return this.PUSoftCurDiscPerCarClass3;
		case 4:
			return this.PUSoftCurDiscPerCarClass4;
		case 5:
			return this.PUSoftCurDiscPerCarClass5;
		default:
			global::UnityEngine.Debug.LogError("Unknown car class");
			return 1f;
		}
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x00064554 File Offset: 0x00062754
	public float PUHardCurDiscPerCarClass(int index)
	{
		switch (index)
		{
		case 0:
			return this.PUHardCurDiscPerCarClass0;
		case 1:
			return this.PUHardCurDiscPerCarClass1;
		case 2:
			return this.PUHardCurDiscPerCarClass2;
		case 3:
			return this.PUHardCurDiscPerCarClass3;
		case 4:
			return this.PUHardCurDiscPerCarClass4;
		case 5:
			return this.PUHardCurDiscPerCarClass5;
		default:
			global::UnityEngine.Debug.LogError("Unknown car class");
			return 1f;
		}
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x000645C0 File Offset: 0x000627C0
	public float PUSoftCurDiscPerUpgradeLevel(int upgradeIndex)
	{
		switch (upgradeIndex)
		{
		case 0:
			return this.PUSoftCurDiscPerUpgradeLevel0;
		case 1:
			return this.PUSoftCurDiscPerUpgradeLevel1;
		case 2:
			return this.PUSoftCurDiscPerUpgradeLevel2;
		case 3:
			return this.PUSoftCurDiscPerUpgradeLevel3;
		case 4:
			return this.PUSoftCurDiscPerUpgradeLevel4;
		default:
			global::UnityEngine.Debug.LogError("Unknown upgrade level");
			return 1f;
		}
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x00064620 File Offset: 0x00062820
	public float PUHardCurDiscPerUpgradeLevel(int upgradeIndex)
	{
		switch (upgradeIndex)
		{
		case 0:
			return this.PUHardCurDiscPerUpgradeLevel0;
		case 1:
			return this.PUHardCurDiscPerUpgradeLevel1;
		case 2:
			return this.PUHardCurDiscPerUpgradeLevel2;
		case 3:
			return this.PUHardCurDiscPerUpgradeLevel3;
		case 4:
			return this.PUHardCurDiscPerUpgradeLevel4;
		default:
			global::UnityEngine.Debug.LogError("Unknown upgrade level");
			return 1f;
		}
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x00064680 File Offset: 0x00062880
	public float GetRespectMultiplier(Tuning.RespectMultiplier[] respectTable, int respect)
	{
		if (respectTable.Length > 0)
		{
			foreach (Tuning.RespectMultiplier respectMultiplier in respectTable)
			{
				if (respect < respectMultiplier.Respect)
				{
					return respectMultiplier.Multiplier;
				}
			}
			return respectTable[respectTable.Length - 1].Multiplier;
		}
		global::UnityEngine.Debug.LogError("Invalid respectTable!!!");
		return 1f;
	}

	// Token: 0x06000F72 RID: 3954 RVA: 0x000646E0 File Offset: 0x000628E0
	public int GetOnlineRaceStreakContinueCost(int streak)
	{
		if (this.OnlineRaceStreakContinueCosts != null && this.OnlineRaceStreakContinueCosts.Length > 0)
		{
			foreach (Tuning.OnlineRaceStreakContinueElement onlineRaceStreakContinueElement in this.OnlineRaceStreakContinueCosts)
			{
				if (streak < onlineRaceStreakContinueElement.Streak)
				{
					return onlineRaceStreakContinueElement.ContinueCost;
				}
			}
			return this.OnlineRaceStreakContinueCosts[this.OnlineRaceStreakContinueCosts.Length - 1].ContinueCost;
		}
		global::UnityEngine.Debug.LogError("Invalid Online Race Streak Continue Cost table!");
		return Tuning.Instance.OnlineRaceStreakContinue;
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x00064764 File Offset: 0x00062964
	public void LoadTuningData()
	{
		this.Unlock();
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (FieldInfo fieldInfo in base.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
		{
			if (fieldInfo.FieldType.IsPrimitive || fieldInfo.FieldType == typeof(string) || fieldInfo.FieldType.IsEnum)
			{
				string text = "tuning." + StringUtil.SafeKey(fieldInfo.Name);
				tuningManager.Apply(this, fieldInfo, text);
			}
			else if (fieldInfo.Name == "Levels")
			{
				string text2 = "levels";
				tuningManager.Apply(this, fieldInfo, text2);
			}
			else if (fieldInfo.Name == "MapIconToggles")
			{
				string text3 = "mapicons";
				tuningManager.Apply(this, fieldInfo, text3);
			}
			else if (fieldInfo.Name == "RespectTableForWin")
			{
				string text4 = "respectTableForWin";
				tuningManager.Apply(this, fieldInfo, text4);
			}
			else if (fieldInfo.Name == "RespectTableForLoss")
			{
				string text5 = "respectTableForLoss";
				tuningManager.Apply(this, fieldInfo, text5);
			}
			else if (fieldInfo.Name == "RespectTableForWhileAwayWin")
			{
				string text6 = "respectTableForWhileAwayWin";
				tuningManager.Apply(this, fieldInfo, text6);
			}
			else if (fieldInfo.Name == "RespectTableForWhileAwayLoss")
			{
				string text7 = "respectTableForWhileAwayLoss";
				tuningManager.Apply(this, fieldInfo, text7);
			}
			else if (fieldInfo.Name == "OnlineRaceStreakContinueCosts")
			{
				string text8 = "olr_continue";
				tuningManager.Apply(this, fieldInfo, text8);
			}
		}
		this.Lock();
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x0000BD80 File Offset: 0x00009F80
	private void Lock()
	{
		Memory.Lock(this, true);
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x0000BD89 File Offset: 0x00009F89
	private void Unlock()
	{
		Memory.Unlock(this);
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x00064934 File Offset: 0x00062B34
	public int GetDeliveryCost(int level)
	{
		int num;
		switch (level)
		{
		case 0:
			num = this.DeliveryCostLevel1;
			break;
		case 1:
			num = this.DeliveryCostLevel2;
			break;
		case 2:
			num = this.DeliveryCostLevel3;
			break;
		case 3:
			num = this.DeliveryCostLevel4;
			break;
		case 4:
			num = this.DeliveryCostLevel5;
			break;
		default:
			global::UnityEngine.Debug.LogError("Level specified to get delivery cost is out of range!");
			num = this.DeliveryCostLevel5;
			break;
		}
		return num;
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x000649B8 File Offset: 0x00062BB8
	public int GetDeliveryTime(int level)
	{
		if (PremiumAccountManager.Instance.IsMember() && this.PremiumAccountInstantDelivery)
		{
			return 0;
		}
		int num;
		switch (level)
		{
		case 0:
			num = this.DeliveryTimeLevel1;
			break;
		case 1:
			num = this.DeliveryTimeLevel2;
			break;
		case 2:
			num = this.DeliveryTimeLevel3;
			break;
		case 3:
			num = this.DeliveryTimeLevel4;
			break;
		case 4:
			num = this.DeliveryTimeLevel5;
			break;
		default:
			global::UnityEngine.Debug.LogError("Level specified to get delivery time is out of range!");
			num = this.DeliveryTimeLevel5;
			break;
		}
		return num;
	}

	// Token: 0x04000F7B RID: 3963
	public float TopBarTextAnimDuration = 2f;

	// Token: 0x04000F7C RID: 3964
	public Tuning.LevelInfo[] Levels = new Tuning.LevelInfo[]
	{
		new Tuning.LevelInfo(),
		new Tuning.LevelInfo
		{
			XP = 1000
		},
		new Tuning.LevelInfo
		{
			XP = 2000
		},
		new Tuning.LevelInfo
		{
			XP = 3000
		},
		new Tuning.LevelInfo
		{
			XP = 4000
		},
		new Tuning.LevelInfo
		{
			XP = 5000
		},
		new Tuning.LevelInfo
		{
			XP = 6000
		},
		new Tuning.LevelInfo
		{
			XP = 7000
		},
		new Tuning.LevelInfo
		{
			XP = 8000
		},
		new Tuning.LevelInfo
		{
			XP = 9000
		},
		new Tuning.LevelInfo
		{
			XP = 10000
		},
		new Tuning.LevelInfo
		{
			XP = 11000
		}
	};

	// Token: 0x04000F7D RID: 3965
	public Color DefaultCarColor = new Color(1f, 1f, 1f, 0.3f);

	// Token: 0x04000F7E RID: 3966
	public Color[] TierColors = new Color[]
	{
		new Color(0.969f, 0.788f, 0f, 1f),
		new Color(0f, 1f, 0.557f, 1f),
		new Color(0f, 0.788f, 1f, 1f),
		new Color(1f, 0.306f, 0f, 1f),
		new Color(1f, 0f, 0.282f, 1f),
		new Color(1f, 1f, 1f, 1f)
	};

	// Token: 0x04000F7F RID: 3967
	public float ButtonDisableAlpha = 0.1f;

	// Token: 0x04000F80 RID: 3968
	public float MaxGripStatValue = 100f;

	// Token: 0x04000F81 RID: 3969
	public float MaxPowerStatValue = 1000f;

	// Token: 0x04000F82 RID: 3970
	public float MinWeightStatValue = 1000f;

	// Token: 0x04000F83 RID: 3971
	public float MaxWeightStatValue = 2500f;

	// Token: 0x04000F84 RID: 3972
	public float MaxGearBoxStatValue = 100f;

	// Token: 0x04000F85 RID: 3973
	public float MaxSuspensionStatValue = 100f;

	// Token: 0x04000F86 RID: 3974
	public float MaxFlywheelShiftDelay = 1f;

	// Token: 0x04000F87 RID: 3975
	public float EnginePowerMagicMultiplier = 1.1f;

	// Token: 0x04000F88 RID: 3976
	public int SuspensionUIUpgradeMultiplier = 3;

	// Token: 0x04000F89 RID: 3977
	public int DefaultSoftCurrency = 1000;

	// Token: 0x04000F8A RID: 3978
	public int EnergyRegenTime = 300;

	// Token: 0x04000F8B RID: 3979
	public int EnergyMax = 7;

	// Token: 0x04000F8C RID: 3980
	public int EnergyUpgrade = 3;

	// Token: 0x04000F8D RID: 3981
	public int OnlineFuelRegenTime = 1500;

	// Token: 0x04000F8E RID: 3982
	public int OnlineFuelMax = 3;

	// Token: 0x04000F8F RID: 3983
	public int OnlineFuelUpgrade = 1;

	// Token: 0x04000F90 RID: 3984
	public int FuelCost = 2;

	// Token: 0x04000F91 RID: 3985
	public int FuelUpgradeCost = 20;

	// Token: 0x04000F92 RID: 3986
	public int FuelCostSale;

	// Token: 0x04000F93 RID: 3987
	public int FuelUpgradeCostSale;

	// Token: 0x04000F94 RID: 3988
	public int OnlineFuelCost = 100;

	// Token: 0x04000F95 RID: 3989
	public int OnlineFuelUpgradeCost = 1000;

	// Token: 0x04000F96 RID: 3990
	public int OnlineFuelOneReFillsCost = 5;

	// Token: 0x04000F97 RID: 3991
	public int OnlineFuelThreeReFillsCost = 10;

	// Token: 0x04000F98 RID: 3992
	public int OnlineFuelFiveReFillsCost = 15;

	// Token: 0x04000F99 RID: 3993
	public int OnlineFuelCostSale;

	// Token: 0x04000F9A RID: 3994
	public int OnlineFuelUpgradeCostSale;

	// Token: 0x04000F9B RID: 3995
	public bool UseOnlineFuel = true;

	// Token: 0x04000F9C RID: 3996
	public bool DailyRacesCostFuel = true;

	// Token: 0x04000F9D RID: 3997
	public float TimeToDisplayStoryPopups = 1.5f;

	// Token: 0x04000F9E RID: 3998
	public int[] RaceWarsChallengeProbablities = new int[] { 0, 5, 15, 30, 60, 100 };

	// Token: 0x04000F9F RID: 3999
	public bool RaceWarsToggle;

	// Token: 0x04000FA0 RID: 4000
	public int RaceWarsChallengeTime = 600;

	// Token: 0x04000FA1 RID: 4001
	public int RaceWarsOpponentsPerChallenge = 3;

	// Token: 0x04000FA2 RID: 4002
	public int RaceWarsDoubleNosFuelCost = 3;

	// Token: 0x04000FA3 RID: 4003
	public int RaceWarsBigStreakStep = 6;

	// Token: 0x04000FA4 RID: 4004
	public int RaceWarsSmallStreakStep = 3;

	// Token: 0x04000FA5 RID: 4005
	public int RaceWarsStreakCap = 21;

	// Token: 0x04000FA6 RID: 4006
	public int RaceWarsStepBeforeFinalStreak = 18;

	// Token: 0x04000FA7 RID: 4007
	public float[] RaceWarsOpponentDoubleNOSChance = new float[] { 0f, 0.25f, 0.5f, 0.8f };

	// Token: 0x04000FA8 RID: 4008
	public float[] RaceWarsOpponentDriftRaceChance = new float[] { 0.1f, 0.2f, 0.35f, 0.5f };

	// Token: 0x04000FA9 RID: 4009
	public float[] RWOpponentHardChance = new float[] { 0f, 0.1f, 0.5f, 0.9f };

	// Token: 0x04000FAA RID: 4010
	public float[] RWOpponentMediumChance = new float[] { 0.4f, 0.5f, 0.4f, 0.1f };

	// Token: 0x04000FAB RID: 4011
	public float[] RWOpponentEasyChance;

	// Token: 0x04000FAC RID: 4012
	public float[] RWMinEBreakValues;

	// Token: 0x04000FAD RID: 4013
	public float[] RWMaxEBreakValues;

	// Token: 0x04000FAE RID: 4014
	public int[] EventPointsPerTrack;

	// Token: 0x04000FAF RID: 4015
	public float[] EventPointsMultipliers;

	// Token: 0x04000FB0 RID: 4016
	public bool ShowDefaultCarAsOwned;

	// Token: 0x04000FB1 RID: 4017
	public float UnlockMsgBlendSpeed;

	// Token: 0x04000FB2 RID: 4018
	public float UnlockMsgHoldDuration;

	// Token: 0x04000FB3 RID: 4019
	public float LockedPriceAlpha;

	// Token: 0x04000FB4 RID: 4020
	public int LockedUpgradeIndex;

	// Token: 0x04000FB5 RID: 4021
	public int ResultsWidth;

	// Token: 0x04000FB6 RID: 4022
	public int ResultsHeight;

	// Token: 0x04000FB7 RID: 4023
	public float CameraDistanceThreshold;

	// Token: 0x04000FB8 RID: 4024
	public float ThresholdsForReallyWinning;

	// Token: 0x04000FB9 RID: 4025
	public float CameraLerpSpeed;

	// Token: 0x04000FBA RID: 4026
	public Color MapIconAlternateColor;

	// Token: 0x04000FBB RID: 4027
	public Color BossPinkSlipMapIconAlternateColor;

	// Token: 0x04000FBC RID: 4028
	public float MapExtentBuffer;

	// Token: 0x04000FBD RID: 4029
	public string SamsungDeviceKeyName;

	// Token: 0x04000FBE RID: 4030
	public string SamsungGalaxyDeviceKeyName;

	// Token: 0x04000FBF RID: 4031
	public bool OtherLevelsEnabled;

	// Token: 0x04000FC0 RID: 4032
	public string OtherLevelsChannel;

	// Token: 0x04000FC1 RID: 4033
	public string OtherLevelsAuth;

	// Token: 0x04000FC2 RID: 4034
	public float WheelBlurSpeed;

	// Token: 0x04000FC3 RID: 4035
	public float MinLoadingScreenTime;

	// Token: 0x04000FC4 RID: 4036
	public float RaceXpMultiplier;

	// Token: 0x04000FC5 RID: 4037
	public float LossXpMultiplier;

	// Token: 0x04000FC6 RID: 4038
	public float[] CashBonusCarClassMultiplier;

	// Token: 0x04000FC7 RID: 4039
	public float[] SoftCurrencyCarClassMultiplier;

	// Token: 0x04000FC8 RID: 4040
	public float[] HardCurrencyCarClassMultiplier;

	// Token: 0x04000FC9 RID: 4041
	public float[] PUSoftCurCarClassMultiplier;

	// Token: 0x04000FCA RID: 4042
	public float[] PUHardCurCarClassMultiplier;

	// Token: 0x04000FCB RID: 4043
	public float PUSoftCurDiscPerCarClass0;

	// Token: 0x04000FCC RID: 4044
	public float PUSoftCurDiscPerCarClass1;

	// Token: 0x04000FCD RID: 4045
	public float PUSoftCurDiscPerCarClass2;

	// Token: 0x04000FCE RID: 4046
	public float PUSoftCurDiscPerCarClass3;

	// Token: 0x04000FCF RID: 4047
	public float PUSoftCurDiscPerCarClass4;

	// Token: 0x04000FD0 RID: 4048
	public float PUSoftCurDiscPerCarClass5;

	// Token: 0x04000FD1 RID: 4049
	public float PUHardCurDiscPerCarClass0;

	// Token: 0x04000FD2 RID: 4050
	public float PUHardCurDiscPerCarClass1;

	// Token: 0x04000FD3 RID: 4051
	public float PUHardCurDiscPerCarClass2;

	// Token: 0x04000FD4 RID: 4052
	public float PUHardCurDiscPerCarClass3;

	// Token: 0x04000FD5 RID: 4053
	public float PUHardCurDiscPerCarClass4;

	// Token: 0x04000FD6 RID: 4054
	public float PUHardCurDiscPerCarClass5;

	// Token: 0x04000FD7 RID: 4055
	public float PUSoftCurDiscPerUpgradeLevel0;

	// Token: 0x04000FD8 RID: 4056
	public float PUSoftCurDiscPerUpgradeLevel1;

	// Token: 0x04000FD9 RID: 4057
	public float PUSoftCurDiscPerUpgradeLevel2;

	// Token: 0x04000FDA RID: 4058
	public float PUSoftCurDiscPerUpgradeLevel3;

	// Token: 0x04000FDB RID: 4059
	public float PUSoftCurDiscPerUpgradeLevel4;

	// Token: 0x04000FDC RID: 4060
	public float PUHardCurDiscPerUpgradeLevel0;

	// Token: 0x04000FDD RID: 4061
	public float PUHardCurDiscPerUpgradeLevel1;

	// Token: 0x04000FDE RID: 4062
	public float PUHardCurDiscPerUpgradeLevel2;

	// Token: 0x04000FDF RID: 4063
	public float PUHardCurDiscPerUpgradeLevel3;

	// Token: 0x04000FE0 RID: 4064
	public float PUHardCurDiscPerUpgradeLevel4;

	// Token: 0x04000FE1 RID: 4065
	public bool StoreCurrencyBonusInPercentage;

	// Token: 0x04000FE2 RID: 4066
	public bool ShowGachaInfoPopUp;

	// Token: 0x04000FE3 RID: 4067
	public bool ShowGachaConfirmationPopUp;

	// Token: 0x04000FE4 RID: 4068
	public string BeginnerSaleFreeCarName;

	// Token: 0x04000FE5 RID: 4069
	public int BeginnerSaleDuration;

	// Token: 0x04000FE6 RID: 4070
	public int BeginnerSaleNotificationTime;

	// Token: 0x04000FE7 RID: 4071
	public float bigarrow_uiAmplitude;

	// Token: 0x04000FE8 RID: 4072
	public float bigarrow_uiSpeed;

	// Token: 0x04000FE9 RID: 4073
	public float bigarrow_uiSquish;

	// Token: 0x04000FEA RID: 4074
	public int BossPinkSlipRaceTimeLimit;

	// Token: 0x04000FEB RID: 4075
	public float GarageFrontWheelAngle;

	// Token: 0x04000FEC RID: 4076
	public float GarageTrayOpenSeconds;

	// Token: 0x04000FED RID: 4077
	public bool GrantFuelOnLevelup;

	// Token: 0x04000FEE RID: 4078
	public MapManager.Class MaxClass;

	// Token: 0x04000FEF RID: 4079
	public Tuning.MapIconToggle[] MapIconToggles;

	// Token: 0x04000FF0 RID: 4080
	public Tuning.RespectMultiplier[] RespectTableForWin;

	// Token: 0x04000FF1 RID: 4081
	public Tuning.RespectMultiplier[] RespectTableForLoss;

	// Token: 0x04000FF2 RID: 4082
	public Tuning.RespectMultiplier[] RespectTableForWhileAwayWin;

	// Token: 0x04000FF3 RID: 4083
	public Tuning.RespectMultiplier[] RespectTableForWhileAwayLoss;

	// Token: 0x04000FF4 RID: 4084
	public Tuning.OnlineRaceStreakContinueElement[] OnlineRaceStreakContinueCosts;

	// Token: 0x04000FF5 RID: 4085
	public string PROMO_TITLE;

	// Token: 0x04000FF6 RID: 4086
	public string PROMO_DESCRIPTION;

	// Token: 0x04000FF7 RID: 4087
	public string PROMO_BUTTON;

	// Token: 0x04000FF8 RID: 4088
	public string PROMO_URL_APPLE;

	// Token: 0x04000FF9 RID: 4089
	public string PROMO_URL_GOOGLE;

	// Token: 0x04000FFA RID: 4090
	public string URL_MOVIES;

	// Token: 0x04000FFB RID: 4091
	public string URL_MOVIES_INTERNATIONAL;

	// Token: 0x04000FFC RID: 4092
	public string URL_MOVIES_GOOGLE;

	// Token: 0x04000FFD RID: 4093
	public string URL_AMC;

	// Token: 0x04000FFE RID: 4094
	public string URL_AMC_GOOGLE;

	// Token: 0x04000FFF RID: 4095
	public string URL_SOUNDTRACK;

	// Token: 0x04001000 RID: 4096
	public string URL_SOUNDTRACK_GOOGLE;

	// Token: 0x04001001 RID: 4097
	public string URL_TRAILER;

	// Token: 0x04001002 RID: 4098
	public string URL_TRAILER_GOOGLE;

	// Token: 0x04001003 RID: 4099
	public Tuning.DailyRewardInfo[] DailyRewards;

	// Token: 0x04001004 RID: 4100
	public int StartBonusPerfect;

	// Token: 0x04001005 RID: 4101
	public int StartBonusGreat;

	// Token: 0x04001006 RID: 4102
	public int ShiftBonusPerfect;

	// Token: 0x04001007 RID: 4103
	public int ShiftBonusGreat;

	// Token: 0x04001008 RID: 4104
	public int DriftBonusPerfect;

	// Token: 0x04001009 RID: 4105
	public int DriftBonusGreat;

	// Token: 0x0400100A RID: 4106
	public int DriftBonus90;

	// Token: 0x0400100B RID: 4107
	public int DriftBonus180;

	// Token: 0x0400100C RID: 4108
	public float[] SkillBonusCarClassMultiplier;

	// Token: 0x0400100D RID: 4109
	public float XpForSoftCurrencyMultiplier;

	// Token: 0x0400100E RID: 4110
	public float XpForHardCurrencyMultiplier;

	// Token: 0x0400100F RID: 4111
	public float SoftToHardCurrencyConversion;

	// Token: 0x04001010 RID: 4112
	public float RaceDifficultyThresholdEasy;

	// Token: 0x04001011 RID: 4113
	public float RaceDifficultyThresholdMedium;

	// Token: 0x04001012 RID: 4114
	public float RaceDifficultyThresholdHard;

	// Token: 0x04001013 RID: 4115
	public float DailyRaceAIAddedQMileTime;

	// Token: 0x04001014 RID: 4116
	public int RandomPlayerEngineUpgrade;

	// Token: 0x04001015 RID: 4117
	public float ToggleDuration;

	// Token: 0x04001016 RID: 4118
	public float ToggleDelay;

	// Token: 0x04001017 RID: 4119
	public float SoundMinRadius;

	// Token: 0x04001018 RID: 4120
	public float SoundMaxRadius;

	// Token: 0x04001019 RID: 4121
	public float MinAiEngineSoundModulation;

	// Token: 0x0400101A RID: 4122
	public float MaxAiEngineSoundModulation;

	// Token: 0x0400101B RID: 4123
	public float MinPlayerEngineSoundModulation;

	// Token: 0x0400101C RID: 4124
	public float MaxPlayerEngineSoundModulation;

	// Token: 0x0400101D RID: 4125
	public float MinCarSFXVolume;

	// Token: 0x0400101E RID: 4126
	public float MaxCarSFXVolume;

	// Token: 0x0400101F RID: 4127
	public float PiSuspensionUpgradeMultiplier;

	// Token: 0x04001020 RID: 4128
	public float PiTireUpgradeMultiplier;

	// Token: 0x04001021 RID: 4129
	public int UpgradeDeliveryStartIndex;

	// Token: 0x04001022 RID: 4130
	public int UpgradeDeliveryNowCost;

	// Token: 0x04001023 RID: 4131
	public int DeliveryCostLevel1;

	// Token: 0x04001024 RID: 4132
	public int DeliveryCostLevel2;

	// Token: 0x04001025 RID: 4133
	public int DeliveryCostLevel3;

	// Token: 0x04001026 RID: 4134
	public int DeliveryCostLevel4;

	// Token: 0x04001027 RID: 4135
	public int DeliveryCostLevel5;

	// Token: 0x04001028 RID: 4136
	public int DeliveryTimeLevel1;

	// Token: 0x04001029 RID: 4137
	public int DeliveryTimeLevel2;

	// Token: 0x0400102A RID: 4138
	public int DeliveryTimeLevel3;

	// Token: 0x0400102B RID: 4139
	public int DeliveryTimeLevel4;

	// Token: 0x0400102C RID: 4140
	public int DeliveryTimeLevel5;

	// Token: 0x0400102D RID: 4141
	public int[] SoftCurPrestigeXpRewardPerCarClass;

	// Token: 0x0400102E RID: 4142
	public int[] HardCurPrestigeXpRewardPerCarClass;

	// Token: 0x0400102F RID: 4143
	public string ForumUrl;

	// Token: 0x04001030 RID: 4144
	[HideInInspector]
	public float AutoLaunchTime;

	// Token: 0x04001031 RID: 4145
	[HideInInspector]
	public float[] PerfectLaunchBoostTorque;

	// Token: 0x04001032 RID: 4146
	[HideInInspector]
	public float PerfectLaunchBoostDuration;

	// Token: 0x04001033 RID: 4147
	[HideInInspector]
	public float[] START_SHIFT_TIME_CONSTANTS;

	// Token: 0x04001034 RID: 4148
	[HideInInspector]
	public float[] TOTAL_SKIDDING_TIME;

	// Token: 0x04001035 RID: 4149
	public string CarsThatWheelie;

	// Token: 0x04001036 RID: 4150
	[HideInInspector]
	public float Left_45_Player_Radius;

	// Token: 0x04001037 RID: 4151
	[HideInInspector]
	public float Left_45_AI_Radius;

	// Token: 0x04001038 RID: 4152
	[HideInInspector]
	public float Left_66_Player_Radius;

	// Token: 0x04001039 RID: 4153
	[HideInInspector]
	public float Left_66_AI_Radius;

	// Token: 0x0400103A RID: 4154
	[HideInInspector]
	public float Right_45_Player_Radius;

	// Token: 0x0400103B RID: 4155
	[HideInInspector]
	public float Right_45_AI_Radius;

	// Token: 0x0400103C RID: 4156
	[HideInInspector]
	public float Right_66_Player_Radius;

	// Token: 0x0400103D RID: 4157
	[HideInInspector]
	public float Right_66_AI_Radius;

	// Token: 0x0400103E RID: 4158
	[HideInInspector]
	public float Right_180_Player_Radius;

	// Token: 0x0400103F RID: 4159
	[HideInInspector]
	public float Right_180_AI_Radius;

	// Token: 0x04001040 RID: 4160
	[HideInInspector]
	public float DriftRequiredMinSpeed;

	// Token: 0x04001041 RID: 4161
	[HideInInspector]
	public float DriftTimeSinceCompletionStage1;

	// Token: 0x04001042 RID: 4162
	[HideInInspector]
	public float DriftTimeSinceCompletionStage2;

	// Token: 0x04001043 RID: 4163
	[HideInInspector]
	public float DriftEBrakeMultiplierSpeedFactor;

	// Token: 0x04001044 RID: 4164
	[HideInInspector]
	public float BaseBoostZoneWidth;

	// Token: 0x04001045 RID: 4165
	[HideInInspector]
	public float DriftMissCornerPercentToBrake;

	// Token: 0x04001046 RID: 4166
	[HideInInspector]
	public float DriftMissCornerPercentToBrake180;

	// Token: 0x04001047 RID: 4167
	[HideInInspector]
	public float[] DRIFT_90_MULTIPLIER;

	// Token: 0x04001048 RID: 4168
	[HideInInspector]
	public float[] DRIFT_180_MULTIPLIER;

	// Token: 0x04001049 RID: 4169
	[HideInInspector]
	public float[] PerfectDriftBoostTorque;

	// Token: 0x0400104A RID: 4170
	[HideInInspector]
	public float DifficultyNoviceShiftRPM;

	// Token: 0x0400104B RID: 4171
	[HideInInspector]
	public float DifficultyEasyShiftRPM;

	// Token: 0x0400104C RID: 4172
	[HideInInspector]
	public float DifficultyMediumShiftRPM;

	// Token: 0x0400104D RID: 4173
	[HideInInspector]
	public float DifficultyHardShiftRPM;

	// Token: 0x0400104E RID: 4174
	[HideInInspector]
	public float DifficultyNoviceDrift;

	// Token: 0x0400104F RID: 4175
	[HideInInspector]
	public float DifficultyEasyDrift;

	// Token: 0x04001050 RID: 4176
	[HideInInspector]
	public float DifficultyMediumDrift;

	// Token: 0x04001051 RID: 4177
	[HideInInspector]
	public float DifficultyHardDrift;

	// Token: 0x04001052 RID: 4178
	public Color DriftPerfectColor;

	// Token: 0x04001053 RID: 4179
	public Color DriftPerfectGateColor;

	// Token: 0x04001054 RID: 4180
	public Color DriftGreatColor;

	// Token: 0x04001055 RID: 4181
	public Color DriftGreatGateColor;

	// Token: 0x04001056 RID: 4182
	public Color DriftGoodColor;

	// Token: 0x04001057 RID: 4183
	public Color DriftGoodGateColor;

	// Token: 0x04001058 RID: 4184
	public Color DriftEarlyColor;

	// Token: 0x04001059 RID: 4185
	public Color DriftEarlyGateColor;

	// Token: 0x0400105A RID: 4186
	public Color DriftMissColor;

	// Token: 0x0400105B RID: 4187
	public Color DriftMissGateColor;

	// Token: 0x0400105C RID: 4188
	public float FlipCarSuccessSpeedMultiplier;

	// Token: 0x0400105D RID: 4189
	public int[] GachaHardXpRewardPerTable;

	// Token: 0x0400105E RID: 4190
	public float GachaIconFadeTime;

	// Token: 0x0400105F RID: 4191
	public float GachaAttractImageDisplayTime;

	// Token: 0x04001060 RID: 4192
	public int GachaSpinAnimFastTickIcons;

	// Token: 0x04001061 RID: 4193
	public int GachaSpinAnimSlowingTickIcons;

	// Token: 0x04001062 RID: 4194
	public float GachaSpinFastTickTime;

	// Token: 0x04001063 RID: 4195
	public float GachaSpinFadeTimeRatio;

	// Token: 0x04001064 RID: 4196
	public float GachaSpinAnimSlowdownRatio;

	// Token: 0x04001065 RID: 4197
	public int TestTrackPayoutTableId_Class1;

	// Token: 0x04001066 RID: 4198
	public int TestTrackPayoutTableId_Class2;

	// Token: 0x04001067 RID: 4199
	public int TestTrackPayoutTableId_Class3;

	// Token: 0x04001068 RID: 4200
	public int TestTrackPayoutTableId_Class4;

	// Token: 0x04001069 RID: 4201
	public int TestTrackPayoutTableId_Class5;

	// Token: 0x0400106A RID: 4202
	public int TestTrackPayoutTableId_Class6;

	// Token: 0x0400106B RID: 4203
	public string TestTrackPayoutBox_Class1;

	// Token: 0x0400106C RID: 4204
	public string TestTrackPayoutBox_Class2;

	// Token: 0x0400106D RID: 4205
	public string TestTrackPayoutBox_Class3;

	// Token: 0x0400106E RID: 4206
	public string TestTrackPayoutBox_Class4;

	// Token: 0x0400106F RID: 4207
	public string TestTrackPayoutBox_Class5;

	// Token: 0x04001070 RID: 4208
	public string TestTrackPayoutBox_Class6;

	// Token: 0x04001071 RID: 4209
	public bool UserGuideEnabled;

	// Token: 0x04001072 RID: 4210
	public int UserGuideTotalLossOnRestart;

	// Token: 0x04001073 RID: 4211
	public int UserGuideTotalLossOnNext;

	// Token: 0x04001074 RID: 4212
	public int UserGuideTotalWonOnNext;

	// Token: 0x04001075 RID: 4213
	public string UserGuideAlwaysPromptUntilRaceId;

	// Token: 0x04001076 RID: 4214
	public CarDB.ENGINE_UPGRADE_CATEGORY[] UserGuideDragUpgradeParts;

	// Token: 0x04001077 RID: 4215
	public CarDB.ENGINE_UPGRADE_CATEGORY[] UserGuideDriftUpgradeParts;

	// Token: 0x04001078 RID: 4216
	public CarDB.ENGINE_UPGRADE_CATEGORY[] UserGuideOveralPartPriorityOrder;

	// Token: 0x04001079 RID: 4217
	public int PremiumAccountDuration;

	// Token: 0x0400107A RID: 4218
	public int PremimumAccountOfferDuration;

	// Token: 0x0400107B RID: 4219
	public int PremiumAccountCost;

	// Token: 0x0400107C RID: 4220
	public int PremiumAccountOfferCost;

	// Token: 0x0400107D RID: 4221
	public bool PremiumAccountIgnoresFuel;

	// Token: 0x0400107E RID: 4222
	public bool PremiumAccountInstantDelivery;

	// Token: 0x0400107F RID: 4223
	public float PremiumAccountDiscount;

	// Token: 0x04001080 RID: 4224
	public float PremiumAccountXpBonus;

	// Token: 0x04001081 RID: 4225
	public float PremiumAccountCoinsBonus;

	// Token: 0x04001082 RID: 4226
	public bool PremiumAccountOn;

	// Token: 0x04001083 RID: 4227
	public bool PremiumAccountUseOffer;

	// Token: 0x04001084 RID: 4228
	public float EliteCarXPBonus;

	// Token: 0x04001085 RID: 4229
	public float EliteCarCoinBonus;

	// Token: 0x04001086 RID: 4230
	public float EliteCarEventPointBonus;

	// Token: 0x04001087 RID: 4231
	public float EliteCarUpgradeDiscount;

	// Token: 0x04001088 RID: 4232
	public float[] EliteCarTransmissionUpgradePct;

	// Token: 0x04001089 RID: 4233
	public int[] EliteRequiredLicensesPerClass;

	// Token: 0x0400108A RID: 4234
	public int OnlineRaceTotalTime;

	// Token: 0x0400108B RID: 4235
	public int OnlineRaceTierStreakCap;

	// Token: 0x0400108C RID: 4236
	public int OnlineRaceMinAwayTime;

	// Token: 0x0400108D RID: 4237
	public int OnlineRaceMaxAwayTime;

	// Token: 0x0400108E RID: 4238
	public int OnlineRaceAvgAwayRaces;

	// Token: 0x0400108F RID: 4239
	public int OnlineRaceQMileTotalMatch;

	// Token: 0x04001090 RID: 4240
	public int OnlineRaceWinRespectReward;

	// Token: 0x04001091 RID: 4241
	public int OnlineRaceWinCurrencyReward;

	// Token: 0x04001092 RID: 4242
	public int OnlineRaceLoseRespectReward;

	// Token: 0x04001093 RID: 4243
	public int OnlineRaceLoseCurrencyReward;

	// Token: 0x04001094 RID: 4244
	public float[] OnlineRaceRewardMultPerTier;

	// Token: 0x04001095 RID: 4245
	public float OnlineRaceQMileRangeVariance;

	// Token: 0x04001096 RID: 4246
	public float OnlineRaceMultiplierIncPerWin;

	// Token: 0x04001097 RID: 4247
	public Tuning.OnlineRaceAiQuarterMileTime[] OnlineRaceQuarterMileTimePerTier;

	// Token: 0x04001098 RID: 4248
	public float OnlineRaceMultiplierMax;

	// Token: 0x04001099 RID: 4249
	public int OnlineRaceStreakContinue;

	// Token: 0x0400109A RID: 4250
	public int OnlineRaceFindCarsRetry;

	// Token: 0x0400109B RID: 4251
	public float OnlineRaceAiDifficultyMinChanceForExpert;

	// Token: 0x0400109C RID: 4252
	public float OnlineRaceAiDifficultyMaxChanceForExpert;

	// Token: 0x0400109D RID: 4253
	public bool EnableFacebookPhotoShare;

	// Token: 0x0400109E RID: 4254
	public bool EnableTrialPay;

	// Token: 0x0400109F RID: 4255
	public string TrialPayCountries;

	// Token: 0x040010A0 RID: 4256
	public int TrialPayTime;

	// Token: 0x040010A1 RID: 4257
	public bool EnableChartboost;

	// Token: 0x040010A2 RID: 4258
	public string achievementsToChallenge;

	// Token: 0x040010A3 RID: 4259
	public string StoryRacesWithCarReq;

	// Token: 0x040010A4 RID: 4260
	public string StoryRacesCarReq;

	// Token: 0x040010A5 RID: 4261
	public int UseRandomPrestigeTotalCar;

	// Token: 0x02000269 RID: 617
	[global::EB.Serializable(Tag = "levelinfo")]
	[global::System.Serializable]
	public class LevelInfo
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0000BD91 File Offset: 0x00009F91
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x0000BD99 File Offset: 0x00009F99
		public int Level { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00064A58 File Offset: 0x00062C58
		public string Name
		{
			get
			{
				return this.Level.ToString();
			}
		}

		// Token: 0x040010A7 RID: 4263
		[global::EB.Serializable(Tag = "x")]
		public int XP;

		// Token: 0x040010A8 RID: 4264
		[global::EB.Serializable(Tag = "r")]
		public int Reward;
	}

	// Token: 0x0200026A RID: 618
	[global::EB.Serializable(Tag = "mapicontoggle")]
	[global::System.Serializable]
	public class MapIconToggle
	{
		// Token: 0x040010AA RID: 4266
		[global::EB.Serializable(Tag = "m")]
		public string MapID;

		// Token: 0x040010AB RID: 4267
		[global::EB.Serializable(Tag = "a")]
		public bool IsActive;

		// Token: 0x040010AC RID: 4268
		[global::EB.Serializable(Tag = "u")]
		public bool USA_Only;
	}

	// Token: 0x0200026B RID: 619
	[global::EB.Serializable(Tag = "respectmult")]
	[global::System.Serializable]
	public class RespectMultiplier
	{
		// Token: 0x040010AD RID: 4269
		[global::EB.Serializable(Tag = "rspct")]
		public int Respect;

		// Token: 0x040010AE RID: 4270
		[global::EB.Serializable(Tag = "rwrd")]
		public float Multiplier = 1f;
	}

	// Token: 0x0200026C RID: 620
	[global::EB.Serializable(Tag = "olrs_cont")]
	[global::System.Serializable]
	public class OnlineRaceStreakContinueElement
	{
		// Token: 0x040010AF RID: 4271
		[global::EB.Serializable(Tag = "s")]
		public int Streak;

		// Token: 0x040010B0 RID: 4272
		[global::EB.Serializable(Tag = "c")]
		public int ContinueCost = 2;
	}

	// Token: 0x0200026D RID: 621
	[global::EB.Serializable(Tag = "dailyrewardinfo")]
	[global::System.Serializable]
	public class DailyRewardInfo
	{
		// Token: 0x040010B1 RID: 4273
		[global::EB.Serializable(Tag = "r")]
		public int[] Reward;
	}

	// Token: 0x0200026E RID: 622
	[global::EB.Serializable(Tag = "onlineqmiletime")]
	[global::System.Serializable]
	public class OnlineRaceAiQuarterMileTime
	{
		// Token: 0x040010B2 RID: 4274
		[global::EB.Serializable(Tag = "min")]
		public float Min;

		// Token: 0x040010B3 RID: 4275
		[global::EB.Serializable(Tag = "max")]
		public float Max;
	}
}
