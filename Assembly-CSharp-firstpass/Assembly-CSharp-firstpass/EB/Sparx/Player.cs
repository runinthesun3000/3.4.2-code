using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001F4 RID: 500
	public class Player
	{
		// Token: 0x06000CE4 RID: 3300 RVA: 0x0000D1AE File Offset: 0x0000B3AE
		public Player(Id uid, uint connId)
		{
			this.UserId = uid;
			this.PlayerId = connId;
			this.Attributes = new Hashtable();
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0003DF7C File Offset: 0x0003C17C
		public Player(object obj)
		{
			this.Attributes = new Hashtable();
			this.UserId = new Id(Dot.Find("uid", obj));
			this.PlayerId = Dot.UInteger("id", obj, this.PlayerId);
			this.Update(obj);
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0000D1CF File Offset: 0x0000B3CF
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0000D1D7 File Offset: 0x0000B3D7
		public Id UserId { get; private set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		public uint PlayerId { get; private set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0000D1F1 File Offset: 0x0000B3F1
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x0000D1F9 File Offset: 0x0000B3F9
		public Hashtable Attributes { get; private set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x0000D202 File Offset: 0x0000B402
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x0000D20A File Offset: 0x0000B40A
		public int Index { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0000D213 File Offset: 0x0000B413
		public bool IsHost
		{
			get
			{
				return this.Index == 0;
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0000D21E File Offset: 0x0000B41E
		public void Update(object obj)
		{
			this.Attributes = Dot.Object("attributes", obj, this.Attributes);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0000D237 File Offset: 0x0000B437
		public override string ToString()
		{
			return Debug.Format("[Player: Id={0}, ConnId={1}, Index={2}, Attributes={3}]", new object[] { this.UserId, this.PlayerId, this.Index, this.Attributes });
		}
	}
}
