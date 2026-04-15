using System;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020000D5 RID: 213
	public class Config
	{
		// Token: 0x04000426 RID: 1062
		public string PublicKey = string.Empty;

		// Token: 0x04000427 RID: 1063
		public Action<Transaction> Verify;

		// Token: 0x04000428 RID: 1064
		public Action OnEnumerate;

		// Token: 0x04000429 RID: 1065
		public Action<string> OnPurchaseFailed;

		// Token: 0x0400042A RID: 1066
		public Action OnPurchaseCanceled;

		// Token: 0x0400042B RID: 1067
		public WalletConfig.ReceiptPersistanceInterface ReceiptPersistance;
	}
}
