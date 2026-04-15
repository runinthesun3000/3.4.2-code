using System;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000179 RID: 377
	public class DefaultWalletListener : WalletListener
	{
		// Token: 0x0600096A RID: 2410 RVA: 0x0000AF6D File Offset: 0x0000916D
		public void OnBalanceUpdated(int balance)
		{
			Util.BroadcastMessage("OnBalanceUpdated", balance);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0000AF7F File Offset: 0x0000917F
		public void OnCreditSuceeded(int id)
		{
			Util.BroadcastMessage("OnCreditSuceeded", id);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0000AF91 File Offset: 0x00009191
		public void OnDebitFailed(int id)
		{
			Util.BroadcastMessage("OnDebitFailed", id);
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0000AFA3 File Offset: 0x000091A3
		public void OnDebitSuceeded(int id)
		{
			Util.BroadcastMessage("OnDebitSuceeded", id);
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0000AFB5 File Offset: 0x000091B5
		public void OnOffersFetched()
		{
			Util.BroadcastMessage("OnOffersFetched");
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0000AFC1 File Offset: 0x000091C1
		public void OnOfferPurchaseFailed(string error)
		{
			Util.BroadcastMessage("OnOfferPurchaseFailed", error);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0000AFCE File Offset: 0x000091CE
		public void OnOfferPurchaseSuceeded(Item item)
		{
			Util.BroadcastMessage("OnOfferPurchaseSuceeded", item);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0000AFDB File Offset: 0x000091DB
		public void OnOfferPurchaseCanceled()
		{
			Util.BroadcastMessage("OnOfferPurchaseCanceled");
		}
	}
}
