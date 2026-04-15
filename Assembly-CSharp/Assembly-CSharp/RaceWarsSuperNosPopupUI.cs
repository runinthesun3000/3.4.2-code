using System;
using System.Collections;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200033A RID: 826
public class RaceWarsSuperNosPopupUI : ConfirmationWithTexutreUI
{
	// Token: 0x060015A3 RID: 5539 RVA: 0x0008F0B0 File Offset: 0x0008D2B0
	protected override void OnAwake()
	{
		base.OnAwake();
		base.SetParameters("ID_UI_DLC_SUPER_NOS_TITLE", "ID_UI_DLC_SUPER_NOS_SUB_TITLE", "Super Nitrous gives you the edge you need to assure victory.", "ui_performanceupgrade/special_nos", 0, false, PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_BUY", "ID_UI_COMMON_CANCEL", null);
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x0000F171 File Offset: 0x0000D371
	protected override void OnStart()
	{
		base.OnStart();
		if (Profile.DlcItemOwned((Profile.DLC_TYPE)this.DlcItem))
		{
			ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseSucceeded", SendMessageOptions.DontRequireReceiver);
			base.ClosePopup();
			return;
		}
		this._purchaseRequested = true;
		this.Fetch();
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x0008F0EC File Offset: 0x0008D2EC
	private void PurchaseSuperNos()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		if (this.myOffer != null)
		{
			Hub.Instance.WalletManager.PurchaseOffer(this.myOffer);
		}
		else
		{
			this.OnOfferPurchaseFailed();
		}
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x000300C4 File Offset: 0x0002E2C4
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x0008F138 File Offset: 0x0008D338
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
			this.OnOfferPurchaseFailed();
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
					if (num == this.itemID)
					{
						global::UnityEngine.Debug.Log("Offer Found");
						this.myOffer = item;
						return;
					}
				}
			}
		}
		this.OnOfferPurchaseFailed();
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x0000F1AD File Offset: 0x0000D3AD
	public void OnOfferPurchaseFailed()
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		this._purchaseRequested = false;
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x0000F1E2 File Offset: 0x0000D3E2
	public void OnOfferPurchaseSucceeded()
	{
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseSucceeded", SendMessageOptions.DontRequireReceiver);
		this._purchaseRequested = false;
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x0000F217 File Offset: 0x0000D417
	public void OnOfferPurchaseCanceled()
	{
		ScreenManager.Instance.BroadcastMessage("OnSuperNosPurchaseFailed", SendMessageOptions.DontRequireReceiver);
		global::UnityEngine.Debug.Log("Purchase Canceled!");
		if (!this._purchaseRequested)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		base.ClosePopup();
		this._purchaseRequested = false;
	}

	// Token: 0x04001720 RID: 5920
	public int DlcItem;

	// Token: 0x04001721 RID: 5921
	public int itemID = 1370;

	// Token: 0x04001722 RID: 5922
	private bool _purchaseRequested;

	// Token: 0x04001723 RID: 5923
	private Item myOffer;
}
