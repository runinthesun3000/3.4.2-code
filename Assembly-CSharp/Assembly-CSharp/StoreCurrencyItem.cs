using System;
using EB;
using UnityEngine;

// Token: 0x02000358 RID: 856
public class StoreCurrencyItem : MonoBehaviour
{
	// Token: 0x17000393 RID: 915
	// (get) Token: 0x06001697 RID: 5783 RVA: 0x0000F974 File Offset: 0x0000DB74
	// (set) Token: 0x06001696 RID: 5782 RVA: 0x0000F965 File Offset: 0x0000DB65
	public StoreCurrencyUI.PurchaseOption purchaseOption
	{
		get
		{
			return this._purchaseOption;
		}
		set
		{
			this._purchaseOption = value;
			this.Refresh();
		}
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x00099478 File Offset: 0x00097678
	public void Refresh()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Quantity");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "ScratchPanel");
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "bonus_price_bg"), false);
		UIUtils.SetLabelContents(base.gameObject, "LabelItemTotalQuantity", string.Empty);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CostSale"), false);
		if (objectExactMatch2 != null)
		{
			NGUITools.SetActive(objectExactMatch2, false);
		}
		bool flag = !string.IsNullOrEmpty(this.purchaseOption.saleBonus);
		if (flag)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemQuantity", Localizer.FormatNumber((float)this.purchaseOption.saleBase, true));
			if (objectExactMatch2 != null)
			{
				int length = this.purchaseOption.saleBase.ToString().Length;
				float num = 1.25f * (float)length / 3f;
				objectExactMatch2.transform.localScale = new Vector3(num, 1f, 1f);
				NGUITools.SetActive(objectExactMatch2, true);
			}
			string text = this.purchaseOption.quantity.ToString();
			UIUtils.SetLabelContents(base.gameObject, "LabelItemTotalQuantity", text);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Bonus"), true);
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "ExtraBonus");
			UIWidget component = Util.GetObjectExactMatch(objectExactMatch3, "bg").GetComponent<UIWidget>();
			Color color = component.color;
			global::UnityEngine.Debug.LogWarning("saleColor is " + color.ToString());
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Bonus");
			UIWidget component2 = Util.GetObjectExactMatch(objectExactMatch4, "bg").GetComponent<UIWidget>();
			component2.color = color;
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "bonus_price_bg"), true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Bonus"), true);
			NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch4, "LabelItemBonusDesc"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch4, "LabelItemBonusQuantity"), false);
		}
		else
		{
			bool flag2 = !string.IsNullOrEmpty(this.purchaseOption.saleOff);
			if (flag2 && this.purchaseOption.offerSaleRef != null)
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "LabelItemCostCurrency"), false);
				NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "CostSale"), true);
				UIUtils.SetLabelContents(base.gameObject, "LabelItemSaleCostCurrency", this.purchaseOption.price);
				UIUtils.SetLabelContents(base.gameObject, "LabelItemOriginalCostCurrency", this.purchaseOption.offerSaleRef.localizedCost);
			}
			UIUtils.SetLabelContents(base.gameObject, "LabelItemQuantity", Localizer.FormatNumber((float)this.purchaseOption.quantity, true));
			string text2 = string.Empty;
			int num2 = Dot.Integer("igcBonus", this._purchaseOption.offer.info, 0);
			if (num2 > 0)
			{
				if (Tuning.Instance.StoreCurrencyBonusInPercentage)
				{
					float num3 = (float)num2 / (float)(this.purchaseOption.quantity - num2);
					int num4 = Mathf.RoundToInt(num3 * 100f);
					text2 = Localizer.Format("ID_UI_CURRENCY_STORE_BONUS_PERCENT", new object[] { num4 });
				}
				else
				{
					text2 = Localizer.Format("ID_UI_CURRENCY_STORE_BONUS_NUMBER", new object[] { num2 });
				}
			}
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Bonus"), num2 > 0);
			UIUtils.SetLabelContents(base.gameObject, "LabelItemBonusQuantity", text2);
		}
		UIUtils.SetLabelContents(base.gameObject, "LabelItemCostCurrency", this.purchaseOption.price);
		UIUtils.SetLabelContents(base.gameObject, "LabelName", this._purchaseOption.name);
		bool flag3 = !string.IsNullOrEmpty(this.purchaseOption.saleOff) || !string.IsNullOrEmpty(this.purchaseOption.saleBonus);
		bool flag4 = this.purchaseOption.notes.Length > 0 && !flag3;
		UIUtils.SetLabelContents(base.gameObject, "LabelItemGeneralNote", this.purchaseOption.notes);
		Util.GetObjectExactMatch(base.gameObject, "GeneralNote").SetActive(flag4);
		bool flag5 = !string.IsNullOrEmpty(this.purchaseOption.saleOff);
		bool flag6 = !flag4 && this.purchaseOption.isBestOffer && !flag5;
		bool flag7 = !flag4 && this.purchaseOption.isPopular && !this.purchaseOption.isBestOffer && !flag5;
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "BestValue"), flag6);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Popular"), flag7);
		bool flag8 = !string.IsNullOrEmpty(this.purchaseOption.saleBonus);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "ExtraBonus"), flag8);
		if (flag8)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemBonusPercent", this.purchaseOption.saleBonus);
		}
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Sale"), flag5);
		if (flag5)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemSale", this.purchaseOption.saleOff);
		}
		else if (flag6)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemBestValue", "ID_UI_CURRENCY_STORE_BEST_VALUE");
		}
		else if (flag7)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelItemPopular", "ID_UI_CURRENCY_STORE_POPULAR");
		}
		if (this.IsBeginnerSale())
		{
			TexturePoolManager.Instance.LoadTexture("ui_store/sale_flag_red", this, new global::EB.Action<Texture2D>(this.OnSaleTextureLoaded));
		}
		TexturePoolManager.Instance.LoadTexture(this._purchaseOption.iconName, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x00099A64 File Offset: 0x00097C64
	private void OnTextureLoaded(Texture2D tex)
	{
		if (tex != null)
		{
			global::UnityEngine.Debug.Log("OnTextureLoaded: " + tex.name);
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
			component.mainTexture = tex;
			TextureFade textureFade = Util.FindComponent<TextureFade>(Util.GetObjectExactMatch(base.gameObject, "Texture"));
			textureFade.SetTexture(component);
		}
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x00099ACC File Offset: 0x00097CCC
	private void OnSaleTextureLoaded(Texture2D tex)
	{
		if (tex != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "TextureSaleFlag").GetComponent<UITexture>();
			component.mainTexture = tex;
		}
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x0000F97C File Offset: 0x0000DB7C
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._purchaseOption.iconName);
		if (this.IsBeginnerSale())
		{
			TexturePoolManager.Instance.ReleaseTexture("ui_store/sale_flag_red");
		}
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x0000F9AD File Offset: 0x0000DBAD
	private bool IsBeginnerSale()
	{
		return Dot.Integer("beginner", this._purchaseOption.offer.info, 0) == 1;
	}

	// Token: 0x04001861 RID: 6241
	private StoreCurrencyUI.PurchaseOption _purchaseOption;
}
