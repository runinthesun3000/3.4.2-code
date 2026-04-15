using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gpg
{
	// Token: 0x02000007 RID: 7
	public static class Game
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600002A RID: 42 RVA: 0x00002350 File Offset: 0x00000550
		// (remove) Token: 0x0600002B RID: 43 RVA: 0x00002367 File Offset: 0x00000567
		public static event Action OnConnected;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600002C RID: 44 RVA: 0x0000237E File Offset: 0x0000057E
		// (remove) Token: 0x0600002D RID: 45 RVA: 0x00002395 File Offset: 0x00000595
		public static event Action OnConnectionFailed;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600002E RID: 46 RVA: 0x000023AC File Offset: 0x000005AC
		// (remove) Token: 0x0600002F RID: 47 RVA: 0x000023C3 File Offset: 0x000005C3
		public static event Action OnDisconnected;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000030 RID: 48 RVA: 0x000023DA File Offset: 0x000005DA
		// (remove) Token: 0x06000031 RID: 49 RVA: 0x000023F1 File Offset: 0x000005F1
		public static event Action OnGameDetailsLoaded;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000032 RID: 50 RVA: 0x00002408 File Offset: 0x00000608
		// (remove) Token: 0x06000033 RID: 51 RVA: 0x0000241F File Offset: 0x0000061F
		public static event Action OnGameDetailsLoadingFailed;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000034 RID: 52 RVA: 0x00002436 File Offset: 0x00000636
		// (remove) Token: 0x06000035 RID: 53 RVA: 0x0000244D File Offset: 0x0000064D
		public static event Action OnAchievementsLoaded;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000036 RID: 54 RVA: 0x00002464 File Offset: 0x00000664
		// (remove) Token: 0x06000037 RID: 55 RVA: 0x0000247B File Offset: 0x0000067B
		public static event Action OnAchievementsLoadingFailed;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000038 RID: 56 RVA: 0x00002492 File Offset: 0x00000692
		// (remove) Token: 0x06000039 RID: 57 RVA: 0x000024A9 File Offset: 0x000006A9
		public static event Action<Achievement> OnAchievementChanged;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600003A RID: 58 RVA: 0x000024C0 File Offset: 0x000006C0
		// (remove) Token: 0x0600003B RID: 59 RVA: 0x000024D7 File Offset: 0x000006D7
		public static event Action OnLeaderboardsLoaded;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600003C RID: 60 RVA: 0x000024EE File Offset: 0x000006EE
		// (remove) Token: 0x0600003D RID: 61 RVA: 0x00002505 File Offset: 0x00000705
		public static event Action OnLeaderboardsLoadingFailed;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600003E RID: 62 RVA: 0x0000251C File Offset: 0x0000071C
		// (remove) Token: 0x0600003F RID: 63 RVA: 0x00002533 File Offset: 0x00000733
		public static event Action<Leaderboard> OnLeaderboardScoresLoaded;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000040 RID: 64 RVA: 0x0000254A File Offset: 0x0000074A
		// (remove) Token: 0x06000041 RID: 65 RVA: 0x00002561 File Offset: 0x00000761
		public static event Action OnLeaderboardScoresLoadingFailed;

		// Token: 0x06000042 RID: 66 RVA: 0x000121F4 File Offset: 0x000103F4
		private static void InvokeOnConnected()
		{
			Action onConnected = Game.OnConnected;
			if (onConnected != null)
			{
				onConnected();
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00012214 File Offset: 0x00010414
		private static void InvokeOnConnectionFailed()
		{
			Action onConnectionFailed = Game.OnConnectionFailed;
			if (onConnectionFailed != null)
			{
				onConnectionFailed();
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00012234 File Offset: 0x00010434
		private static void InvokeOnDisconnected()
		{
			Action onDisconnected = Game.OnDisconnected;
			if (onDisconnected != null)
			{
				onDisconnected();
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00012254 File Offset: 0x00010454
		private static void InvokeOnGameDetailsLoaded()
		{
			Action onGameDetailsLoaded = Game.OnGameDetailsLoaded;
			if (onGameDetailsLoaded != null)
			{
				onGameDetailsLoaded();
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00012274 File Offset: 0x00010474
		private static void InvokeOnGameDetailsLoadingFailed()
		{
			Action onGameDetailsLoadingFailed = Game.OnGameDetailsLoadingFailed;
			if (onGameDetailsLoadingFailed != null)
			{
				onGameDetailsLoadingFailed();
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00012294 File Offset: 0x00010494
		private static void InvokeOnAchievementsLoaded()
		{
			Action onAchievementsLoaded = Game.OnAchievementsLoaded;
			if (onAchievementsLoaded != null)
			{
				onAchievementsLoaded();
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000122B4 File Offset: 0x000104B4
		private static void InvokeOnAchievementsLoadingFailed()
		{
			Action onAchievementsLoadingFailed = Game.OnAchievementsLoadingFailed;
			if (onAchievementsLoadingFailed != null)
			{
				onAchievementsLoadingFailed();
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000122D4 File Offset: 0x000104D4
		private static void InvokeOnAchievementChanged(Achievement achievement)
		{
			Action<Achievement> onAchievementChanged = Game.OnAchievementChanged;
			if (onAchievementChanged != null)
			{
				onAchievementChanged(achievement);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000122F4 File Offset: 0x000104F4
		private static void InvokeOnLeaderboardsLoaded()
		{
			Action onLeaderboardsLoaded = Game.OnLeaderboardsLoaded;
			if (onLeaderboardsLoaded != null)
			{
				onLeaderboardsLoaded();
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00012314 File Offset: 0x00010514
		private static void InvokeOnLeaderboardsLoadingFailed()
		{
			Action onLeaderboardsLoadingFailed = Game.OnLeaderboardsLoadingFailed;
			if (onLeaderboardsLoadingFailed != null)
			{
				onLeaderboardsLoadingFailed();
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00012334 File Offset: 0x00010534
		private static void InvokeOnLeaderboardScoresLoaded(Leaderboard leaderboard)
		{
			Action<Leaderboard> onLeaderboardScoresLoaded = Game.OnLeaderboardScoresLoaded;
			if (onLeaderboardScoresLoaded != null)
			{
				onLeaderboardScoresLoaded(leaderboard);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00012354 File Offset: 0x00010554
		private static void InvokeOnLeaderboardScoresLoadingFailed()
		{
			Action onLeaderboardScoresLoadingFailed = Game.OnLeaderboardScoresLoadingFailed;
			if (onLeaderboardScoresLoadingFailed != null)
			{
				onLeaderboardScoresLoadingFailed();
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002578 File Offset: 0x00000778
		private static void DebugLog(string message)
		{
			if (!Game.Verbose)
			{
				return;
			}
			Debug.Log("[Gpg.Game] " + message);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002595 File Offset: 0x00000795
		public static string CurrentAccountName
		{
			get
			{
				return Game.GamesClient.Call<string>("getCurrentAccountName", new object[0]);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000025AC File Offset: 0x000007AC
		public static bool IsConnected
		{
			get
			{
				return Game.GamesClient.Call<bool>("isConnected", new object[0]);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000025C3 File Offset: 0x000007C3
		public static bool IsConnecting
		{
			get
			{
				return Game.GamesClient.Call<bool>("isConnecting", new object[0]);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000025DA File Offset: 0x000007DA
		public static IEnumerable<Achievement> Achievements
		{
			get
			{
				return Game._achievements;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000025E1 File Offset: 0x000007E1
		public static IEnumerable<Leaderboard> Leaderboards
		{
			get
			{
				return Game._leaderboards;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000025E8 File Offset: 0x000007E8
		private static void ClearData()
		{
			Game._achievements.Clear();
			Game._leaderboards.Clear();
			Game.ClearGameDetails();
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002603 File Offset: 0x00000803
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000260A File Offset: 0x0000080A
		public static string Name { get; private set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002612 File Offset: 0x00000812
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002619 File Offset: 0x00000819
		public static string Description { get; private set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002621 File Offset: 0x00000821
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002628 File Offset: 0x00000828
		public static string PrimaryCategory { get; private set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002630 File Offset: 0x00000830
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002637 File Offset: 0x00000837
		public static string SecondaryCategory { get; private set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000263F File Offset: 0x0000083F
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002646 File Offset: 0x00000846
		public static string DeveloperName { get; private set; }

		// Token: 0x0600005F RID: 95 RVA: 0x0000264E File Offset: 0x0000084E
		private static void ClearGameDetails()
		{
			Game.Name = string.Empty;
			Game.Description = string.Empty;
			Game.PrimaryCategory = string.Empty;
			Game.SecondaryCategory = string.Empty;
			Game.DeveloperName = string.Empty;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00012374 File Offset: 0x00010574
		private static void ReadGameDetails(AndroidJavaObject obj)
		{
			Game.ClearGameDetails();
			if (obj == null)
			{
				return;
			}
			Game.Name = obj.Call<string>("getDisplayName", new object[0]);
			Game.Description = obj.Call<string>("getDescription", new object[0]);
			Game.PrimaryCategory = obj.Call<string>("getPrimaryCategory", new object[0]);
			Game.SecondaryCategory = obj.Call<string>("getSecondaryCategory", new object[0]);
			Game.DeveloperName = obj.Call<string>("getDeveloperName", new object[0]);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000123FC File Offset: 0x000105FC
		private static void InitAndroidAdapterIfNeeded()
		{
			if (Game._androidAdapterJavaObject != null || Game._androidAdapterGameObject != null || Game._androidAdapterComponent != null)
			{
				return;
			}
			Game._androidAdapterGameObject = new GameObject("GpgAndroidAdapter");
			global::UnityEngine.Object.DontDestroyOnLoad(Game._androidAdapterGameObject);
			Game._androidAdapterComponent = Game._androidAdapterGameObject.AddComponent<GpgAdapter>();
			GpgAdapter androidAdapterComponent = Game._androidAdapterComponent;
			androidAdapterComponent.OnConnected = (Action<string>)Delegate.Combine(androidAdapterComponent.OnConnected, new Action<string>(Game._OnConnected));
			GpgAdapter androidAdapterComponent2 = Game._androidAdapterComponent;
			androidAdapterComponent2.OnDisconnected = (Action<string>)Delegate.Combine(androidAdapterComponent2.OnDisconnected, new Action<string>(Game._OnDisconnected));
			GpgAdapter androidAdapterComponent3 = Game._androidAdapterComponent;
			androidAdapterComponent3.OnConnectionFailed = (Action<string>)Delegate.Combine(androidAdapterComponent3.OnConnectionFailed, new Action<string>(Game._OnConnectionFailed));
			GpgAdapter androidAdapterComponent4 = Game._androidAdapterComponent;
			androidAdapterComponent4.OnAchievementsLoaded = (Action<string>)Delegate.Combine(androidAdapterComponent4.OnAchievementsLoaded, new Action<string>(Game._OnAchievementsLoaded));
			GpgAdapter androidAdapterComponent5 = Game._androidAdapterComponent;
			androidAdapterComponent5.OnGamesLoaded = (Action<string>)Delegate.Combine(androidAdapterComponent5.OnGamesLoaded, new Action<string>(Game._OnGamesLoaded));
			GpgAdapter androidAdapterComponent6 = Game._androidAdapterComponent;
			androidAdapterComponent6.OnLeaderboardMetadataLoaded = (Action<string>)Delegate.Combine(androidAdapterComponent6.OnLeaderboardMetadataLoaded, new Action<string>(Game._OnLeaderboardMetadataLoaded));
			GpgAdapter androidAdapterComponent7 = Game._androidAdapterComponent;
			androidAdapterComponent7.OnLeaderboardScoresLoaded = (Action<string>)Delegate.Combine(androidAdapterComponent7.OnLeaderboardScoresLoaded, new Action<string>(Game._OnLeaderboardScoresLoaded));
			Game._androidAdapterJavaObject = new AndroidJavaObject("com.artofbytes.gpg.android.GpgAndroidAdapter", new object[] { "GpgAndroidAdapter" });
			Game._gamesClientJavaObject = Game._androidAdapterJavaObject.Call<AndroidJavaObject>("getClient", new object[0]);
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002682 File Offset: 0x00000882
		private static AndroidJavaObject AndroidAdapter
		{
			get
			{
				Game.InitAndroidAdapterIfNeeded();
				return Game._androidAdapterJavaObject;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000268E File Offset: 0x0000088E
		private static AndroidJavaObject GamesClient
		{
			get
			{
				Game.InitAndroidAdapterIfNeeded();
				return Game._gamesClientJavaObject;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000269A File Offset: 0x0000089A
		private static bool IsStatusOk(string status)
		{
			return status == "0";
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000026A7 File Offset: 0x000008A7
		public static void Connect()
		{
			if (!Game.AndroidAdapter.Call<bool>("connect", new object[] { true }))
			{
				Game.InvokeOnConnectionFailed();
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000026D1 File Offset: 0x000008D1
		public static void SignIn()
		{
			if (!Game.AndroidAdapter.Call<bool>("connect", new object[] { false }))
			{
				Game.InvokeOnConnectionFailed();
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000026FB File Offset: 0x000008FB
		private static void _OnConnected(string status)
		{
			Game.InvokeOnConnected();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002702 File Offset: 0x00000902
		private static void _OnConnectionFailed(string status)
		{
			Game.InvokeOnConnectionFailed();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002709 File Offset: 0x00000909
		public static void Disconnect()
		{
			if (!Game.AndroidAdapter.Call<bool>("disconnect", new object[0]))
			{
				Game.ClearData();
				Game.InvokeOnDisconnected();
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000272F File Offset: 0x0000092F
		private static void _OnDisconnected(string status)
		{
			Game.ClearData();
			Game.InvokeOnDisconnected();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000273B File Offset: 0x0000093B
		public static void SignOut()
		{
			Game.GamesClient.Call("signOut", new object[0]);
			Game.Disconnect();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002757 File Offset: 0x00000957
		public static void LoadGameDetails()
		{
			if (!Game.GamesClient.Call<bool>("loadGame", new object[0]))
			{
				Game.DebugLog("Failed to load game details, probably not connected to Google Play Game");
				Game.ClearGameDetails();
				Game.InvokeOnGameDetailsLoadingFailed();
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000125A0 File Offset: 0x000107A0
		private static void _OnGamesLoaded(string status)
		{
			Game.ClearGameDetails();
			if (!Game.IsStatusOk(status))
			{
				Game.InvokeOnGameDetailsLoadingFailed();
				return;
			}
			AndroidJavaObject androidJavaObject = Game.AndroidAdapter.Call<AndroidJavaObject>("getGames", new object[0]);
			if (androidJavaObject != null)
			{
				int num = androidJavaObject.Call<int>("getCount", new object[0]);
				for (int i = 0; i < num; i++)
				{
					AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("get", new object[] { i });
					if (androidJavaObject2 != null)
					{
						Game.ReadGameDetails(androidJavaObject2);
						break;
					}
				}
			}
			Game.InvokeOnGameDetailsLoaded();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002787 File Offset: 0x00000987
		public static void LoadAchievements()
		{
			if (!Game.AndroidAdapter.Call<bool>("loadAchievements", new object[0]))
			{
				Game.DebugLog("Failed to load achievements, probably not connected to Google Play Game");
				Game._achievements.Clear();
				Game.InvokeOnAchievementsLoadingFailed();
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0001263C File Offset: 0x0001083C
		private static void _OnAchievementsLoaded(string status)
		{
			Game._achievements.Clear();
			if (!Game.IsStatusOk(status))
			{
				Game.InvokeOnAchievementsLoadingFailed();
				return;
			}
			AndroidJavaObject androidJavaObject = Game.AndroidAdapter.Call<AndroidJavaObject>("getAchievements", new object[0]);
			if (androidJavaObject != null)
			{
				int num = androidJavaObject.Call<int>("getCount", new object[0]);
				for (int i = 0; i < num; i++)
				{
					AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("get", new object[] { i });
					if (androidJavaObject2 == null)
					{
						break;
					}
					Game._achievements.Add(new Achievement(androidJavaObject2));
				}
			}
			Game.InvokeOnAchievementsLoaded();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000027BC File Offset: 0x000009BC
		public static void ShowAchievements()
		{
			if (!Game.AndroidAdapter.Call<bool>("showAchievements", new object[0]))
			{
				Game.DebugLog("Failed to show achievements, probably not connected to Google Play Game");
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000126E0 File Offset: 0x000108E0
		public static void IncrementAchievement(string id, int steps)
		{
			if (!Game.IsConnected)
			{
				Game.DebugLog("Failed to increment achievement, not connected to Google Play Game");
				return;
			}
			Game.GamesClient.Call("incrementAchievement", new object[] { id, steps });
			foreach (Achievement achievement in Game._achievements)
			{
				if (achievement.Id == id && steps > 0)
				{
					achievement.Increment(steps);
					Game.InvokeOnAchievementChanged(achievement);
					break;
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00012794 File Offset: 0x00010994
		public static void RevealAchievement(string id)
		{
			if (!Game.IsConnected)
			{
				Game.DebugLog("Failed to increment achievement, not connected to Google Play Game");
				return;
			}
			Game.GamesClient.Call("revealAchievement", new object[] { id });
			foreach (Achievement achievement in Game._achievements)
			{
				if (achievement.Id == id)
				{
					achievement.Reveal();
					Game.InvokeOnAchievementChanged(achievement);
					break;
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00012838 File Offset: 0x00010A38
		public static void UnlockAchievement(string id)
		{
			if (!Game.IsConnected)
			{
				Game.DebugLog("Failed to increment achievement, not connected to Google Play Game");
				return;
			}
			Game.GamesClient.Call("unlockAchievement", new object[] { id });
			foreach (Achievement achievement in Game._achievements)
			{
				if (achievement.Id == id)
				{
					achievement.Unlock();
					Game.InvokeOnAchievementChanged(achievement);
					break;
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000027E2 File Offset: 0x000009E2
		public static void LoadLeaderboards()
		{
			if (!Game.AndroidAdapter.Call<bool>("loadLeaderboardMetadata", new object[0]))
			{
				Game.DebugLog("Failed to load leaderboards, probably not connected to Google Play Game");
				Game._leaderboards.Clear();
				Game.InvokeOnLeaderboardsLoadingFailed();
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000128DC File Offset: 0x00010ADC
		private static void _OnLeaderboardMetadataLoaded(string status)
		{
			Game._leaderboards.Clear();
			if (!Game.IsStatusOk(status))
			{
				Game.InvokeOnLeaderboardsLoadingFailed();
				return;
			}
			AndroidJavaObject androidJavaObject = Game.AndroidAdapter.Call<AndroidJavaObject>("getLeaderboards", new object[0]);
			if (androidJavaObject != null)
			{
				int num = androidJavaObject.Call<int>("getCount", new object[0]);
				for (int i = 0; i < num; i++)
				{
					AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("get", new object[] { i });
					if (androidJavaObject2 == null)
					{
						break;
					}
					Game._leaderboards.Add(new Leaderboard(androidJavaObject2));
				}
			}
			Game.InvokeOnLeaderboardsLoaded();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002817 File Offset: 0x00000A17
		public static void ShowLeaderboards()
		{
			if (!Game.AndroidAdapter.Call<bool>("showAllLeaderboards", new object[0]))
			{
				Game.DebugLog("Failed to show leaderboards, probably not connected to Google Play Game");
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000283D File Offset: 0x00000A3D
		public static void ShowLeaderboard(string leaderboardId)
		{
			if (!Game.AndroidAdapter.Call<bool>("showLeaderboard", new object[] { leaderboardId }))
			{
				Game.DebugLog("Failed to show leaderboard " + leaderboardId + ", probably not connected to Google Play Game");
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002872 File Offset: 0x00000A72
		public static void SubmitScore(string leaderboardId, long score)
		{
			if (!Game.IsConnected)
			{
				Game.DebugLog("Failed to submit score, not connected to Google Play Game");
				return;
			}
			Game.GamesClient.Call("submitScore", new object[] { leaderboardId, score });
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000028AB File Offset: 0x00000AAB
		public static void SubmitScore(string leaderboardId, TimeSpan timeSpan)
		{
			Game.SubmitScore(leaderboardId, (long)timeSpan.TotalMilliseconds);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00012980 File Offset: 0x00010B80
		public static void LoadScores(string leaderboardId, LeaderboardSpan span, LeaderboardCollection collection, LeaderboardSeed seed, int maxResults = 25)
		{
			string text = ((seed != LeaderboardSeed.Top) ? "loadPlayerCenteredScores" : "loadTopScores");
			if (!Game.AndroidAdapter.Call<bool>(text, new object[]
			{
				leaderboardId,
				(int)span,
				(int)collection,
				maxResults
			}))
			{
				Game.DebugLog("Failed to load score, probably not connected to Google Play Game or another LoadScores request is in progress");
				Game.InvokeOnLeaderboardScoresLoadingFailed();
				return;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000129EC File Offset: 0x00010BEC
		private static void _OnLeaderboardScoresLoaded(string status)
		{
			if (!Game.IsStatusOk(status))
			{
				Game.InvokeOnLeaderboardScoresLoadingFailed();
				return;
			}
			Leaderboard leaderboard = null;
			AndroidJavaObject androidJavaObject = Game.AndroidAdapter.Call<AndroidJavaObject>("getLeaderboardScoresSource", new object[0]);
			if (androidJavaObject != null)
			{
				int num = androidJavaObject.Call<int>("getCount", new object[0]);
				for (int i = 0; i < num; i++)
				{
					AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("get", new object[] { i });
					if (androidJavaObject2 != null)
					{
						leaderboard = new Leaderboard(androidJavaObject2);
						break;
					}
				}
			}
			if (leaderboard == null)
			{
				Game.InvokeOnLeaderboardScoresLoadingFailed();
				return;
			}
			bool flag = true;
			foreach (Leaderboard leaderboard2 in Game._leaderboards)
			{
				if (leaderboard2.Id == leaderboard.Id)
				{
					flag = false;
					leaderboard = leaderboard2;
					break;
				}
			}
			if (flag)
			{
				Game._leaderboards.Add(leaderboard);
			}
			LeaderboardSpan leaderboardSpan = (LeaderboardSpan)Game.AndroidAdapter.Call<int>("getLeaderboardScoresSpan", new object[0]);
			LeaderboardCollection leaderboardCollection = (LeaderboardCollection)Game.AndroidAdapter.Call<int>("getLeaderboardScoresCollection", new object[0]);
			leaderboard.Data = new LeaderboardData(leaderboardSpan, leaderboardCollection);
			AndroidJavaObject androidJavaObject3 = Game.AndroidAdapter.Call<AndroidJavaObject>("getLeaderboardScoresData", new object[0]);
			if (androidJavaObject3 != null)
			{
				int num2 = androidJavaObject3.Call<int>("getCount", new object[0]);
				for (int j = 0; j < num2; j++)
				{
					AndroidJavaObject androidJavaObject4 = androidJavaObject.Call<AndroidJavaObject>("get", new object[] { j });
					if (androidJavaObject4 != null)
					{
						leaderboard.Data.Scores.Add(new LeaderboardScore(androidJavaObject4));
						break;
					}
				}
			}
			Game.InvokeOnLeaderboardScoresLoaded(leaderboard);
		}

		// Token: 0x04000023 RID: 35
		public static bool Verbose = true;

		// Token: 0x04000024 RID: 36
		private static List<Achievement> _achievements = new List<Achievement>();

		// Token: 0x04000025 RID: 37
		private static List<Leaderboard> _leaderboards = new List<Leaderboard>();

		// Token: 0x04000026 RID: 38
		private static AndroidJavaObject _androidAdapterJavaObject;

		// Token: 0x04000027 RID: 39
		private static AndroidJavaObject _gamesClientJavaObject;

		// Token: 0x04000028 RID: 40
		private static GameObject _androidAdapterGameObject;

		// Token: 0x04000029 RID: 41
		private static GpgAdapter _androidAdapterComponent;
	}
}
