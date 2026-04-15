using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000144 RID: 324
	public class GameManagerAPI : IDisposable
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x0000A798 File Offset: 0x00008998
		public GameManagerAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0000A7B2 File Offset: 0x000089B2
		public void DisconnectEndPoints()
		{
			Coroutines.NextFrame(delegate
			{
				foreach (KeyValuePair<string, EndPoint> keyValuePair in this._masterServerEndpoints)
				{
					keyValuePair.Value.Dispose();
				}
				this._masterServerEndpoints.Clear();
			});
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00031C14 File Offset: 0x0002FE14
		private EndPoint GetEndPoint(MasterServer server)
		{
			EndPoint endPoint;
			if (this._masterServerEndpoints.TryGetValue(server.EndPoint, out endPoint))
			{
				return endPoint;
			}
			endPoint = server.CreateEndPoint();
			this._masterServerEndpoints.Add(server.EndPoint, endPoint);
			return endPoint;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00031C58 File Offset: 0x0002FE58
		public MasterServer[] ParseMasterServers(ArrayList arrayList)
		{
			List<MasterServer> list = new List<MasterServer>();
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					list.Add(new MasterServer(obj));
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00031CC8 File Offset: 0x0002FEC8
		public void GetMasterServers(Action<string, MasterServer[]> callback)
		{
			Request request = this._api.Get("/master/list");
			this._api.Service(request, delegate(Response r)
			{
				if (r.sucessful)
				{
					callback(null, this.ParseMasterServers(r.arrayList));
				}
				else
				{
					callback(r.localizedError, null);
				}
			});
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00031D14 File Offset: 0x0002FF14
		public void PingMasterServer(MasterServer server, Action<string, MasterServer> callback)
		{
			QosProbe qosProbe = new QosProbe(4, 2000, 128, server.Hostname, server.PingPort);
			qosProbe.OnComplete += delegate
			{
				Debug.Log("Probes complete " + qosProbe.AvgPing, new object[0]);
				server.Ping = qosProbe.AvgPing;
				if (qosProbe.Data != null && qosProbe.Data.Length > 0)
				{
					try
					{
						string @string = Encoding.GetString(qosProbe.Data);
						object obj2 = JSON.Parse(@string);
						server.GameCount = Dot.Integer("g", obj2, 0);
						server.PlayerCount = Dot.Integer("p", obj2, 0);
					}
					catch
					{
					}
				}
				callback(null, server);
				qosProbe.Dispose();
			};
			qosProbe.OnError += delegate(string obj)
			{
				callback(obj, server);
				qosProbe.Dispose();
			};
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00031D90 File Offset: 0x0002FF90
		public void JoinGame(MasterServer server, long gameId, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("joinGame", new ArrayList { gameId, playerAttributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		public void FindPrivateGame(string name, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/push/key-get");
			request.AddData("key", name);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00031E38 File Offset: 0x00030038
		public void ResetServer(MasterServer server, int maxPlayers, Hashtable attributes, Hashtable playerAttributes, string privateKey, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("resetServer", new ArrayList
			{
				new Hashtable
				{
					{ "max_players", maxPlayers },
					{ "attributes", attributes },
					{ "private", privateKey }
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00031EBC File Offset: 0x000300BC
		public void ListGames(MasterServer server, Hashtable attributes, Action<string, MasterServerGame[]> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("listGames", new ArrayList { attributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("List Games Error:" + err, new object[0]);
					callback(err, null);
					return;
				}
				List<MasterServerGame> list = new List<MasterServerGame>();
				ArrayList arrayList = (ArrayList)obj;
				foreach (object obj2 in arrayList)
				{
					list.Add(new MasterServerGame(obj2));
				}
				callback(null, list.ToArray());
			});
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00031F04 File Offset: 0x00030104
		public void FindGame(MasterServer server, Hashtable queryAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("find", new ArrayList { queryAttributes, playerAttributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00031F58 File Offset: 0x00030158
		public void FindOrCreateGame(MasterServer server, Hashtable queryAttributes, int maxPlayers, Hashtable resetAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("findOrCreate", new ArrayList
			{
				queryAttributes,
				new Hashtable
				{
					{ "max_players", maxPlayers },
					{ "attributes", resetAttributes }
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00031FD8 File Offset: 0x000301D8
		public void Dispose()
		{
			foreach (EndPoint endPoint in this._masterServerEndpoints.Values)
			{
				endPoint.Dispose();
			}
			this._masterServerEndpoints.Clear();
		}

		// Token: 0x040005DF RID: 1503
		private EndPoint _api;

		// Token: 0x040005E0 RID: 1504
		private Dictionary<string, EndPoint> _masterServerEndpoints = new Dictionary<string, EndPoint>();
	}
}
