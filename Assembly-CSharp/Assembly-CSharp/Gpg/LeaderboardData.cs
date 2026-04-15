using System;
using System.Collections.Generic;

namespace Gpg
{
	// Token: 0x0200000E RID: 14
	public class LeaderboardData
	{
		// Token: 0x0600008B RID: 139 RVA: 0x000029C8 File Offset: 0x00000BC8
		public LeaderboardData(LeaderboardSpan span, LeaderboardCollection collection)
		{
			this.Span = span;
			this.Collection = collection;
			this.Scores = new List<LeaderboardScore>();
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000029E9 File Offset: 0x00000BE9
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000029F1 File Offset: 0x00000BF1
		public LeaderboardSpan Span { get; private set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000029FA File Offset: 0x00000BFA
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002A02 File Offset: 0x00000C02
		public LeaderboardCollection Collection { get; private set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002A0B File Offset: 0x00000C0B
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002A13 File Offset: 0x00000C13
		public IList<LeaderboardScore> Scores { get; private set; }
	}
}
