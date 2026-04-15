using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200019D RID: 413
	public class GachaPickResult
	{
		// Token: 0x06000A5D RID: 2653 RVA: 0x000377A4 File Offset: 0x000359A4
		public GachaPickResult(Hashtable data = null)
		{
			if (data != null)
			{
				this.SoftCurrentToPay = Dot.Integer("softToPay", data, 0);
				this.XpToGive = Dot.Integer("xpToGive", data, 0);
				ArrayList arrayList = Dot.Array("items", data, null);
				if (arrayList != null)
				{
					List<GachaPickItem> list = new List<GachaPickItem>();
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						GachaPickItem gachaPickItem = new GachaPickItem(hashtable);
						list.Add(gachaPickItem);
					}
					this.Items = list.ToArray();
				}
				else
				{
					this.Items = new GachaPickItem[0];
				}
			}
			else
			{
				this.SoftCurrentToPay = 0;
				this.XpToGive = 0;
				this.Items = new GachaPickItem[0];
			}
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0000B741 File Offset: 0x00009941
		public override string ToString()
		{
			return string.Format("SoftCurrentToPay:{0} XpToGive:{1} Items #:{2}", this.SoftCurrentToPay, this.XpToGive, this.Items.Length);
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x0000B770 File Offset: 0x00009970
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x0000B778 File Offset: 0x00009978
		public int SoftCurrentToPay { get; private set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0000B781 File Offset: 0x00009981
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x0000B789 File Offset: 0x00009989
		public int XpToGive { get; private set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x0000B792 File Offset: 0x00009992
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x0000B79A File Offset: 0x0000999A
		public GachaPickItem[] Items { get; private set; }
	}
}
