using System;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001F2 RID: 498
	public class NetworkWS : Network
	{
		// Token: 0x06000CD8 RID: 3288 RVA: 0x0000D0C2 File Offset: 0x0000B2C2
		public NetworkWS()
		{
			this._deferred = new Deferred(4);
			this._sendBuffer = new Buffer(65536);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0000D0E6 File Offset: 0x0000B2E6
		public override void Dispose()
		{
			this._deferred.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0000D10F File Offset: 0x0000B30F
		public override void Update()
		{
			this._deferred.Dispatch();
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0003DD50 File Offset: 0x0003BF50
		public override void Connect(string url, uint connId)
		{
			Debug.Log("Connecting to " + url, new object[0]);
			byte[] bytes = BitConverter.GetBytes(connId);
			this._socket = new WebSocket();
			this._socket.OnData += this.OnSocketReceive;
			this._socket.OnConnect += this.OnSocketConnect;
			this._socket.OnError += this.OnSocketError;
			this._socket.ConnectAsync(new Uri(url), "io.sparx.game", bytes);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0000D11C File Offset: 0x0000B31C
		public override void Disconnect(bool now)
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
				base.DispatchDisconnect(string.Empty);
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0003DDE4 File Offset: 0x0003BFE4
		public override void SendTo(uint playerId, Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			if (playerId != 0U)
			{
				b |= 64;
				this._sendBuffer.WriteByte(b);
				this._sendBuffer.WriteUInt32LE(playerId);
			}
			else
			{
				this._sendBuffer.WriteByte(b);
			}
			this._sendBuffer.WriteBuffer(packet.Data);
			this._socket.SendBinary(this._sendBuffer);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0003DE60 File Offset: 0x0003C060
		public override void Broadcast(Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			b |= 128;
			this._sendBuffer.WriteByte(b);
			this._sendBuffer.WriteBuffer(packet.Data);
			this._socket.SendBinary(this._sendBuffer);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0000D146 File Offset: 0x0000B346
		private void OnSocketError(string error)
		{
			Debug.LogError("Socket error!: " + error, new object[0]);
			this._deferred.Defer(new Action<string>(base.DispatchError), new object[] { error });
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0000D17F File Offset: 0x0000B37F
		private void OnSocketConnect()
		{
			Debug.Log("NetworkWS: Connected", new object[0]);
			this._deferred.Defer(new Action(base.DispatchConnect), new object[0]);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0003DEBC File Offset: 0x0003C0BC
		private void OnSocketReceive(byte[] data)
		{
			try
			{
				Buffer buffer = new Buffer(data, false);
				byte b = buffer.ReadByte();
				byte b2 = b & 15;
				uint num = 0U;
				if ((b & 64) != 0)
				{
					num = buffer.ReadUInt32LE();
				}
				Buffer buffer2 = buffer.Remaining();
				Packet packet = new Packet((Channel)b2, buffer2);
				this._deferred.Defer(new Action<uint, Packet>(base.DispatchReceive), new object[] { num, packet });
			}
			catch (Exception ex)
			{
				this._deferred.Defer(new Action<string>(base.DispatchError), new object[] { "error occured decoding packet : " + ex.ToString() });
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0003DD38 File Offset: 0x0003BF38
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x00008FA5 File Offset: 0x000071A5
		public override bool IsLocal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000894 RID: 2196
		private WebSocket _socket;

		// Token: 0x04000895 RID: 2197
		private Deferred _deferred;

		// Token: 0x04000896 RID: 2198
		private Buffer _sendBuffer;

		// Token: 0x020001F3 RID: 499
		private enum PacketMask
		{
			// Token: 0x04000898 RID: 2200
			None,
			// Token: 0x04000899 RID: 2201
			Broadcast = 128,
			// Token: 0x0400089A RID: 2202
			Player = 64,
			// Token: 0x0400089B RID: 2203
			Channel = 15
		}
	}
}
