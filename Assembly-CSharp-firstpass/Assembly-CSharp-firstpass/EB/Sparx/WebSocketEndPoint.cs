using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001E7 RID: 487
	public class WebSocketEndPoint : HttpEndPoint
	{
		// Token: 0x06000C7E RID: 3198 RVA: 0x0003D19C File Offset: 0x0003B39C
		public WebSocketEndPoint(string endPoint, EndPointOptions options)
			: base(WebSocketEndPoint.MakeHttpEndpoint(endPoint), options)
		{
			this._wsUrl = new Uri(endPoint);
			this._socket = new TalkWebSocket();
			this._socket.ActivityTimeout = options.ActivityTimeout;
			this._socket.OnError += this.OnError;
			if (options.KeepAlive)
			{
				this.ConnectIfNeeded();
			}
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0000CC08 File Offset: 0x0000AE08
		private static string MakeHttpEndpoint(string endPoint)
		{
			return endPoint.Replace("wss://", "https://").Replace("ws://", "http://");
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0000CC29 File Offset: 0x0000AE29
		public override void Dispose()
		{
			base.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0003D214 File Offset: 0x0003B414
		private void OnError(string error)
		{
			if (base.Options.KeepAlive)
			{
				this._deferred.Defer(new Action(delegate
				{
					Coroutines.SetTimeout(delegate
					{
						Debug.Log("Reconnecting", new object[0]);
						this.ConnectIfNeeded();
					}, 1000);
				}), new object[0]);
			}
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0003D254 File Offset: 0x0003B454
		private void ConnectIfNeeded()
		{
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._wsUrl, base.Options.Protocol, base.Options.Key);
			}
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0000CC4E File Offset: 0x0000AE4E
		public override void Update()
		{
			base.Update();
			this._deferred.Dispatch();
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0003D2A0 File Offset: 0x0003B4A0
		public override void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			this.ConnectIfNeeded();
			this._socket.RPC(name, args, delegate(string err, object result)
			{
				this._deferred.Defer(callback, new object[] { err, result });
			});
		}

		// Token: 0x04000864 RID: 2148
		private TalkWebSocket _socket;

		// Token: 0x04000865 RID: 2149
		private Deferred _deferred = new Deferred(8);

		// Token: 0x04000866 RID: 2150
		private Uri _wsUrl;
	}
}
