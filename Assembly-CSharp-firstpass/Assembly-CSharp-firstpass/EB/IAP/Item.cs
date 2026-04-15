using System;
using System.Collections;

namespace EB.IAP
{
	// Token: 0x020000D7 RID: 215
	public class Item
	{
		// Token: 0x04000431 RID: 1073
		public string productId = string.Empty;

		// Token: 0x04000432 RID: 1074
		public float cost;

		// Token: 0x04000433 RID: 1075
		public int cents;

		// Token: 0x04000434 RID: 1076
		public string localizedCost = string.Empty;

		// Token: 0x04000435 RID: 1077
		public bool valid;

		// Token: 0x04000436 RID: 1078
		public bool show = true;

		// Token: 0x04000437 RID: 1079
		public ItemType type;

		// Token: 0x04000438 RID: 1080
		public int value;

		// Token: 0x04000439 RID: 1081
		public Hashtable info;

		// Token: 0x0400043A RID: 1082
		public string currencyCode = string.Empty;

		// Token: 0x0400043B RID: 1083
		public string localizedTitle = string.Empty;

		// Token: 0x0400043C RID: 1084
		public string localizedDesc = string.Empty;

		// Token: 0x0400043D RID: 1085
		public string developerPayload = string.Empty;
	}
}
