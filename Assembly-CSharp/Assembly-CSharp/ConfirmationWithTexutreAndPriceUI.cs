using System;
using EB;
using UnityEngine;

// Token: 0x02000282 RID: 642
public class ConfirmationWithTexutreAndPriceUI : PopupScript
{
	// Token: 0x06001012 RID: 4114 RVA: 0x000676C8 File Offset: 0x000658C8
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.SetParameters(titleStringId, subtitleStringId, description, textureName, currency, disableBackButton, popupType, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", "ID_UI_VISUALCONFIRM_LEAVE", callback);
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x000676F8 File Offset: 0x000658F8
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, string hardCurrencyPrice, string softCurrencyPrice, string leaveLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		if (popupType == PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD)
		{
			this._rightButtonPosition = new Vector3(273f, -254f, 0f);
			this._leftButtonPosition = new Vector3(-273f, -254f, 0f);
			this._centerButtonPosition = new Vector3(0f, -254f, 0f);
		}
		base.SetParameters(titleStringId, subtitleStringId, description, popupType, textureName, hardCurrencyPrice, softCurrencyPrice, leaveLabel);
		this._disableBackButton = disableBackButton;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Currency");
		if (objectExactMatch != null)
		{
			if (currency > 0)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UIUtils.SetLabelContents(objectExactMatch, Localizer.FormatNumber((float)currency, true));
			}
			else
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
		}
		this._callback = callback;
		if (string.IsNullOrEmpty(textureName))
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
			if (objectExactMatch2 != null)
			{
				UILabel component = objectExactMatch2.GetComponent<UILabel>();
				if (component != null)
				{
					component.pivot = UIWidget.Pivot.Top;
				}
				objectExactMatch2.transform.localPosition = new Vector3(0f, objectExactMatch2.transform.localPosition.y, objectExactMatch2.transform.localPosition.z);
			}
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle");
			if (objectExactMatch3 != null)
			{
				UILabel component2 = objectExactMatch3.GetComponent<UILabel>();
				if (component2 != null)
				{
					component2.pivot = UIWidget.Pivot.Center;
				}
				objectExactMatch3.transform.localPosition = new Vector3(0f, objectExactMatch3.transform.localPosition.y, objectExactMatch3.transform.localPosition.z);
			}
		}
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x000678BC File Offset: 0x00065ABC
	public void ToggleButton(PopupScript.CALLBACK_BUTTON button, bool enable)
	{
		switch (button)
		{
		case PopupScript.CALLBACK_BUTTON.OK:
		case PopupScript.CALLBACK_BUTTON.HARD_PURCHASE:
			NGUITools.SetActive(this._okGameObject, enable);
			return;
		case PopupScript.CALLBACK_BUTTON.CANCEL:
		case PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE:
			NGUITools.SetActive(this._cancelGameObject, enable);
			return;
		case PopupScript.CALLBACK_BUTTON.CLOSE:
			NGUITools.SetActive(this._leaveGameObject, enable);
			return;
		default:
			return;
		}
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x00067914 File Offset: 0x00065B14
	public void ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON button, bool enable)
	{
		switch (button)
		{
		case PopupScript.CALLBACK_BUTTON.OK:
		case PopupScript.CALLBACK_BUTTON.HARD_PURCHASE:
			NGUITools.SetActive(Util.GetObjectExactMatch(this._okGameObject, "Icon"), enable);
			this.FixButtonLabelPosition(Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOk").GetComponent<UILabel>(), enable);
			return;
		case PopupScript.CALLBACK_BUTTON.CANCEL:
		case PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE:
			NGUITools.SetActive(Util.GetObjectExactMatch(this._cancelGameObject, "Icon"), enable);
			this.FixButtonLabelPosition(Util.GetObjectExactMatch(this._okGameObject, "LabelBtnCancel").GetComponent<UILabel>(), enable);
			return;
		}
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x000679A8 File Offset: 0x00065BA8
	public void TogglePrestigeIcon(PopupScript.CALLBACK_BUTTON button, bool enable)
	{
		UILabel component = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOk").GetComponent<UILabel>();
		switch (button)
		{
		case PopupScript.CALLBACK_BUTTON.OK:
		case PopupScript.CALLBACK_BUTTON.HARD_PURCHASE:
		{
			GameObject gameObject = Util.GetObjectExactMatch(this._okGameObject, "PrestigeIcon");
			if (gameObject != null)
			{
				gameObject.transform.localPosition = new Vector3(-90f, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._okGameObject, "BG_scale");
				objectExactMatch.transform.localScale = new Vector3(0.8f, objectExactMatch.transform.localScale.y, objectExactMatch.transform.localScale.z);
				NGUITools.SetActive(gameObject, enable);
				component.pivot = UIWidget.Pivot.Left;
				component.gameObject.transform.localPosition = new Vector3(-36f, 84f, -3f);
			}
			return;
		}
		case PopupScript.CALLBACK_BUTTON.CANCEL:
		case PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE:
		{
			GameObject gameObject = Util.GetObjectExactMatch(this._cancelGameObject, "PrestigeIcon");
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
				this.FixButtonLabelPosition(Util.GetObjectExactMatch(this._cancelGameObject, "LabelBtnCancel").GetComponent<UILabel>(), enable);
			}
			return;
		}
		}
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x00067B08 File Offset: 0x00065D08
	private void FixButtonLabelPosition(UILabel label, bool enable)
	{
		if (enable)
		{
			label.pivot = UIWidget.Pivot.Left;
			label.gameObject.transform.localPosition = new Vector3(-46f, 84f, -3f);
		}
		else
		{
			label.pivot = UIWidget.Pivot.Center;
			label.gameObject.transform.localPosition = new Vector3(0f, 84f, -3f);
		}
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x00067B78 File Offset: 0x00065D78
	public void SetXPReward(int softCurrencyXpReward, int hardCurrencyXPReward)
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "SoftXPLabel").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "HardXPLabel").GetComponent<UILabel>();
		component.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { string.Format("{0:0}", softCurrencyXpReward) });
		component2.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { string.Format("{0:0}", hardCurrencyXPReward) });
		NGUITools.SetActive(component.transform.parent.gameObject, softCurrencyXpReward != 0);
		NGUITools.SetActive(component2.transform.parent.gameObject, hardCurrencyXPReward != 0);
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x0000C277 File Offset: 0x0000A477
	private void OnPurchaseWithHardCurrency()
	{
		if (this._popupType == PopupScript.POPUP_TYPE.OK)
		{
			this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		}
		else
		{
			this._pressedButton = PopupScript.CALLBACK_BUTTON.HARD_PURCHASE;
		}
		base.ClosePopup();
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x0000C29D File Offset: 0x0000A49D
	private void OnPurchaseWithSoftCurrency()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE;
		base.ClosePopup();
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x0000C2AC File Offset: 0x0000A4AC
	private void OnLeave()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CLOSE;
		base.ClosePopup();
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x00067C3C File Offset: 0x00065E3C
	public void ToggleSaleBanners(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, enable);
		}
		if (objectExactMatch2 != null)
		{
			NGUITools.SetActive(objectExactMatch2, enable);
		}
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x00067C94 File Offset: 0x00065E94
	public void SetupSalePrices(CarDB.CarMetaData carMetadata)
	{
		this.SetupSaleBanner(carMetadata.softCost, carMetadata.softCostSale, Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft"));
		this.SetupSaleBanner(carMetadata.hardCost, carMetadata.hardCostSale, Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard"));
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00067CE8 File Offset: 0x00065EE8
	private void SetupSaleBanner(int cost, int costSale, GameObject saleBannerGameObj)
	{
		if (costSale <= 0)
		{
			NGUITools.SetActive(saleBannerGameObj, false);
			return;
		}
		string text = string.Format("{0:0}", cost);
		GameObject objectExactMatch = Util.GetObjectExactMatch(saleBannerGameObj, "LabelCostSale");
		if (objectExactMatch != null)
		{
			UIUtils.SetLabelContents(objectExactMatch, text);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(saleBannerGameObj, "ScratchPanel");
		if (objectExactMatch2 != null)
		{
			int length = text.Length;
			float num = 1.2f * (float)length / 3f;
			objectExactMatch2.transform.localScale = new Vector3(num, 1f, 1f);
		}
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x0000C2BB File Offset: 0x0000A4BB
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnLeave();
		}
	}
}
