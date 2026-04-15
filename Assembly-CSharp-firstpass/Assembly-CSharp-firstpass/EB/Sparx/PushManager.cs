using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001C7 RID: 455
	public class PushManager : SubSystem, Updatable
	{
		// Token: 0x06000B8D RID: 2957 RVA: 0x0000C2AB File Offset: 0x0000A4AB
		public override void Initialize(Config config)
		{
			this._api = new PushAPI(base.Hub.ApiEndPoint);
			this._deffered = new Deferred(4);
			this._url = null;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00008FA5 File Offset: 0x000071A5
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0003A598 File Offset: 0x00038798
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0003A5AC File Offset: 0x000387AC
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("push", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnGetPushToken(null, hashtable);
			}
			else
			{
				this._api.GetPushToken(new Action<string, Hashtable>(this.OnGetPushToken));
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0003A608 File Offset: 0x00038808
		public void Update()
		{
			this._deffered.Dispatch();
			if (!this._gotToken)
			{
				string text = OtherLevelsSDK.readStringFromFile("AndroidToken");
				if (!string.IsNullOrEmpty(text))
				{
					OtherLevelsPlugin.Instance.deviceToken = text;
					this._gotToken = true;
				}
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0000C2D6 File Offset: 0x0000A4D6
		private void OnSentApplePushToken(string error)
		{
			if (!string.IsNullOrEmpty(error))
			{
				Debug.Log("failed to send push token  " + error, new object[0]);
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0000C2F9 File Offset: 0x0000A4F9
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0000C31F File Offset: 0x0000A51F
		public override void Dispose()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0003A654 File Offset: 0x00038854
		private void SetupSocket()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
			this._socket = new WebSocket();
			this._socket.OnConnect += this.OnConnect;
			this._socket.OnError += this.OnError;
			this._socket.OnMessage += this.OnMessage;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x000055D5 File Offset: 0x000037D5
		private void OnConnect()
		{
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0003A6C8 File Offset: 0x000388C8
		private void HandleMessage(string data)
		{
			Debug.Log("Got async message: " + data, new object[0]);
			try
			{
				object obj = JSON.Parse(data);
				string text = Dot.String("component", obj, string.Empty);
				string text2 = Dot.String("message", obj, string.Empty);
				object obj2 = Dot.Find("payload", obj);
				Manager manager = base.Hub.GetManager(text);
				if (manager != null)
				{
					manager.Async(text2, obj2);
				}
				else
				{
					Debug.LogError("Failed to find manager: " + text, new object[0]);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to parse async notification " + ex, new object[0]);
			}
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0003A78C File Offset: 0x0003898C
		private void OnMessage(string data)
		{
			this._deffered.Defer(new Action(delegate
			{
				this.HandleMessage(data);
			}), new object[0]);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0003A7CC File Offset: 0x000389CC
		private void OnError(string error)
		{
			this._deffered.Defer(new Action(delegate
			{
				Debug.Log("Lost connect to push server: " + error, new object[0]);
				Coroutines.SetTimeout(delegate
				{
					this.ConnectWebsocket();
				}, 1000);
			}), new object[0]);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0003A80C File Offset: 0x00038A0C
		private void ConnectWebsocket()
		{
			if (base.State != SubSystemState.Connected)
			{
				return;
			}
			if (this._socket == null)
			{
				this.SetupSocket();
			}
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._url, "io.sparx.push", null);
			}
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0003A860 File Offset: 0x00038A60
		private void OnGetPushToken(string error, Hashtable result)
		{
			string text = Dot.String("websocket", result, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				this._url = new Uri(text);
				base.State = SubSystemState.Connected;
				this.ConnectWebsocket();
			}
			else
			{
				base.State = SubSystemState.Error;
			}
		}

		// Token: 0x040007C8 RID: 1992
		private PushAPI _api;

		// Token: 0x040007C9 RID: 1993
		private WebSocket _socket;

		// Token: 0x040007CA RID: 1994
		private Deferred _deffered;

		// Token: 0x040007CB RID: 1995
		private Uri _url;

		// Token: 0x040007CC RID: 1996
		private bool _gotToken;
	}
}
