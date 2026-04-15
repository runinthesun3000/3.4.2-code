using System;
using System.Collections;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001E8 RID: 488
public class PremiumAccountManager : MonoBehaviour
{
	// Token: 0x17000216 RID: 534
	// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00009E0D File Offset: 0x0000800D
	// (set) Token: 0x06000B8D RID: 2957 RVA: 0x00009E14 File Offset: 0x00008014
	public static PremiumAccountManager Instance { get; private set; }

	// Token: 0x06000B8E RID: 2958 RVA: 0x00009E1C File Offset: 0x0000801C
	private void Awake()
	{
		PremiumAccountManager.Instance = this;
		TelemetryManager.getPremiumAccountType = () => this.GetAccountStatus().ToString();
		this._callback = null;
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x0004F8C0 File Offset: 0x0004DAC0
	public PremiumAccountManager.AccountStatus GetAccountStatus()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int num = count + Tuning.Instance.PremimumAccountOfferDuration;
		if (count == 0)
		{
			return PremiumAccountManager.AccountStatus.Virgin;
		}
		if (count - global::EB.Time.Now > 0)
		{
			return PremiumAccountManager.AccountStatus.Member;
		}
		if (num - global::EB.Time.Now > 0 && !Tuning.Instance.PremiumAccountUseOffer)
		{
			return PremiumAccountManager.AccountStatus.Offer;
		}
		return PremiumAccountManager.AccountStatus.Lapsed;
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x0004F928 File Offset: 0x0004DB28
	public int GetTimeRemaining()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int num = count - global::EB.Time.Now;
		return (num <= 0) ? 0 : num;
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x0004F964 File Offset: 0x0004DB64
	public int GetOfferTimeRemaining()
	{
		int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken);
		int premimumAccountOfferDuration = Tuning.Instance.PremimumAccountOfferDuration;
		int num = count + premimumAccountOfferDuration - global::EB.Time.Now;
		return (num <= 0) ? 0 : num;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x00009E3C File Offset: 0x0000803C
	public bool IsMember()
	{
		return Tuning.Instance.PremiumAccountOn && this.GetAccountStatus() == PremiumAccountManager.AccountStatus.Member;
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x00009E58 File Offset: 0x00008058
	public bool IsOffer()
	{
		return Tuning.Instance.PremiumAccountOn && this.GetAccountStatus() == PremiumAccountManager.AccountStatus.Offer;
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x0004F9AC File Offset: 0x0004DBAC
	public bool UseRealMoney()
	{
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		if (payouts != null && payouts.Length > 0)
		{
			foreach (Item item in payouts)
			{
				ArrayList arrayList = Dot.Array("catalogItems", item.info, new ArrayList());
				if (arrayList.Count > 0)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						if (hashtable["title"].ToString().Equals(this.premiumAccountCatalogItem))
						{
							return Tuning.Instance.PremiumAccountUseOffer;
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x0004FAA8 File Offset: 0x0004DCA8
	public string GetLocalizedCost()
	{
		if (string.IsNullOrEmpty(this._localizedCost))
		{
			WalletManager walletManager = Hub.Instance.WalletManager;
			Item[] payouts = walletManager.Payouts;
			if (payouts != null && payouts.Length > 0)
			{
				foreach (Item item in payouts)
				{
					ArrayList arrayList = Dot.Array("catalogItems", item.info, new ArrayList());
					if (arrayList.Count > 0)
					{
						foreach (object obj in arrayList)
						{
							Hashtable hashtable = (Hashtable)obj;
							if (hashtable["title"].ToString().Equals(this.premiumAccountCatalogItem))
							{
								this._localizedCost = item.localizedCost;
								return this._localizedCost;
							}
						}
					}
				}
			}
			global::EB.Debug.LogError("Unable to find offer!", new object[0]);
			return string.Empty;
		}
		return this._localizedCost;
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x0004FBD8 File Offset: 0x0004DDD8
	public void BuyMembership(global::EB.Action<global::InventoryListener.PurchaseResult> cb)
	{
		if (!this.IsMember())
		{
			Hashtable hashtable = new Hashtable();
			int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
			hashtable[this.premiumAccountToken] = num;
			if (Tuning.Instance.PremiumAccountUseOffer)
			{
				WalletManager walletManager = Hub.Instance.WalletManager;
				Item[] payouts = walletManager.Payouts;
				if (payouts != null && payouts.Length > 0)
				{
					foreach (Item item in payouts)
					{
						ArrayList arrayList = Dot.Array("catalogItems", item.info, new ArrayList());
						if (arrayList.Count > 0)
						{
							foreach (object obj in arrayList)
							{
								Hashtable hashtable2 = (Hashtable)obj;
								if (hashtable2["title"].ToString().Equals(this.premiumAccountCatalogItem))
								{
									this._callback = cb;
									this.state = PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN;
									Hub.Instance.WalletManager.PurchaseOffer(item);
									return;
								}
							}
						}
					}
				}
			}
			int cost = ((!this.IsOffer()) ? Tuning.Instance.PremiumAccountCost : Tuning.Instance.PremiumAccountOfferCost);
			global::InventoryListener.PurchaseHard(hashtable, this.premiumAccountToken, cost, SafeAction.Wrap<global::InventoryListener.PurchaseResult>(this, delegate(global::InventoryListener.PurchaseResult result)
			{
				if (result == global::InventoryListener.PurchaseResult.Ok)
				{
					this.OnMembershipPurchased(cost);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				if (cb != null)
				{
					cb(result);
				}
			}));
		}
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x0004FDD0 File Offset: 0x0004DFD0
	private void OnMembershipPurchased(int cost)
	{
		int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
		int now = global::EB.Time.Now;
		int num2 = num;
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE);
		if (this.IsOffer())
		{
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_OFFER_PURCHASE);
		}
		if (Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			Profile.Instance.RefillEnergy();
		}
		this.SendTelemetryForMembershipPurchase(now, num2, cost);
		ScreenManager.Instance.BroadcastMessage("OnBannerStateChange", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x00009E74 File Offset: 0x00008074
	public void OnPurchaseFail()
	{
		if (this.state != PremiumAccountManager.TRANSACTION_STATE.NONE)
		{
			this.OnTransactionFailed();
		}
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x0004FE6C File Offset: 0x0004E06C
	public void ResetMembership()
	{
		int num = Mathf.Min(Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
		Hub.Instance.InventoryManager.UseItem(this.premiumAccountToken, num);
		StatManager.Instance.ResetStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE, true);
		ScreenManager.Instance.BroadcastMessage("OnBannerStateChange", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x00009E87 File Offset: 0x00008087
	public int GetPurchaseCount()
	{
		return (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.PREMIUM_ACCOUNT_PURCHASE);
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x0004FED0 File Offset: 0x0004E0D0
	private void SendTelemetryForMembershipPurchase(int startTimestamp, int endTimestamp, int hardPaid)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["start"] = startTimestamp;
		hashtable["end"] = endTimestamp;
		hashtable["hardPaid"] = hardPaid;
		Telemetry.Event("custom/membership_purchase", 1, hashtable);
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x00009E96 File Offset: 0x00008096
	private void OnTransactionFailed()
	{
		this.state = PremiumAccountManager.TRANSACTION_STATE.NONE;
		if (this._callback != null)
		{
			this._callback(global::InventoryListener.PurchaseResult.Failed);
			this._callback = null;
		}
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x0004FF24 File Offset: 0x0004E124
	public void OnInventoryUpdated()
	{
		switch (this.state)
		{
		case PremiumAccountManager.TRANSACTION_STATE.NONE:
		case PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN:
		{
			int count = Hub.Instance.InventoryManager.GetCount(this.premiumAccountCatalogItem);
			if (count > 0)
			{
				this.state = PremiumAccountManager.TRANSACTION_STATE.CONSUME_TOKEN;
				Hub.Instance.InventoryManager.UseItem(this.premiumAccountCatalogItem, 1);
				int num = Mathf.Min(global::EB.Time.Now + Tuning.Instance.PremiumAccountDuration - Hub.Instance.InventoryManager.GetCount(this.premiumAccountToken), int.MaxValue);
				Hub.Instance.InventoryManager.AddItem(this.premiumAccountToken, num);
			}
			else if (this.state == PremiumAccountManager.TRANSACTION_STATE.PURCHASE_TOKEN)
			{
				this.OnTransactionFailed();
			}
			break;
		}
		case PremiumAccountManager.TRANSACTION_STATE.CONSUME_TOKEN:
			this.state = PremiumAccountManager.TRANSACTION_STATE.NONE;
			this.OnMembershipPurchased(-1);
			if (this._callback != null)
			{
				this._callback(global::InventoryListener.PurchaseResult.Ok);
				this._callback = null;
			}
			break;
		}
	}

	// Token: 0x04000B9F RID: 2975
	private string premiumAccountToken = "premium_account";

	// Token: 0x04000BA0 RID: 2976
	private string premiumAccountCatalogItem = "vipclub";

	// Token: 0x04000BA1 RID: 2977
	private global::EB.Action<global::InventoryListener.PurchaseResult> _callback;

	// Token: 0x04000BA2 RID: 2978
	private string _localizedCost = string.Empty;

	// Token: 0x04000BA3 RID: 2979
	private PremiumAccountManager.TRANSACTION_STATE state;

	// Token: 0x020001E9 RID: 489
	private enum TRANSACTION_STATE
	{
		// Token: 0x04000BA6 RID: 2982
		NONE,
		// Token: 0x04000BA7 RID: 2983
		PURCHASE_TOKEN,
		// Token: 0x04000BA8 RID: 2984
		CONSUME_TOKEN
	}

	// Token: 0x020001EA RID: 490
	public enum AccountStatus
	{
		// Token: 0x04000BAA RID: 2986
		Virgin,
		// Token: 0x04000BAB RID: 2987
		Member,
		// Token: 0x04000BAC RID: 2988
		Offer,
		// Token: 0x04000BAD RID: 2989
		Lapsed
	}
}
