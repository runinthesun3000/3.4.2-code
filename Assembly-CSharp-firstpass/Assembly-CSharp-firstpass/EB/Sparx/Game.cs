using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001EA RID: 490
	public class Game : IDisposable
	{
		// Token: 0x06000C8A RID: 3210 RVA: 0x0003D330 File Offset: 0x0003B530
		public Game(GameParams pars)
		{
			this._pars = pars;
			this._network = NetworkFactory.Create(pars.Url);
			this._network.OnConnect += this.OnNetworkConnect;
			this._network.OnError += this.OnNetworkError;
			this._network.OnReceive += this.OnNetworkReceive;
			this._network.OnDisconnect += this.OnNetworkDisconnect;
			Screen.sleepTimeout = -1;
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0000CCB8 File Offset: 0x0000AEB8
		public Player LocalPlayer
		{
			get
			{
				return this._local;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		public Player HostPlayer
		{
			get
			{
				return (this._players.Count <= 0) ? null : this._players[0];
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0000CCE5 File Offset: 0x0000AEE5
		public List<Player> Players
		{
			get
			{
				return this._players;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x0000CCED File Offset: 0x0000AEED
		public Hashtable Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x0000CCF5 File Offset: 0x0000AEF5
		public bool Connected
		{
			get
			{
				return this._sentJoin;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0000CCFD File Offset: 0x0000AEFD
		public long Id
		{
			get
			{
				return this._pars.GameId;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0000CD0A File Offset: 0x0000AF0A
		public bool IsHost
		{
			get
			{
				return this._local != null && this._local.IsHost;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0000CD28 File Offset: 0x0000AF28
		public bool Started
		{
			get
			{
				return this._started;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0000CD30 File Offset: 0x0000AF30
		public string PrivateKey
		{
			get
			{
				return this._privateKey;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0000CD38 File Offset: 0x0000AF38
		public bool IsPrivate
		{
			get
			{
				return !string.IsNullOrEmpty(this._privateKey);
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0000CD48 File Offset: 0x0000AF48
		public NetworkStats Stats
		{
			get
			{
				return this._network.Stats;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0000CD55 File Offset: 0x0000AF55
		public Network Network
		{
			get
			{
				return this._network;
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0000CD5D File Offset: 0x0000AF5D
		public void Connect()
		{
			this._network.Connect(this._pars.Url, this._pars.ConnId);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0000CD80 File Offset: 0x0000AF80
		public void Update()
		{
			this._network.Update();
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0000CD8D File Offset: 0x0000AF8D
		public void Disconnect(bool now)
		{
			this._wantDisconnect = true;
			this._network.Disconnect(now);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0000CDA2 File Offset: 0x0000AFA2
		public void LeaveGame(string message)
		{
			this._disconnectMessage = message;
			this.Disconnect(false);
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0000CDB2 File Offset: 0x0000AFB2
		public void Dispose()
		{
			this._network.Dispose();
			Screen.sleepTimeout = -2;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0000CDC6 File Offset: 0x0000AFC6
		public virtual void Start()
		{
			if (this.IsHost && !this._started && !this._sentStart)
			{
				this._sentStart = true;
				this.SendGameCommand(0U, "start", null);
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0000CDFD File Offset: 0x0000AFFD
		public virtual void End()
		{
			if (this.IsHost && this._started && !this._sentEnd)
			{
				this._sentEnd = true;
				this.SendGameCommand(0U, "end", null);
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0003D3E0 File Offset: 0x0003B5E0
		public Player GetPlayer(uint playerId)
		{
			foreach (Player player in this._players)
			{
				if (player.PlayerId == playerId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0003D44C File Offset: 0x0003B64C
		public Player GetPlayer(Id userId)
		{
			foreach (Player player in this._players)
			{
				if (player.UserId == userId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0003D4BC File Offset: 0x0003B6BC
		public void SetAttributes(Hashtable values)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "attributes", values);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this._attributes[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0000CE34 File Offset: 0x0000B034
		public void UpdatePlayerAttributes(Hashtable values)
		{
			if (this.LocalPlayer != null)
			{
				Dot.DeepCopy(values, this.LocalPlayer.Attributes);
			}
			this.SendGameCommand(0U, "playerattributes", values);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0003D544 File Offset: 0x0003B744
		public void SendTo(uint playerId, Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.SendTo(playerId, packet);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0003D568 File Offset: 0x0003B768
		public void Broadcast(Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.Broadcast(packet);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0003D58C File Offset: 0x0003B78C
		public void SendGameCommand(uint playerId, string command, object data)
		{
			string text = command;
			if (data != null)
			{
				text = text + ":" + JSON.Stringify(data);
			}
			this._network.SendTo(playerId, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0000CE60 File Offset: 0x0000B060
		public void KickPlayer(uint playerId)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "kick", playerId);
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0003D5C8 File Offset: 0x0003B7C8
		private void OnReceiveGameCommand(uint playerId, string command, object data)
		{
			Debug.Log("Got game command {0} {1}", new object[] { command, data });
			switch (command)
			{
			case "private":
				this._privateKey = data.ToString();
				break;
			case "attributes":
				if (data is Hashtable)
				{
					Debug.Log("Updating attributes", new object[0]);
					this._attributes = new Hashtable((Hashtable)data);
					if (this._sentJoin)
					{
						this._pars.Listener.OnAttributesUpdated(this);
					}
				}
				break;
			case "roster":
			{
				ArrayList arrayList = (ArrayList)data;
				List<Player> list = new List<Player>();
				List<Player> list2 = new List<Player>();
				List<Player> list3 = new List<Player>();
				foreach (object obj in arrayList)
				{
					Player player = new Player(obj);
					Player player2 = this.GetPlayer(player.PlayerId);
					if (player2 == null)
					{
						list2.Add(player);
					}
					else
					{
						player2.Update(obj);
						player = player2;
					}
					list.Add(player);
				}
				List<Player> players = this._players;
				this._players = list;
				foreach (Player player3 in players)
				{
					if (this.GetPlayer(player3.PlayerId) == null)
					{
						list3.Add(player3);
					}
				}
				for (int i = 0; i < this._players.Count; i++)
				{
					this._players[i].Index = i;
				}
				if (this._sentJoin)
				{
					foreach (Player player4 in list3)
					{
						this._pars.Listener.OnPlayerLeft(this, player4);
					}
					foreach (Player player5 in list2)
					{
						this._pars.Listener.OnPlayerJoined(this, player5);
					}
				}
				else
				{
					this._sentJoin = true;
					this._local = this.GetPlayer(this._pars.ConnId);
					this._pars.Listener.OnJoinedGame(this);
				}
				break;
			}
			case "start":
				this._sentEnd = false;
				this._started = true;
				this._pars.Listener.OnGameStarted(this);
				break;
			case "end":
				this._sentStart = false;
				this._started = false;
				this._pars.Listener.OnGameEnded(this);
				break;
			case "kick":
				this._disconnectMessage = "ID_SPARX_ERROR_GAME_KICKED";
				this.Disconnect(false);
				break;
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0000CE7F File Offset: 0x0000B07F
		private void OnNetworkConnect()
		{
			Debug.Log("Network connected, sending hello", new object[0]);
			this.SendGameCommand(0U, "hello", null);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0003D984 File Offset: 0x0003BB84
		private void OnNetworkReceive(uint playerId, Packet packet)
		{
			switch (packet.Channel)
			{
			case Channel.Manager_Reliable:
			case Channel.Manager_Unreliable:
			{
				string text = packet.Utf8Data;
				object obj = null;
				int num = text.IndexOf(':');
				if (num > 0)
				{
					obj = JSON.Parse(text.Substring(num + 1));
					text = text.Substring(0, num);
				}
				this.OnReceiveGameCommand(playerId, text, obj);
				break;
			}
			case Channel.Game_Reliable:
			case Channel.Game_UnReliable:
			{
				Player player = this.GetPlayer(playerId);
				this._pars.Listener.OnReceive(this, player, packet);
				break;
			}
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0003DA14 File Offset: 0x0003BC14
		private void OnNetworkDisconnect(string message)
		{
			Debug.Log("OnNetworkDisconnect: " + message, new object[0]);
			if (!string.IsNullOrEmpty(this._disconnectMessage))
			{
				message = Localizer.GetString(this._disconnectMessage);
			}
			else if (!this._wantDisconnect)
			{
				message = Localizer.GetString("ID_SPARX_ERROR_GAME_LOST_CONNECTION");
			}
			Hub.Instance.GameManager.DestroyGameSoon(message);
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0000CE9E File Offset: 0x0000B09E
		private void OnNetworkError(string error)
		{
			Debug.LogError("OnNetworkError: " + error, new object[0]);
			Hub.Instance.GameManager.DestroyGameSoon(error);
		}

		// Token: 0x0400086D RID: 2157
		private readonly GameParams _pars;

		// Token: 0x0400086E RID: 2158
		private Network _network;

		// Token: 0x0400086F RID: 2159
		private List<Player> _players = new List<Player>();

		// Token: 0x04000870 RID: 2160
		private Player _local;

		// Token: 0x04000871 RID: 2161
		private Hashtable _attributes = new Hashtable();

		// Token: 0x04000872 RID: 2162
		private bool _sentJoin;

		// Token: 0x04000873 RID: 2163
		private bool _sentStart;

		// Token: 0x04000874 RID: 2164
		private bool _sentEnd;

		// Token: 0x04000875 RID: 2165
		private bool _started;

		// Token: 0x04000876 RID: 2166
		private string _disconnectMessage = string.Empty;

		// Token: 0x04000877 RID: 2167
		private bool _wantDisconnect;

		// Token: 0x04000878 RID: 2168
		private string _privateKey;
	}
}
