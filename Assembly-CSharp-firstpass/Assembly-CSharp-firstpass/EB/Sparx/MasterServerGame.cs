using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001F6 RID: 502
	public class MasterServerGame
	{
		// Token: 0x06000D06 RID: 3334 RVA: 0x0003E150 File Offset: 0x0003C350
		public MasterServerGame(object data)
		{
			this.Id = Dot.Long("id", data, 0L);
			this.PlayerCount = Dot.Integer("player_count", data, 0);
			this.MaxPlayers = Dot.Integer("max_players", data, 0);
			this.Attributes = Dot.Object("attributes", data, new Hashtable());
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x0000D346 File Offset: 0x0000B546
		// (set) Token: 0x06000D08 RID: 3336 RVA: 0x0000D34E File Offset: 0x0000B54E
		public long Id { get; private set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x0000D357 File Offset: 0x0000B557
		// (set) Token: 0x06000D0A RID: 3338 RVA: 0x0000D35F File Offset: 0x0000B55F
		public int PlayerCount { get; private set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0000D368 File Offset: 0x0000B568
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x0000D370 File Offset: 0x0000B570
		public int MaxPlayers { get; private set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0000D379 File Offset: 0x0000B579
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x0000D381 File Offset: 0x0000B581
		public Hashtable Attributes { get; private set; }

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003E1B0 File Offset: 0x0003C3B0
		public override string ToString()
		{
			return Debug.Format("[MasterServerGame: Id={0}, PlayerCount={1}, MaxPlayers={2}, Attributes={3}]", new object[] { this.Id, this.PlayerCount, this.MaxPlayers, this.Attributes });
		}
	}
}
