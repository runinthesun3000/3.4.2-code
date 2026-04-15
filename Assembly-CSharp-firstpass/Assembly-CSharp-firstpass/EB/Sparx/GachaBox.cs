using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB.Sparx
{
	// Token: 0x020001A0 RID: 416
	public class GachaBox
	{
		// Token: 0x06000A71 RID: 2673 RVA: 0x000378F0 File Offset: 0x00035AF0
		public GachaBox(int index, Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Index = index;
			this.Token = string.Empty;
			this.Image = string.Empty;
			this.Multiplier = 0;
			this.PossiblePrizes = new List<GachaPossiblePrize>();
			if (data != null)
			{
				this.Name = Dot.String("name", data, string.Empty);
				this.Token = Dot.String("token", data, string.Empty);
				this.Image = Dot.String("image", data, string.Empty);
				this.Multiplier = Dot.Integer("multiplier", data, 0);
				ArrayList arrayList = Dot.Array("possiblePrizes", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						GachaPossiblePrize gachaPossiblePrize = new GachaPossiblePrize(obj as Hashtable);
						if (gachaPossiblePrize.IsValid)
						{
							this.PossiblePrizes.Add(gachaPossiblePrize);
						}
					}
				}
				this.SoftCurrency = new GachaBoxSpendInfo(Dot.Object("sc", data, null));
				this.HardCurrency = new GachaBoxSpendInfo(Dot.Object("hc", data, null));
				this.Tokens = new GachaBoxSpendInfo(Dot.Object("tokenc", data, null));
			}
			else
			{
				this.SoftCurrency = new GachaBoxSpendInfo(null);
				this.HardCurrency = new GachaBoxSpendInfo(null);
				this.Tokens = new GachaBoxSpendInfo(null);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0000B859 File Offset: 0x00009A59
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00037A84 File Offset: 0x00035C84
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (GachaPossiblePrize gachaPossiblePrize in this.PossiblePrizes)
			{
				stringBuilder.Append(gachaPossiblePrize.Type);
				stringBuilder.Append("->");
				stringBuilder.Append(gachaPossiblePrize.Data);
				stringBuilder.Append(",");
			}
			return string.Format("Name:{0} Index:{1} Multiplier:{2} SC:{3} HC:{4} Token:{5} PossiblePrizes:{6}", new object[] { this.Name, this.Index, this.Multiplier, this.SoftCurrency, this.HardCurrency, this.Tokens, stringBuilder });
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x0000B869 File Offset: 0x00009A69
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x0000B871 File Offset: 0x00009A71
		public string Name { get; private set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0000B87A File Offset: 0x00009A7A
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x0000B882 File Offset: 0x00009A82
		public int Index { get; private set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x0000B88B File Offset: 0x00009A8B
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x0000B893 File Offset: 0x00009A93
		public string Token { get; private set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x0000B89C File Offset: 0x00009A9C
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x0000B8A4 File Offset: 0x00009AA4
		public string Image { get; private set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x0000B8AD File Offset: 0x00009AAD
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x0000B8B5 File Offset: 0x00009AB5
		public int Multiplier { get; private set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x0000B8BE File Offset: 0x00009ABE
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x0000B8C6 File Offset: 0x00009AC6
		public GachaBoxSpendInfo SoftCurrency { get; private set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0000B8CF File Offset: 0x00009ACF
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x0000B8D7 File Offset: 0x00009AD7
		public GachaBoxSpendInfo HardCurrency { get; private set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x0000B8E0 File Offset: 0x00009AE0
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x0000B8E8 File Offset: 0x00009AE8
		public GachaBoxSpendInfo Tokens { get; private set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x0000B8F1 File Offset: 0x00009AF1
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x0000B8F9 File Offset: 0x00009AF9
		public List<GachaPossiblePrize> PossiblePrizes { get; private set; }
	}
}
