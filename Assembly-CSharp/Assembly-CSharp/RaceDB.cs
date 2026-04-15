using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000212 RID: 530
public class RaceDB
{
	// Token: 0x06000D32 RID: 3378 RVA: 0x00056FF0 File Offset: 0x000551F0
	public static string SanitizeRaceId(string raceId)
	{
		char[] array = new char[] { '\r', '\n' };
		if (!string.IsNullOrEmpty(raceId))
		{
			return raceId.TrimEnd(array);
		}
		return string.Empty;
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x00057028 File Offset: 0x00055228
	public static RaceDB.RaceData GetRaceDBbyHash(int hash)
	{
		RaceDB.RaceData raceData = null;
		if (RaceDB._RaceDataDicByHash.TryGetValue(hash, out raceData))
		{
			return raceData;
		}
		return null;
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x0005704C File Offset: 0x0005524C
	public static RaceDB.RaceData GetRaceDB(string raceId)
	{
		int num = Hash.StringHash(RaceDB.SanitizeRaceId(raceId).Trim());
		return RaceDB.GetRaceDBbyHash(num);
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x00057070 File Offset: 0x00055270
	public static void Initialize(string fileName)
	{
		Memory.Unlock(RaceDB._RaceDataDicByHash);
		if (RaceDB._isInitialized)
		{
			return;
		}
		TextAsset textAsset = Assets.Load<TextAsset>(fileName);
		if (textAsset == null)
		{
			global::UnityEngine.Debug.LogError("File Not Found " + RaceDB._filename);
		}
		else
		{
			RaceDB.LoadRaceData(textAsset);
		}
		if (RaceDB._isInitialized)
		{
			RaceDB._filename = fileName;
		}
		Memory.Lock(RaceDB._RaceDataDicByHash, true);
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x000570E0 File Offset: 0x000552E0
	public static void LoadRaceData(TextAsset textAsset)
	{
		bool flag = false;
		string[] array = textAsset.text.Split(new char[] { '\n' });
		for (int i = 1; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[] { ',' });
			if (array2.Length != 1)
			{
				if (array2.Length != 30)
				{
					global::UnityEngine.Debug.LogError(string.Concat(new object[] { " RaceDB file wrong number of colums :", array2.Length, " instead of:", 30 }));
				}
				try
				{
					RaceDB.RaceData raceData = new RaceDB.RaceData();
					raceData.raceID = RaceDB.SanitizeRaceId(array2[0]);
					raceData.SetRaceType(array2[1]);
					raceData.sceneName = array2[2];
					raceData.trackCode = array2[3];
					raceData.title = array2[4];
					raceData.description = array2[5];
					raceData.raceIcon = array2[6];
					raceData.popupStartRace = array2[23];
					raceData.popupEndRace = array2[24];
					raceData.SetDifficulty(array2[25]);
					raceData.rewardAiCar = !array2[26].Equals(string.Empty) && Convert.ToBoolean(Convert.ToInt32(array2[26]));
					raceData.SetAiVehicle(array2[20]);
					raceData.aiName = array2[18];
					raceData.SetPlayerVehicle(array2[27]);
					raceData.playerVisual = array2[29];
					if (!float.TryParse(array2[28], out raceData.playerTargetTime))
					{
						raceData.playerTargetTime = 0f;
					}
					if (!int.TryParse(array2[7], out raceData.hardReward))
					{
						raceData.hardReward = 0;
					}
					if (!int.TryParse(array2[9], out raceData.softReward))
					{
						raceData.softReward = 0;
					}
					if (!int.TryParse(array2[11], out raceData.xpReward))
					{
						raceData.xpReward = 0;
					}
					if (!int.TryParse(array2[8], out raceData.hardReward2))
					{
						raceData.hardReward2 = 0;
					}
					if (!int.TryParse(array2[10], out raceData.softReward2))
					{
						raceData.softReward2 = 0;
					}
					if (!int.TryParse(array2[12], out raceData.xpReward2))
					{
						raceData.xpReward2 = 0;
					}
					if (!int.TryParse(array2[13], out raceData.respectReward))
					{
						raceData.respectReward = 0;
					}
					if (!int.TryParse(array2[14], out raceData.respectPenalty))
					{
						raceData.respectPenalty = 0;
					}
					raceData.heistReward = array2[15];
					raceData.heistHardCurrencyReward = array2[16];
					raceData.heistRewardTexture = array2[17];
					if (!float.TryParse(array2[19], out raceData.aiTargetTime))
					{
						raceData.aiTargetTime = 0f;
					}
					raceData.aiVisual = array2[21];
					raceData.raceClass = RaceDB.GetClass(raceData.raceID);
					raceData.raceMode = RaceDB.GetRaceMode(raceData.raceID);
					string[] array3 = array2[22].Split(new char[] { '&' });
					if (array3.Length == 0)
					{
						raceData.heistGateTimes = new float[1];
					}
					else
					{
						raceData.heistGateTimes = new float[array3.Length];
						for (int j = 0; j < array3.Length; j++)
						{
							if (!float.TryParse(array3[j], out raceData.heistGateTimes[j]))
							{
								raceData.heistGateTimes[j] = 0f;
							}
						}
					}
					if (!RaceDB._RaceDataDicByHash.ContainsKey(raceData.Hash))
					{
						RaceDB._RaceDataDicByHash[raceData.Hash] = raceData;
						RaceDB._RaceIDList.Add(raceData.raceID);
					}
					else
					{
						global::UnityEngine.Debug.LogError("Duplicated Race ID on CSV file! Fix it!");
					}
				}
				catch (Exception ex)
				{
					global::EB.Debug.Log(string.Concat(new object[]
					{
						"Failed to parse RaceDB line:",
						i,
						"   ",
						ex.ToString()
					}), new object[0]);
					flag = true;
				}
			}
		}
		foreach (string text in RaceDB._RaceIDList)
		{
			string text2 = RaceDB.GetRaceDB(text).raceClass + "_" + RaceDB.GetRaceDB(text).raceMode;
			if (RaceDB.GetRaceIds(RaceDB.GetRaceDB(text).raceClass, RaceDB.GetRaceDB(text).raceMode) == null)
			{
				RaceDB._raceIdsByClassAndMode[text2] = new List<string>();
			}
			RaceDB._raceIdsByClassAndMode[text2].Add(text);
			text2 = RaceDB.GetRaceDB(text).raceClass + "_" + RaceDB.GetRaceDB(text).RaceType;
			if (RaceDB.GetRaceIds(RaceDB.GetRaceDB(text).raceClass, RaceDB.GetRaceDB(text).RaceType) == null)
			{
				RaceDB._raceIdsByClassAndType[text2] = new List<string>();
			}
			RaceDB._raceIdsByClassAndType[text2].Add(text);
		}
		RaceDB._isInitialized = !flag;
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x00057638 File Offset: 0x00055838
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_TYPE raceType)
	{
		List<string> list = null;
		if (RaceDB._raceIdsByClassAndType.TryGetValue(raceClass + "_" + raceType, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x00057674 File Offset: 0x00055874
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode)
	{
		List<string> list = null;
		if (RaceDB._raceIdsByClassAndMode.TryGetValue(raceClass + "_" + raceMode, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x000576B0 File Offset: 0x000558B0
	public static List<string> GetRaceIds(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode, RaceDB.RACE_TYPE raceType)
	{
		List<string> raceIds = RaceDB.GetRaceIds(raceClass, raceMode);
		if (raceIds == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (string text in raceIds)
		{
			if (RaceDB.GetRaceDB(text).RaceType == raceType)
			{
				list.Add(text);
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x0005773C File Offset: 0x0005593C
	public static List<string> GetRaceIds(RaceDB.RACE_MODE raceMode)
	{
		List<string> list = new List<string>();
		foreach (string text in RaceDB._RaceIDList)
		{
			if (RaceDB.GetRaceDB(text).raceMode == raceMode)
			{
				list.Add(text);
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x0000AB70 File Offset: 0x00008D70
	public static List<string> GetAllRaceIds()
	{
		return RaceDB._RaceIDList;
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x000577BC File Offset: 0x000559BC
	public static void LoadTuningData()
	{
		Memory.Unlock(RaceDB._RaceDataDicByHash);
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (string text in RaceDB._RaceIDList)
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(text);
			tuningManager.Apply(raceDB, "race." + StringUtil.SafeKey(text));
		}
		Memory.Lock(RaceDB._RaceDataDicByHash, true);
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0005784C File Offset: 0x00055A4C
	public static string GetAllRaceInfoDebugString()
	{
		string text = string.Empty;
		foreach (string text2 in RaceDB._RaceIDList)
		{
			text = text + RaceDB.GetRaceInfoDebugString(text2) + "\n";
		}
		return text;
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x000578B8 File Offset: 0x00055AB8
	public static string GetRaceInfoDebugString(string raceId)
	{
		int num = Hash.StringHash(raceId);
		string text = string.Empty;
		foreach (float num2 in RaceDB._RaceDataDicByHash[num].heistGateTimes)
		{
			text = text + num2 + " ";
		}
		return string.Concat(new object[]
		{
			" \n Race ID:\t\t\t\t",
			raceId,
			" \n Race Type:\t\t\t",
			RaceDB._RaceDataDicByHash[num].RaceType.ToString(),
			" \n Scene Name:\t\t",
			RaceDB._RaceDataDicByHash[num].sceneName,
			" \n Track Code:\t\t\t",
			RaceDB._RaceDataDicByHash[num].trackCode,
			" \n description:\t\t\t",
			RaceDB._RaceDataDicByHash[num].title,
			" \n hard Reward:\t\t",
			RaceDB._RaceDataDicByHash[num].hardReward,
			" \n soft Reward:\t\t\t",
			RaceDB._RaceDataDicByHash[num].softReward,
			" \n Ai Name:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].aiName,
			" \n Ai Target Time:\t\t",
			RaceDB._RaceDataDicByHash[num].aiTargetTime,
			" \n Ai Vehicle:\t\t\t",
			RaceDB._RaceDataDicByHash[num].AiCarPrefabName,
			" \n Ai Visual:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].aiVisual,
			" \n Heist Gate Times:\t\t",
			text,
			" \n Reward AI Car:\t\t",
			RaceDB._RaceDataDicByHash[num].rewardAiCar,
			" \n Launch Difficulty:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].LaunchDifficulty.ToString(),
			" \n Shift Difficulty:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].ShiftDifficulty.ToString(),
			" \n Drift Difficulty:\t\t\t\t",
			RaceDB._RaceDataDicByHash[num].DriftDifficulty.ToString()
		});
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x00057B04 File Offset: 0x00055D04
	public static RaceDB.RACE_MODE GetRaceMode(string raceId)
	{
		if (raceId.Contains("_daily_"))
		{
			return RaceDB.RACE_MODE.DAILY;
		}
		if (raceId.Contains("_ladder_"))
		{
			return RaceDB.RACE_MODE.LADDER;
		}
		if (raceId.Contains("_challenge_"))
		{
			return RaceDB.RACE_MODE.CHALLENGE;
		}
		if (raceId.Contains("_story_"))
		{
			return RaceDB.RACE_MODE.STORY;
		}
		if (raceId.Contains("_boss_pink_slip"))
		{
			return RaceDB.RACE_MODE.BOSS_PINK_SLIP;
		}
		if (raceId.Contains("_online_"))
		{
			return RaceDB.RACE_MODE.ONLINE;
		}
		if (raceId.Contains("_trial_"))
		{
			return RaceDB.RACE_MODE.TEST_TRACK;
		}
		if (raceId.Contains("_racewars_") && !raceId.Contains("_trial_"))
		{
			return RaceDB.RACE_MODE.RACE_WARS;
		}
		return RaceDB.RACE_MODE.MISC;
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x0000AB77 File Offset: 0x00008D77
	public static MapManager.Class GetClass(string raceId)
	{
		return MapManager.GetClass(raceId);
	}

	// Token: 0x04000CD5 RID: 3285
	public static List<string> _RaceIDList = new List<string>();

	// Token: 0x04000CD6 RID: 3286
	private static Dictionary<int, RaceDB.RaceData> _RaceDataDicByHash = new Dictionary<int, RaceDB.RaceData>();

	// Token: 0x04000CD7 RID: 3287
	private static Dictionary<string, List<string>> _raceIdsByClassAndMode = new Dictionary<string, List<string>>();

	// Token: 0x04000CD8 RID: 3288
	private static Dictionary<string, List<string>> _raceIdsByClassAndType = new Dictionary<string, List<string>>();

	// Token: 0x04000CD9 RID: 3289
	public static bool _isInitialized;

	// Token: 0x04000CDA RID: 3290
	public static string _filename;

	// Token: 0x02000213 RID: 531
	public enum RACE_TYPE
	{
		// Token: 0x04000CDC RID: 3292
		DRAG,
		// Token: 0x04000CDD RID: 3293
		DRIFT,
		// Token: 0x04000CDE RID: 3294
		HEIST,
		// Token: 0x04000CDF RID: 3295
		WAREHOUSE,
		// Token: 0x04000CE0 RID: 3296
		LAP,
		// Token: 0x04000CE1 RID: 3297
		SPEED_TRAP,
		// Token: 0x04000CE2 RID: 3298
		DRIFT_LAP
	}

	// Token: 0x02000214 RID: 532
	public enum RACE_MODE
	{
		// Token: 0x04000CE4 RID: 3300
		LADDER,
		// Token: 0x04000CE5 RID: 3301
		DAILY,
		// Token: 0x04000CE6 RID: 3302
		CHALLENGE,
		// Token: 0x04000CE7 RID: 3303
		STORY,
		// Token: 0x04000CE8 RID: 3304
		BOSS_PINK_SLIP,
		// Token: 0x04000CE9 RID: 3305
		MISC,
		// Token: 0x04000CEA RID: 3306
		ONLINE,
		// Token: 0x04000CEB RID: 3307
		RACE_WARS,
		// Token: 0x04000CEC RID: 3308
		TEST_TRACK
	}

	// Token: 0x02000215 RID: 533
	public enum CAR_TYPE
	{
		// Token: 0x04000CEE RID: 3310
		NONE,
		// Token: 0x04000CEF RID: 3311
		SPECIFIED,
		// Token: 0x04000CF0 RID: 3312
		RANDOM_MATCHING_CLASS,
		// Token: 0x04000CF1 RID: 3313
		RANDOM_MATCHING_PLAYER_CLASS,
		// Token: 0x04000CF2 RID: 3314
		RANDOM
	}

	// Token: 0x02000216 RID: 534
	public enum RaceField
	{
		// Token: 0x04000CF4 RID: 3316
		raceID,
		// Token: 0x04000CF5 RID: 3317
		type,
		// Token: 0x04000CF6 RID: 3318
		SceneName,
		// Token: 0x04000CF7 RID: 3319
		trackCode,
		// Token: 0x04000CF8 RID: 3320
		title,
		// Token: 0x04000CF9 RID: 3321
		description,
		// Token: 0x04000CFA RID: 3322
		raceIcon,
		// Token: 0x04000CFB RID: 3323
		hardReward,
		// Token: 0x04000CFC RID: 3324
		hardReward2,
		// Token: 0x04000CFD RID: 3325
		softReward,
		// Token: 0x04000CFE RID: 3326
		softReward2,
		// Token: 0x04000CFF RID: 3327
		xpReward,
		// Token: 0x04000D00 RID: 3328
		xpReward2,
		// Token: 0x04000D01 RID: 3329
		respectReward,
		// Token: 0x04000D02 RID: 3330
		respectPenalty,
		// Token: 0x04000D03 RID: 3331
		heistReward,
		// Token: 0x04000D04 RID: 3332
		heistHardCurrencyReward,
		// Token: 0x04000D05 RID: 3333
		heistRewardTexture,
		// Token: 0x04000D06 RID: 3334
		aiName,
		// Token: 0x04000D07 RID: 3335
		aiTargetTime,
		// Token: 0x04000D08 RID: 3336
		aiVehicle,
		// Token: 0x04000D09 RID: 3337
		aiVisual,
		// Token: 0x04000D0A RID: 3338
		heistGateTimes,
		// Token: 0x04000D0B RID: 3339
		popupStartRace,
		// Token: 0x04000D0C RID: 3340
		popupEndRace,
		// Token: 0x04000D0D RID: 3341
		difficulty,
		// Token: 0x04000D0E RID: 3342
		rewardAiCar,
		// Token: 0x04000D0F RID: 3343
		playerVehicle,
		// Token: 0x04000D10 RID: 3344
		playerTargetTime,
		// Token: 0x04000D11 RID: 3345
		playerVisual,
		// Token: 0x04000D12 RID: 3346
		K_LENGTH
	}

	// Token: 0x02000217 RID: 535
	public enum POPUP_FIELDS
	{
		// Token: 0x04000D14 RID: 3348
		TAG,
		// Token: 0x04000D15 RID: 3349
		SIZE,
		// Token: 0x04000D16 RID: 3350
		NAME,
		// Token: 0x04000D17 RID: 3351
		MESSAGE,
		// Token: 0x04000D18 RID: 3352
		COUNT
	}

	// Token: 0x02000218 RID: 536
	public enum STORY_POPUP_TYPES
	{
		// Token: 0x04000D1A RID: 3354
		SA,
		// Token: 0x04000D1B RID: 3355
		SUF,
		// Token: 0x04000D1C RID: 3356
		WSA,
		// Token: 0x04000D1D RID: 3357
		WSO,
		// Token: 0x04000D1E RID: 3358
		LSA,
		// Token: 0x04000D1F RID: 3359
		LSO,
		// Token: 0x04000D20 RID: 3360
		LSG
	}

	// Token: 0x02000219 RID: 537
	[global::EB.Serializable(Tag = "racedata")]
	public class RaceData
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0000AB7F File Offset: 0x00008D7F
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(RaceDB.SanitizeRaceId(this.raceID).Trim());
				}
				return this._hash;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x0000ABAD File Offset: 0x00008DAD
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x0000ABB5 File Offset: 0x00008DB5
		public RaceDB.RACE_TYPE RaceType
		{
			get
			{
				return this._raceType;
			}
			set
			{
				this._raceType = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0000ABBE File Offset: 0x00008DBE
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x0000ABC6 File Offset: 0x00008DC6
		public UserSettings.DIFFICULTY LaunchDifficulty
		{
			get
			{
				return this._launchDifficulty;
			}
			set
			{
				this._launchDifficulty = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0000ABCF File Offset: 0x00008DCF
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x0000ABD7 File Offset: 0x00008DD7
		public UserSettings.DIFFICULTY ShiftDifficulty
		{
			get
			{
				return this._shiftDifficulty;
			}
			set
			{
				this._shiftDifficulty = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0000ABE0 File Offset: 0x00008DE0
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		public UserSettings.DIFFICULTY DriftDifficulty
		{
			get
			{
				return this._driftDifficulty;
			}
			set
			{
				this._driftDifficulty = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0000ABF1 File Offset: 0x00008DF1
		public CarClass.CAR_CLASS AiCarClass
		{
			get
			{
				return this._aiCarClass;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0000ABF9 File Offset: 0x00008DF9
		public RaceDB.CAR_TYPE AiCarType
		{
			get
			{
				return this._aiCarType;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0000AC01 File Offset: 0x00008E01
		public RaceDB.CAR_TYPE PlayerCarType
		{
			get
			{
				return this._playerCarType;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0000AC09 File Offset: 0x00008E09
		public CarClass.CAR_CLASS PlayerCarClass
		{
			get
			{
				return this._playerCarClass;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0000AC11 File Offset: 0x00008E11
		public string AiCarPrefabName
		{
			get
			{
				return this._aiCarPrefabName;
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00057BB4 File Offset: 0x00055DB4
		public void SetRaceType(string raceType)
		{
			if (raceType.Equals("drag"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRAG;
			}
			else if (raceType.Equals("drift"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRIFT;
			}
			else if (raceType.Equals("heist"))
			{
				this.RaceType = RaceDB.RACE_TYPE.HEIST;
			}
			else if (raceType.Equals("warehouse"))
			{
				this.RaceType = RaceDB.RACE_TYPE.WAREHOUSE;
			}
			else if (raceType.Equals("lap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.LAP;
			}
			else if (raceType.Equals("drift_lap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.DRIFT_LAP;
			}
			else if (raceType.Equals("speed_trap"))
			{
				this.RaceType = RaceDB.RACE_TYPE.SPEED_TRAP;
			}
			else
			{
				global::UnityEngine.Debug.LogError("Wrong race type string stored in RaceDB. race type string: " + raceType);
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00057C98 File Offset: 0x00055E98
		public void SetDifficulty(string difficulty)
		{
			string[] array = difficulty.Split(new char[] { '&' });
			if (array.Length != 1 && array.Length != 3)
			{
				global::UnityEngine.Debug.LogError("Wrong number of difficulty levels found. Total found: " + array.Length);
				return;
			}
			this.LaunchDifficulty = this.GetDifficultyEnum(array[0]);
			this.ShiftDifficulty = ((array.Length <= 1) ? this.GetDifficultyEnum(array[0]) : this.GetDifficultyEnum(array[1]));
			this.DriftDifficulty = ((array.Length <= 2) ? this.GetDifficultyEnum(array[0]) : this.GetDifficultyEnum(array[2]));
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00057D3C File Offset: 0x00055F3C
		private UserSettings.DIFFICULTY GetDifficultyEnum(string difficulty)
		{
			if (difficulty.Equals("novice"))
			{
				return UserSettings.DIFFICULTY.NOVICE;
			}
			if (difficulty.Equals("easy"))
			{
				return UserSettings.DIFFICULTY.EASY;
			}
			if (difficulty.Equals("medium"))
			{
				return UserSettings.DIFFICULTY.MEDIUM;
			}
			if (difficulty.Equals("hard"))
			{
				return UserSettings.DIFFICULTY.HARD;
			}
			if (difficulty.Equals("expert"))
			{
				return UserSettings.DIFFICULTY.EXPERT;
			}
			global::UnityEngine.Debug.LogError("Wrong difficulty string stored in RaceDB. Difficulty string: " + difficulty);
			return UserSettings.DIFFICULTY.MEDIUM;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00057DB4 File Offset: 0x00055FB4
		public void SetAiVehicle(string aiVehicleName)
		{
			if (aiVehicleName.ToLower().StartsWith("class_"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS;
				this._aiCarClass = (CarClass.CAR_CLASS)((int)Enum.Parse(typeof(CarClass.CAR_CLASS), aiVehicleName.Remove(0, "class_".Length)));
			}
			else if (aiVehicleName.ToLower().Contains("match_player_class"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS;
			}
			else if (aiVehicleName.ToLower().Contains("random"))
			{
				this._aiCarType = RaceDB.CAR_TYPE.RANDOM;
			}
			else
			{
				this._aiCarType = RaceDB.CAR_TYPE.SPECIFIED;
				this._aiCarPrefabName = CarDB.AddCarNamePrefix(aiVehicleName);
			}
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00057E64 File Offset: 0x00056064
		public void SetPlayerVehicle(string playerVehicleName)
		{
			if (playerVehicleName == null || playerVehicleName.Equals(string.Empty))
			{
				this.playerCarPrefabName = string.Empty;
				this._playerCarType = RaceDB.CAR_TYPE.NONE;
			}
			else if (playerVehicleName.ToLower().StartsWith("class_"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS;
				this._playerCarClass = (CarClass.CAR_CLASS)((int)Enum.Parse(typeof(CarClass.CAR_CLASS), playerVehicleName.Remove(0, "class_".Length)));
			}
			else if (playerVehicleName.ToLower().Contains("random"))
			{
				this._playerCarType = RaceDB.CAR_TYPE.RANDOM;
			}
			else
			{
				this.playerCarPrefabName = CarDB.AddCarNamePrefix(playerVehicleName);
				this._playerCarType = RaceDB.CAR_TYPE.SPECIFIED;
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0000AC19 File Offset: 0x00008E19
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0000AC21 File Offset: 0x00008E21
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000D21 RID: 3361
		[NoSerialize]
		public string raceID;

		// Token: 0x04000D22 RID: 3362
		[NoSerialize]
		public string sceneName;

		// Token: 0x04000D23 RID: 3363
		[NoSerialize]
		public string trackCode;

		// Token: 0x04000D24 RID: 3364
		[NoSerialize]
		public string title;

		// Token: 0x04000D25 RID: 3365
		[NoSerialize]
		public string description;

		// Token: 0x04000D26 RID: 3366
		[NoSerialize]
		public string raceIcon;

		// Token: 0x04000D27 RID: 3367
		[global::EB.Serializable(Tag = "hr")]
		public int hardReward;

		// Token: 0x04000D28 RID: 3368
		[global::EB.Serializable(Tag = "hr2")]
		public int hardReward2;

		// Token: 0x04000D29 RID: 3369
		[global::EB.Serializable(Tag = "sr")]
		public int softReward;

		// Token: 0x04000D2A RID: 3370
		[global::EB.Serializable(Tag = "sr2")]
		public int softReward2;

		// Token: 0x04000D2B RID: 3371
		[global::EB.Serializable(Tag = "xp")]
		public int xpReward;

		// Token: 0x04000D2C RID: 3372
		[global::EB.Serializable(Tag = "xp2")]
		public int xpReward2;

		// Token: 0x04000D2D RID: 3373
		[global::EB.Serializable(Tag = "rp")]
		public int respectReward;

		// Token: 0x04000D2E RID: 3374
		[global::EB.Serializable(Tag = "rpen")]
		public int respectPenalty;

		// Token: 0x04000D2F RID: 3375
		[NoSerialize]
		public string heistReward;

		// Token: 0x04000D30 RID: 3376
		[NoSerialize]
		public string heistHardCurrencyReward;

		// Token: 0x04000D31 RID: 3377
		[NoSerialize]
		public string heistRewardTexture;

		// Token: 0x04000D32 RID: 3378
		[NoSerialize]
		public string aiName;

		// Token: 0x04000D33 RID: 3379
		[global::EB.Serializable(Tag = "ait")]
		public float aiTargetTime;

		// Token: 0x04000D34 RID: 3380
		[NoSerialize]
		public string aiVisual;

		// Token: 0x04000D35 RID: 3381
		[global::EB.Serializable(Tag = "hgt")]
		public float[] heistGateTimes;

		// Token: 0x04000D36 RID: 3382
		[NoSerialize]
		public string popupStartRace;

		// Token: 0x04000D37 RID: 3383
		[NoSerialize]
		public string popupEndRace;

		// Token: 0x04000D38 RID: 3384
		[NoSerialize]
		public bool rewardAiCar;

		// Token: 0x04000D39 RID: 3385
		[NoSerialize]
		public string playerCarPrefabName;

		// Token: 0x04000D3A RID: 3386
		[NoSerialize]
		public string playerVisual;

		// Token: 0x04000D3B RID: 3387
		[global::EB.Serializable(Tag = "ptt")]
		public float playerTargetTime;

		// Token: 0x04000D3C RID: 3388
		[NoSerialize]
		public RaceDB.RACE_MODE raceMode;

		// Token: 0x04000D3D RID: 3389
		[NoSerialize]
		public MapManager.Class raceClass;

		// Token: 0x04000D3E RID: 3390
		private RaceDB.RACE_TYPE _raceType;

		// Token: 0x04000D3F RID: 3391
		private bool _carClassSpecified;

		// Token: 0x04000D40 RID: 3392
		private CarClass.CAR_CLASS _aiCarClass;

		// Token: 0x04000D41 RID: 3393
		private RaceDB.CAR_TYPE _aiCarType;

		// Token: 0x04000D42 RID: 3394
		private string _aiCarPrefabName;

		// Token: 0x04000D43 RID: 3395
		private RaceDB.CAR_TYPE _playerCarType;

		// Token: 0x04000D44 RID: 3396
		private CarClass.CAR_CLASS _playerCarClass;

		// Token: 0x04000D45 RID: 3397
		private UserSettings.DIFFICULTY _launchDifficulty;

		// Token: 0x04000D46 RID: 3398
		private UserSettings.DIFFICULTY _shiftDifficulty;

		// Token: 0x04000D47 RID: 3399
		private UserSettings.DIFFICULTY _driftDifficulty;

		// Token: 0x04000D48 RID: 3400
		private int _hash;
	}
}
