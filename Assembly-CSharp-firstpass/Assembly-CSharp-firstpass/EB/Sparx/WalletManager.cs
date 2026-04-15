using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x020001E1 RID: 481
	public class WalletManager : SubSystem, Updatable
	{
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x0000C84E File Offset: 0x0000AA4E
		public int Balance
		{
			get
			{
				return this._balance;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0000C85B File Offset: 0x0000AA5B
		public Item[] Payouts
		{
			get
			{
				return this._payouts.ToArray();
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x00008FA5 File Offset: 0x000071A5
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0003BCE8 File Offset: 0x00039EE8
		public override void Initialize(Config config)
		{
			this._balance = 0;
			this._api = new WalletAPI(base.Hub.ApiEndPoint);
			this._config = config.WalletConfig;
			this._payouts = new List<Item>();
			this._verify = new List<Transaction>();
			this._lastFetchTime = 0;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Missing wallet listener");
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0003BD5C File Offset: 0x00039F5C
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0003BD70 File Offset: 0x00039F70
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this._lastFetchTime = 0;
			this._payouts.Clear();
			this._verify.Clear();
			if (this._iapManager == null)
			{
				Config config = new Config();
				Config config2 = config;
				config2.OnEnumerate = (Action)Delegate.Combine(config2.OnEnumerate, new Action(this.OnEnumerate));
				Config config3 = config;
				config3.Verify = (Action<Transaction>)Delegate.Combine(config3.Verify, new Action<Transaction>(this.OnVerify));
				Config config4 = config;
				config4.OnPurchaseFailed = (Action<string>)Delegate.Combine(config4.OnPurchaseFailed, new Action<string>(this.OnPurchaseFailed));
				Config config5 = config;
				config5.OnPurchaseCanceled = (Action)Delegate.Combine(config5.OnPurchaseCanceled, new Action(this.OnPurchaseCanceled));
				config.PublicKey = this._config.IAPPublicKey;
				config.ReceiptPersistance = this._config.ReceiptPersistance;
				this._iapManager = new Manager(config);
			}
			Hashtable hashtable = Dot.Object("wallet", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, hashtable);
			}
			else
			{
				this.Fetch();
			}
			this._fetchWait = Dot.Integer("offer_delay", base.Hub.LoginManager.LoginData, this._fetchWait);
			this.FetchOffersDelayed();
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0000C868 File Offset: 0x0000AA68
		public override void OnEnteredForeground()
		{
			base.OnEnteredForeground();
			if (this._fetchBalance)
			{
				this._fetchBalance = false;
				this.Fetch();
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0000C888 File Offset: 0x0000AA88
		private void FetchOffersDelayed()
		{
			this._enumerated = false;
			Coroutines.ClearTimeout(this._fetchTimeout);
			this._fetchTimeout = Coroutines.SetTimeout(new Action(this.FetchOffers), this._fetchWait * 1000);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0000C8BF File Offset: 0x0000AABF
		public void GetOfferUrl(string offerName, Action<string, string> callback)
		{
			this._fetchBalance = true;
			this._api.FetchOfferUrl(this._iapManager.ProviderName, offerName, callback);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0003BECC File Offset: 0x0003A0CC
		public void Update()
		{
			if (this._verify.Count > 0 && !string.IsNullOrEmpty(this._externalId) && this._enumerated)
			{
				Transaction transaction = this._verify[0];
				this._verify.RemoveAt(0);
				this.VerifyPayout(transaction);
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0003BF28 File Offset: 0x0003A128
		private void VerifyPayout(Transaction transaction)
		{
			Item payout = this._payouts.Find((Item obj) => obj.productId == transaction.productId);
			if (payout == null)
			{
				Debug.LogError("Failed to verify receipt! Cant find payout", new object[0]);
				this._verify.Add(transaction);
				return;
			}
			Hashtable hashtable = new Hashtable();
			hashtable["cents"] = payout.cents;
			hashtable["currency"] = payout.currencyCode;
			hashtable["externalTrkid"] = this._externalId;
			hashtable["payoutid"] = Dot.Integer("payoutid", payout.info, 0);
			hashtable["platform"] = transaction.platform;
			hashtable["response-data"] = transaction.payload;
			hashtable["response-signature"] = transaction.signature;
			this._api.VerifyPayout(this._iapManager.ProviderName, hashtable, delegate(string err, Hashtable res)
			{
				this.OnVerifyPayout(payout, transaction, err, res);
			});
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0003C068 File Offset: 0x0003A268
		private void OnVerifyPayout(Item item, Transaction t, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Fatal: failed to verify payout", new object[0]);
				this._config.Listener.OnOfferPurchaseFailed(err);
				this._verify.Add(t);
				this.FetchOffersDelayed();
				return;
			}
			this._lastFetchTime = 0;
			this.Fetch();
			this._iapManager.Complete(t);
			Coroutines.Run(this.HandlePurchsedSuceeded(item));
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0003C0DC File Offset: 0x0003A2DC
		private IEnumerator HandlePurchsedSuceeded(Item item)
		{
			if (base.Hub.InventoryManager != null)
			{
				int id = base.Hub.InventoryManager.Sync();
				yield return base.Hub.InventoryManager.Wait(id);
			}
			this._config.Listener.OnOfferPurchaseSuceeded(item);
			yield break;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0000C8E0 File Offset: 0x0000AAE0
		public override void Disconnect(bool isLogout)
		{
			this._balance = 0;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0003C108 File Offset: 0x0003A308
		private void AddOffers(ItemType type, ArrayList items)
		{
			foreach (object obj in items)
			{
				Item item = new Item();
				item.productId = Dot.String("productId", obj, string.Empty);
				item.value = Dot.Integer("value", obj, 0);
				item.cost = Dot.Single("cost", obj, 0f);
				item.cents = (int)(item.cost * 100f);
				item.localizedCost = item.cost.ToString();
				item.info = Dot.Object("info", obj, new Hashtable());
				item.type = type;
				item.valid = true;
				this._payouts.Add(item);
			}
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0003C1F4 File Offset: 0x0003A3F4
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "sync":
				this.Fetch();
				break;
			case "offers":
				this.FetchOffers();
				break;
			case "payouts":
				this.FetchPayouts();
				break;
			}
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0000C8EE File Offset: 0x0000AAEE
		public void FetchOffers()
		{
			if (this._iapManager == null)
			{
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._lastFetchTime = Time.Now;
			this.FetchPayouts();
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0000C91D File Offset: 0x0000AB1D
		private void FetchPayouts()
		{
			if (this._iapManager == null)
			{
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._api.FetchPayouts(this._iapManager.ProviderName, new Action<string, Hashtable>(this.OnLoadPayouts));
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0003C294 File Offset: 0x0003A494
		private void OnLoadPayouts(string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Failed to get payout: " + err, new object[0]);
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._externalId = Dot.String("externalTrkid", data, this._externalId);
			this._payouts.Clear();
			this._enumerated = false;
			object obj = Dot.Find("data.payoutSets.0", data);
			if (obj != null)
			{
				ArrayList arrayList = Dot.Array("payouts", obj, new ArrayList());
				foreach (object obj2 in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj2;
					Item item = new Item();
					item.info = hashtable;
					item.cost = Dot.Single("cost", hashtable, 0f);
					item.cents = (int)(item.cost * 100f);
					item.value = Dot.Integer("numOfIGC", hashtable, 0);
					item.localizedCost = Dot.String("coststring", hashtable, string.Empty);
					item.productId = Dot.String("thirdPartyId", hashtable, string.Empty);
					item.type = ItemType.Consumable;
					item.show = Dot.Bool("show", hashtable, false);
					item.developerPayload = this._externalId + "@=>@" + Dot.String("payoutid", hashtable, string.Empty);
					this._payouts.Add(item);
				}
			}
			ArrayList arrayList2 = Dot.Array("offers.soft", data, null);
			if (arrayList2 != null)
			{
				this.AddOffers(ItemType.Soft, arrayList2);
			}
			this._iapManager.Enumerate(this._payouts);
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0000C95D File Offset: 0x0000AB5D
		public void PurchaseOffer(Item item)
		{
			if (this._iapManager != null)
			{
				this._iapManager.PurchaseItem(item);
			}
			else
			{
				this._config.Listener.OnOfferPurchaseFailed("ID_SPARX_ERROR_MUST_BE_LOGGED_IN");
			}
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0000C990 File Offset: 0x0000AB90
		public void Fetch()
		{
			this._api.Fetch(new Action<string, Hashtable>(this.OnFetch));
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0000C9A9 File Offset: 0x0000ABA9
		public int Credit(int value, string reason)
		{
			return this._api.Credit(value, reason, new Action<int, string, Hashtable>(this.OnCredit));
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
		public int Debit(int value, string reason)
		{
			return this._api.Debit(value, reason, new Action<int, string, Hashtable>(this.OnDebit));
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0000C9DF File Offset: 0x0000ABDF
		private void OnCredit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnCreditSuceeded(id);
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0000CA0C File Offset: 0x0000AC0C
		private void OnDebit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				this._config.Listener.OnDebitFailed(id);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnDebitSuceeded(id);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0000CA43 File Offset: 0x0000AC43
		public void StoreBalance(Hashtable data)
		{
			this._balance = Dot.Integer("balance", data, this.Balance);
			this._config.Listener.OnBalanceUpdated(this.Balance);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0000CA77 File Offset: 0x0000AC77
		private void OnFetch(string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			this.StoreBalance(data);
			if (base.State == SubSystemState.Connecting)
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0003C468 File Offset: 0x0003A668
		private void OnEnumerate()
		{
			Debug.Log("IAP OnEnumerate", new object[0]);
			this._payouts.RemoveAll((Item obj) => !obj.valid);
			this._enumerated = true;
			this._config.Listener.OnOffersFetched();
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0000CAA6 File Offset: 0x0000ACA6
		private void OnVerify(Transaction transaction)
		{
			Debug.Log("IAP Verify", new object[0]);
			this._verify.Add(transaction);
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
		private void OnPurchaseFailed(string error)
		{
			Debug.Log("Purchase failed! " + error, new object[0]);
			this._config.Listener.OnOfferPurchaseFailed(error);
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0000CAED File Offset: 0x0000ACED
		private void OnPurchaseCanceled()
		{
			Debug.Log("OnPurchaseCancled", new object[0]);
			this._config.Listener.OnOfferPurchaseCanceled();
		}

		// Token: 0x04000834 RID: 2100
		private WalletConfig _config;

		// Token: 0x04000835 RID: 2101
		private WalletAPI _api;

		// Token: 0x04000836 RID: 2102
		private SafeInt _balance;

		// Token: 0x04000837 RID: 2103
		private Manager _iapManager;

		// Token: 0x04000838 RID: 2104
		private List<Item> _payouts;

		// Token: 0x04000839 RID: 2105
		private List<Transaction> _verify;

		// Token: 0x0400083A RID: 2106
		private int _lastFetchTime;

		// Token: 0x0400083B RID: 2107
		private object _fetchTimeout;

		// Token: 0x0400083C RID: 2108
		private int _fetchWait = 1;

		// Token: 0x0400083D RID: 2109
		private string _externalId = string.Empty;

		// Token: 0x0400083E RID: 2110
		private bool _enumerated;

		// Token: 0x0400083F RID: 2111
		private bool _fetchBalance;
	}
}
