using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020000DA RID: 218
	public class AmazonProvider : MonoBehaviour, Provider
	{
		// Token: 0x0600064A RID: 1610 RVA: 0x0002A334 File Offset: 0x00028534
		public static AmazonProvider Create(Config config)
		{
			AmazonProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_kindle");
			gameObject.AddComponent<AmazonIAPManager>();
			return gameObject.AddComponent<IAPAmazonProvider>();
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0000907F File Offset: 0x0000727F
		private void Awake()
		{
			Debug.Log("AmazonProvider.Awake : DontDestroyOnLoad", new object[0]);
			global::UnityEngine.Object.DontDestroyOnLoad(this);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0002A360 File Offset: 0x00028560
		private IEnumerator RetryPendingPurchases()
		{
			Debug.Log("Retrying Amazon pending PURCHASES", new object[0]);
			int retryCount = 0;
			float waitSeconds = 1f;
			while (retryCount < this.kMaxRetryCount)
			{
				if (AmazonProvider._config.ReceiptPersistance == null)
				{
					Debug.Log("NO RECEIPT PERSISTANCE", new object[0]);
					break;
				}
				Hashtable pendingPurchases = AmazonProvider._config.ReceiptPersistance.GetPendingPurchaseReceipts();
				if (pendingPurchases.Count <= 0)
				{
					Debug.Log("No Pending Purchases! Done!", new object[0]);
					break;
				}
				Hashtable pendingPurchasesCopy = new Hashtable(pendingPurchases);
				IDictionaryEnumerator iter = pendingPurchasesCopy.GetEnumerator();
				while (iter.MoveNext())
				{
					string receiptString = (string)iter.Key;
					string sku = (string)iter.Value;
					Debug.Log("Retrying Amazon pending purchase token " + receiptString + " - " + sku, new object[0]);
					Hashtable ht = new Hashtable();
					ht["token"] = receiptString;
					ht["sku"] = sku;
					ht["type"] = "CONSUMABLE";
					AmazonReceipt amazonReceipt = new AmazonReceipt(ht);
					this.purchaseSuccessfulEvent(amazonReceipt);
				}
				yield return new WaitForSeconds(waitSeconds);
				waitSeconds *= 2f;
				retryCount++;
			}
			Debug.Log("Retrying Amazon pending PURCHASES DONE", new object[0]);
			yield break;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0002A37C File Offset: 0x0002857C
		private IEnumerator RequestAmazonUserId()
		{
			Debug.Log("Getting Amazon User ID", new object[0]);
			int retryCount = 0;
			float waitSeconds = 1f;
			while (retryCount < this.kMaxRetryCount && string.IsNullOrEmpty(this._userId))
			{
				AmazonIAP.initiateGetUserIdRequest();
				yield return new WaitForSeconds(waitSeconds);
				waitSeconds *= 2f;
				retryCount++;
			}
			if (!string.IsNullOrEmpty(this._userId))
			{
				Coroutines.Run(this.RetryPendingPurchases());
			}
			Debug.Log("RequestAmazonUserId Finished - Result: {0}", new object[] { (!string.IsNullOrEmpty(this._userId)) ? this._userId : "failed." });
			yield break;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0002A398 File Offset: 0x00028598
		public void PurchaseItem(Item item)
		{
			if (item.type == ItemType.Subscription)
			{
			}
			Debug.Log("PurchaseItem: " + item.productId, new object[0]);
			AmazonIAP.initiatePurchaseRequest(item.productId);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0002A3E4 File Offset: 0x000285E4
		public void Enumerate(List<Item> items)
		{
			this._items = items;
			List<string> list = ArrayUtils.Map<Item, string>(items, delegate(Item item)
			{
				if (item.type == ItemType.Soft)
				{
					return null;
				}
				return item.productId;
			});
			string[] array = list.ToArray();
			AmazonIAP.initiateItemDataRequest(array);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0002A42C File Offset: 0x0002862C
		public void Complete(Transaction transaction)
		{
			Debug.Log("AmazonProvider.Complete.", new object[0]);
			if (AmazonProvider._config.ReceiptPersistance != null)
			{
				bool flag = AmazonProvider._config.ReceiptPersistance.RemovePendingPurchaseReceipt(transaction.transactionId);
				Debug.Log("+++++++++++++ REMOVAL SUCCESSFUL", new object[0]);
			}
			else
			{
				Debug.Log("++++++++ NO RECEIPT PERSISTANCE!!", new object[0]);
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0002A494 File Offset: 0x00028694
		private void OnEnable()
		{
			Debug.Log("AmazonIAPOnEnable", new object[0]);
			AmazonIAPManager.itemDataRequestFailedEvent += this.itemDataRequestFailedEvent;
			AmazonIAPManager.itemDataRequestFinishedEvent += this.itemDataRequestFinishedEvent;
			AmazonIAPManager.purchaseFailedEvent += this.purchaseFailedEvent;
			AmazonIAPManager.purchaseSuccessfulEvent += this.purchaseSuccessfulEvent;
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent += this.purchaseUpdatesRequestFailedEvent;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent += this.purchaseUpdatesRequestSuccessfulEvent;
			AmazonIAPManager.onSdkAvailableEvent += this.onSdkAvailableEvent;
			AmazonIAPManager.onGetUserIdResponseEvent += this.onGetUserIdResponseEvent;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0002A53C File Offset: 0x0002873C
		private void OnDisable()
		{
			Debug.Log("AmazonIAPOnDisable", new object[0]);
			AmazonIAPManager.itemDataRequestFailedEvent -= this.itemDataRequestFailedEvent;
			AmazonIAPManager.itemDataRequestFinishedEvent -= this.itemDataRequestFinishedEvent;
			AmazonIAPManager.purchaseFailedEvent -= this.purchaseFailedEvent;
			AmazonIAPManager.purchaseSuccessfulEvent -= this.purchaseSuccessfulEvent;
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent -= this.purchaseUpdatesRequestFailedEvent;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent -= this.purchaseUpdatesRequestSuccessfulEvent;
			AmazonIAPManager.onSdkAvailableEvent -= this.onSdkAvailableEvent;
			AmazonIAPManager.onGetUserIdResponseEvent -= this.onGetUserIdResponseEvent;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0002A5E4 File Offset: 0x000287E4
		private void itemDataRequestFailedEvent()
		{
			Debug.Log("itemDataRequestFailedEvent", new object[0]);
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = false;
				}
				if (AmazonProvider._config.OnEnumerate != null)
				{
					AmazonProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0002A678 File Offset: 0x00028878
		private void itemDataRequestFinishedEvent(List<string> unavailableSkus, List<AmazonItem> availableItems)
		{
			Debug.Log(string.Concat(new object[] { "itemDataRequestFinishedEvent. unavailable skus: ", unavailableSkus.Count, ", available items: ", availableItems.Count }), new object[0]);
			if (this._items != null && availableItems != null)
			{
				Debug.Log("AmazonItems:", new object[0]);
				foreach (AmazonItem amazonItem in availableItems)
				{
					Debug.Log(amazonItem.ToString(), new object[0]);
				}
				foreach (Item item in this._items)
				{
					if (item.type != ItemType.Soft)
					{
						item.valid = false;
					}
					foreach (AmazonItem amazonItem2 in availableItems)
					{
						if (amazonItem2.sku == item.productId)
						{
							item.valid = true;
							item.localizedCost = amazonItem2.price;
							item.localizedTitle = amazonItem2.title;
							item.localizedDesc = amazonItem2.description;
							Debug.Log("parsing cents: {0}", new object[] { amazonItem2.price });
							float num = 0f;
							string price = amazonItem2.price;
							bool flag = float.TryParse(price, out num);
							if (flag)
							{
								item.cents = (int)(num * 100f);
								Debug.Log("cents: {0}", new object[] { item.cents });
								break;
							}
							item.cents = (int)item.cost * 100;
							Debug.Log("Cost {0}", new object[] { item.cost });
							Debug.Log("item currency code {0}", new object[] { item.currencyCode });
							break;
						}
					}
				}
				if (AmazonProvider._config.OnEnumerate != null)
				{
					AmazonProvider._config.OnEnumerate();
				}
				Coroutines.Run(this.RequestAmazonUserId());
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0002A91C File Offset: 0x00028B1C
		private void purchaseFailedEvent(string reason)
		{
			Debug.Log("purchaseFailedEvent: " + reason, new object[0]);
			if (AmazonProvider._config.OnPurchaseFailed != null)
			{
				if (reason == "Unknown Reason")
				{
					Debug.Log("purchaseFailedEvent: Unknown Reason -- assuming this means a closed window.", new object[0]);
					AmazonProvider._config.OnPurchaseCanceled();
				}
				else
				{
					Debug.LogError("Purchase failed: {0}", new object[] { reason });
					AmazonProvider._config.OnPurchaseFailed(reason);
				}
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0002A9A8 File Offset: 0x00028BA8
		private void purchaseSuccessfulEvent(AmazonReceipt receipt)
		{
			Debug.Log("purchaseSuccessfulEvent: " + receipt, new object[0]);
			Transaction transaction = new Transaction();
			transaction.transactionId = receipt.token;
			transaction.signature = string.Empty;
			Hashtable hashtable = new Hashtable();
			hashtable["token"] = receipt.token;
			hashtable["sku"] = receipt.sku;
			hashtable["userId"] = this._userId;
			transaction.payload = JSON.Stringify(hashtable);
			transaction.productId = receipt.sku;
			if (AmazonProvider._config.ReceiptPersistance != null)
			{
				AmazonProvider._config.ReceiptPersistance.AddPendingPurchaseReceipt(receipt.token, receipt.sku);
			}
			else
			{
				Debug.Log("++++++++ NO RECEIPT PERSISTANCE!!", new object[0]);
			}
			if (AmazonProvider._config.Verify != null)
			{
				AmazonProvider._config.Verify(transaction);
			}
			else
			{
				this.Complete(transaction);
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00009097 File Offset: 0x00007297
		private void purchaseUpdatesRequestFailedEvent()
		{
			Debug.LogWarning("purchaseUpdatesRequestFailedEvent", new object[0]);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0002AAA4 File Offset: 0x00028CA4
		private void purchaseUpdatesRequestSuccessfulEvent(List<string> revokedSkus, List<AmazonReceipt> receipts)
		{
			Debug.Log("purchaseUpdatesRequestSuccessfulEvent. revoked skus count: {0} - receipts count: {1}", new object[] { revokedSkus.Count, receipts.Count });
			foreach (AmazonReceipt amazonReceipt in receipts)
			{
				Debug.Log("Purchase Update Receipt: {0}", new object[] { amazonReceipt });
				this.purchaseSuccessfulEvent(amazonReceipt);
			}
			foreach (string text in revokedSkus)
			{
				Debug.LogError("Purchase Update Revoked SKU: {0}", new object[] { text });
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000090A9 File Offset: 0x000072A9
		private void onSdkAvailableEvent(bool isTestMode)
		{
			Debug.Log("onSdkAvailableEvent. isTestMode: " + isTestMode, new object[0]);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000090C6 File Offset: 0x000072C6
		private void onGetUserIdResponseEvent(string userId)
		{
			if (string.IsNullOrEmpty(userId))
			{
				Debug.Log("onGetUserIdResponseEvent: failed - re-requesting!", new object[0]);
			}
			else
			{
				Debug.Log("onGetUserIdResponseEvent: " + userId, new object[0]);
				this._userId = userId;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00009105 File Offset: 0x00007305
		public string Name
		{
			get
			{
				return "amazonapp";
			}
		}

		// Token: 0x04000444 RID: 1092
		private static Config _config;

		// Token: 0x04000445 RID: 1093
		private AndroidJavaClass _class;

		// Token: 0x04000446 RID: 1094
		private List<Item> _items;

		// Token: 0x04000447 RID: 1095
		private string _userId;

		// Token: 0x04000448 RID: 1096
		private int kMaxRetryCount = 3;
	}
}
