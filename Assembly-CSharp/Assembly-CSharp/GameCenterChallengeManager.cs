using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x020001D3 RID: 467
public class GameCenterChallengeManager : MonoBehaviour
{
	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06000AFF RID: 2815 RVA: 0x000099D6 File Offset: 0x00007BD6
	// (set) Token: 0x06000B00 RID: 2816 RVA: 0x000099DD File Offset: 0x00007BDD
	public static GameCenterChallengeManager Instance { get; private set; }

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000B01 RID: 2817 RVA: 0x000099E5 File Offset: 0x00007BE5
	public List<GameCenterChallengeManager.Challenge> ActiveChallengeData
	{
		get
		{
			return this.activeChallengeData;
		}
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x000099ED File Offset: 0x00007BED
	public void Awake()
	{
		GameCenterChallengeManager.Instance = this;
		this.friendProfilesForChallenge = new Dictionary<string, List<IUserProfile>>();
		this.scoresToChallenge = new Dictionary<string, int>();
		this.activeChallengeData = new List<GameCenterChallengeManager.Challenge>();
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x00009A16 File Offset: 0x00007C16
	public void Start()
	{
		this._config = Hub.Instance.Config.GameCenterConfig;
	}

	// Token: 0x06000B04 RID: 2820 RVA: 0x0004D4FC File Offset: 0x0004B6FC
	private void Update()
	{
		if (this.achievementData == null && !this._initializingAchievements && Social.localUser.authenticated)
		{
			this.InitializeAchievements();
		}
		if (this.leaderboardData == null && !this._initializingLeaderboards && Social.localUser.authenticated)
		{
			this.InitializeLeaderboards();
		}
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x0004D560 File Offset: 0x0004B760
	public void RefreshReceivedChallenges()
	{
		if (Social.localUser.authenticated && this.achievementData != null && this.leaderboardData != null)
		{
			Hub.Instance.GameCenterManager.GetActiveChallenges(new global::EB.Action<object>(this.OnActiveChallenges));
		}
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x0004D5B0 File Offset: 0x0004B7B0
	private void OnActiveChallenges(object res)
	{
		ArrayList arrayList = Dot.Array("challenges", res, null);
		if (arrayList != null)
		{
			List<string> list = new List<string>();
			this.activeChallengeData.Clear();
			foreach (object obj in arrayList)
			{
				GameCenterChallengeManager.Challenge challenge = new GameCenterChallengeManager.Challenge();
				challenge.challengerId = Dot.String("issuer", obj, string.Empty);
				double.TryParse(Dot.String("time", obj, string.Empty), out challenge.time);
				challenge.id = Dot.String("identifier", obj, string.Empty);
				challenge.message = Dot.String("message", obj, string.Empty);
				ulong.TryParse(Dot.String("score", obj, string.Empty), out challenge.targetValue);
				string text = Dot.String("type", obj, string.Empty);
				if (text.ToLower().Equals("achievement"))
				{
					challenge.challengeType = GameCenterChallengeManager.Challenge.ChallengeType.Achievement;
					foreach (IAchievementDescription achievementDescription in this.achievementData)
					{
						if (achievementDescription.id.Equals(challenge.id))
						{
							challenge.title = achievementDescription.title;
							break;
						}
					}
					global::UnityEngine.Debug.Log(string.Concat(new object[] { "Retrieved achievement challenge details: challengerId = ", challenge.challengerId, ", issued at = ", challenge.time, ", for achievement ", challenge.id }));
				}
				else if (text.ToLower().Equals("score"))
				{
					challenge.challengeType = GameCenterChallengeManager.Challenge.ChallengeType.Score;
					foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
					{
						if (leaderboard.id.Equals(challenge.id))
						{
							string text2 = Localizer.FormatTimeHundredthsSeconds((int)challenge.targetValue);
							challenge.title = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_CHALLENGER_TITLE", new object[] { text2, leaderboard.title });
							break;
						}
					}
					global::UnityEngine.Debug.Log(string.Concat(new object[] { "Retrieved score challenge details: challengerId = ", challenge.challengerId, ", issued at = ", challenge.time, ", for leaderboard ", challenge.id, ", with score ", challenge.targetValue }));
				}
				else
				{
					global::UnityEngine.Debug.LogError("Unknown challenge type: " + text);
				}
				this.activeChallengeData.Add(challenge);
				list.Add(challenge.challengerId);
			}
			string[] array = list.ToArray();
			Social.LoadUsers(array, delegate(IUserProfile[] profiles)
			{
				foreach (GameCenterChallengeManager.Challenge challenge2 in this.activeChallengeData)
				{
					foreach (IUserProfile userProfile in profiles)
					{
						if (challenge2.challengerId.Equals(userProfile.id))
						{
							challenge2.challengerProfile = userProfile;
							break;
						}
					}
				}
			});
			ScreenManager.Instance.BroadcastMessage("UpdateMessageBadge");
		}
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x0004D934 File Offset: 0x0004BB34
	public void DeclineChallenge(GameCenterChallengeManager.Challenge challenge)
	{
		foreach (GameCenterChallengeManager.Challenge challenge2 in this.activeChallengeData)
		{
			if (challenge.id.Equals(challenge2.id) && challenge.challengerId.Equals(challenge2.challengerId))
			{
				this.activeChallengeData.Remove(challenge2);
				break;
			}
		}
		Hub.Instance.GameCenterManager.DeclineChallenge(challenge.challengerId, challenge.id);
		ScreenManager.Instance.BroadcastMessage("UpdateMessageBadge");
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x00009A2D File Offset: 0x00007C2D
	private void InitializeAchievements()
	{
		this._initializingAchievements = true;
		Social.LoadAchievementDescriptions(delegate(IAchievementDescription[] achievements)
		{
			global::UnityEngine.Debug.Log("achievements loaded");
			this.achievementData = new List<IAchievementDescription>(achievements);
		});
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x0004D9F0 File Offset: 0x0004BBF0
	private void InitializeLeaderboards()
	{
		this._initializingLeaderboards = true;
		this.leaderboardData = new List<GameCenterChallengeManager.Leaderboard>();
		foreach (object obj in Enum.GetValues(typeof(Leaderboards.LeaderboardIndex)))
		{
			Leaderboards.LeaderboardIndex leaderboardIndex = (Leaderboards.LeaderboardIndex)((int)obj);
			this.InitLeaderboard(leaderboardIndex);
		}
	}

	// Token: 0x06000B0A RID: 2826 RVA: 0x0004DA70 File Offset: 0x0004BC70
	private void InitLeaderboard(Leaderboards.LeaderboardIndex leaderboardIndex)
	{
		if (this.leaderboardData != null)
		{
			GameCenterChallengeManager.Leaderboard leaderboard = new GameCenterChallengeManager.Leaderboard();
			leaderboard.id = this._config.LeaderboardPrefix + (int)leaderboardIndex;
			leaderboard.title = string.Empty;
			Hub.Instance.GameCenterManager.GetLeaderboardTitle((int)leaderboardIndex, new global::EB.Action<string, string>(this.OnLeaderboardTitle));
			this.leaderboardData.Add(leaderboard);
		}
	}

	// Token: 0x06000B0B RID: 2827 RVA: 0x0004DAE0 File Offset: 0x0004BCE0
	private void OnLeaderboardTitle(string categoryId, string title)
	{
		foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
		{
			if (leaderboard.id.Equals(categoryId))
			{
				leaderboard.title = title;
				break;
			}
		}
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x0004DB50 File Offset: 0x0004BD50
	public void OnScoreReported(int leaderboardId, int score)
	{
		global::UnityEngine.Debug.Log("on score reported: " + this._config.LeaderboardPrefix + leaderboardId);
		this.scoresToChallenge[this._config.LeaderboardPrefix + leaderboardId] = score;
		string text = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_SCORE", new object[0]);
		Hub.Instance.GameCenterManager.StartScoreChallengeFlow(leaderboardId, score, text, new global::EB.Action<object>(this.OnScoreChallengeablePlayers));
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0004DBD0 File Offset: 0x0004BDD0
	private void OnScoreChallengeablePlayers(object res)
	{
		if (res != null)
		{
			string categoryId = Dot.String("lbCategory", res, string.Empty);
			global::UnityEngine.Debug.Log("OnScoreChallengeablePlayers for: " + categoryId);
			ArrayList arrayList = Dot.Array("players", res, null);
			if (arrayList != null)
			{
				this.friendProfilesForChallenge[categoryId] = new List<IUserProfile>();
				string[] array = (string[])arrayList.ToArray(typeof(string));
				foreach (string text in array)
				{
					global::UnityEngine.Debug.Log("found player " + text);
				}
				Social.LoadUsers(array, delegate(IUserProfile[] profiles)
				{
					global::UnityEngine.Debug.Log("Loaded users from Social API! Adding to friendProfilesForChallenge[" + categoryId + "]");
					foreach (IUserProfile userProfile in profiles)
					{
						global::UnityEngine.Debug.Log(userProfile.userName);
						this.friendProfilesForChallenge[categoryId].Add(userProfile);
					}
				});
			}
		}
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0004DCA4 File Offset: 0x0004BEA4
	public void OnAchievementPosted(string achievementId)
	{
		global::UnityEngine.Debug.Log("OnAchievementPosted: " + achievementId);
		char[] array = new char[] { '&' };
		string[] array2 = Tuning.Instance.achievementsToChallenge.Split(array, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array2)
		{
			if (text.Equals(achievementId))
			{
				string text2 = this._config.AchievementPrefix + achievementId;
				global::UnityEngine.Debug.Log("Checking for challengeable friends for achievement: " + text2);
				string text3 = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_ACHIEVEMENT", new object[0]);
				Hub.Instance.GameCenterManager.StartAchievementChallengeFlow(text2, text3, new global::EB.Action<object>(this.OnAchievementChallengeablePlayers));
				break;
			}
		}
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0004DD64 File Offset: 0x0004BF64
	private void OnAchievementChallengeablePlayers(object res)
	{
		if (res != null)
		{
			string reportedAchievement = Dot.String("achievementName", res, string.Empty);
			global::UnityEngine.Debug.Log("OnAchievementChallengeablePlayers for: " + reportedAchievement);
			ArrayList arrayList = Dot.Array("players", res, null);
			if (arrayList != null)
			{
				this.friendProfilesForChallenge[reportedAchievement] = new List<IUserProfile>();
				string[] array = (string[])arrayList.ToArray(typeof(string));
				foreach (string text in array)
				{
					global::UnityEngine.Debug.Log("found player " + text);
				}
				Social.LoadUsers(array, delegate(IUserProfile[] profiles)
				{
					global::UnityEngine.Debug.Log("Loaded users from Social API for achievement " + reportedAchievement);
					foreach (IUserProfile userProfile in profiles)
					{
						global::UnityEngine.Debug.Log(userProfile.userName);
						this.friendProfilesForChallenge[reportedAchievement].Add(userProfile);
					}
					if (ScreenManager.Instance.IsScreenOpen("GarageUI"))
					{
						this.GameCenterChallengeDisplayUI();
					}
				});
			}
		}
		else
		{
			global::UnityEngine.Debug.Log("res is null!!!!");
		}
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x0004DE44 File Offset: 0x0004C044
	public void IssueChallengeAchievement(string reportedAchievement, IUserProfile[] players, string message)
	{
		if (this.friendProfilesForChallenge.ContainsKey(reportedAchievement))
		{
			this.friendProfilesForChallenge.Remove(reportedAchievement);
			string text = string.Empty;
			string text2 = ";";
			foreach (IUserProfile userProfile in players)
			{
				text = text + userProfile.id + text2;
			}
			text = text.TrimEnd(text2.ToCharArray());
			global::UnityEngine.Debug.LogWarning("Issuing achievement challenge with playerstring: " + text);
			Hub.Instance.GameCenterManager.IssueChallengeAchievement(reportedAchievement, text, message);
		}
		else
		{
			global::UnityEngine.Debug.LogError("Attempted to issue a challenge for an achievement that we don't about! " + reportedAchievement);
		}
	}

	// Token: 0x06000B11 RID: 2833 RVA: 0x0004DEEC File Offset: 0x0004C0EC
	public void IssueChallengeScore(string categoryId, IUserProfile[] players, string message)
	{
		if (this.friendProfilesForChallenge.ContainsKey(categoryId))
		{
			this.friendProfilesForChallenge.Remove(categoryId);
			string text = string.Empty;
			string text2 = ";";
			foreach (IUserProfile userProfile in players)
			{
				text = text + userProfile.id + text2;
			}
			text = text.TrimEnd(text2.ToCharArray());
			global::UnityEngine.Debug.LogWarning("Issuing achievement challenge with playerstring: " + text);
			Hub.Instance.GameCenterManager.IssueChallengeScore(categoryId, text, message);
		}
		else
		{
			global::UnityEngine.Debug.LogError("Attempted to issue a challenge for a leaderboard that we don't about! " + categoryId);
		}
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x00009A47 File Offset: 0x00007C47
	private void DeclineToChallenge(string id)
	{
		if (this.friendProfilesForChallenge.ContainsKey(id))
		{
			this.friendProfilesForChallenge.Remove(id);
		}
	}

	// Token: 0x06000B13 RID: 2835 RVA: 0x00009A67 File Offset: 0x00007C67
	private bool ShouldDisplayChallenge()
	{
		return !this._uiDisplayed && this.friendProfilesForChallenge.Count > 0;
	}

	// Token: 0x06000B14 RID: 2836 RVA: 0x0004DF94 File Offset: 0x0004C194
	private IAchievementDescription GetAchievementToChallenge()
	{
		if (this.achievementData != null)
		{
			foreach (string text in this.friendProfilesForChallenge.Keys)
			{
				global::UnityEngine.Debug.Log("key is " + text);
				if (text.StartsWith(this._config.AchievementPrefix))
				{
					foreach (IAchievementDescription achievementDescription in this.achievementData)
					{
						global::UnityEngine.Debug.Log("achievement is " + achievementDescription.id);
						if (achievementDescription.id.Equals(text))
						{
							return achievementDescription;
						}
					}
					break;
				}
			}
		}
		return null;
	}

	// Token: 0x06000B15 RID: 2837 RVA: 0x0004E098 File Offset: 0x0004C298
	private GameCenterChallengeManager.Leaderboard GetLeaderboardToChallenge()
	{
		if (this.leaderboardData != null)
		{
			foreach (string text in this.friendProfilesForChallenge.Keys)
			{
				global::UnityEngine.Debug.Log("key is " + text);
				if (this.scoresToChallenge.ContainsKey(text))
				{
					foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
					{
						if (leaderboard.id.Equals(text))
						{
							return leaderboard;
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06000B16 RID: 2838 RVA: 0x0004E17C File Offset: 0x0004C37C
	public void GameCenterChallengeDisplayUI()
	{
		if (this.ShouldDisplayChallenge())
		{
			IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
			if (achievementToChallenge != null)
			{
				GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengePopupUI", true);
				if (gameObject != null)
				{
					GameCenterChallengePopupUI component = gameObject.GetComponent<GameCenterChallengePopupUI>();
					component.SetAchievementData(achievementToChallenge);
					component._callback = new global::EB.Action<PopupScript.CALLBACK_BUTTON>(this.OnChallengeFriendsAchievement);
					this._uiDisplayed = true;
					return;
				}
			}
			GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
			if (leaderboardToChallenge != null)
			{
				GameObject gameObject2 = ScreenManager.Instance.OpenPopup("GameCenterChallengePopupUI", true);
				if (gameObject2 != null)
				{
					GameCenterChallengePopupUI component2 = gameObject2.GetComponent<GameCenterChallengePopupUI>();
					component2.SetScoreData(leaderboardToChallenge, this.scoresToChallenge[leaderboardToChallenge.id]);
					component2._callback = new global::EB.Action<PopupScript.CALLBACK_BUTTON>(this.OnChallengeFriendsScore);
					this._uiDisplayed = true;
					return;
				}
			}
		}
	}

	// Token: 0x06000B17 RID: 2839 RVA: 0x0004E250 File Offset: 0x0004C450
	private void OnChallengeFriendsAchievement(PopupScript.CALLBACK_BUTTON button)
	{
		IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
		if (button == PopupScript.CALLBACK_BUTTON.OK)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengeSelectFriendsUI", false);
			if (gameObject != null)
			{
				GameCenterChallengeSelectFriendsUI component = gameObject.GetComponent<GameCenterChallengeSelectFriendsUI>();
				component.Init(true, this.friendProfilesForChallenge[achievementToChallenge.id], new global::EB.Action<List<IUserProfile>, string>(this.OnChallengeFriendsSelectedAchievement));
			}
		}
		else
		{
			this.DeclineToChallenge(achievementToChallenge.id);
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000B18 RID: 2840 RVA: 0x0004E2D0 File Offset: 0x0004C4D0
	private void OnChallengeFriendsSelectedAchievement(List<IUserProfile> challengedFriends, string message)
	{
		IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
		if (challengedFriends == null || challengedFriends.Count == 0)
		{
			this.DeclineToChallenge(achievementToChallenge.id);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		else
		{
			this.IssueChallengeAchievement(achievementToChallenge.id, challengedFriends.ToArray(), message);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000B19 RID: 2841 RVA: 0x0004E354 File Offset: 0x0004C554
	private void OnChallengeFriendsScore(PopupScript.CALLBACK_BUTTON button)
	{
		GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
		if (button == PopupScript.CALLBACK_BUTTON.OK)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengeSelectFriendsUI", false);
			if (gameObject != null)
			{
				GameCenterChallengeSelectFriendsUI component = gameObject.GetComponent<GameCenterChallengeSelectFriendsUI>();
				component.Init(false, this.friendProfilesForChallenge[leaderboardToChallenge.id], new global::EB.Action<List<IUserProfile>, string>(this.OnChallengeFriendsSelectedScore));
			}
		}
		else
		{
			this.DeclineToChallenge(leaderboardToChallenge.id);
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x0004E3D4 File Offset: 0x0004C5D4
	private void OnChallengeFriendsSelectedScore(List<IUserProfile> challengedFriends, string message)
	{
		GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
		if (challengedFriends == null || challengedFriends.Count == 0)
		{
			this.DeclineToChallenge(leaderboardToChallenge.id);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		else
		{
			this.IssueChallengeScore(leaderboardToChallenge.id, challengedFriends.ToArray(), message);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		this.scoresToChallenge.Remove(leaderboardToChallenge.id);
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x0004E468 File Offset: 0x0004C668
	private IEnumerator MarkScreenClosed()
	{
		yield return new WaitForSeconds(0.5f);
		this._uiDisplayed = false;
		yield break;
	}

	// Token: 0x04000B40 RID: 2880
	private GameCenterConfig _config;

	// Token: 0x04000B41 RID: 2881
	private Dictionary<string, List<IUserProfile>> friendProfilesForChallenge;

	// Token: 0x04000B42 RID: 2882
	private List<IAchievementDescription> achievementData;

	// Token: 0x04000B43 RID: 2883
	private List<GameCenterChallengeManager.Leaderboard> leaderboardData;

	// Token: 0x04000B44 RID: 2884
	private Dictionary<string, int> scoresToChallenge;

	// Token: 0x04000B45 RID: 2885
	private List<GameCenterChallengeManager.Challenge> activeChallengeData;

	// Token: 0x04000B46 RID: 2886
	private bool _initializingAchievements;

	// Token: 0x04000B47 RID: 2887
	private bool _initializingLeaderboards;

	// Token: 0x04000B48 RID: 2888
	private bool _challengesChecked;

	// Token: 0x04000B49 RID: 2889
	private bool _uiDisplayed;

	// Token: 0x020001D4 RID: 468
	public class Leaderboard
	{
		// Token: 0x04000B4B RID: 2891
		public string id = string.Empty;

		// Token: 0x04000B4C RID: 2892
		public string title = string.Empty;
	}

	// Token: 0x020001D5 RID: 469
	public class Challenge
	{
		// Token: 0x04000B4D RID: 2893
		public string challengerId;

		// Token: 0x04000B4E RID: 2894
		public IUserProfile challengerProfile;

		// Token: 0x04000B4F RID: 2895
		public GameCenterChallengeManager.Challenge.ChallengeType challengeType;

		// Token: 0x04000B50 RID: 2896
		public string id;

		// Token: 0x04000B51 RID: 2897
		public ulong targetValue;

		// Token: 0x04000B52 RID: 2898
		public string message;

		// Token: 0x04000B53 RID: 2899
		public double time;

		// Token: 0x04000B54 RID: 2900
		public string title;

		// Token: 0x020001D6 RID: 470
		public enum ChallengeType
		{
			// Token: 0x04000B56 RID: 2902
			Achievement,
			// Token: 0x04000B57 RID: 2903
			Score
		}
	}
}
