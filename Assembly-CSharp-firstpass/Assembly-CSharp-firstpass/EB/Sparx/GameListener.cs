using System;

namespace EB.Sparx
{
	// Token: 0x0200017B RID: 379
	public interface GameListener
	{
		// Token: 0x06000976 RID: 2422
		void OnJoinedGame(Game game);

		// Token: 0x06000977 RID: 2423
		void OnLeaveGame(Game game, string reason);

		// Token: 0x06000978 RID: 2424
		void OnPlayerJoined(Game game, Player player);

		// Token: 0x06000979 RID: 2425
		void OnPlayerLeft(Game game, Player player);

		// Token: 0x0600097A RID: 2426
		void OnAttributesUpdated(Game game);

		// Token: 0x0600097B RID: 2427
		void OnReceive(Game game, Player player, Packet packet);

		// Token: 0x0600097C RID: 2428
		void OnGameStarted(Game game);

		// Token: 0x0600097D RID: 2429
		void OnGameEnded(Game game);

		// Token: 0x0600097E RID: 2430
		void OnJoinGameFailed(string err);

		// Token: 0x0600097F RID: 2431
		void OnUpdate(Game game);
	}
}
