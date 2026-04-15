using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020000DF RID: 223
	public class GoogleProvider : MonoBehaviour, Provider
	{
		// Token: 0x06000671 RID: 1649 RVA: 0x0002AF54 File Offset: 0x00029154
		public static GoogleProvider Create(Config config)
		{
			GoogleProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_android");
			return gameObject.AddComponent<IAPGoogleProvider>();
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0002AF78 File Offset: 0x00029178
		private void Awake()
		{
			this._class = new AndroidJavaClass("com.explodingbarrel.iap.MainActivity");
			this._class.CallStatic("Setup", new object[]
			{
				GoogleProvider._config.PublicKey,
				true
			});
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0002AFCC File Offset: 0x000291CC
		public void PurchaseItem(Item item)
		{
			this.Wait(delegate
			{
				string text = "inapp";
				if (item.type == ItemType.Subscription)
				{
					text = "subs";
				}
				Debug.Log("PurchaseItem: " + item.productId, new object[0]);
				this._inFlight = true;
				this._class.CallStatic("PurchaseItem", new object[] { item.productId, text, item.developerPayload });
			});
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0002B000 File Offset: 0x00029200
		public void Enumerate(List<Item> items)
		{
			this.Wait(delegate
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
				string text = ArrayUtils.Join(list, ',');
				this._inFlight = true;
				this._class.CallStatic("Enumerate", new object[] { text });
			});
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00009191 File Offset: 0x00007391
		private void Wait(Action callback)
		{
			Coroutines.Run(this.DoWait(callback));
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0002B034 File Offset: 0x00029234
		private IEnumerator DoWait(Action callback)
		{
			while (this._inFlight)
			{
				yield return 1;
			}
			callback();
			yield break;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0002B060 File Offset: 0x00029260
		private void OnIAPUnsupported()
		{
			Debug.Log("OnIAPUnsupported", new object[0]);
			this._inFlight = false;
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = false;
				}
				if (GoogleProvider._config.OnEnumerate != null)
				{
					GoogleProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0002B0FC File Offset: 0x000292FC
		private void OnIAPSuppored(string skuDetails)
		{
			Debug.Log("OnIAPSuppored: " + skuDetails, new object[0]);
			this._inFlight = false;
			if (this._items != null && !string.IsNullOrEmpty(skuDetails))
			{
				ArrayList arrayList = JSON.Parse(skuDetails) as ArrayList;
				foreach (Item item in this._items)
				{
					if (item.type != ItemType.Soft)
					{
						item.valid = false;
					}
					foreach (object obj in arrayList)
					{
						if (Dot.String("productId", obj, string.Empty) == item.productId)
						{
							item.valid = true;
							item.localizedCost = Dot.String("price", obj, string.Empty);
							item.localizedTitle = Dot.String("title", obj, string.Empty);
							item.localizedDesc = Dot.String("description", obj, string.Empty);
							item.currencyCode = Dot.String("price_currency_code", obj, string.Empty);
							item.cents = Dot.Integer("cents", obj, (int)(item.cost * 100f));
							break;
						}
					}
				}
				if (GoogleProvider._config.OnEnumerate != null)
				{
					GoogleProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x000091A0 File Offset: 0x000073A0
		private void OnIAPComplete(string details)
		{
			Debug.Log("OnIAPComplete: " + details, new object[0]);
			this._inFlight = false;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0002B2C4 File Offset: 0x000294C4
		public void Complete(Transaction transaction)
		{
			this.Wait(delegate
			{
				this._inFlight = true;
				this._class.CallStatic("CompletePurchase", new object[] { transaction.payload, transaction.signature });
			});
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000091BF File Offset: 0x000073BF
		private void OnItemPurchaseCanceled(string ignore)
		{
			Debug.Log("OnItemPurchaseCanceled:", new object[0]);
			this._inFlight = false;
			if (GoogleProvider._config.OnPurchaseCanceled != null)
			{
				GoogleProvider._config.OnPurchaseCanceled();
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x000091F6 File Offset: 0x000073F6
		private void OnItemPurchaseFailed(string error)
		{
			Debug.Log("OnItemPurchaseFailed: " + error, new object[0]);
			this._inFlight = false;
			if (GoogleProvider._config.OnPurchaseFailed != null)
			{
				GoogleProvider._config.OnPurchaseFailed(error);
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0002B2F8 File Offset: 0x000294F8
		private void OnItemPurchased(string jsonParts)
		{
			Debug.Log("OnItemPurchased: " + jsonParts, new object[0]);
			this._inFlight = false;
			string[] array = jsonParts.Split(new char[] { '|' });
			string text = array[0];
			string text2 = array[1];
			object obj = JSON.Parse(text);
			Transaction transaction = new Transaction();
			transaction.transactionId = Dot.String("orderId", obj, string.Empty);
			transaction.signature = text2;
			transaction.payload = text;
			transaction.productId = Dot.String("productId", obj, string.Empty);
			if (GoogleProvider._config.Verify != null)
			{
				GoogleProvider._config.Verify(transaction);
			}
			else
			{
				this.Complete(transaction);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00009234 File Offset: 0x00007434
		public string Name
		{
			get
			{
				return "googleapp";
			}
		}

		// Token: 0x0400045C RID: 1116
		private static Config _config;

		// Token: 0x0400045D RID: 1117
		private AndroidJavaClass _class;

		// Token: 0x0400045E RID: 1118
		private List<Item> _items;

		// Token: 0x0400045F RID: 1119
		private bool _inFlight;
	}
}
