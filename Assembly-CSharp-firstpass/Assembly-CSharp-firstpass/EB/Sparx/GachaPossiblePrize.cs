using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200019E RID: 414
	public class GachaPossiblePrize
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x00037894 File Offset: 0x00035A94
		public GachaPossiblePrize(Hashtable data = null)
		{
			this.Type = string.Empty;
			this.Data = string.Empty;
			if (data != null)
			{
				this.Type = Dot.String("type", data, string.Empty);
				this.Data = Dot.String("data", data, string.Empty);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0000B7A3 File Offset: 0x000099A3
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Type);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0000B7B3 File Offset: 0x000099B3
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x0000B7BB File Offset: 0x000099BB
		public string Type { get; private set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0000B7C4 File Offset: 0x000099C4
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0000B7CC File Offset: 0x000099CC
		public string Data { get; private set; }
	}
}
