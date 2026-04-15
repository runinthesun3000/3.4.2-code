using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001C3 RID: 451
public class TournamentManager : SubSystem
{
	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00009428 File Offset: 0x00007628
	// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0000942F File Offset: 0x0000762F
	public static TournamentManager Instance { get; private set; }

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00009440 File Offset: 0x00007640
	// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00009437 File Offset: 0x00007637
	public TournamentManager.TournamentInfo Latest { get; private set; }

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00009451 File Offset: 0x00007651
	// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00009448 File Offset: 0x00007648
	public int PrizeCount { get; private set; }

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00009462 File Offset: 0x00007662
	// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00009459 File Offset: 0x00007659
	public int MessageCount { get; private set; }

	// Token: 0x06000A63 RID: 2659 RVA: 0x0000946A File Offset: 0x0000766A
	public override void Initialize(Config config)
	{
		TournamentManager.Instance = this;
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x0004A7B4 File Offset: 0x000489B4
	public override IEnumerator LoadOfflineData()
	{
		yield break;
	}

	// Token: 0x06000A65 RID: 2661 RVA: 0x0004A7C8 File Offset: 0x000489C8
	public override void Connect()
	{
		if (base.Hub.LoginManager.LoginData != null)
		{
			this.OnFetch(string.Empty, Dot.Object("tournaments", base.Hub.LoginManager.LoginData, null));
			this.PrizeCount = Dot.Integer("prizes", base.Hub.LoginManager.LoginData, this.PrizeCount);
			this.MessageCount = Dot.Integer("messages", base.Hub.LoginManager.LoginData, this.MessageCount);
		}
		else
		{
			this.Fetch(false, null);
		}
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000A66 RID: 2662 RVA: 0x00009472 File Offset: 0x00007672
	public override void Disconnect(bool isLogout)
	{
		this.Latest = null;
		this.lastFetch = 0;
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x0004A870 File Offset: 0x00048A70
	private void OnFetch(string err, object data)
	{
		this.Latest = null;
		if (data != null)
		{
			this.Latest = new TournamentManager.TournamentInfo(data);
			global::EB.Debug.Log("There is a latest tournament: " + this.Latest.name, new object[0]);
			this.PrizeCount = Dot.Integer("prizes", data, this.PrizeCount);
			this.MessageCount = Dot.Integer("messages", data, this.MessageCount);
		}
		this.lastFetch = global::EB.Time.Now;
	}

	// Token: 0x06000A68 RID: 2664 RVA: 0x0004A8F0 File Offset: 0x00048AF0
	public void Fetch(bool force = false, global::EB.Action cb = null)
	{
		if (global::EB.Time.Now - this.lastFetch < 900)
		{
			if (cb != null)
			{
				cb();
			}
			return;
		}
		Request request = base.Hub.ApiEndPoint.Get("/tournaments/latest");
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnFetch(string.Empty, res.result);
			}
			if (cb != null)
			{
				cb();
			}
		});
	}

	// Token: 0x06000A69 RID: 2665 RVA: 0x00009482 File Offset: 0x00007682
	private void OnFetchPrizes(string err, object data)
	{
		if (data != null)
		{
			this.PrizeCount = Dot.Integer("prizes", data, this.PrizeCount);
		}
	}

