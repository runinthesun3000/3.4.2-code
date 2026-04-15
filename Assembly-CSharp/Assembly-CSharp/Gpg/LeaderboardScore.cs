using System;
using UnityEngine;

namespace Gpg
{
	// Token: 0x0200000D RID: 13
	public class LeaderboardScore
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00012BE0 File Offset: 0x00010DE0
		public LeaderboardScore(AndroidJavaObject obj)
		{
			this.Rank = obj.Call<string>("getDisplayRank", new object[0]);
			this.Score = obj.Call<string>("getDisplayScore", new object[0]);
			this.ScoreHolderName = obj.Call<string>("getScoreHolderDisplayName", new object[0]);
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00002995 File Offset: 0x00000B95
		// (set) Token: 0x06000086 RID: 134 RVA: 0x0000299D File Offset: 0x00000B9D
		public string Rank { get; private set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000029A6 File Offset: 0x00000BA6
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000029AE File Offset: 0x00000BAE
		public string Score { get; private set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000029B7 File Offset: 0x00000BB7
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000029BF File Offset: 0x00000BBF
		public string ScoreHolderName { get; private set; }
	}
}
