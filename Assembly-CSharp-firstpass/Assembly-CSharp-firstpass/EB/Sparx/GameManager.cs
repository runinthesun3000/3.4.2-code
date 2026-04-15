using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001AA RID: 426
	public class GameManager : SubSystem, Updatable
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x0000BC29 File Offset: 0x00009E29
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x0000BC31 File Offset: 0x00009E31
		public MasterServer[] MasterServers { get; private set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x0000BC3A File Offset: 0x00009E3A
		public MasterServer BestMasterServer
		{
			get
			{
				if (this.MasterServers.Length > 0)
				{
					return this.MasterServers[0];
				}
				return null;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0000BC54 File Offset: 0x00009E54
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0000BC5C File Offset: 0x00009E5C
		public Game Game { get; private set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00008FA5 File Offset: 0x000071A5
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00038694 File Offset: 0x00036894
		public override void Initialize(Config config)
		{
			this._config = config.GameManagerConfig;
			this._api = new GameManagerAPI(base.Hub.ApiEndPoint);
			this.MasterServers = new MasterServer[0];
			NetworkFactory.Register("null", typeof(NetworkNull));
			NetworkFactory.Register("ws", typeof(NetworkWS));
			NetworkFactory.Register("wss", typeof(NetworkWS));
			BugReport.OnBugReport += this.OnCrash;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0003871C File Offset: 0x0003691C
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00038730 File Offset: 0x00036930
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			ArrayList arrayList = Dot.Array("master", base.Hub.LoginManager.LoginData, null);
			if (arrayList != null)
			{
				this.OnGetMasterServers(null, this._api.ParseMasterServers(arrayList));
			}
			else
			{
				this.RefreshMasterServerList();
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0000BC65 File Offset: 0x00009E65
		public void Update()
		{
			if (this.Game != null)
			{
				this.Game.Update();
				if (this._config.Listener != null)
				{
					this._config.Listener.OnUpdate(this.Game);
				}
			}
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0000BCA3 File Offset: 0x00009EA3
		public override void Disconnect(bool isLogout)
		{
			if (!isLogout && this.Game != null && this.Game.Network.IsLocal)
			{
				return;
			}
			this.DestroyGameInternal(string.Empty);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0000BCD7 File Offset: 0x00009ED7
		private void OnCrash()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(true);
			}
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0000BCF0 File Offset: 0x00009EF0
		public override void Dispose()
		{
			this._api.Dispose();
			if (this.Game != null)
			{
				this.Game.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00038784 File Offset: 0x00036984
		public MasterServer GetMasterServer(string name)
		{
			foreach (MasterServer masterServer in this.MasterServers)
			{
				if (masterServer.Name == name)
				{
					return masterServer;
				}
			}
			return null;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x000387C4 File Offset: 0x000369C4
		public void ListGames(MasterServer server, Hashtable attributes, Action complete)
		{
			this._api.ListGames(server, attributes, delegate(string err, MasterServerGame[] games)
			{
				if (string.IsNullOrEmpty(err))
				{
					server.Games = games;
				}
				if (complete != null)
				{
					complete();
				}
			});
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00038804 File Offset: 0x00036A04
		public void FindGame(GameManager.FindGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindGame(walk.Server, pars.SearchAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0003884C File Offset: 0x00036A4C
		public void FindOrCreateGame(GameManager.FindOrCreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindOrCreateGame(walk.Server, pars.SearchAttributes, pars.MaxPlayers, pars.ResetAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00038894 File Offset: 0x00036A94
		public void DestroyGameSoon(string err)
		{
			Coroutines.NextFrame(delegate
			{
				this.DestroyGameInternal(err);
			});
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0000BD19 File Offset: 0x00009F19
		private void DestroyGameInternal(string error)
		{
			if (this.Game != null)
			{
				this._config.Listener.OnLeaveGame(this.Game, error);
				this.Game.Dispose();
				this.Game = null;
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0000BD4F File Offset: 0x00009F4F
		public void LeaveGame()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(false);
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0000BD68 File Offset: 0x00009F68
		public void RefreshMasterServerList()
		{
			this._api.GetMasterServers(new Action<string, MasterServer[]>(this.OnGetMasterServers));
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x000388C8 File Offset: 0x00036AC8
		public Game CreateLocalGame(GameManager.LocalCreateGameParams pars)
		{
			this.OnJoinGameResult(string.Empty, new Hashtable
			{
				{ "connId", 1 },
				{ "gameId", 1 },
				{ "url", "null://locahost" }
			});
			this.Game.SetAttributes(pars.Attributes);
			this.Game.SetAttributes(pars.CampaignAttributes);
			this.Game.HostPlayer.Update(new Hashtable { { "attributes", pars.PlayerAttributes } });
			if (pars.AIPlayers != null)
			{
				this.Game.SendGameCommand(0U, "ai", pars.AIPlayers);
			}
			return this.Game;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00038990 File Offset: 0x00036B90
		public void CreateOrJoinPrivateGame(string key, GameManager.CreateGameParams pars)
		{
			this._api.FindPrivateGame(key, delegate(string error, Hashtable game)
			{
				if (!string.IsNullOrEmpty(error))
				{
					this._config.Listener.OnJoinGameFailed(error);
					return;
				}
				long num = Dot.Long("gameId", game, 0L);
				string text = Dot.String("master", game, string.Empty);
				if (num <= 0L)
				{
					new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
					{
						pars.PlayerAttributes["ping"] = walk.Server.Ping;
						this._api.ResetServer(walk.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, key, new Action<string, object>(walk.OnResult));
					});
					return;
				}
				MasterServer masterServer = this.GetMasterServer(text);
				if (masterServer == null)
				{
					this._config.Listener.OnJoinGameFailed(Localizer.GetString("ID_SPARX_ERROR_MASTER_SERVER_UNKNOWN"));
					return;
				}
				this._api.JoinGame(masterServer, num, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
			});
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x000389D8 File Offset: 0x00036BD8
		public void CreateGame(MasterServer server, GameManager.CreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers obj)
			{
				this._api.ResetServer(obj.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, null, new Action<string, object>(obj.OnResult));
			});
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0000BD81 File Offset: 0x00009F81
		public void JoinGame(MasterServer server, GameManager.JoinGameParams pars)
		{
			this._api.JoinGame(server, pars.GameId, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00038A20 File Offset: 0x00036C20
		private void OnJoinGameResult(string err, object result)
		{
			long num = Dot.Long("gameId", result, 0L);
			if (!string.IsNullOrEmpty(err) || num == 0L)
			{
				Debug.LogError("Join game failed: " + err, new object[0]);
				if (!Localizer.GetString(err, out err))
				{
					err = Localizer.GetString("ID_SPARX_ERROR_JOIN_GAME");
				}
				this._config.Listener.OnJoinGameFailed(err);
				return;
			}
			Debug.Log("Connecting to game", new object[0]);
			this.Game = new Game(new GameParams(result)
			{
				Listener = this._config.Listener
			});
			this.Game.Connect();
			this._api.DisconnectEndPoints();
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00038AD8 File Offset: 0x00036CD8
		private void OnGetMasterServers(string error, MasterServer[] list)
		{
			if (!string.IsNullOrEmpty(error) || list.Length == 0)
			{
				Debug.LogError("Failed to get master server list!", new object[0]);
				base.FatalError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				return;
			}
			base.State = SubSystemState.Connected;
			if (this._config.PingEnabled)
			{
				this.MasterServers = list;
				this._pingsRemaining = this.MasterServers.Length;
				foreach (MasterServer masterServer in this.MasterServers)
				{
					this._api.PingMasterServer(masterServer, new Action<string, MasterServer>(this.OnPingResult));
				}
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00038B88 File Offset: 0x00036D88
		private void OnPingResult(string error, MasterServer server)
		{
			Debug.Log("Ping Result: " + server, new object[0]);
			this._pingsRemaining--;
			if (this._pingsRemaining == 0)
			{
				Debug.Log("Ping complete", new object[0]);
				Array.Sort<MasterServer>(this.MasterServers, (MasterServer m1, MasterServer m2) => m1.CompareTo(m2));
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0000BDA9 File Offset: 0x00009FA9
		private void OnListGames(string error, MasterServerGame[] result)
		{
			Debug.Log("OnListGames {0}, {1}", new object[] { error, result });
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0000BDC3 File Offset: 0x00009FC3
		public override void OnEnteredBackground()
		{
			if (this.Game != null && !this.Game.Network.IsLocal)
			{
				Debug.LogError("Entered Background, disconnecting game", new object[0]);
				this.Game.Disconnect(true);
			}
		}

		// Token: 0x0400075D RID: 1885
		private GameManagerAPI _api;

		// Token: 0x0400075E RID: 1886
		private GameManagerConfig _config;

		// Token: 0x0400075F RID: 1887
		private int _pingsRemaining;

		// Token: 0x020001AB RID: 427
		public struct CreateGameParams
		{
			// Token: 0x04000763 RID: 1891
			public int MaxPlayers;

			// Token: 0x04000764 RID: 1892
			public Hashtable Attributes;

			// Token: 0x04000765 RID: 1893
			public Hashtable PlayerAttributes;
		}

		// Token: 0x020001AC RID: 428
		public struct LocalCreateGameParams
		{
			// Token: 0x06000AF1 RID: 2801 RVA: 0x00038C04 File Offset: 0x00036E04
			public void AddAIPlayer(Hashtable attributes)
			{
				if (this.AIPlayers == null)
				{
					this.AIPlayers = new ArrayList();
				}
				Hashtable hashtable = new Hashtable();
				hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId;
				hashtable["id"] = (long)this.AIPlayers.Count + 10L;
				hashtable["attributes"] = attributes;
				this.AIPlayers.Add(hashtable);
			}

			// Token: 0x04000766 RID: 1894
			public Hashtable Attributes;

			// Token: 0x04000767 RID: 1895
			public Hashtable PlayerAttributes;

			// Token: 0x04000768 RID: 1896
			public ArrayList AIPlayers;

			// Token: 0x04000769 RID: 1897
			public Hashtable CampaignAttributes;
		}

		// Token: 0x020001AD RID: 429
		public struct JoinGameParams
		{
			// Token: 0x0400076A RID: 1898
			public long GameId;

			// Token: 0x0400076B RID: 1899
			public Hashtable PlayerAttributes;
		}

		// Token: 0x020001AE RID: 430
		public struct FindGameParams
		{
			// Token: 0x0400076C RID: 1900
			public Hashtable SearchAttributes;

			// Token: 0x0400076D RID: 1901
			public Hashtable PlayerAttributes;
		}

		// Token: 0x020001AF RID: 431
		public struct FindOrCreateGameParams
		{
			// Token: 0x0400076E RID: 1902
			public int MaxPlayers;

			// Token: 0x0400076F RID: 1903
			public Hashtable SearchAttributes;

			// Token: 0x04000770 RID: 1904
			public Hashtable ResetAttributes;

			// Token: 0x04000771 RID: 1905
			public Hashtable PlayerAttributes;
		}

		// Token: 0x020001B0 RID: 432
		private class WalkServers
		{
			// Token: 0x06000AF2 RID: 2802 RVA: 0x0000BE0A File Offset: 0x0000A00A
			public WalkServers(MasterServer[] servers, Action<string, object> onDone, Action<GameManager.WalkServers> onNext)
			{
				this._onDone = onDone;
				this._onNext = onNext;
				this._servers = servers;
				this._index = 0;
				this.Next(string.Empty);
			}

			// Token: 0x1700013F RID: 319
			// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x0000BE39 File Offset: 0x0000A039
			public MasterServer Server
			{
				get
				{
					return this._servers[this._index];
				}
			}

			// Token: 0x06000AF4 RID: 2804 RVA: 0x0000BE48 File Offset: 0x0000A048
			public void OnResult(string err, object result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this._index++;
					this.Next(err);
				}
				else
				{
					this._onDone(err, result);
				}
			}

			// Token: 0x06000AF5 RID: 2805 RVA: 0x00038C80 File Offset: 0x00036E80
			private void Next(string err)
			{
				if (this._index < this._servers.Length)
				{
					this._onNext(this);
				}
				else
				{
					if (string.IsNullOrEmpty(err))
					{
						err = "ID_SPARX_ERROR_NOFREEGAMES";
					}
					this._onDone(err, null);
				}
			}

			// Token: 0x04000772 RID: 1906
			private Action<string, object> _onDone;

			// Token: 0x04000773 RID: 1907
			private Action<GameManager.WalkServers> _onNext;

			// Token: 0x04000774 RID: 1908
			private MasterServer[] _servers;

			// Token: 0x04000775 RID: 1909
			private int _index;
		}
	}
}
