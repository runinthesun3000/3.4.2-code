using System;
using UnityEngine;

// Token: 0x02000008 RID: 8
public class GpgAdapter : MonoBehaviour
{
	// Token: 0x0600007D RID: 125 RVA: 0x000028C3 File Offset: 0x00000AC3
	public void onConnected(string status)
	{
		Debug.Log("GpgAdapter.onConnected: " + status);
		this.OnConnected(status);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000028E1 File Offset: 0x00000AE1
	public void onDisconnected(string status)
	{
		Debug.Log("GpgAdapter.onDisconnected: " + status);
		this.OnDisconnected(status);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x000028FF File Offset: 0x00000AFF
	public void onConnectionFailed(string status)
	{
		Debug.Log("GpgAdapter.onConnectionFailed: " + status);
		this.OnConnectionFailed(status);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x0000291D File Offset: 0x00000B1D
	public void onAchievementsLoaded(string status)
	{
		Debug.Log("GpgAdapter.onAchievementsLoaded: " + status);
		this.OnAchievementsLoaded(status);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x0000293B File Offset: 0x00000B3B
	public void onLeaderboardMetadataLoaded(string status)
	{
		Debug.Log("GpgAdapter.onLeaderboardMetadataLoaded: " + status);
		this.OnLeaderboardMetadataLoaded(status);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00002959 File Offset: 0x00000B59
	public void onLeaderboardScoresLoaded(string status)
	{
		Debug.Log("GpgAdapter.onLeaderboardScoresLoaded: " + status);
		this.OnLeaderboardScoresLoaded(status);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00002977 File Offset: 0x00000B77
	public void onGamesLoaded(string status)
	{
		Debug.Log("GpgAdapter.onGamesLoaded: " + status);
		this.OnGamesLoaded(status);
	}

	// Token: 0x0400003B RID: 59
	public Action<string> OnConnected;

	// Token: 0x0400003C RID: 60
	public Action<string> OnDisconnected;

	// Token: 0x0400003D RID: 61
	public Action<string> OnConnectionFailed;

	// Token: 0x0400003E RID: 62
	public Action<string> OnAchievementsLoaded;

	// Token: 0x0400003F RID: 63
	public Action<string> OnLeaderboardMetadataLoaded;

	// Token: 0x04000040 RID: 64
	public Action<string> OnLeaderboardScoresLoaded;

	// Token: 0x04000041 RID: 65
	public Action<string> OnGamesLoaded;
}
