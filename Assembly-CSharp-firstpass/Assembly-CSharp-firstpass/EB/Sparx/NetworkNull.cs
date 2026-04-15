using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001F1 RID: 497
	public class NetworkNull : Network
	{
		// Token: 0x06000CCE RID: 3278 RVA: 0x0000D0A6 File Offset: 0x0000B2A6
		public override void Connect(string url, uint connId)
		{
			this._connId = connId;
			base.DispatchConnect();
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0000D0B5 File Offset: 0x0000B2B5
		public override void Disconnect(bool now)
		{
			base.DispatchDisconnect(string.Empty);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003DB24 File Offset: 0x0003BD24
		public override void SendTo(uint playerId, Packet packet)
		{
			if (playerId == 0U)
			{
				if (packet.Channel == Channel.Manager_Reliable)
				{
					string utf8Data = packet.Utf8Data;
					string text = utf8Data;
					int num = utf8Data.IndexOf(':');
					object obj = null;
					if (num >= 0)
					{
						text = utf8Data.Substring(0, num);
						try
						{
							obj = JSON.Parse(utf8Data.Substring(num + 1));
						}
						catch
						{
						}
					}
					this.HandleGameCommand(text, obj);
				}
			}
			else if (playerId == this._connId)
			{
				base.DispatchReceive(playerId, packet);
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Broadcast(Packet packet)
		{
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Update()
		{
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0003DBB4 File Offset: 0x0003BDB4
		private Hashtable CreateLocalPlayer()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId.ToString();
			hashtable["id"] = this._connId;
			return hashtable;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0003DC00 File Offset: 0x0003BE00
		private void HandleGameCommand(string message, object payload)
		{
			switch (message)
			{
			case "hello":
				this.ReturnGameCommand("roster", new ArrayList { this.CreateLocalPlayer() });
				break;
			case "start":
				this.ReturnGameCommand(message, payload);
				break;
			case "ai":
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(this.CreateLocalPlayer());
				IEnumerator enumerator = AOT.GetEnumerator(payload);
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					arrayList.Add(obj);
				}
				this.ReturnGameCommand("roster", arrayList);
				break;
			}
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003DD00 File Offset: 0x0003BF00
		private void ReturnGameCommand(string message, object payload)
		{
			string text = message;
			if (payload != null)
			{
				text = text + ":" + JSON.Stringify(payload);
			}
			base.DispatchReceive(0U, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0003DD38 File Offset: 0x0003BF38
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000071A6 File Offset: 0x000053A6
		public override bool IsLocal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000892 RID: 2194
		private uint _connId;
	}
}
