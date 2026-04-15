using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace EB.Sparx
{
	// Token: 0x020001A6 RID: 422
	public class GameCenterManager : SubSystem
	{
		// Token: 0x06000AAB RID: 2731 RVA: 0x0003825C File Offset: 0x0003645C
		public GameCenterManager()
		{
			GameObject gameObject = new GameObject("gc_callbacks", new Type[] { typeof(SparxGameCenterManager) });
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this._callbacks = gameObject.GetComponent<SparxGameCenterManager>();
			if (this._callbacks == null)
			{
				Debug.LogError("Callbacks is null !!!", new object[0]);
			}
			this._callbacks.emitter.On<object>("leaderboardTitle", new Action<object>(this.OnLeaderboardTitle));
			this._callbacks.emitter.On<object>("achievementChallengePlayers", new Action<object>(this.OnAchievementChallengePlayers));
			this._callbacks.emitter.On<object>("scoreChallengePlayers", new Action<object>(this.OnScoreChallengePlayers));
			this._callbacks.emitter.On<object>("activeChallenges", new Action<object>(this.OnActiveChallenges));
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0000BA6F File Offset: 0x00009C6F
		public override void Initialize(Config config)
		{
			this._config = config.GameCenterConfig;
			this._api = new GameCenterAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00038348 File Offset: 0x00036548
		public override IEnumerator LoadOfflineData()
		{
			this.ConnectToGameCenter();
			yield break;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0000BA93 File Offset: 0x00009C93
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			this.ConnectToGameCenter();
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00038364 File Offset: 0x00036564
		public void ReportScore(int leaderboardId, int score)
		{
			if (!string.IsNullOrEmpty(this._config.LeaderboardPrefix))
			{
				Debug.Log(string.Concat(new object[] { "Report score: ", leaderboardId, " ", score }), new object[0]);
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0000BAA2 File Offset: 0x00009CA2
		private void OnReportScore(bool success)
		{
			Debug.Log("OnReportScore: " + success, new object[0]);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000383C0 File Offset: 0x000365C0
		public void ReportProgress(string achievementId, double progress)
		{
			if (!string.IsNullOrEmpty(this._config.AchievementPrefix))
			{
				if (progress > 100.0)
				{
					progress = 100.0;
				}
				if (progress < 0.0)
				{
					progress = 0.0;
				}
				Debug.Log(string.Concat(new object[] { "Report progress: ", achievementId, " ", progress }), new object[0]);
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0000BABF File Offset: 0x00009CBF
		private void OnReportProgress(bool success)
		{
			Debug.Log("OnReportProgress: " + success, new object[0]);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0000BADC File Offset: 0x00009CDC
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0000BAE5 File Offset: 0x00009CE5
		public void ShowLeaderboardUI()
		{
			Debug.Log("ShowLeaderboardUI", new object[0]);
			Social.ShowLeaderboardUI();
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0000BAFC File Offset: 0x00009CFC
		public void ShowAchievementsUI()
		{
			Debug.Log("ShowAchievementsUI", new object[0]);
			Social.ShowAchievementsUI();
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x000055D5 File Offset: 0x000037D5
		public void IssueChallengeAchievement(string achievementName, string players, string message)
		{
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0000BB13 File Offset: 0x00009D13
		public void StartAchievementChallengeFlow(string achievementName, string message, Action<object> callback)
		{
			this._achievementPlayersCallback = callback;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000055D5 File Offset: 0x000037D5
		public void IssueChallengeScore(string leaderboardId, string players, string message)
		{
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0000BB1C File Offset: 0x00009D1C
		public void StartScoreChallengeFlow(int leaderboardId, int playerScore, string message, Action<object> callback)
		{
			this._scorePlayersCallback = callback;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0000BB26 File Offset: 0x00009D26
		public void GetLeaderboardTitle(int leaderboardId, Action<string, string> callback)
		{
			this._leaderboardTitleCallback = callback;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0003844C File Offset: 0x0003664C
		private void OnLeaderboardTitle(object result)
		{
			string text = Dot.String("data", result, string.Empty);
			char[] array = new char[] { ';' };
			string[] array2 = text.Split(array, StringSplitOptions.RemoveEmptyEntries);
			if (this._leaderboardTitleCallback != null && array2.Length == 2)
			{
				this._leaderboardTitleCallback(array2[0], array2[1]);
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0000BB2F File Offset: 0x00009D2F
		private void OnAchievementChallengePlayers(object result)
		{
			if (this._achievementPlayersCallback != null)
			{
				this._achievementPlayersCallback(result);
			}
			else
			{
				Debug.LogError("_achievementPlayersCallback is null!!!!", new object[0]);
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0000BB5D File Offset: 0x00009D5D
		private void OnScoreChallengePlayers(object result)
		{
			if (this._scorePlayersCallback != null)
			{
				this._scorePlayersCallback(result);
			}
			else
			{
				Debug.LogError("_scorePlayersCallback is null!!!", new object[0]);
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0000BB8B File Offset: 0x00009D8B
		private void OnActiveChallenges(object result)
		{
			if (this._challengeListCallback != null)
			{
				this._challengeListCallback(result);
			}
			else
			{
				Debug.LogError("_challengeListCallback is null!!!", new object[0]);
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0000BBB9 File Offset: 0x00009DB9
		public void GetActiveChallenges(Action<object> callback)
		{
			this._challengeListCallback = callback;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000055D5 File Offset: 0x000037D5
		public void DeclineChallenge(string challengerId, string challengeId)
		{
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x000055D5 File Offset: 0x000037D5
		public void DisplayGcChallengeUI()
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x000384A4 File Offset: 0x000366A4
		private void ConnectToGameCenter()
		{
			ILocalUser localUser = Social.localUser;
			if (localUser != null)
			{
				if (localUser.authenticated)
				{
					this.OnAuthenticate(true);
				}
				else if (!this._isAuthenticating)
				{
					this._isAuthenticating = true;
					localUser.Authenticate(new Action<bool>(this.OnAuthenticate));
				}
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x000055D5 File Offset: 0x000037D5
		private void OnSetGameCenterId(string error)
		{
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x000384F8 File Offset: 0x000366F8
		private void OnAuthenticate(bool success)
		{
			this._isAuthenticating = false;
			Debug.Log("On Gamecenter auth " + success, new object[0]);
			if (success && base.State == SubSystemState.Connected)
			{
				User localUser = base.Hub.LoginManager.LocalUser;
				if (localUser != null)
				{
					string gameCenterId = localUser.GameCenterId;
					if (gameCenterId != Social.localUser.id)
					{
						this._api.SetGameCenterId(Social.localUser.id, Social.localUser.userName, new Action<string>(this.OnSetGameCenterId));
					}
				}
			}
		}

		// Token: 0x0400074E RID: 1870
		private SparxGameCenterManager _callbacks;

		// Token: 0x0400074F RID: 1871
		private GameCenterAPI _api;

		// Token: 0x04000750 RID: 1872
		private GameCenterConfig _config;

		// Token: 0x04000751 RID: 1873
		private bool _isAuthenticating;

		// Token: 0x04000752 RID: 1874
		private Action<string, string> _leaderboardTitleCallback;

		// Token: 0x04000753 RID: 1875
		private Action<object> _achievementPlayersCallback;

		// Token: 0x04000754 RID: 1876
		private Action<object> _scorePlayersCallback;

		// Token: 0x04000755 RID: 1877
		private Action<object> _challengeListCallback;
	}
}
