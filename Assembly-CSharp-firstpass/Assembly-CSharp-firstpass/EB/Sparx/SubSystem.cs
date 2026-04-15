using System;

namespace EB.Sparx
{
	// Token: 0x020001D5 RID: 469
	public abstract class SubSystem : Manager
	{
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x0000C5E8 File Offset: 0x0000A7E8
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		public SubSystemState State { get; set; }

		// Token: 0x06000BF2 RID: 3058
		public abstract void Connect();

		// Token: 0x06000BF3 RID: 3059
		public abstract void Disconnect(bool isLogout);

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0000C5F9 File Offset: 0x0000A7F9
		protected void FatalError(string error)
		{
			Debug.LogError("SubSystem Error: {0}", new object[] { error });
			this.State = SubSystemState.Error;
			base.Hub.FatalError(error);
		}
	}
}
