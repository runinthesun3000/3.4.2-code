using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class SparxGameCenterManager : MonoBehaviour
{
	// Token: 0x06000ACC RID: 2764 RVA: 0x00038598 File Offset: 0x00036798
	private void OnAchievementChallengePlayerList(string playerString)
	{
		global::EB.Debug.Log("OnAchievementChallengePlayerList: " + playerString, new object[0]);
		object obj = JSON.Parse(playerString);
		this.emitter.Emit<object>("achievementChallengePlayers", obj);
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x000385D4 File Offset: 0x000367D4
	private void OnScoreChallengePlayerList(string playerString)
	{
		global::EB.Debug.Log("OnScoreChallengePlayerList: " + playerString, new object[0]);
		object obj = JSON.Parse(playerString);
		this.emitter.Emit<object>("scoreChallengePlayers", obj);
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x00038610 File Offset: 0x00036810
	private void OnActiveChallengeList(string challengeString)
	{
		global::EB.Debug.Log("OnActiveChallengeList: " + challengeString, new object[0]);
		object obj = JSON.Parse(challengeString);
		this.emitter.Emit<object>("activeChallenges", obj);
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x0003864C File Offset: 0x0003684C
	private void OnLeaderboardTitle(string dataString)
	{
		global::EB.Debug.Log("OnLeaderboardTitle: " + dataString, new object[0]);
		object obj = new Hashtable { { "data", dataString } };
		this.emitter.Emit<object>("leaderboardTitle", obj);
	}

	// Token: 0x04000759 RID: 1881
	public EventEmitter emitter = new EventEmitter();
}
