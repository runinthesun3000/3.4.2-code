using System;
using UnityEngine;

namespace Gpg
{
	// Token: 0x0200000F RID: 15
	public class Leaderboard
	{
		// Token: 0x06000092 RID: 146 RVA: 0x00012C38 File Offset: 0x00010E38
		public Leaderboard(AndroidJavaObject obj)
		{
			this.Id = obj.Call<string>("getLeaderboardId", new object[0]);
			this.DisplayName = obj.Call<string>("getDisplayName", new object[0]);
			this.ScoreOrder = (LeaderboardScoreOrder)obj.Call<int>("getScoreOrder", new object[0]);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00002A1C File Offset: 0x00000C1C
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00002A24 File Offset: 0x00000C24
		public string Id { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002A2D File Offset: 0x00000C2D
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002A35 File Offset: 0x00000C35
		public string DisplayName { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002A3E File Offset: 0x00000C3E
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002A46 File Offset: 0x00000C46
		public LeaderboardScoreOrder ScoreOrder { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002A4F File Offset: 0x00000C4F
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002A57 File Offset: 0x00000C57
		public LeaderboardData Data { get; internal set; }

		// Token: 0x0600009B RID: 155 RVA: 0x00012C90 File Offset: 0x00010E90
		public override string ToString()
		{
			string text = "[Leaderboard " + this.DisplayName;
			text = text + ", " + this.ScoreOrder;
			return text + "]";
		}
	}
}
