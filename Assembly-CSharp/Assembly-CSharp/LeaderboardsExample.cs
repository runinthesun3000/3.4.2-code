using System;
using Gpg;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class LeaderboardsExample : MonoBehaviour
{
	// Token: 0x06000020 RID: 32 RVA: 0x00011BF8 File Offset: 0x0000FDF8
	private void Start()
	{
		Game.OnConnected += delegate
		{
			Debug.Log("Connected to Google Play Games");
		};
		Game.OnConnectionFailed += delegate
		{
			Debug.LogWarning("Failed to connect to Google Play Games");
		};
		Game.OnDisconnected += delegate
		{
			Debug.Log("Disconnected from Google Play Games");
		};
		Game.OnLeaderboardsLoaded += delegate
		{
			Debug.Log("Leaderboards loaded:");
			foreach (Leaderboard leaderboard2 in Game.Leaderboards)
			{
				Debug.Log("  " + leaderboard2);
			}
		};
		Game.OnLeaderboardsLoadingFailed += delegate
		{
			Debug.LogWarning("Leaderboards loading failed");
		};
		Game.OnLeaderboardScoresLoaded += delegate(Leaderboard leaderboard)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Leaderboard Scores loaded for ",
				leaderboard.DisplayName,
				" [",
				leaderboard.Data.Span,
				", ",
				leaderboard.Data.Collection,
				"]"
			}));
			foreach (LeaderboardScore leaderboardScore in leaderboard.Data.Scores)
			{
				Debug.Log(string.Concat(new string[] { "  [", leaderboardScore.Rank, "] ", leaderboardScore.ScoreHolderName, " - ", leaderboardScore.Score }));
			}
		};
		Game.OnLeaderboardScoresLoadingFailed += delegate
		{
			Debug.LogWarning("Leaderboard scores loading failed");
		};
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00011CF4 File Offset: 0x0000FEF4
	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(10f, 10f, (float)(Screen.width - 20), (float)(Screen.height - 20)));
		GUI.skin.button.fixedHeight = (float)((Screen.height - 20) / 10);
		GUI.skin.button.fixedWidth = (float)(Screen.width - 20);
		if (!Game.IsConnected)
		{
			if (GUILayout.Button("Connect", new GUILayoutOption[0]))
			{
				Game.Connect();
			}
			if (GUILayout.Button("Sign In", new GUILayoutOption[0]))
			{
				Game.SignIn();
			}
		}
		else
		{
			if (GUILayout.Button("Load Leaderboards", new GUILayoutOption[0]))
			{
				Game.LoadLeaderboards();
			}
			if (GUILayout.Button("Show All Leaderboards", new GUILayoutOption[0]))
			{
				Game.ShowLeaderboards();
			}
			GUI.skin.button.fixedWidth = (float)((Screen.width - 20) / 3 - 3);
			if (this.ScoreLeaderboardId != string.Empty)
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button("Submit Score", new GUILayoutOption[0]))
				{
					long num = 1L + (long)(100f / global::UnityEngine.Random.Range(0.01f, 100f));
					Debug.Log("Submitting score: " + num);
					Game.SubmitScore(this.ScoreLeaderboardId, num);
				}
				if (GUILayout.Button("Show", new GUILayoutOption[0]))
				{
					Game.ShowLeaderboard(this.ScoreLeaderboardId);
				}
				if (GUILayout.Button("Load Top", new GUILayoutOption[0]))
				{
					Game.LoadScores(this.ScoreLeaderboardId, LeaderboardSpan.Weekly, LeaderboardCollection.Public, LeaderboardSeed.Top, 25);
				}
				GUILayout.EndHorizontal();
			}
			if (this.TimeLeaderboardId != string.Empty)
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button("Submit Time", new GUILayoutOption[0]))
				{
					long num2 = (long)Mathf.Sqrt(global::UnityEngine.Random.Range(0.001f, 100f)) * 10000L;
					Debug.Log("Submitting time: " + num2);
					Game.SubmitScore(this.TimeLeaderboardId, num2);
				}
				if (GUILayout.Button("Show", new GUILayoutOption[0]))
				{
					Game.ShowLeaderboard(this.TimeLeaderboardId);
				}
				if (GUILayout.Button("Load Top", new GUILayoutOption[0]))
				{
					Game.LoadScores(this.TimeLeaderboardId, LeaderboardSpan.Weekly, LeaderboardCollection.Public, LeaderboardSeed.Top, 25);
				}
				GUILayout.EndHorizontal();
			}
			if (this.MoneyLeaderboardId != string.Empty)
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button("Submit Money", new GUILayoutOption[0]))
				{
					long num3 = 1L + (long)(100f / global::UnityEngine.Random.Range(0.01f, 100f)) * 1000000L;
					Debug.Log("Submitting money: " + num3);
					Game.SubmitScore(this.MoneyLeaderboardId, num3);
				}
				if (GUILayout.Button("Show", new GUILayoutOption[0]))
				{
					Game.ShowLeaderboard(this.MoneyLeaderboardId);
				}
				if (GUILayout.Button("Load Top", new GUILayoutOption[0]))
				{
					Game.LoadScores(this.MoneyLeaderboardId, LeaderboardSpan.Weekly, LeaderboardCollection.Public, LeaderboardSeed.Top, 25);
				}
				GUILayout.EndHorizontal();
			}
			GUI.skin.button.fixedWidth = (float)(Screen.width - 20);
			if (GUILayout.Button("Disconnect", new GUILayoutOption[0]))
			{
				Game.Disconnect();
			}
			if (GUILayout.Button("Sign Out", new GUILayoutOption[0]))
			{
				Game.SignOut();
			}
		}
		if (GUILayout.Button("Exit", new GUILayoutOption[0]))
		{
			Application.Quit();
		}
		GUILayout.EndArea();
	}

	// Token: 0x04000019 RID: 25
	public string ScoreLeaderboardId = string.Empty;

	// Token: 0x0400001A RID: 26
	public string TimeLeaderboardId = string.Empty;

	// Token: 0x0400001B RID: 27
	public string MoneyLeaderboardId = string.Empty;
}
