using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001F7 RID: 503
public class RaceWarsManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x1700024F RID: 591
	// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0000A66E File Offset: 0x0000886E
	// (set) Token: 0x06000C64 RID: 3172 RVA: 0x0000A675 File Offset: 0x00008875
	public static RaceWarsManager Instance { get; private set; }

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0000A67D File Offset: 0x0000887D
	public bool Reporting
	{
		get
		{
			return this._reporting;
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0000A685 File Offset: 0x00008885
	public bool ErrorReporting
	{
		get
		{
			return this._errorReporting;
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0000A68D File Offset: 0x0000888D
	// (set) Token: 0x06000C68 RID: 3176 RVA: 0x0000A695 File Offset: 0x00008895
	public RaceWarsManager.RaceWarsOpponent CurrentOpponent
	{
		get
		{
			return this._raceWarsOpponent;
		}
		set
		{
			this._raceWarsOpponent = value;
			RaceManager.Instance.AiCarRecipe = this._raceWarsOpponent.carRecord.recipe;
		}
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x000533B0 File Offset: 0x000515B0
	private void Awake()
	{
		RaceWarsManager.Instance = this;
		this._challengeInfo = new RaceWarsManager.ChallengeInfo(Tuning.Instance.RaceWarsOpponentsPerChallenge, Profile.Instance.Recipe.CarClass);
		global::UnityEngine.Debug.Log(this._challengeInfo.carClass);
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x0005340C File Offset: 0x0005160C
	private void Start()
	{
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			this._cachedFoundRecords[car_CLASS] = new List<CarManager.CarRecord>();
		}
		global::UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"Displayed Time = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			"  Challenge class = ",
			this.RWChallengeInfo.carClass
		}));
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x000534C8 File Offset: 0x000516C8
	public void Initialize()
	{
		global::UnityEngine.Debug.Log("Initializing");
		this.RaceWars();
		this.MyRaceWarsInfo();
		this.SetupPlayerAttributes();
		CarManager.Instance.UpdateEliteTuningData();
		if (this.RaceWarsOn && (this._challengeInfo.raceStarted || this._raceWarsPlayerInfo.currentStreak >= Tuning.Instance.RaceWarsStreakCap))
		{
			global::UnityEngine.Debug.Log("raceStarted");
			this.ReportReset();
		}
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x00053548 File Offset: 0x00051748
	public void Refresh()
	{
		this.RefreshRaceWars();
		this.RefreshMyRaceWarsInfo();
		this.SetupPlayerAttributes();
		CarManager.Instance.UpdateEliteTuningData();
		if (this.RaceWarsOn && (this._challengeInfo.raceStarted || this._raceWarsPlayerInfo.currentStreak >= Tuning.Instance.RaceWarsStreakCap))
		{
			global::UnityEngine.Debug.Log("raceStarted");
			this.ReportReset();
		}
	}

	// Token: 0x06000C6D RID: 3181 RVA: 0x000535BC File Offset: 0x000517BC
	private void RaceWars()
	{
		Hashtable hashtable = new Hashtable();
		hashtable = Dot.Object("racewars", this._hub.LoginManager.LoginData, null);
		this.BuildRaceWarsData(hashtable);
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x000535F4 File Offset: 0x000517F4
	private void RefreshRaceWars()
	{
		Request request = this._hub.ApiEndPoint.Get("/racewars/latest");
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this.BuildRaceWarsData(response.hashtable);
			}
		}));
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x0005363C File Offset: 0x0005183C
	private void BuildRaceWarsData(Hashtable racewars)
	{
		if (racewars == null)
		{
			return;
		}
		this._eventId = Dot.String("id", racewars, string.Empty);
		this._eventName = Dot.String("name", racewars, string.Empty);
		this._ended = Dot.Bool("ended", racewars, true);
		this._eventStartTime = Dot.Integer("starts", racewars, 0);
		this._eventEndTime = Dot.Integer("ends", racewars, 0);
		this._streakMStonesInfo = Dot.Array("streak_milestones", racewars, new ArrayList());
		this._pointMStonesInfo = Dot.Array("point_milestones", racewars, new ArrayList());
		RaceWarsManager.CompareMilestones compareMilestones = new RaceWarsManager.CompareMilestones("streak");
		this._streakMStonesInfo.Sort(compareMilestones);
		compareMilestones = new RaceWarsManager.CompareMilestones("point");
		this._pointMStonesInfo.Sort(compareMilestones);
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x0005371C File Offset: 0x0005191C
	private void MyRaceWarsInfo()
	{
		Hashtable hashtable = new Hashtable();
		hashtable = Dot.Object("myRacewarInfo", this._hub.LoginManager.LoginData, null);
		this.BuildMyRaceWarsInfo(hashtable);
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x00053754 File Offset: 0x00051954
	private void RefreshMyRaceWarsInfo()
	{
		Request request = this._hub.ApiEndPoint.Get("/racewars/myInfo");
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this.BuildMyRaceWarsInfo(response.hashtable);
			}
		}));
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x0005379C File Offset: 0x0005199C
	private void BuildMyRaceWarsInfo(Hashtable myRaceWarsInfo)
	{
		if (myRaceWarsInfo == null)
		{
			return;
		}
		int num = Dot.Integer("bestStreak", myRaceWarsInfo, 0);
		int num2 = Dot.Integer("currentStreak", myRaceWarsInfo, 0);
		int num3 = Dot.Integer("score", myRaceWarsInfo, 0);
		int num4 = Dot.Integer("rank", myRaceWarsInfo, 0);
		Hashtable hashtable = Dot.Object("nextpm", myRaceWarsInfo, new Hashtable());
		int num5 = Dot.Integer("point", hashtable, 0);
		ArrayList arrayList = Dot.Array("items", hashtable, new ArrayList());
		List<RaceWarsManager.MileStoneReward> list = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj in arrayList)
		{
			string text = Dot.String("n", obj, string.Empty);
			int num6 = Dot.Integer("q", obj, 0);
			int num7 = Dot.Integer("t", obj, 0);
			global::EB.Debug.Log(string.Concat(new object[] { "Point reward ", text, " x ", num6, "; Type = ", num7 }), new object[0]);
			list.Add(new RaceWarsManager.MileStoneReward(text, num6, num7));
		}
		Hashtable hashtable2 = Dot.Object("nextsm", myRaceWarsInfo, new Hashtable());
		int num8 = Dot.Integer("streak", hashtable2, 0);
		ArrayList arrayList2 = Dot.Array("items", hashtable2, new ArrayList());
		List<RaceWarsManager.MileStoneReward> list2 = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj2 in arrayList2)
		{
			string text2 = Dot.String("n", obj2, string.Empty);
			int num9 = Dot.Integer("q", obj2, 0);
			int num10 = Dot.Integer("t", obj2, 0);
			global::EB.Debug.Log(string.Concat(new object[] { "Streak reward ", text2, " x ", num9, "; Type = ", num10 }), new object[0]);
			list2.Add(new RaceWarsManager.MileStoneReward(text2, num9, num10));
		}
		this._raceWarsPlayerInfo = new RaceWarsManager.RaceWarsPlayerInfo(num, num2, num3, num5, num8, list, list2, num4);
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x00053A20 File Offset: 0x00051C20
	private void SetupPlayerAttributes()
	{
		this._playerAttributes = new Hashtable();
		this._playerAttributes["level"] = Profile.Instance.Level;
		this._playerAttributes["name"] = Hub.Instance.LoginManager.LocalUser.Name;
		this._playerAttributes["tutorial"] = !TutorialManager.Instance.IsTutorialCompleted();
		this._playerAttributes["totalXp"] = Profile.Instance.XP;
		this._playerAttributes["totalCoins"] = Profile.Instance.SoftCurrency;
		this._playerAttributes["carTID"] = Profile.Instance.Recipe.TournamentID;
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00053AFC File Offset: 0x00051CFC
	public void ReportResult(bool won)
	{
		this.SetupPlayerAttributes();
		this._reporting = true;
		this._errorReporting = false;
		this._challengeInfo.eventPointReward = ((!won) ? 0 : this._challengeInfo.eventPointReward);
		if (!this._playerAttributes.ContainsKey("recipe"))
		{
			this._playerAttributes["recipe"] = Profile.Instance.Recipe.ToHashtable();
		}
		Request request = this._hub.ApiEndPoint.Post("/racewars/report");
		request.AddData("api", RaceWarsManager.ApiVersion);
		request.AddData("id", this._eventId);
		request.AddData("win", won);
		request.AddData("player", this._playerAttributes);
		request.AddData("opponent", this.CurrentOpponent.OpponentAttributes);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				this._raceWarsPlayerInfo.eventPoints = Dot.Integer("s", hashtable, 0);
				this._raceWarsPlayerInfo.rank = Dot.Integer("r", hashtable, 0);
				this.UpdateMileStones();
				global::UnityEngine.Debug.Log("My next streak mStone is " + this._raceWarsPlayerInfo.nextStkMStone);
				global::UnityEngine.Debug.Log("My Streak is " + this._raceWarsPlayerInfo.currentStreak);
				global::UnityEngine.Debug.Log("My rank is " + this._raceWarsPlayerInfo.rank);
				global::UnityEngine.Debug.Log("I have " + this._raceWarsPlayerInfo.eventPoints + " points");
				global::UnityEngine.Debug.Log("My next point mStone is " + this._raceWarsPlayerInfo.nextPtsMStone);
				if (won)
				{
					this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
					global::UnityEngine.Debug.Log("Got a server response - ReportWin " + response.sucessful);
					if (this._raceWarsPlayerInfo.currentStreak % 3 == 0)
					{
						this.RWChallengeInfo.ResetChallenge();
					}
					else
					{
						this.RWChallengeInfo.SetRaceCompleted();
					}
				}
				else
				{
					this.RWChallengeInfo.ResetChallenge();
					this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.LOST;
					global::UnityEngine.Debug.Log("Got a server response - ReportLoss " + response.sucessful);
				}
				this.UpdateMileStones();
				this.Save();
			}
			else
			{
				this._errorReporting = true;
				global::UnityEngine.Debug.Log("Error No response on Reporting Race Wars result");
			}
			this._reporting = false;
		}));
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x00053C3C File Offset: 0x00051E3C
	public void ReportTimeOut()
	{
		this.SetupPlayerAttributes();
		Request request = this._hub.ApiEndPoint.Post("/racewars/timeout");
		request.AddData("id", this._eventId);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				global::UnityEngine.Debug.Log(Dot.Integer("streak", hashtable, 0));
				this.UpdateMileStones();
				this.RWChallengeInfo.ResetChallenge();
				this.Save();
			}
			else
			{
				global::UnityEngine.Debug.Log("Error No response on Reporting Race Wars timeout");
			}
		}));
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x00053CAC File Offset: 0x00051EAC
	public void ReportReset()
	{
		this.SetupPlayerAttributes();
		Request request = this._hub.ApiEndPoint.Post("/racewars/reset");
		request.AddData("id", this._eventId);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				global::UnityEngine.Debug.Log(Dot.Integer("streak", hashtable, 0));
				this.UpdateMileStones();
				this.RWChallengeInfo.ResetChallenge();
				this.Save();
			}
			else
			{
				global::UnityEngine.Debug.Log("Error No response on Reporting Race Wars reset");
			}
		}));
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0000A6B8 File Offset: 0x000088B8
	public string EventID
	{
		get
		{
			return this._eventId;
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06000C78 RID: 3192 RVA: 0x0000A6C0 File Offset: 0x000088C0
	public string RaceWarsEventName
	{
		get
		{
			return this._eventName;
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0000A6C8 File Offset: 0x000088C8
	public bool RaceWarsOn
	{
		get
		{
			this._ended = global::EB.Time.Now > this._eventEndTime;
			return !this._ended;
		}
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x06000C7A RID: 3194 RVA: 0x0000A6F5 File Offset: 0x000088F5
	public int RaceWarsEventStartTime
	{
		get
		{
			return this._eventStartTime;
		}
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0000A702 File Offset: 0x00008902
	public int RaceWarsEventEndTime
	{
		get
		{
			return this._eventEndTime;
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06000C7C RID: 3196 RVA: 0x0000A70F File Offset: 0x0000890F
	public RaceWarsManager.RaceWarsPlayerInfo PlayerInfo
	{
		get
		{
			return this._raceWarsPlayerInfo;
		}
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x00053D1C File Offset: 0x00051F1C
	public bool ShouldDisplayInfoTab()
	{
		return RaceWarsManager.Instance.RaceWarsOn && Tuning.Instance.RaceWarsToggle && TutorialManager.Instance.IsTutorialCompleted() && Profile.Instance.IsRaceWon("e_story_06");
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x00053D68 File Offset: 0x00051F68
	private void UpdateMileStones()
	{
		if (!this.RaceWarsOn)
		{
			return;
		}
		this._raceWarsPlayerInfo.nextPtsMStone = this.GetNextMileStone(RaceWarsManager.REWARD_TYPE.POINT);
		this._raceWarsPlayerInfo.nextStkMStone = this.GetNextMileStone(RaceWarsManager.REWARD_TYPE.STREAK);
		this._raceWarsPlayerInfo.nextStkRewards = this.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.STREAK, this.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.STREAK));
		this._raceWarsPlayerInfo.nextPtsRewards = this.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.POINT, this.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.POINT));
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x00053DE4 File Offset: 0x00051FE4
	public int GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE rewardType)
	{
		int num = 0;
		string text = string.Empty;
		ArrayList arrayList = new ArrayList();
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
			num = this._raceWarsPlayerInfo.nextStkMStone;
			text = "streak";
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
			num = this._raceWarsPlayerInfo.nextPtsMStone;
			text = "point";
		}
		int i = 0;
		if (arrayList != null && arrayList.Count > 0)
		{
			while (i < arrayList.Count)
			{
				Hashtable hashtable = (Hashtable)arrayList[i];
				global::UnityEngine.Debug.Log("EB.Dot.Integer(key, milestone, 0)  is " + Dot.Integer(text, hashtable, 0));
				if (Dot.Integer(text, hashtable, 0) == num)
				{
					global::UnityEngine.Debug.Log("Found My Index");
					return i;
				}
				i++;
			}
			return arrayList.Count - 1;
		}
		return -1;
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x00053ECC File Offset: 0x000520CC
	public int GetNextMileStone(RaceWarsManager.REWARD_TYPE rewardType)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		string text = string.Empty;
		if (rewardType != RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
			{
				text = "point";
				arrayList = this._pointMStonesInfo;
				num = this._raceWarsPlayerInfo.eventPoints;
			}
		}
		else
		{
			num = this._raceWarsPlayerInfo.currentStreak;
			arrayList = this._streakMStonesInfo;
			text = "streak";
		}
		if (arrayList != null && arrayList.Count > 0)
		{
			foreach (object obj in arrayList)
			{
				Hashtable hashtable = (Hashtable)obj;
				global::UnityEngine.Debug.Log("EB.Dot.Integer(key, milestone, 0)  is " + Dot.Integer(text, hashtable, 0));
				if (Dot.Integer(text, hashtable, 0) > num)
				{
					return Dot.Integer(text, hashtable, 0);
				}
			}
			return Dot.Integer(text, arrayList[arrayList.Count - 1], 0);
		}
		return -1;
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x00054000 File Offset: 0x00052200
	public int GetMileStoneAtIndex(RaceWarsManager.REWARD_TYPE rewardType, int index)
	{
		ArrayList arrayList = new ArrayList();
		string text = string.Empty;
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
			text = "streak";
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
			text = "point";
		}
		if (arrayList == null || arrayList.Count == 0)
		{
			return 0;
		}
		if (index < 0)
		{
			index = 0;
		}
		else if (index >= arrayList.Count)
		{
			index = arrayList.Count - 1;
		}
		Hashtable hashtable = (Hashtable)arrayList[index];
		return Dot.Integer(text, hashtable, 0);
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x00054094 File Offset: 0x00052294
	public List<RaceWarsManager.MileStoneReward> GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE rewardType, int index)
	{
		ArrayList arrayList = new ArrayList();
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
		}
		if (arrayList == null || arrayList.Count == 0)
		{
			return null;
		}
		if (index < 0)
		{
			index = 0;
		}
		else if (index >= arrayList.Count)
		{
			index = arrayList.Count - 1;
		}
		ArrayList arrayList2 = Dot.Array("items", arrayList[index], new ArrayList());
		if (arrayList2.Count == 0)
		{
			arrayList2 = Dot.Array("items", arrayList[0], new ArrayList());
		}
		List<RaceWarsManager.MileStoneReward> list = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj in arrayList2)
		{
			string text = Dot.String("n", obj, string.Empty);
			int num = Dot.Integer("q", obj, 0);
			int num2 = Dot.Integer("t", obj, 0);
			global::UnityEngine.Debug.Log(string.Concat(new object[]
			{
				rewardType.ToString(),
				" reward ",
				text,
				" x ",
				num,
				"; Type = ",
				num2
			}));
			list.Add(new RaceWarsManager.MileStoneReward(text, num, num2));
		}
		return list;
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0000A717 File Offset: 0x00008917
	public ArrayList StreakMilestones
	{
		get
		{
			return this._streakMStonesInfo;
		}
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0000A71F File Offset: 0x0000891F
	public ArrayList PointMilestones
	{
		get
		{
			return this._pointMStonesInfo;
		}
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0000A727 File Offset: 0x00008927
	public RaceWarsManager.ChallengeInfo RWChallengeInfo
	{
		get
		{
			return this._challengeInfo;
		}
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0000A72F File Offset: 0x0000892F
	// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0000A737 File Offset: 0x00008937
	public RaceWarsManager.RACEWARS_CHALLENGE_STATE RaceWarsChallengeState
	{
		get
		{
			return this._raceWarsChallengeState;
		}
		set
		{
			this._raceWarsChallengeState = value;
		}
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x0000A740 File Offset: 0x00008940
	public void ResetRaceState()
	{
		this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x0000A740 File Offset: 0x00008940
	public void ResetAll()
	{
		this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x0005421C File Offset: 0x0005241C
	public Coroutine FindOpponents(RaceWarsManager.ChallengeInfo challengeInfo, global::EB.Action<List<CarManager.CarRecord>> callback)
	{
		this._opponentRecords = new List<CarManager.CarRecord>();
		if (this._opponentRecords.Count >= challengeInfo.numberOfOpponents)
		{
			global::UnityEngine.Debug.Log("Found " + challengeInfo.numberOfOpponents + " records from a chached record list.");
			callback(this._opponentRecords);
			return null;
		}
		this._findCarsCallback = callback;
		return CarManager.Instance.FindOpponents(challengeInfo, Tuning.Instance.OnlineRaceQMileTotalMatch, new Action<RaceWarsManager.ChallengeInfo, List<CarManager.CarRecord>, List<User>>(this.OnMultipleOpponentsFromServer));
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x000542A0 File Offset: 0x000524A0
	private void OnMultipleOpponentsFromServer(RaceWarsManager.ChallengeInfo challengeInfo, List<CarManager.CarRecord> records, List<User> users)
	{
		global::UnityEngine.Debug.Log("Total qMileTime Matches found: " + records.Count);
		if (this._cachedFoundRecords[challengeInfo.carClass].Count > 15)
		{
			this._cachedFoundRecords[challengeInfo.carClass].Clear();
		}
		foreach (CarManager.CarRecord carRecord in records)
		{
			if (carRecord.recipe.ValidateRecipe())
			{
				User user = Hub.Instance.UserManager.GetUser(carRecord.ToHashtable() as Hashtable);
				if (user != null && user.HasName)
				{
					global::UnityEngine.Debug.LogWarning(string.Concat(new object[]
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
					this._cachedFoundRecords[challengeInfo.carClass].Add(carRecord);
				}
			}
		}
		if (this._opponentRecords.Count >= challengeInfo.numberOfOpponents)
		{
			this._findCarsCallback(this._opponentRecords);
		}
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x00054418 File Offset: 0x00052618
	public void SetNextRacewarsTrack()
	{
		MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass);
		List<string> raceIds = RaceDB.GetRaceIds(raceClassFromCarClass, RaceDB.RACE_MODE.RACE_WARS, this.CurrentOpponent.raceType);
		Profile.Instance.CurrentRaceId = raceIds[0];
		Profile.Instance.CurrentMapId = MapManager.GetMapId(raceClassFromCarClass, RaceDB.RACE_MODE.RACE_WARS, RaceDB.RACE_TYPE.DRAG);
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x00054470 File Offset: 0x00052670
	public IEnumerator PrepareRaceWarsChallenge()
	{
		this.RWChallengeInfo.carClass = Profile.Instance.Recipe.CarClass;
		this.FindOpponents(this._challengeInfo, delegate(List<CarManager.CarRecord> records)
		{
			if (records.Count < this._challengeInfo.numberOfOpponents)
			{
				global::UnityEngine.Debug.LogError("Couldn't find any opponents");
			}
		});
		yield return null;
		yield break;
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0005448C File Offset: 0x0005268C
	public IEnumerator TakeOpponentsScreenshots(List<CarManager.CarRecord> opponentsList)
	{
		ScreenManager.Instance.DisplayLoadingScreen(true, "Loading_Cars");
		GameObject playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		GameObject playerCar = playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator carCreator = playerCar.GetComponent<CarCreator>();
		string fileName = string.Empty;
		CarManager.Instance.SanitizeRecipes();
		yield return new WaitForEndOfFrame();
		CarManager.CarRecord activeCar = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		for (int i = 0; i < opponentsList.Count; i++)
		{
			playerCar.SetActive(false);
			GameObject tempCar = new GameObject();
			global::UnityEngine.Object car = Assets.Load(CarDB.GetPrefabPath(opponentsList[i].recipe.Name));
			tempCar = global::UnityEngine.Object.Instantiate(car, playerCarLocator.transform.position, playerCarLocator.transform.rotation) as GameObject;
			tempCar.transform.parent = playerCarLocator.transform;
			carCreator.BuildVisualUpgrade(opponentsList[i].recipe, tempCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
			yield return new WaitForEndOfFrame();
			Profile.Instance.PrepareCarForScreenShot(tempCar);
			fileName = string.Concat(new string[]
			{
				"CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				opponentsList[i].carId,
				"_",
				opponentsList[i].recipe.GetVisualUpgradeString(),
				".jpg"
			});
			yield return base.StartCoroutine(Profile.Instance.TakeScreenShot(fileName));
			global::UnityEngine.Object.Destroy(tempCar);
			if (i == opponentsList.Count - 1)
			{
				playerCar.SetActive(true);
				carCreator.BuildVisualUpgrade(activeCar.recipe, playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
				yield return new WaitForEndOfFrame();
			}
			ScreenManager.Instance.DisplayLoadingScreen(false, "Loading_Cars");
		}
		yield return null;
		yield break;
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x000544B8 File Offset: 0x000526B8
	public bool EvaluatePinkSlipConditions()
	{
		if (UnlocksManager.Instance.IsUnlocked("a_boss_pink_slip_02"))
		{
			return false;
		}
		if (Profile.Instance.IsRaceWon("b_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("a_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.FIVE) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.FIVE)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("c_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("b_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.FOUR) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.FOUR)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("d_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("c_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.THREE) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.THREE)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("e_story_09") && !UnlocksManager.Instance.IsUnlocked("d_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.TWO) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.TWO)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x0005463C File Offset: 0x0005283C
	private bool EvalutePinkSlipTutorialConditions()
	{
		if (UnlocksManager.Instance.IsUnlocked("tutorial_pinkslip"))
		{
			return false;
		}
		switch (Profile.Instance.Recipe.CarClass)
		{
		case CarClass.CAR_CLASS.TWO:
			if (Profile.Instance.IsRacePlayed("d_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("d_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.TWO))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.THREE:
			if (Profile.Instance.IsRacePlayed("c_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("c_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.THREE))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.FOUR:
			if (Profile.Instance.IsRacePlayed("b_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("b_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FOUR))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.FIVE:
			if (!Profile.Instance.IsRaceWon("a_story_09"))
			{
				if (Profile.Instance.IsRacePlayed("a_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("a_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FIVE))
				{
					return true;
				}
			}
			else if (Profile.Instance.IsRacePlayed("a_boss_pink_slip_02") && !Profile.Instance.IsRaceWon("a_boss_pink_slip_02") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FIVE))
			{
				return true;
			}
			break;
		}
		return false;
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x00009798 File Offset: 0x00007998
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x000547DC File Offset: 0x000529DC
	public IEnumerator Save(Id userId, Hashtable data)
	{
		global::UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"UserID = ",
			userId,
			" timeDisplayed = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			" class = ",
			this.RWChallengeInfo.carClass,
			" shouldDisplay = ",
			this.RWChallengeInfo.shouldDisplayChallenge,
			" race started = ",
			this.RWChallengeInfo.raceStarted,
			" races completed = ",
			this.RWChallengeInfo.racesCompleted
		}));
		data["timeDisplayed"] = this.RWChallengeInfo.challengeDisplayedTime;
		data["class"] = (int)this.RWChallengeInfo.carClass;
		data["shouldDisplay"] = this.RWChallengeInfo.shouldDisplayChallenge;
		data["raceStarted"] = this.RWChallengeInfo.raceStarted;
		data["racesCompleted"] = this.RWChallengeInfo.racesCompleted;
		yield break;
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x00054814 File Offset: 0x00052A14
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.RWChallengeInfo.ResetChallenge();
		this.RWChallengeInfo.challengeDisplayedTime = Dot.Integer("timeDisplayed", data, 0);
		this.RWChallengeInfo.carClass = (CarClass.CAR_CLASS)Dot.Integer("class", data, 0);
		this.RWChallengeInfo.shouldDisplayChallenge = Dot.Bool("shouldDisplay", data, false);
		this.RWChallengeInfo.raceStarted = Dot.Bool("raceStarted", data, false);
		this.RWChallengeInfo.racesCompleted = Dot.Integer("racesComplete", data, 0);
		global::UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"UserID = ",
			userId,
			" timeDisplayed = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			" class = ",
			this.RWChallengeInfo.carClass,
			" shouldDisplay = ",
			this.RWChallengeInfo.shouldDisplayChallenge,
			" race started = ",
			this.RWChallengeInfo.raceStarted,
			" races completed = ",
			this.RWChallengeInfo.racesCompleted
		}));
		yield break;
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0000A749 File Offset: 0x00008949
	public string Key
	{
		get
		{
			return "racewars";
		}
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x0005484C File Offset: 0x00052A4C
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00006DAA File Offset: 0x00004FAA
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000C1E RID: 3102
	private const int MAX_CACHED_RECORDS_PER_TIER = 15;

	// Token: 0x04000C1F RID: 3103
	public static int ApiVersion = 2;

	// Token: 0x04000C20 RID: 3104
	private Hub _hub = Hub.Instance;

	// Token: 0x04000C21 RID: 3105
	private RaceWarsManager.RACEWARS_CHALLENGE_STATE _raceWarsChallengeState;

	// Token: 0x04000C22 RID: 3106
	private SafeInt _eventEndTime = 0;

	// Token: 0x04000C23 RID: 3107
	private SafeInt _eventStartTime = 0;

	// Token: 0x04000C24 RID: 3108
	private SafeBool _ended = true;

	// Token: 0x04000C25 RID: 3109
	private string _eventName = string.Empty;

	// Token: 0x04000C26 RID: 3110
	private string _eventId = string.Empty;

	// Token: 0x04000C27 RID: 3111
	private ArrayList _streakMStonesInfo;

	// Token: 0x04000C28 RID: 3112
	private ArrayList _pointMStonesInfo;

	// Token: 0x04000C29 RID: 3113
	private bool _reporting;

	// Token: 0x04000C2A RID: 3114
	private bool _errorReporting;

	// Token: 0x04000C2B RID: 3115
	private RaceWarsManager.RaceWarsPlayerInfo _raceWarsPlayerInfo;

	// Token: 0x04000C2C RID: 3116
	private Hashtable _playerAttributes;

	// Token: 0x04000C2D RID: 3117
	private RaceWarsManager.RaceWarsOpponent _raceWarsOpponent;

	// Token: 0x04000C2E RID: 3118
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04000C2F RID: 3119
	private string _nextRace;

	// Token: 0x04000C30 RID: 3120
	private Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>> _cachedFoundRecords = new Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>>();

	// Token: 0x04000C31 RID: 3121
	private List<CarManager.CarRecord> _opponentRecords = new List<CarManager.CarRecord>();

	// Token: 0x04000C32 RID: 3122
	private global::EB.Action<List<CarManager.CarRecord>> _findCarsCallback;

	// Token: 0x020001F8 RID: 504
	public enum RACEWARS_CHALLENGE_STATE
	{
		// Token: 0x04000C35 RID: 3125
		LOST,
		// Token: 0x04000C36 RID: 3126
		WON
	}

	// Token: 0x020001F9 RID: 505
	public struct RaceWarsPlayerInfo
	{
		// Token: 0x06000C9B RID: 3227 RVA: 0x00054950 File Offset: 0x00052B50
		public RaceWarsPlayerInfo(int streakBest, int streak, int eventPts, int nextPtsM, int nextStkM, List<RaceWarsManager.MileStoneReward> pointRewards, List<RaceWarsManager.MileStoneReward> streakRewards, int playerRank)
		{
			this.bestStreak = streakBest;
			this.currentStreak = streak;
			this.eventPoints = eventPts;
			this.nextPtsMStone = nextPtsM;
			this.nextStkMStone = nextStkM;
			this.nextPtsRewards = pointRewards;
			this.nextStkRewards = streakRewards;
			this.rank = playerRank;
		}

		// Token: 0x04000C37 RID: 3127
		public SafeInt bestStreak;

		// Token: 0x04000C38 RID: 3128
		public SafeInt currentStreak;

		// Token: 0x04000C39 RID: 3129
		public SafeInt eventPoints;

		// Token: 0x04000C3A RID: 3130
		public SafeInt nextPtsMStone;

		// Token: 0x04000C3B RID: 3131
		public SafeInt nextStkMStone;

		// Token: 0x04000C3C RID: 3132
		public List<RaceWarsManager.MileStoneReward> nextPtsRewards;

		// Token: 0x04000C3D RID: 3133
		public List<RaceWarsManager.MileStoneReward> nextStkRewards;

		// Token: 0x04000C3E RID: 3134
		public SafeInt rank;
	}

	// Token: 0x020001FA RID: 506
	public class RaceWarsOpponent
	{
		// Token: 0x06000C9C RID: 3228 RVA: 0x000549B8 File Offset: 0x00052BB8
		public RaceWarsOpponent(Hashtable attributes)
		{
			this.OpponentAttributes = attributes;
			this.carRecord = new CarManager.CarRecord(attributes);
			this.opponentName = this.carRecord.recipe.Name;
			this.opponentPI = CarStatsDisplayHelper.Instance.GetPIFromRecipe(this.carRecord.recipe);
			this.eventPointScore = Dot.Integer("targetScore", attributes, 0);
			this.doubleNOS = Dot.Bool("dblNos", attributes, false);
			this.raceType = ((!(Dot.String("type", attributes, string.Empty) == "drag")) ? RaceDB.RACE_TYPE.DRIFT_LAP : RaceDB.RACE_TYPE.DRAG);
			switch (Dot.Integer("diff", attributes, 0))
			{
			case 0:
				this.opponentDiff = UserSettings.DIFFICULTY.EASY;
				break;
			case 1:
				this.opponentDiff = UserSettings.DIFFICULTY.MEDIUM;
				break;
			case 2:
				this.opponentDiff = UserSettings.DIFFICULTY.HARD;
				break;
			default:
				this.opponentDiff = UserSettings.DIFFICULTY.MEDIUM;
				break;
			}
			this.adjustedPI = CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(this.carRecord.recipe, this.opponentDiff);
		}

		// Token: 0x04000C3F RID: 3135
		public CarManager.CarRecord carRecord;

		// Token: 0x04000C40 RID: 3136
		public string opponentName;

		// Token: 0x04000C41 RID: 3137
		public int opponentPI;

		// Token: 0x04000C42 RID: 3138
		public int adjustedPI;

		// Token: 0x04000C43 RID: 3139
		public bool doubleNOS;

		// Token: 0x04000C44 RID: 3140
		public RaceDB.RACE_TYPE raceType;

		// Token: 0x04000C45 RID: 3141
		public UserSettings.DIFFICULTY opponentDiff;

		// Token: 0x04000C46 RID: 3142
		public Hashtable OpponentAttributes;

		// Token: 0x04000C47 RID: 3143
		public int eventPointScore;
	}

	// Token: 0x020001FB RID: 507
	public class CompareMilestones : IComparer
	{
		// Token: 0x06000C9D RID: 3229 RVA: 0x0000A782 File Offset: 0x00008982
		public CompareMilestones(string key)
		{
			this.key = key;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00054AD8 File Offset: 0x00052CD8
		public int Compare(object x, object y)
		{
			return Dot.Integer(this.key, x, 0).CompareTo(Dot.Integer(this.key, y, 0));
		}

		// Token: 0x04000C48 RID: 3144
		private string key;
	}

	// Token: 0x020001FC RID: 508
	public enum REWARD_TYPE
	{
		// Token: 0x04000C4A RID: 3146
		STREAK,
		// Token: 0x04000C4B RID: 3147
		POINT
	}

	// Token: 0x020001FD RID: 509
	public class MileStoneReward
	{
		// Token: 0x06000C9F RID: 3231 RVA: 0x0000A791 File Offset: 0x00008991
		public MileStoneReward(string rwName, int rwQuantity, int rwType)
		{
			this.name = rwName;
			this.quantity = rwQuantity;
			this.type = rwType;
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0000A7AE File Offset: 0x000089AE
		// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x0000A7B6 File Offset: 0x000089B6
		public string name { get; private set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x0000A7BF File Offset: 0x000089BF
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x0000A7C7 File Offset: 0x000089C7
		public int quantity { get; private set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0000A7D0 File Offset: 0x000089D0
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x0000A7D8 File Offset: 0x000089D8
		public int type { get; private set; }

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00054B08 File Offset: 0x00052D08
		public string GetString()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["name"] = this.name;
			hashtable["quantity"] = this.quantity;
			hashtable["type"] = this.type;
			return JSON.Stringify(hashtable);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00054B60 File Offset: 0x00052D60
		public string GetRewardIconName()
		{
			switch (this.type)
			{
			case 0:
				return "coin_icon";
			case 1:
				return "fast_buck_big";
			case 2:
				return "ui_gacha/Gacha_Icons_Perf";
			case 3:
				return "ui_gacha/Gacha_Icons_Visual";
			case 4:
				return "Token_Icon";
			case 7:
				return "pvp_energy";
			case 8:
				return "pvp_refill";
			}
			string name = this.name;
			switch (name)
			{
			case "bronze":
				return "ui_gacha/free_gagha_spin_black";
			case "silver":
				return "ui_gacha/free_gagha_spin_bronze";
			case "gold":
				return "ui_gacha/free_gagha_spin_silver";
			case "platinum":
				return "ui_gacha/free_gagha_spin_gold";
			}
			return "ui_gacha/free_gagha_spin_black";
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00054C70 File Offset: 0x00052E70
		public Vector3 GetImgScale()
		{
			switch (this.type)
			{
			case 0:
				return new Vector3(32f, 32f, 1f);
			case 1:
				return new Vector3(32f, 32f, 1f);
			case 2:
				return new Vector3(64f, 64f, 1f);
			case 3:
				return new Vector3(64f, 64f, 1f);
			case 4:
				return new Vector3(32f, 32f, 1f);
			case 7:
				return new Vector3(32f, 32f, 1f);
			case 8:
				return new Vector3(32f, 32f, 1f);
			case 9:
				return new Vector3(48f, 48f, 1f);
			}
			return new Vector3(32f, 32f, 1f);
		}
	}

	// Token: 0x020001FE RID: 510
	public class ChallengeInfo
	{
		// Token: 0x06000CA9 RID: 3241 RVA: 0x00054D74 File Offset: 0x00052F74
		public ChallengeInfo(int nOpponents, CarClass.CAR_CLASS cClass)
		{
			this.racesBeforeChallenge = 0;
			this.challengeDisplayedTime = 0;
			this.shouldDisplayChallenge = false;
			this.raceStarted = false;
			this.racesCompleted = 0;
			this.numberOfOpponents = nOpponents;
			this.currOpponents = new List<RaceWarsManager.RaceWarsOpponent>();
			this.carClass = cClass;
			this.minQMileTime = 8f;
			this.maxQMileTime = 20f;
			this.minEBrake = -1f;
			this.maxEBrake = -1f;
			this.eventPointReward = 0;
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00054DF8 File Offset: 0x00052FF8
		public void SetShouldDisplayChallenge()
		{
			if (RaceWarsManager.Instance.EvaluatePinkSlipConditions() || RaceWarsManager.Instance.EvalutePinkSlipTutorialConditions())
			{
				this.shouldDisplayChallenge = false;
				return;
			}
			if (!RaceWarsManager.Instance.RaceWarsOn)
			{
				this.shouldDisplayChallenge = false;
				return;
			}
			if (!Profile.Instance.IsRaceWon("e_story_06"))
			{
				this.shouldDisplayChallenge = false;
				return;
			}
			if (this.challengeDisplayedTime == 0 || !this.shouldDisplayChallenge)
			{
				if (this.racesBeforeChallenge >= Tuning.Instance.RaceWarsChallengeProbablities.Length)
				{
					this.shouldDisplayChallenge = true;
					this.carClass = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash).recipe.CarClass;
					return;
				}
				int num = Tuning.Instance.RaceWarsChallengeProbablities[this.racesBeforeChallenge];
				if ((float)num >= global::UnityEngine.Random.Range(0f, 100f))
				{
					CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
					if (car != null)
					{
						this.carClass = car.recipe.CarClass;
						this.shouldDisplayChallenge = true;
					}
					else
					{
						this.shouldDisplayChallenge = false;
					}
					return;
				}
			}
			this.shouldDisplayChallenge = false;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00054F3C File Offset: 0x0005313C
		public void SetChallengeDisplayedTimeNow()
		{
			this.challengeDisplayedTime = global::EB.Time.Now;
			RaceWarsManager.Instance.Save();
			global::UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"Displayed Time = ",
				RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime,
				"  Challenge class = ",
				RaceWarsManager.Instance.RWChallengeInfo.carClass
			}));
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00054FB0 File Offset: 0x000531B0
		public int GetChallengeTimeRemaining()
		{
			if (this.challengeDisplayedTime != 0)
			{
				int num = this.challengeDisplayedTime + Tuning.Instance.RaceWarsChallengeTime - global::EB.Time.Now;
				return (num <= 0) ? (-1) : num;
			}
			return Tuning.Instance.RaceWarsChallengeTime;
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00054FFC File Offset: 0x000531FC
		public void SetRaceCompleted()
		{
			global::UnityEngine.Debug.Log("RaceCompleted");
			this.carClass = Profile.Instance.Recipe.CarClass;
			this.racesBeforeChallenge = 0;
			this.shouldDisplayChallenge = true;
			this.raceStarted = false;
			this.racesCompleted++;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0005504C File Offset: 0x0005324C
		public void SetRaceStarted()
		{
			global::UnityEngine.Debug.Log("RaceStarted");
			this.carClass = Profile.Instance.Recipe.CarClass;
			this.racesBeforeChallenge = 0;
			this.shouldDisplayChallenge = true;
			this.raceStarted = true;
			RaceWarsManager.Instance.Save();
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00055098 File Offset: 0x00053298
		public void ResetChallenge()
		{
			global::UnityEngine.Debug.Log("Reset");
			this.carClass = Profile.Instance.Recipe.CarClass;
			this.racesBeforeChallenge = 0;
			this.challengeDisplayedTime = 0;
			this.shouldDisplayChallenge = false;
			this.raceStarted = false;
			this.racesCompleted = 0;
			RaceWarsTimeExpiredPopupUI._timeoutOpen = false;
		}

		// Token: 0x04000C50 RID: 3152
		public int racesBeforeChallenge;

		// Token: 0x04000C51 RID: 3153
		public int challengeDisplayedTime;

		// Token: 0x04000C52 RID: 3154
		public bool shouldDisplayChallenge;

		// Token: 0x04000C53 RID: 3155
		public bool raceStarted;

		// Token: 0x04000C54 RID: 3156
		public int racesCompleted;

		// Token: 0x04000C55 RID: 3157
		public int numberOfOpponents;

		// Token: 0x04000C56 RID: 3158
		public List<RaceWarsManager.RaceWarsOpponent> currOpponents;

		// Token: 0x04000C57 RID: 3159
		public CarClass.CAR_CLASS carClass;

		// Token: 0x04000C58 RID: 3160
		public float minQMileTime;

		// Token: 0x04000C59 RID: 3161
		public float maxQMileTime;

		// Token: 0x04000C5A RID: 3162
		public float minEBrake;

		// Token: 0x04000C5B RID: 3163
		public float maxEBrake;

		// Token: 0x04000C5C RID: 3164
		public int eventPointReward;
	}
}
