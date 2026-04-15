using System;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x0200017F RID: 383
	public interface WalletListener
	{
		// Token: 0x0600098B RID: 2443
		void OnBalanceUpdated(int balance);

		// Token: 0x0600098C RID: 2444
		void OnCreditSuceeded(int id);

		// Token: 0x0600098D RID: 2445
		void OnDebitFailed(int id);

		// Token: 0x0600098E RID: 2446
		void OnDebitSuceeded(int id);

		// Token: 0x0600098F RID: 2447
		void OnOffersFetched();

		// Token: 0x06000990 RID: 2448
		void OnOfferPurchaseFailed(string error);

		// Token: 0x06000991 RID: 2449
		void OnOfferPurchaseSuceeded(Item item);

		// Token: 0x06000992 RID: 2450
		void OnOfferPurchaseCanceled();
	}
}