	// Token: 0x06000A6A RID: 2666 RVA: 0x0004A974 File Offset: 0x00048B74
	public void FetchPrizes(bool force = false, global::EB.Action cb = null)
	{
		Request request = base.Hub.ApiEndPoint.Get("/tournaments/prizecount");
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnFetchPrizes(string.Empty, res.result);
			}
			if (cb != null)
			{
				cb();
			}
		});
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x000094A1 File Offset: 0x000076A1
	public int GetLastFetchTime()
	{
		return this.lastFetch;
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x0004A9CC File Offset: 0x00048BCC
	public override void Async(string message, object payload)
	{
		base.Async(message, payload);
		string text = message.ToLower();
		switch (text)
		{
		case "addsoft":
		{
			int num2 = Dot.Integer("value", payload, 0);
			Profile.Instance.AddSoftCurrency(num2);
			break;
		}
		case "addxp":
		{
			int num3 = Dot.Integer("value", payload, 0);
			Profile.Instance.AddXP(num3);
			break;
		}
		case "fetch":
		{
			int num4 = Dot.Integer("value", payload, 0);
			Coroutines.SetTimeout(new global::EB.Action(this.Fetch), num4);
			break;
		}
		case "prizecount":
			this.PrizeCount = Dot.Integer("value", payload, this.PrizeCount);
			break;
		case "messagecount":
			this.MessageCount = Dot.Integer("value", payload, this.MessageCount);
			break;
		case "xpscore":
		{
			int num5 = Dot.Integer("value", payload, 0);
			ScreenManager.Instance.BroadcastMessage("OnTournamentXPScore", num5, SendMessageOptions.DontRequireReceiver);
			break;
		}
		}
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x0004AB50 File Offset: 0x00048D50
	public void Report(Hashtable scores, Hashtable actionAttributes, Hashtable playerAttributes)
	{
		playerAttributes["level"] = Profile.Instance.Level;
		playerAttributes["name"] = Hub.Instance.LoginManager.LocalUser.Name;
		playerAttributes["tutorial"] = !TutorialManager.Instance.IsTutorialCompleted();
		playerAttributes["totalXp"] = Profile.Instance.XP;
		playerAttributes["totalCoins"] = Profile.Instance.SoftCurrency;
		if (!playerAttributes.ContainsKey("recipe"))
		{
			playerAttributes["recipe"] = Profile.Instance.Recipe.ToHashtable();
		}
		Request request = base.Hub.ApiEndPoint.Post("/tournaments/report");
		request.AddData("scores", scores);
		request.AddData("attributes", actionAttributes);
		request.AddData("player", playerAttributes);
		request.AddData("nonce", Nonce.Generate());
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			ArrayList arrayList = res.result as ArrayList;
			if (arrayList != null && arrayList.Count > 0)
			{
				Hashtable hashtable = arrayList[0] as Hashtable;
				string text = Dot.String("type", hashtable, string.Empty);
				if (text.ToLower().Equals("xp"))
				{
					int num = Dot.Integer("score", hashtable, 0);
					ScreenManager.Instance.BroadcastMessage("OnTournamentXPScore", num, SendMessageOptions.DontRequireReceiver);
				}
			}
		});
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x0004AC8C File Offset: 0x00048E8C
	public void ReportXPFromSpend(int xp, int spentAmount, bool spentHard, string spentOn)
	{
		if (spentOn == "debug")
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		hashtable["xp"] = xp;
		hashtable["coins"] = 0;
		hashtable2["purchase"] = true;
		hashtable2["amount"] = spentAmount;
		hashtable2["hard"] = spentHard;
		hashtable2["bought"] = spentOn;
		this.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x000094A9 File Offset: 0x000076A9
	public bool ShowTestTrack()
	{
		return this.Latest != null && this.Latest.IsActive() && this.Latest.isTestTrackEvent;
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x0004AD28 File Offset: 0x00048F28
	public int GetEPForTestTrack(MapManager.Class tier, int raceIndex)
	{
		raceIndex = Mathf.Max(0, raceIndex);
		raceIndex = Mathf.Min(Tuning.Instance.EventPointsPerTrack.Length - 1, raceIndex);
		int num = Tuning.Instance.EventPointsPerTrack[raceIndex];
		float num2 = Tuning.Instance.EventPointsMultipliers[tier - MapManager.Class.ONE];
		return Mathf.RoundToInt((float)num * num2);
	}

	// Token: 0x06000A71 RID: 2673 RVA: 0x000094D4 File Offset: 0x000076D4
	public int GetTestEventTotalEP()
	{
		return (this.Latest == null) ? 0 : this.Latest.score;
	}

	// Token: 0x04000ADC RID: 2780
	public const int TEST_TRACK_RACES_TOTAL = 6;

	// Token: 0x04000ADD RID: 2781
	private const int kFetchSeconds = 900;

	// Token: 0x04000ADE RID: 2782
	private int lastFetch;

	// Token: 0x020001C4 RID: 452
	public class TournamentInfo
	{
		// Token: 0x06000A73 RID: 2675 RVA: 0x0004AE00 File Offset: 0x00049000
		public TournamentInfo(object data)
		{
			this.id = Dot.String("id", data, string.Empty);
			this.name = Dot.String("name", data, string.Empty);
			this.message = Dot.String("message", data, string.Empty);
			this.starts = Dot.Integer("starts", data, 0);
			this.ends = Dot.Integer("ends", data, 0);
			this.rank = Dot.Integer("rank", data, -1);
			this.ended = Dot.Bool("ended", data, false);
			this.score = Dot.Integer("score", data, 0);
			this.isTestTrackEvent = Dot.Bool("isTestTrackEvent", data, false);
			int num = Dot.Integer("min", data, 0);
			int num2 = Dot.Integer("max", data, 0);
			if (this.ended && num != 0 && num2 != 0)
			{
				this.prize = this.rank >= num && this.rank <= num2;
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x000094F2 File Offset: 0x000076F2
		public bool IsActive()
		{
			return this.ends > global::EB.Time.Now;
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00009501 File Offset: 0x00007701
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x0000950F File Offset: 0x0000770F
		public TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS SeenStatus
		{
			get
			{
				return (TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS)SecurePrefs.GetInt(this.id, 0);
			}
			set
			{
				SecurePrefs.SetInt(this.id, (int)value);
			}
		}

		// Token: 0x04000AE5 RID: 2789
		public string id;

		// Token: 0x04000AE6 RID: 2790
		public string name;

		// Token: 0x04000AE7 RID: 2791
		public string message;

		// Token: 0x04000AE8 RID: 2792
		public int starts;

		// Token: 0x04000AE9 RID: 2793
		public int ends;

		// Token: 0x04000AEA RID: 2794
		public int rank;

		// Token: 0x04000AEB RID: 2795
		public int score;

		// Token: 0x04000AEC RID: 2796
		public bool ended;

		// Token: 0x04000AED RID: 2797
		public bool isTestTrackEvent;

		// Token: 0x04000AEE RID: 2798
		public bool prize;

		// Token: 0x020001C5 RID: 453
		public enum TOURNAMENT_SEEN_STATUS
		{
			// Token: 0x04000AF0 RID: 2800
			NOT_SEEN,
			// Token: 0x04000AF1 RID: 2801
			SEEN_NEW_TOURNAMENT,
			// Token: 0x04000AF2 RID: 2802
			SEEN_RESULTS
		}
	}
}
