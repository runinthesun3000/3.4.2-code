using System;

namespace EB.Sparx
{
	// Token: 0x020001EF RID: 495
	public abstract class Network : IDisposable
	{
		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000CB6 RID: 3254 RVA: 0x0000CF3A File Offset: 0x0000B13A
		// (remove) Token: 0x06000CB7 RID: 3255 RVA: 0x0000CF53 File Offset: 0x0000B153
		public event Action OnConnect;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000CB8 RID: 3256 RVA: 0x0000CF6C File Offset: 0x0000B16C
		// (remove) Token: 0x06000CB9 RID: 3257 RVA: 0x0000CF85 File Offset: 0x0000B185
		public event Action<string> OnDisconnect;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000CBA RID: 3258 RVA: 0x0000CF9E File Offset: 0x0000B19E
		// (remove) Token: 0x06000CBB RID: 3259 RVA: 0x0000CFB7 File Offset: 0x0000B1B7
		public event Action<string> OnError;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000CBC RID: 3260 RVA: 0x0000CFD0 File Offset: 0x0000B1D0
		// (remove) Token: 0x06000CBD RID: 3261 RVA: 0x0000CFE9 File Offset: 0x0000B1E9
		public event Action<uint, Packet> OnReceive;

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000CBE RID: 3262
		public abstract NetworkStats Stats { get; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000CBF RID: 3263
		public abstract bool IsLocal { get; }

		// Token: 0x06000CC0 RID: 3264
		public abstract void Connect(string url, uint connId);

		// Token: 0x06000CC1 RID: 3265
		public abstract void Disconnect(bool now);

		// Token: 0x06000CC2 RID: 3266
		public abstract void SendTo(uint playerId, Packet packet);

		// Token: 0x06000CC3 RID: 3267
		public abstract void Broadcast(Packet packet);

		// Token: 0x06000CC4 RID: 3268
		public abstract void Update();

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0000D002 File Offset: 0x0000B202
		public virtual void Dispose()
		{
			this.OnConnect = null;
			this.OnDisconnect = null;
			this.OnError = null;
			this.OnReceive = null;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0000D020 File Offset: 0x0000B220
		protected void DispatchConnect()
		{
			if (this.OnConnect != null)
			{
				this.OnConnect();
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0000D038 File Offset: 0x0000B238
		protected void DispatchDisconnect(string reason)
		{
			if (this.OnDisconnect != null)
			{
				this.OnDisconnect(reason);
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0000D051 File Offset: 0x0000B251
		protected void DispatchError(string error)
		{
			if (this.OnError != null)
			{
				this.OnError(error);
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0000D06A File Offset: 0x0000B26A
		protected void DispatchReceive(uint playerId, Packet packet)
		{
			if (this.OnReceive != null)
			{
				this.OnReceive(playerId, packet);
			}
		}

		// Token: 0x04000889 RID: 2185
		public const uint HostId = 0U;

		// Token: 0x0400088A RID: 2186
		public const uint BroadcastId = 4294967295U;

		// Token: 0x0400088B RID: 2187
		public const uint NpcId = 10U;

		// Token: 0x0400088C RID: 2188
		public const uint NpcIdLast = 20U;
	}
}
