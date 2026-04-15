using System;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020000D8 RID: 216
	public class Transaction
	{
		// Token: 0x0400043E RID: 1086
		public string transactionId = string.Empty;

		// Token: 0x0400043F RID: 1087
		public string productId = string.Empty;

		// Token: 0x04000440 RID: 1088
		public string payload = string.Empty;

		// Token: 0x04000441 RID: 1089
		public string signature = string.Empty;

		// Token: 0x04000442 RID: 1090
		public string platform = Device.MobilePlatform;
	}
}
