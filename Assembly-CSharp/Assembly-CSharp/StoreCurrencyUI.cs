using System;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000359 RID: 857
public class StoreCurrencyUI : MonoBehaviour
{
	// Token: 0x0600169E RID: 5790 RVA: 0x0000F9E0 File Offset: 0x0000DBE0
	private void Awake()
	{
		this._grid = Util.FindComponent<UIGrid>(base.gameObject);
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00099B04 File Offset: 0x00097D04
	private void Start()
	{
		this.Fetch();
		this._labelCoinsHard = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsHard").GetComponent<UILabel>();
		this._labelCoinsHard.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
		this._labelCoinsSoft = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsSoft").GetComponent<UILabel>();
		this._labelCoinsSoft.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.SOFT), true);
		this._banner = Util.GetObjectExactMatch(base.gameObject, "Banner");
		if (this._banner != null)
		{
			if (!Profile.Instance.IsBeginnerSaleAvailable())
			{
				this._banner.SetActive(false);
			}
			else
			{
				TexturePoolManager.Instance.LoadTexture("ui_store/sale_flag_white", this, new global::EB.Action<Texture2D>(this.OnSaleTextureLoaded));
				this._bannerTimerText = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_TITLE", new object[] { BeginnerSaleUI.GetSaleTime() });
				UIUtils.SetLabelContents(this._banner, "LabelTimer", this._bannerTimerText);
				this._thumbnailName = BeginnerSaleManager.Instance.BeginnerSaleSmallArtName;
				TexturePoolManager.Instance.LoadTexture(this._thumbnailName, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
				UIEventListener.Get(this._banner).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
				string text = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_FREE", new object[] { BeginnerSaleManager.Instance.BeginnerSaleMinValue });
				UIUtils.SetLabelContents(this._banner, "LabelDescription", text);
			}
		}
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x00099C94 File Offset: 0x00097E94
	private void OnSaleTextureLoaded(Texture2D tex)
	{
		if (tex != null)
		{
			UITexture component = Util.GetObjectExactMatch(this._banner, "TextureSaleFlag").GetComponent<UITexture>();
			component.mainTexture = tex;
		}
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x00099CCC File Offset: 0x00097ECC
	private void Update()
	{
		if (this.reprocessResults)
		{
			this.reprocessResults = false;
			this.OnOffersFetched();
		}
		if (this._banner != null && this._banner.activeSelf)
		{
			if (!Profile.Instance.IsBeginnerSaleAvailable())
			{
				this._banner.SetActive(false);
			}
			else
			{
				string text = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_TITLE", new object[] { BeginnerSaleUI.GetSaleTime() });
				if (text != this._bannerTimerText)
				{
					this._bannerTimerText = text;
					UIUtils.SetLabelContents(this._banner, "LabelTimer", this._bannerTimerText);
				}
			}
		}
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x000300C4 File Offset: 0x0002E2C4
	private void Fetch()
	{
		global::EB.Debug.Log(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		Hub.Instance.WalletManager.FetchOffers();
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x0000BE31 File Offset: 0x0000A031
	private void OnClose(GameObject obj)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x00099D7C File Offset: 0x00097F7C
	private void OnOffersFetched()
	{
		if (this._grid == null)
		{
			this.reprocessResults = true;
			return;
		}
		bool flag = false;
		for (int i = 0; i < this._grid.transform.GetChildCount(); i++)
		{
			global::UnityEngine.Object.Destroy(this._grid.transform.GetChild(i).gameObject);
			flag = true;
		}
		if (flag)
		{
			this.reprocessResults = true;
			return;
		}
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		global::EB.Debug.Log(string.Format("[{0}] Got callback with {1} offers.", global::UnityEngine.Time.frameCount, payouts.Length), new object[0]);
		ScreenManager.Instance.HideBlockingOperationUI();
		if (payouts == null || payouts.Length < 1)
		{
			global::EB.Debug.Log("Fetch failed ...", new object[0]);
			return;
		}
		List<StoreCurrencyUI.PurchaseOption> list = new List<StoreCurrencyUI.PurchaseOption>();
		foreach (Item item in payouts)
		{
			if (!item.show)
			{
				global::UnityEngine.Debug.Log("offer.show is false, skipping " + item.ToString());
			}
			else if (Dot.Integer("visible", item.info, 0) == 1)
			{
				StoreCurrencyUI.PurchaseOption purchaseOption = new StoreCurrencyUI.PurchaseOption();
				purchaseOption.price = item.localizedCost;
				purchaseOption.quantity = item.value;
				purchaseOption.notes = Dot.String("notes", item.info, string.Empty);
				purchaseOption.name = Dot.String("longName", item.info, string.Empty);
				purchaseOption.name = "ID_UI_STORE_" + purchaseOption.name.Replace(" ", "_").ToUpper();
				purchaseOption.offer = item;
				purchaseOption.iconName = "ui_store/store_icon_00" + Dot.Integer("art", item.info, 1).ToString();
				int num = Dot.Integer("salebonus", item.info, 0);
				if (num != 0)
				{
					purchaseOption.saleBonus = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { num });
				}
				int num2 = Dot.Integer("saleoff", item.info, 0);
				if (num2 != 0)
				{
					purchaseOption.saleOff = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_OFF", new object[] { num2 });
					string text = Dot.String("saleoffref", item.info, string.Empty);
					foreach (Item item2 in payouts)
					{
						if (item2.productId.Equals(text))
						{
							purchaseOption.offerSaleRef = item2;
						}
					}
				}
				purchaseOption.saleBase = Dot.Integer("salebase", item.info, 0);
				bool flag2 = Dot.Integer("value", item.info, 0) == 1;
				purchaseOption.isBestOffer = flag2;
				bool flag3 = Dot.Integer("popular", item.info, 0) == 1;
				purchaseOption.isPopular = flag3;
				list.Add(purchaseOption);
				GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._itemPrefab);
				gameObject.name = string.Format("[{0}] {1} - {2} for '{3}'", new object[]
				{
					list.Count - 1,
					"CurrencyOffer",
					purchaseOption.quantity,
					purchaseOption.price
				});
				StoreCurrencyItem storeCurrencyItem = Util.FindComponent<StoreCurrencyItem>(gameObject);
				storeCurrencyItem.purchaseOption = purchaseOption;
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "GetMoreButton");
				UICallback uicallback = Util.FindComponent<UICallback>(gameObject);
				uicallback.Target = this;
				uicallback.Method = "OnItemSelected";
			}
		}
		this._grid.Reposition();
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x0000F9F3 File Offset: 0x0000DBF3
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._thumbnailName);
		TexturePoolManager.Instance.ReleaseTexture("ui_store/sale_flag_white");
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x0009A168 File Offset: 0x00098368
	public void OnItemSelected(GameObject selectedItem)
	{
		if (!this._ignoreInput)
		{
			global::UnityEngine.Debug.Log("OnItemSelected");
			StoreCurrencyItem storeCurrencyItem = Util.FindComponent<StoreCurrencyItem>(selectedItem);
			if (storeCurrencyItem != null)
			{
				this._ignoreInput = true;
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
				StoreCurrencyUI.PurchaseOption purchaseOption = storeCurrencyItem.purchaseOption;
				Item offer = purchaseOption.offer;
				this._chosenPurchaseOption = purchaseOption;
				global::UnityEngine.Debug.Log(purchaseOption.name);
				Hub.Instance.WalletManager.PurchaseOffer(offer);
			}
		}
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x0009A1E8 File Offset: 0x000983E8
	private void OnOfferPurchaseFailed(string error)
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		string text = error ?? "ID_UI_TRANSACTION_FAILED_UNKOWN";
		global::UnityEngine.Debug.LogWarning(text);
		ScreenManager.Instance.ShowError(text, null);
		this._chosenPurchaseOption = null;
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x0009A23C File Offset: 0x0009843C
	private void OnOfferPurchaseSucceeded()
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		Item offer = this._chosenPurchaseOption.offer;
		GameObject gameObject = ScreenManager.Instance.OpenPopup("PurchaseConfirmUI", true);
		if (gameObject != null)
		{
			PurchaseConfirmUI component = gameObject.GetComponent<PurchaseConfirmUI>();
			if (component != null)
			{
				component.SetParam("ID_UI_PURCHASE_CONFIRM_TITLE", "ID_UI_PURCHASE_CONFIRM_SUB", Localizer.Format("ID_UI_PURCHASE_CONFIRM_DESC", new object[] { this._chosenPurchaseOption.name }), this._chosenPurchaseOption.iconName, 0, 0, null);
				this._labelCoinsHard = Util.GetObjectExactMatch(base.gameObject, "LabelCoinsHard").GetComponent<UILabel>();
				this._labelCoinsHard.text = Localizer.FormatNumber(Profile.Instance.GetCurrency(Profile.CURRENCY_TYPE.HARD), true);
			}
		}
		this._chosenPurchaseOption = null;
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x0000FA14 File Offset: 0x0000DC14
	private void OnOfferPurchaseCanceled()
	{
		this._ignoreInput = false;
		if (this._chosenPurchaseOption == null)
		{
			return;
		}
		ScreenManager.Instance.HideBlockingOperationUI();
		this._chosenPurchaseOption = null;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x00004E1C File Offset: 0x0000301C
	private void OnClickBanner(GameObject button)
	{
		ScreenManager.Instance.OpenPopup("BeginnerSaleUI", true);
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x0009A31C File Offset: 0x0009851C
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._banner, "CarTexture");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
		}
	}

	// Token: 0x04001862 RID: 6242
	private const string TitlePrefix = "ID_UI_CURRENCY_STORE_TITLE_";

	// Token: 0x04001863 RID: 6243
	public GameObject _itemPrefab;

	// Token: 0x04001864 RID: 6244
	private StoreCurrencyUI.PurchaseOption _chosenPurchaseOption;

	// Token: 0x04001865 RID: 6245
	private UIGrid _grid;

	// Token: 0x04001866 RID: 6246
	private UILabel _labelCoinsHard;

	// Token: 0x04001867 RID: 6247
	private UILabel _labelCoinsSoft;

	// Token: 0x04001868 RID: 6248
	private GameObject _banner;

	// Token: 0x04001869 RID: 6249
	private string _bannerTimerText;

	// Token: 0x0400186A RID: 6250
	private bool _ignoreInput;

	// Token: 0x0400186B RID: 6251
	private string _thumbnailName = string.Empty;

	// Token: 0x0400186C RID: 6252
	private bool reprocessResults;

	// Token: 0x0200035A RID: 858
	[global::System.Serializable]
	public class PurchaseOption
	{
		// Token: 0x0400186D RID: 6253
		public int quantity;

		// Token: 0x0400186E RID: 6254
		public string price;

		// Token: 0x0400186F RID: 6255
		public string notes;

		// Token: 0x04001870 RID: 6256
		public bool isBestOffer;

		// Token: 0x04001871 RID: 6257
		public bool isPopular;

		// Token: 0x04001872 RID: 6258
		public string saleOff;

		// Token: 0x04001873 RID: 6259
		public string saleBonus;

		// Token: 0x04001874 RID: 6260
		public int saleBase;

		// Token: 0x04001875 RID: 6261
		public string name;

		// Token: 0x04001876 RID: 6262
		public string iconName;

		// Token: 0x04001877 RID: 6263
		public Item offer;

		// Token: 0x04001878 RID: 6264
		public Item offerSaleRef;
	}
}
