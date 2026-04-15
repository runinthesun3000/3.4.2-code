using System;
using Gpg;
using UnityEngine;

// Token: 0x02000005 RID: 5
public class AchievementsExample : MonoBehaviour
{
	// Token: 0x06000017 RID: 23 RVA: 0x000118F8 File Offset: 0x0000FAF8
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
		Game.OnAchievementsLoaded += delegate
		{
			Debug.Log("Achievements loaded:");
			foreach (Achievement achievement2 in Game.Achievements)
			{
				Debug.Log("  " + achievement2);
			}
		};
		Game.OnAchievementsLoadingFailed += delegate
		{
			Debug.LogWarning("Achievements loading failed");
		};
		Game.OnAchievementChanged += delegate(Achievement achievement)
		{
			Debug.Log("Achievement changed: " + achievement);
		};
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000119D4 File Offset: 0x0000FBD4
	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(10f, 10f, (float)(Screen.width - 20), (float)(Screen.height - 20)));
		GUI.skin.button.fixedHeight = (float)((Screen.height - 20) / 10);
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
			if (GUILayout.Button("Show Achievements", new GUILayoutOption[0]))
			{
				Game.ShowAchievements();
			}
			if (GUILayout.Button("Load Achievements", new GUILayoutOption[0]))
			{
				Game.LoadAchievements();
			}
			if (this.HiddenAchievementId != string.Empty && GUILayout.Button("Reveal Achievement", new GUILayoutOption[0]))
			{
				Game.RevealAchievement(this.HiddenAchievementId);
			}
			if (this.RegularAchievementId != string.Empty && GUILayout.Button("Unlock Achievement", new GUILayoutOption[0]))
			{
				Game.UnlockAchievement(this.RegularAchievementId);
			}
			if (this.IncrementalAchievementId != string.Empty && GUILayout.Button("Increment Achievement", new GUILayoutOption[0]))
			{
				Game.IncrementAchievement(this.IncrementalAchievementId, 1);
			}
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

	// Token: 0x04000010 RID: 16
	public string RegularAchievementId = string.Empty;

	// Token: 0x04000011 RID: 17
	public string HiddenAchievementId = string.Empty;

	// Token: 0x04000012 RID: 18
	public string IncrementalAchievementId = string.Empty;
}
