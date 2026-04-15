using System;

namespace EB.Sparx
{
	// Token: 0x020001E9 RID: 489
	public class GameParams
	{
		// Token: 0x06000C89 RID: 3209 RVA: 0x0003D2E0 File Offset: 0x0003B4E0
		public GameParams(object obj)
		{
			this.ConnId = (uint)Dot.Long("connId", obj, 0L);
			this.GameId = Dot.Long("gameId", obj, 0L);
			this.Url = Dot.String("url", obj, string.Empty);
		}

		// Token: 0x04000869 RID: 2153
		public uint ConnId;

		// Token: 0x0400086A RID: 2154
		public long GameId;

		// Token: 0x0400086B RID: 2155
		public string Url;

		// Token: 0x0400086C RID: 2156
		public GameListener Listener;
	}
}
