using System;
using System.Collections;
using EB;
using EB.IAP;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000133 RID: 307
[MenuItem(Path = "Actions/Purchase DLC")]
public class SequenceAction_PurchaseDLC : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000628 RID: 1576 RVA: 0x00006F8D File Offset: 0x0000518D
	[Entry]
	public void Purchase()
	{
		if (Profile.DlcItemOwned((Profile.DLC_TYPE)this.DlcItem))
		{
			this.AlreadyOwned.Invoke();
			return;
		}
		this._purchaseRequested = true;
		this.Fetch();
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x000300C4 File Offset: 0x0002E2C4
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x00030114 File Offset: 0x0002E314
	[Entry]
	public void OnOffersFetched()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		global::EB.Debug.Log(string.Format("[{0}] Got callback with {1} offers.", global::UnityEngine.Time.frameCount, payouts.Length), new object[0]);
		ScreenManager.Instance.HideBlockingOperationUI();
		if (payouts == null || payouts.Length < 1)
		{
			global::EB.Debug.Log("Fetch failed ...", new object[0]);
			this.Failed.Invoke();
			return;
		}
		foreach (Item item in payouts)
		{
			ArrayList arrayList = Dot.Array("catalogItems", item.info, new ArrayList());
			if (arrayList.Count > 0)
			{
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					int num;
					int.TryParse(hashtable["itemId"].ToString(), out num);
					if (num == this.ItemId)
					{
						Hub.Instance.WalletManager.PurchaseOffer(item);
						return;
					}
				}
			}
		}
		this.Failed.Invoke();
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x00006FB8 File Offset: 0x000051B8
	[Entry]
	public void OnOfferPurchaseFailed()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Failed.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x00006FE2 File Offset: 0x000051E2
	[Entry]
	public void OnOfferPurchaseSucceeded()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Succeeded.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x0000700C File Offset: 0x0000520C
	[Entry]
	public void OnOfferPurchaseCanceled()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this.Canceled.Invoke();
		this._purchaseRequested = false;
	}

	// Token: 0x0400069A RID: 1690
	[Property]
	public int ItemId;

	// Token: 0x0400069B RID: 1691
	[Property(MapTo = typeof(Profile.DLC_TYPE))]
	public int DlcItem;

	// Token: 0x0400069C RID: 1692
	[Trigger]
	public Trigger Failed = new Trigger();

	// Token: 0x0400069D RID: 1693
	[Trigger]
	public Trigger Succeeded = new Trigger();

	// Token: 0x0400069E RID: 1694
	[Trigger]
	public Trigger Canceled = new Trigger();

	// Token: 0x0400069F RID: 1695
	[Trigger]
	public Trigger AlreadyOwned = new Trigger();

	// Token: 0x040006A0 RID: 1696
	private bool _purchaseRequested;
}
