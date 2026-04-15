using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001DF RID: 479
	public class WalletConfig
	{
		// Token: 0x04000831 RID: 2097
		public WalletConfig.ReceiptPersistanceInterface ReceiptPersistance;

		// Token: 0x04000832 RID: 2098
		public WalletListener Listener;

		// Token: 0x04000833 RID: 2099
		public string IAPPublicKey = string.Empty;

		// Token: 0x020001E0 RID: 480
		public interface ReceiptPersistanceInterface
		{
			// Token: 0x06000C34 RID: 3124
			void AddPendingPurchaseReceipt(string receipt, string api);

			// Token: 0x06000C35 RID: 3125
			bool RemovePendingPurchaseReceipt(string receipt);

			// Token: 0x06000C36 RID: 3126
			Hashtable GetPendingPurchaseReceipts();
		}
	}
}
