using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001CF RID: 463
public class DailyRaceManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00009850 File Offset: 0x00007A50
	// (set) Token: 0x06000ACF RID: 2767 RVA: 0x00009857 File Offset: 0x00007A57
	public static DailyRaceManager Instance { get; private set; }

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x0000985F File Offset: 0x00007A5F
	// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x0000986C File Offset: 0x00007A6C
	public int DailyRacesStartTime
	{
		get
		{
			return this._dailyRacesStartTime;
		}
		set
		{
			this._dailyRacesStartTime = value;
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x0000987A File Offset: 0x00007A7A
	public int ConsecutiveDays
	{
		get
		{
			return this._consecutiveDays;
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00009887 File Offset: 0x00007A87
	public int TotalRacesWonToday
	{
		get
		{
			return this._racesWonToday;
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00009894 File Offset: 0x00007A94
	public int TotalConsecutiveJackpotWon
	{
		get
		{
			return this._totalConsecutiveJackpotWon;
		}
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x000098A1 File Offset: 0x00007AA1
	private void Awake()
	{
		DailyRaceManager.Instance = this;
		this._racesDone = new List<string>();
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x000096A3 File Offset: 0x000078A3
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x0004CD94 File Offset: 0x0004AF94
	public void CheckRaces()
	{
		int num = global::EB.Time.Now / DailyRaceManager.DailyRacesPeriod;
		if (num != this._lastDay)
		{
			if (num - this._lastWonJackpotDay > 1)
			{
				this._lastWonJackpotDay = num;
				this._totalConsecutiveJackpotWon = 0;
			}
			this._lastDay = num;
			this.ResetRaces();
		}
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x000098B4 File Offset: 0x00007AB4
	public void ResetRaces()
	{
		this._racesDone.Clear();
		this._racesWonToday = 0;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x0004CE04 File Offset: 0x0004B004
	public void RaceComplete(string raceId, bool raceWon)
	{
		if (!this._racesDone.Contains(raceId))
		{
			if (this._racesWonToday == 0)
			{
				this._dailyRacesStartTime = global::EB.Time.Now;
			}
			if (raceWon)
			{
				this._racesWonToday = SafeInt.op_Increment(this._racesWonToday);
			}
			this._racesDone.Add(raceId);
			if (this.TodaysRacesComplete())
			{
				if (this.JackpotWon())
				{
					if (this._lastDay - this._lastWonJackpotDay <= 1)
					{
						this._totalConsecutiveJackpotWon = SafeInt.op_Increment(this._totalConsecutiveJackpotWon);
					}
					else
					{
						this._totalConsecutiveJackpotWon = 0;
					}
					this._lastWonJackpotDay = this._lastDay;
				}
				AchievementManager.AddDailyRaceWon();
			}
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
		}
		else
		{
			global::UnityEngine.Debug.LogError("User shouldn't be able to play the same daily race on the same day. Duplicate daily raceID: " + raceId);
		}
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0004CEFC File Offset: 0x0004B0FC
	public string GetNextDailyRace()
	{
		int count = this._racesDone.Count;
		if (count >= 3)
		{
			return string.Empty;
		}
		MapManager.Class highestUnlockedClass = Profile.Instance.GetHighestUnlockedClass();
		string classPrefix = MapManager.GetClassPrefix(highestUnlockedClass);
		string text = classPrefix + "_daily_race_0" + (count + 1).ToString();
		global::UnityEngine.Debug.Log("next daily race is " + text);
		return text;
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x000098E7 File Offset: 0x00007AE7
	public int GetNextDailyRaceIndex()
	{
		return this._racesDone.Count;
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x0004CF60 File Offset: 0x0004B160
	public bool ShowDailyRaceIcon(string mapID)
	{
		if (!this.TodaysRacesComplete() && Profile.Instance.LastCompletedTutorialId >= 16)
		{
			MapManager.Class highestUnlockedClass = Profile.Instance.GetHighestUnlockedClass();
			string classPrefix = MapManager.GetClassPrefix(highestUnlockedClass);
			return mapID.StartsWith(classPrefix);
		}
		return false;
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x000098F4 File Offset: 0x00007AF4
	public bool JackpotWon()
	{
		return this._racesWonToday >= 3;
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x00009907 File Offset: 0x00007B07
	public bool TodaysRacesComplete()
	{
		return this._racesDone.Count >= 3;
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x0004CFA4 File Offset: 0x0004B1A4
	public int GetJackpotSize(bool postResults)
	{
		if (RaceManager.Instance.RaceData != null)
		{
			MapManager.Class raceClass = RaceManager.Instance.RaceData.raceClass;
			int num = raceClass - MapManager.Class.ONE;
			if (num >= 0 && num < Tuning.Instance.DailyRewards.Length)
			{
				Tuning.DailyRewardInfo dailyRewardInfo = Tuning.Instance.DailyRewards[num];
				if (dailyRewardInfo.Reward.Length > 0)
				{
					int num2 = ((!postResults) ? this._consecutiveDays : (this._consecutiveDays - 1));
					num2 = Mathf.Clamp(num2, 0, dailyRewardInfo.Reward.Length - 1);
					return dailyRewardInfo.Reward[num2];
				}
			}
		}
		return 0;
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0004D04C File Offset: 0x0004B24C
	public int GetNextJackpotSize(bool postResults)
	{
		if (RaceManager.Instance.RaceData != null)
		{
			MapManager.Class raceClass = RaceManager.Instance.RaceData.raceClass;
			int num = raceClass - MapManager.Class.ONE;
			if (num >= 0 && num < Tuning.Instance.DailyRewards.Length)
			{
				Tuning.DailyRewardInfo dailyRewardInfo = Tuning.Instance.DailyRewards[num];
				if (dailyRewardInfo.Reward.Length > 0)
				{
					int num2 = ((!postResults) ? this._consecutiveDays : (this._consecutiveDays - 1));
					int num3 = Mathf.Clamp(num2 + 1, 0, dailyRewardInfo.Reward.Length - 1);
					return dailyRewardInfo.Reward[num3];
				}
			}
		}
		return 0;
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0004D0F8 File Offset: 0x0004B2F8
	public void CheckConsecutiveDaysProgress()
	{
		int num = 2 * DailyRaceManager.DailyRacesPeriod - (global::EB.Time.Now - this.DailyRacesStartTime);
		if (num <= 0)
		{
			this.ResetConsecutiveDaysProgress();
		}
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x0004D128 File Offset: 0x0004B328
	public void IncrementConsecutiveDays()
	{
		this._consecutiveDays += 1;
		this._dailyRacesStartTime = global::EB.Time.Now;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x0000991A File Offset: 0x00007B1A
	public void ResetConsecutiveDaysProgress()
	{
		this._consecutiveDays = 0;
		this._dailyRacesStartTime = global::EB.Time.Now;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x00009952 File Offset: 0x00007B52
	public void DebugSetConsecutiveDays(int days)
	{
		this._consecutiveDays = days;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x0000997A File Offset: 0x00007B7A
	public void DebugSetDailyRacesPeriod(int seconds)
	{
		DailyRaceManager.DailyRacesPeriod = seconds;
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x0004D178 File Offset: 0x0004B378
	private void DefaultData()
	{
		this._lastDay = 0;
		this._lastWonJackpotDay = 0;
		this._totalConsecutiveJackpotWon = 0;
		this._dailyRacesStartTime = 0;
		this._consecutiveDays = 0;
		this._racesWonToday = 0;
		this._racesDone.Clear();
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x0004D1D8 File Offset: 0x0004B3D8
	public IEnumerator Save(Id userId, Hashtable data)
	{
		global::UnityEngine.Debug.Log(">>>>> Saving DailyRace data.");
		data["races"] = this._racesDone.ToArray();
		data["lastDay"] = this._lastDay;
		data["racesWonToday"] = this._racesWonToday;
		data["consecDays"] = this._consecutiveDays;
		data["lastWonJackpotDay"] = this._lastWonJackpotDay;
		data["totalConsecJackpotWon"] = this._totalConsecutiveJackpotWon;
		data["startTime"] = this._dailyRacesStartTime;
		yield break;
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x0004D204 File Offset: 0x0004B404
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.DefaultData();
		ArrayList tmpArray = Dot.Array("races", data, new ArrayList());
		foreach (object item in tmpArray)
		{
			this._racesDone.Add(item.ToString());
		}
		this._lastDay = Dot.Integer("lastDay", data, 0);
		this._racesWonToday = Dot.Integer("racesWonToday", data, 0);
		this._consecutiveDays = Dot.Integer("consecDays", data, 0);
		this._lastWonJackpotDay = Dot.Integer("lastWonJackpotDay", data, 0);
		this._totalConsecutiveJackpotWon = Dot.Integer("totalConsecJackpotWon", data, 0);
		this._dailyRacesStartTime = Dot.Integer("startTime", data, 0);
		this.CheckRaces();
		this.CheckConsecutiveDaysProgress();
		yield break;
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x0004D230 File Offset: 0x0004B430
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000AEA RID: 2794 RVA: 0x00009982 File Offset: 0x00007B82
	public string Key
	{
		get
		{
			return "dailyraces";
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00006DAA File Offset: 0x00004FAA
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000B27 RID: 2855
	private const int NUM_DAILY_RACES = 3;

	// Token: 0x04000B28 RID: 2856
	private SafeInt _lastDay = 0;

	// Token: 0x04000B29 RID: 2857
	private SafeInt _lastWonJackpotDay = 0;

	// Token: 0x04000B2A RID: 2858
	private SafeInt _totalConsecutiveJackpotWon = 0;

	// Token: 0x04000B2B RID: 2859
	private SafeInt _dailyRacesStartTime = 0;

	// Token: 0x04000B2C RID: 2860
	private SafeInt _consecutiveDays = 0;

	// Token: 0x04000B2D RID: 2861
	private SafeInt _racesWonToday = 0;

	// Token: 0x04000B2E RID: 2862
	private List<string> _racesDone;

	// Token: 0x04000B2F RID: 2863
	public static int DailyRacesPeriod = 86400;
}
