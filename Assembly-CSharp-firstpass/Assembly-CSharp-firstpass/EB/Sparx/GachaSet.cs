using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB.Sparx
{
	// Token: 0x020001A1 RID: 417
	public class GachaSet
	{
		// Token: 0x06000A86 RID: 2694 RVA: 0x00037B64 File Offset: 0x00035D64
		public GachaSet(Hashtable data = null)
		{
			this.Version = string.Empty;
			this.Name = string.Empty;
			this.AttractImages = new List<string>();
			this.PossiblePrizes = new List<GachaPossiblePrize>();
			this.Boxes = new List<GachaBox>();
			if (data != null)
			{
				this.Version = Dot.String("version", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				ArrayList arrayList = Dot.Array("attracts", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						if (obj is string)
						{
							this.AttractImages.Add(obj as string);
						}
					}
					this.AttractImages.Reverse();
				}
				ArrayList arrayList2 = Dot.Array("possiblePrizes", data, null);
				if (arrayList2 != null)
				{
					foreach (object obj2 in arrayList2)
					{
						GachaPossiblePrize gachaPossiblePrize = new GachaPossiblePrize(obj2 as Hashtable);
						if (gachaPossiblePrize.IsValid)
						{
							this.PossiblePrizes.Add(gachaPossiblePrize);
						}
					}
					this.PossiblePrizes.Reverse();
				}
				ArrayList arrayList3 = Dot.Array("boxes", data, null);
				if (arrayList3 != null)
				{
					for (int i = 0; i < arrayList3.Count; i++)
					{
						GachaBox gachaBox = new GachaBox(i, arrayList3[i] as Hashtable);
						if (gachaBox.IsValid)
						{
							this.Boxes.Add(gachaBox);
						}
					}
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0000B902 File Offset: 0x00009B02
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && !string.IsNullOrEmpty(this.Version);
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00037D54 File Offset: 0x00035F54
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
			return string.Format("Name:{0} Boxes:{3} Attracts:{1} PossiblePrizes:{2}", new object[]
			{
				this.Name,
				string.Join(",", this.AttractImages.ToArray()),
				stringBuilder,
				this.Boxes.Count
			});
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0000B925 File Offset: 0x00009B25
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x0000B92D File Offset: 0x00009B2D
		public string Version { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0000B936 File Offset: 0x00009B36
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0000B93E File Offset: 0x00009B3E
		public string Name { get; private set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0000B947 File Offset: 0x00009B47
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x0000B94F File Offset: 0x00009B4F
		public List<string> AttractImages { get; private set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x0000B958 File Offset: 0x00009B58
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x0000B960 File Offset: 0x00009B60
		public List<GachaPossiblePrize> PossiblePrizes { get; private set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x0000B969 File Offset: 0x00009B69
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x0000B971 File Offset: 0x00009B71
		public List<GachaBox> Boxes { get; private set; }
	}
}
