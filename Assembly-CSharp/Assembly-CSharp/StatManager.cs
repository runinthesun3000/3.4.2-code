using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000208 RID: 520
public class StatManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0000A8D3 File Offset: 0x00008AD3
	// (set) Token: 0x06000CDF RID: 3295 RVA: 0x0000A8DA File Offset: 0x00008ADA
	public static StatManager Instance { get; private set; }

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0000A8E2 File Offset: 0x00008AE2
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._saveRequired;
		}
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x00055DA0 File Offset: 0x00053FA0
	public void Awake()
	{
		StatManager.Instance = this;
		foreach (object obj in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
		{
			StatManager.STAT_TYPE stat_TYPE = (StatManager.STAT_TYPE)((int)obj);
			this._stats.Add(stat_TYPE, 0f);
		}
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x000096A3 File Offset: 0x000078A3
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x00055E1C File Offset: 0x0005401C
	public float GetStat(StatManager.STAT_TYPE statType)
	{
		float num = 0f;
		this._stats.TryGetValue(statType, out num);
		return num;
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0000A8EA File Offset: 0x00008AEA
	public void IncrementStat(StatManager.STAT_TYPE statType)
	{
		this.IncrementStatByValue(statType, 1f);
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0000A8F8 File Offset: 0x00008AF8
	public void IncrementStatByValue(StatManager.STAT_TYPE statType, float val)
	{
		this.SetStat(statType, this.GetStat(statType) + val);
		this.UpdateStatAchievementProgress(statType);
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x00055E40 File Offset: 0x00054040
	private void UpdateStatAchievementProgress(StatManager.STAT_TYPE statType)
	{
		float stat = this.GetStat(statType);
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x0000A911 File Offset: 0x00008B11
	public void SetStat(StatManager.STAT_TYPE statType, float val)
	{
		this._stats[statType] = val;
		this.SaveStats();
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x00055E58 File Offset: 0x00054058
	public void ResetAllStats()
	{
		foreach (KeyValuePair<StatManager.STAT_TYPE, float> keyValuePair in this._stats)
		{
			this.ResetStat(keyValuePair.Key, true);
		}
		this.SaveStats();
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x0000A926 File Offset: 0x00008B26
	public void SaveStats()
	{
		this._saving = true;
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x0000A92F File Offset: 0x00008B2F
	private void LateUpdate()
	{
		if (this._saving)
		{
			this._saving = false;
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
		}
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x0000A95D File Offset: 0x00008B5D
	public void ResetStat(StatManager.STAT_TYPE statType, bool save = true)
	{
		this._stats[statType] = 0f;
		if (save)
		{
			this.SaveStats();
		}
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00006DAA File Offset: 0x00004FAA
	public bool OnlyLoadLocal
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x00055EC0 File Offset: 0x000540C0
	public IEnumerator Save(Id userId, Hashtable data)
	{
		foreach (KeyValuePair<StatManager.STAT_TYPE, float> pair in this._stats)
		{
			data[pair.Key.ToString()] = this._stats[pair.Key];
		}
		yield break;
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x00055EEC File Offset: 0x000540EC
	public IEnumerator Load(Id userId, Hashtable data)
	{
		foreach (object obj in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
		{
			StatManager.STAT_TYPE statType = (StatManager.STAT_TYPE)((int)obj);
			this._stats[statType] = 0f;
		}
		foreach (object key in data.Keys)
		{
			float val;
			if (!string.IsNullOrEmpty(key.ToString()) && float.TryParse(data[key].ToString(), out val))
			{
				foreach (object obj2 in Enum.GetValues(typeof(StatManager.STAT_TYPE)))
				{
					StatManager.STAT_TYPE statType2 = (StatManager.STAT_TYPE)((int)obj2);
					if (key.ToString() == statType2.ToString())
					{
						this._stats[statType2] = val;
					}
				}
			}
		}
		this.SetStat(StatManager.STAT_TYPE.LOSS_STREAK, 0f);
		this.SetStat(StatManager.STAT_TYPE.WIN_STREAK, 0f);
		yield break;
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x00055F18 File Offset: 0x00054118
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x0000A97C File Offset: 0x00008B7C
	public string Key
	{
		get
		{
			return "stats";
		}
	}

	// Token: 0x04000C89 RID: 3209
	private Dictionary<StatManager.STAT_TYPE, float> _stats = new Dictionary<StatManager.STAT_TYPE, float>();

	// Token: 0x04000C8A RID: 3210
	private bool _saving;

	// Token: 0x04000C8B RID: 3211
	private bool _saveRequired;

	// Token: 0x02000209 RID: 521
	public enum STAT_TYPE
	{
		// Token: 0x04000C8E RID: 3214
		WINS,
		// Token: 0x04000C8F RID: 3215
		LOSSES,
		// Token: 0x04000C90 RID: 3216
		GAMES_PLAYED,
		// Token: 0x04000C91 RID: 3217
		UNIQUE_GAMES_PLAYED,
		// Token: 0x04000C92 RID: 3218
		UNIQUE_WINS,
		// Token: 0x04000C93 RID: 3219
		UNIQUE_LOSSES,
		// Token: 0x04000C94 RID: 3220
		TOTAL_DISTANCE_DRIVEN,
		// Token: 0x04000C95 RID: 3221
		WIN_STREAK,
		// Token: 0x04000C96 RID: 3222
		LOSS_STREAK,
		// Token: 0x04000C97 RID: 3223
		ONLINE_RACE_BEST_STREAK,
		// Token: 0x04000C98 RID: 3224
		LB_DRAG_CHALLENGE_1,
		// Token: 0x04000C99 RID: 3225
		LB_DRAG_CHALLENGE_2,
		// Token: 0x04000C9A RID: 3226
		LB_DRAG_CHALLENGE_3,
		// Token: 0x04000C9B RID: 3227
		LB_DRAG_CHALLENGE_4,
		// Token: 0x04000C9C RID: 3228
		LB_DRAG_CHALLENGE_5,
		// Token: 0x04000C9D RID: 3229
		LB_DRAG_CHALLENGE_6,
		// Token: 0x04000C9E RID: 3230
		LB_DRIFT_CHALLENGE_1_5,
		// Token: 0x04000C9F RID: 3231
		LB_DRIFT_CHALLENGE_2_5,
		// Token: 0x04000CA0 RID: 3232
		LB_DRIFT_CHALLENGE_3_5,
		// Token: 0x04000CA1 RID: 3233
		LB_DRIFT_CHALLENGE_4_5,
		// Token: 0x04000CA2 RID: 3234
		LB_DRIFT_CHALLENGE_5_5,
		// Token: 0x04000CA3 RID: 3235
		PREMIUM_ACCOUNT_PURCHASE,
		// Token: 0x04000CA4 RID: 3236
		PREMIUM_ACCOUNT_OFFER_PURCHASE,
		// Token: 0x04000CA5 RID: 3237
		GAMES_PLAYED_CLASS_ONE,
		// Token: 0x04000CA6 RID: 3238
		GAMES_PLAYED_CLASS_TWO,
		// Token: 0x04000CA7 RID: 3239
		GAMES_PLAYED_CLASS_THREE,
		// Token: 0x04000CA8 RID: 3240
		GAMES_PLAYED_CLASS_FOUR,
		// Token: 0x04000CA9 RID: 3241
		GAMES_PLAYED_CLASS_FIVE,
		// Token: 0x04000CAA RID: 3242
		GAMES_PLAYED_CLASS_SIX
	}
}
