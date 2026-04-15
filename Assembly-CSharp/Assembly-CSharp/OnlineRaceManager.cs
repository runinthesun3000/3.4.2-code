using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001E2 RID: 482
public class OnlineRaceManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00009C0F File Offset: 0x00007E0F
	// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00009C16 File Offset: 0x00007E16
	public static OnlineRaceManager Instance { get; private set; }

	// Token: 0x06000B55 RID: 2901 RVA: 0x00009C1E File Offset: 0x00007E1E
	public void Awake()
	{
		OnlineRaceManager.Instance = this;
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x0004EBB4 File Offset: 0x0004CDB4
	public void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			this._cachedFoundRecords[car_CLASS] = new List<CarManager.CarRecord>();
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000B57 RID: 2903 RVA: 0x00009C26 File Offset: 0x00007E26
	// (set) Token: 0x06000B58 RID: 2904 RVA: 0x00009C33 File Offset: 0x00007E33
	public int OnlineExpiryTime
	{
		get
		{
			return this._onlineExpiryTime;
		}
		set
		{
			this._onlineExpiryTime = value;
			this.Save();
		}
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x00009C48 File Offset: 0x00007E48
	public void SetWhileAwayRewardScreenDisplayed()
	{
		this._displayedWhileAwayRewardScreen = true;
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x0004EC3C File Offset: 0x0004CE3C
	public bool ShouldDisplayWhileAwayRewardScreen()
	{
		return !this._displayedWhileAwayRewardScreen && TutorialManager.Instance.IsTutorialCompleted() && Profile.Instance.TotalAwayTimeSinceLastLogout > Tuning.Instance.OnlineRaceMinAwayTime && !Tuning.Instance.RaceWarsToggle;
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00009C51 File Offset: 0x00007E51
	// (set) Token: 0x06000B5C RID: 2908 RVA: 0x00009C5E File Offset: 0x00007E5E
	public OnlineRaceManager.RACE_STATE RaceState
	{
		get
		{
			return (OnlineRaceManager.RACE_STATE)this._raceState;
		}
		set
		{
			this._raceState = (int)value;
			this.Save();
		}
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x00009C73 File Offset: 0x00007E73
	public float GetMultiplierForStreak(int streak)
	{
		return Mathf.Min(Tuning.Instance.OnlineRaceMultiplierMax, (float)streak * Tuning.Instance.OnlineRaceMultiplierIncPerWin);
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00009C91 File Offset: 0x00007E91
	public float Multiplier
	{
		get
		{
			return this.GetMultiplierForStreak(this.GetOnlineRaceTotalStreak());
		}
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00009C9F File Offset: 0x00007E9F
	public bool IsMultiplierMax
	{
		get
		{
			return this.Multiplier >= Tuning.Instance.OnlineRaceMultiplierMax;
		}
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x00009CB6 File Offset: 0x00007EB6
	public void ResetTimer()
	{
		this._onlineExpiryTime = global::EB.Time.Now + Tuning.Instance.OnlineRaceTotalTime;
		this.Save();
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x00009CDA File Offset: 0x00007EDA
	public void ResetStreaks()
	{
		this._onlineStreaks.Clear();
		this.Save();
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x00009CEE File Offset: 0x00007EEE
	public void ResetRaceState()
	{
		this.RaceState = OnlineRaceManager.RACE_STATE.WON;
		this.Save();
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x00009CFE File Offset: 0x00007EFE
	public void ResetAll()
	{
		this._onlineExpiryTime = global::EB.Time.Now + Tuning.Instance.OnlineRaceTotalTime;
		this._onlineStreaks.Clear();
		this.RaceState = OnlineRaceManager.RACE_STATE.WON;
		this.Save();
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x0004EC8C File Offset: 0x0004CE8C
	public List<OnlineRaceManager.AwayRaceResult> CalculateAwayWinLoss(int timeSinceLastActivity)
	{
		if (timeSinceLastActivity > Tuning.Instance.OnlineRaceMaxAwayTime)
		{
			timeSinceLastActivity = Tuning.Instance.OnlineRaceMaxAwayTime;
		}
		List<OnlineRaceManager.AwayRaceResult> list = new List<OnlineRaceManager.AwayRaceResult>();
		foreach (CarManager.CarRecord carRecord in CarManager.Instance.OwnedCars)
		{
			Tuning.OnlineRaceAiQuarterMileTime onlineRaceAiQuarterMileTime = Tuning.Instance.OnlineRaceQuarterMileTimePerTier[(int)carRecord.recipe.CarClass];
			OnlineRaceManager.AwayRaceResult awayRaceResult = new OnlineRaceManager.AwayRaceResult();
			awayRaceResult.CarRecord = carRecord;
			int num = (int)((float)(timeSinceLastActivity / Tuning.Instance.OnlineRaceAvgAwayRaces) * (0.8f + (float)global::UnityEngine.Random.Range(0, 5) / 10f));
			float num2 = (onlineRaceAiQuarterMileTime.Max - carRecord.recipe.quartermile) * 100f / (onlineRaceAiQuarterMileTime.Max - onlineRaceAiQuarterMileTime.Min);
			for (int i = 0; i < num; i++)
			{
				if ((float)global::UnityEngine.Random.Range(0, 106) > num2)
				{
					awayRaceResult.Losses++;
				}
				else
				{
					awayRaceResult.Wins++;
				}
			}
			float num3 = 1f;
			if (carRecord.recipe.CarClass < (CarClass.CAR_CLASS)Tuning.Instance.OnlineRaceRewardMultPerTier.Length)
			{
				num3 = Tuning.Instance.OnlineRaceRewardMultPerTier[(int)carRecord.recipe.CarClass];
			}
			awayRaceResult.RewardedRespect = Mathf.RoundToInt(((float)(awayRaceResult.Wins * Tuning.Instance.OnlineRaceWinRespectReward) * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWhileAwayWin, Profile.Instance.RespectPoints) + (float)(awayRaceResult.Losses * Tuning.Instance.OnlineRaceLoseRespectReward) * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWhileAwayLoss, Profile.Instance.RespectPoints)) * num3);
			awayRaceResult.RewardedCurrency = Mathf.RoundToInt((float)(awayRaceResult.Wins * Tuning.Instance.OnlineRaceWinCurrencyReward + awayRaceResult.Losses * Tuning.Instance.OnlineRaceLoseCurrencyReward) * num3);
			list.Add(awayRaceResult);
		}
		return list;
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x0004EEBC File Offset: 0x0004D0BC
	public float GetCurOnlineRaceAiQuarterMileTime(CarClass.CAR_CLASS carClass)
	{
		if (carClass >= (CarClass.CAR_CLASS)Tuning.Instance.OnlineRaceQuarterMileTimePerTier.Length)
		{
			global::UnityEngine.Debug.LogError("Asking for tier " + carClass + " --Not enough values set for OnlineRaceQuarterMileTimePerTier in tuning");
			return 0f;
		}
		Tuning.OnlineRaceAiQuarterMileTime onlineRaceAiQuarterMileTime = Tuning.Instance.OnlineRaceQuarterMileTimePerTier[(int)carClass];
		return onlineRaceAiQuarterMileTime.Max - (onlineRaceAiQuarterMileTime.Max - onlineRaceAiQuarterMileTime.Min) / (float)Tuning.Instance.OnlineRaceTierStreakCap * (float)this.GetCappedOnlineRaceStreak(MapManager.GetRaceClassFromCarClass(carClass));
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x0004EF38 File Offset: 0x0004D138
	public UserSettings.DIFFICULTY GetCurOnlineRaceAiDifficulty(MapManager.Class raceClass)
	{
		int cappedOnlineRaceStreak = this.GetCappedOnlineRaceStreak(raceClass);
		float num = global::UnityEngine.Random.Range(0f, 1f);
		global::UnityEngine.Debug.LogWarning(string.Concat(new object[] { "streak is ", cappedOnlineRaceStreak, ", rand is ", num }));
		switch (cappedOnlineRaceStreak)
		{
		case 0:
			return UserSettings.DIFFICULTY.MEDIUM;
		case 1:
			return (num >= 0.9f) ? UserSettings.DIFFICULTY.HARD : UserSettings.DIFFICULTY.MEDIUM;
		case 2:
			return (num >= 0.7f) ? UserSettings.DIFFICULTY.HARD : UserSettings.DIFFICULTY.MEDIUM;
		case 3:
			return (num >= 0.4f) ? UserSettings.DIFFICULTY.HARD : UserSettings.DIFFICULTY.MEDIUM;
		case 4:
			return UserSettings.DIFFICULTY.HARD;
		case 5:
			return (num >= 0.8f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 6:
			return (num >= 0.6f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 7:
			return (num >= 0.4f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 8:
			return (num >= 0.2f) ? UserSettings.DIFFICULTY.EXPERT : UserSettings.DIFFICULTY.HARD;
		case 9:
			return UserSettings.DIFFICULTY.EXPERT;
		default:
			return UserSettings.DIFFICULTY.EXPERT;
		}
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x0004F050 File Offset: 0x0004D250
	public int GetOnlineRaceTotalStreak()
	{
		int num = 0;
		foreach (object obj in Enum.GetValues(typeof(MapManager.Class)))
		{
			MapManager.Class @class = (MapManager.Class)((int)obj);
			num += this.GetOnlineRaceStreak(@class);
		}
		return num;
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x00009D34 File Offset: 0x00007F34
	public int GetOnlineRaceStreak(MapManager.Class tier)
	{
		if (this._onlineStreaks.Contains((int)tier))
		{
			return Convert.ToInt32(this._onlineStreaks[(int)tier]);
		}
		return 0;
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x0004F0C4 File Offset: 0x0004D2C4
	public int GetCappedOnlineRaceStreak(MapManager.Class tier)
	{
		int num = this.GetOnlineRaceStreak(tier);
		if (num > Tuning.Instance.OnlineRaceTierStreakCap)
		{
			num = Tuning.Instance.OnlineRaceTierStreakCap;
		}
		return num;
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x0004F0F8 File Offset: 0x0004D2F8
	public void AddOnlineRaceStreak(MapManager.Class tier)
	{
		if (this._onlineStreaks.Contains((int)tier))
		{
			this._onlineStreaks[(int)tier] = this.GetOnlineRaceStreak(tier) + 1;
		}
		else
		{
			this._onlineStreaks[(int)tier] = 1;
		}
		float num = (float)this.GetOnlineRaceTotalStreak();
		if (num > StatManager.Instance.GetStat(StatManager.STAT_TYPE.ONLINE_RACE_BEST_STREAK))
		{
			StatManager.Instance.SetStat(StatManager.STAT_TYPE.ONLINE_RACE_BEST_STREAK, num);
		}
		this.Save();
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x0004F184 File Offset: 0x0004D384
	public void DebugPrintAwayRaceResults(int timeSinceLastLogin)
	{
		List<OnlineRaceManager.AwayRaceResult> list = this.CalculateAwayWinLoss(timeSinceLastLogin);
		foreach (OnlineRaceManager.AwayRaceResult awayRaceResult in list)
		{
			global::UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"Away Race Results - ",
				awayRaceResult.CarRecord.recipe.Name,
				" - Wins: ",
				awayRaceResult.Wins,
				" - Losses: ",
				awayRaceResult.Losses
			}));
		}
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x00009D64 File Offset: 0x00007F64
	private void ResetOnlineRaceData()
	{
		this._onlineExpiryTime = 0;
		this._raceState = 0;
		this._displayedWhileAwayRewardScreen = false;
		this._onlineStreaks.Clear();
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x0004F234 File Offset: 0x0004D434
	public Coroutine FindCar(CarClass.CAR_CLASS carClass, global::EB.Action<CarManager.CarRecord> callback)
	{
		float curOnlineRaceAiQuarterMileTime = this.GetCurOnlineRaceAiQuarterMileTime(carClass);
		float num = curOnlineRaceAiQuarterMileTime - Tuning.Instance.OnlineRaceQMileRangeVariance;
		float num2 = curOnlineRaceAiQuarterMileTime + Tuning.Instance.OnlineRaceQMileRangeVariance;
		return this.FindCar(num, num2, carClass, callback);
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x0004F270 File Offset: 0x0004D470
	public Coroutine FindCar(float minQMileTime, float maxQMileTime, CarClass.CAR_CLASS carClass, global::EB.Action<CarManager.CarRecord> callback)
	{
		CarManager.CarRecord carRecord = this.FindAndRemoveRecord(minQMileTime, maxQMileTime, carClass);
		if (carRecord != null)
		{
			global::UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"Found a record from cached record list. Matched online race qMileTimes: ",
				carRecord.recipe.Name,
				": ",
				carRecord.quartermile
			}));
			callback(carRecord);
			return null;
		}
		this._findCarCallback = callback;
		global::UnityEngine.Debug.Log(string.Concat(new object[] { "OnlineRaceManager - Looking for qMileTime from ", minQMileTime, " to ", maxQMileTime }));
		return CarManager.Instance.FindCars(minQMileTime, maxQMileTime, carClass, Tuning.Instance.OnlineRaceQMileTotalMatch, new Action<CarClass.CAR_CLASS, float, float, List<CarManager.CarRecord>, List<User>>(this.OnCarsFromServer));
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x0004F330 File Offset: 0x0004D530
	private void OnCarsFromServer(CarClass.CAR_CLASS carClass, float minQMile, float maxQMile, List<CarManager.CarRecord> records, List<User> users)
	{
		global::UnityEngine.Debug.Log("Total qMileTime Matches found: " + records.Count);
		if (this._cachedFoundRecords[carClass].Count > 15)
		{
			this._cachedFoundRecords[carClass].Clear();
		}
		foreach (CarManager.CarRecord carRecord in records)
		{
			if (carRecord.recipe.ValidateRecipe())
			{
				User user = Hub.Instance.UserManager.GetUser(carRecord.ToHashtable() as Hashtable);
				if (user != null && user.HasName)
				{
					global::UnityEngine.Debug.Log(string.Concat(new object[]
					{
						"Matched online race qMileTimes: ",
						carRecord.recipe.Name,
						": ",
						carRecord.quartermile,
						" ---UserName: ",
						user.Name,
						" ---UserId: ",
						carRecord.userId
					}));
					this._cachedFoundRecords[carClass].Add(carRecord);
				}
			}
		}
		CarManager.CarRecord carRecord2 = this.FindAndRemoveRecord(minQMile, maxQMile, carClass);
		if (carRecord2 == null)
		{
			if (Mathf.Abs(maxQMile - minQMile) < (float)Tuning.Instance.OnlineRaceFindCarsRetry * Tuning.Instance.OnlineRaceQMileRangeVariance)
			{
				float num = maxQMile + Tuning.Instance.OnlineRaceQMileRangeVariance;
				global::UnityEngine.Debug.LogWarning(string.Concat(new object[] { "Unable to find entry, expanding search range to ", minQMile, " to ", num }));
				this.FindCar(minQMile, num, carClass, this._findCarCallback);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning(string.Concat(new object[] { "Could not find a record matching quarterMile time range: ", minQMile, " to ", maxQMile, " for car tier: ", carClass }));
				this._findCarCallback(carRecord2);
			}
		}
		else
		{
			this._findCarCallback(carRecord2);
		}
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x0004F560 File Offset: 0x0004D760
	private CarManager.CarRecord FindAndRemoveRecord(float qMileTime, CarClass.CAR_CLASS carClass)
	{
		float num = qMileTime - Tuning.Instance.OnlineRaceQMileRangeVariance;
		float num2 = qMileTime + Tuning.Instance.OnlineRaceQMileRangeVariance;
		return this.FindAndRemoveRecord(num, num2, carClass);
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x0004F590 File Offset: 0x0004D790
	private CarManager.CarRecord FindAndRemoveRecord(float minQMileTime, float maxQMileTime, CarClass.CAR_CLASS carClass)
	{
		if (this._cachedFoundRecords[carClass].Count == 0)
		{
			return null;
		}
		CarManager.CarRecord carRecord = null;
		int num = -1;
		for (int i = 0; i < this._cachedFoundRecords[carClass].Count; i++)
		{
			CarManager.CarRecord carRecord2 = this._cachedFoundRecords[carClass][i];
			if (carRecord2.quartermile >= minQMileTime && carRecord2.quartermile <= maxQMileTime)
			{
				carRecord = carRecord2;
				num = i;
				break;
			}
		}
		if (carRecord != null)
		{
			this._cachedFoundRecords[carClass].RemoveAt(num);
		}
		return carRecord;
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x00009798 File Offset: 0x00007998
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x0004F628 File Offset: 0x0004D828
	public IEnumerator Save(Id userId, Hashtable data)
	{
		Serialization.Serialize("expiry", this._onlineExpiryTime, data);
		Serialization.Serialize("race_state", this._raceState, data);
		data["streaks"] = this._onlineStreaks;
		yield break;
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x0004F654 File Offset: 0x0004D854
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.ResetOnlineRaceData();
		int value = 0;
		if (Serialization.Deserialize<int>("expiry", data, ref value))
		{
			this._onlineExpiryTime = value;
		}
		if (Serialization.Deserialize<int>("race_state", data, ref value))
		{
			this._raceState = value;
		}
		Hashtable tmp = Dot.Object("streaks", data, new Hashtable());
		foreach (object obj in tmp)
		{
			DictionaryEntry pair = (DictionaryEntry)obj;
			int hashKey = 0;
			int hashValue = 0;
			if (int.TryParse(pair.Key.ToString(), out hashKey) && int.TryParse(pair.Value.ToString(), out hashValue))
			{
				this._onlineStreaks[hashKey] = hashValue;
			}
			else
			{
				global::UnityEngine.Debug.LogError("Problem reading online race streak save data");
			}
		}
		yield break;
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x0004F680 File Offset: 0x0004D880
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00009D90 File Offset: 0x00007F90
	public string Key
	{
		get
		{
			return "onlineRaces";
		}
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x06000B77 RID: 2935 RVA: 0x00006DAA File Offset: 0x00004FAA
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000B7D RID: 2941
	private const int MAX_CACHED_RECORDS_PER_TIER = 15;

	// Token: 0x04000B7E RID: 2942
	private Hashtable _onlineStreaks = new Hashtable();

	// Token: 0x04000B7F RID: 2943
	private SafeInt _onlineExpiryTime = 0;

	// Token: 0x04000B80 RID: 2944
	private SafeInt _raceState = 0;

	// Token: 0x04000B81 RID: 2945
	private bool _displayedWhileAwayRewardScreen;

	// Token: 0x04000B82 RID: 2946
	private Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>> _cachedFoundRecords = new Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>>();

	// Token: 0x04000B83 RID: 2947
	private global::EB.Action<CarManager.CarRecord> _findCarCallback;

	// Token: 0x020001E3 RID: 483
	public enum RACE_STATE
	{
		// Token: 0x04000B86 RID: 2950
		LOST,
		// Token: 0x04000B87 RID: 2951
		WON
	}

	// Token: 0x020001E4 RID: 484
	public class AwayRaceResult
	{
		// Token: 0x04000B88 RID: 2952
		public CarManager.CarRecord CarRecord;

		// Token: 0x04000B89 RID: 2953
		public int Wins;

		// Token: 0x04000B8A RID: 2954
		public int Losses;

		// Token: 0x04000B8B RID: 2955
		public int RewardedCurrency;

		// Token: 0x04000B8C RID: 2956
		public int RewardedRespect;
	}
}
