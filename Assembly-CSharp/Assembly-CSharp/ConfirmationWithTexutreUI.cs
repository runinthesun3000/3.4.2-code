using System;
using EB;
using UnityEngine;

// Token: 0x02000283 RID: 643
public class ConfirmationWithTexutreUI : PopupScript
{
	// Token: 0x06001021 RID: 4129 RVA: 0x00067D88 File Offset: 0x00065F88
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.SetParameters(titleStringId, subtitleStringId, description, textureName, currency, disableBackButton, popupType, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", callback);
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00067DB4 File Offset: 0x00065FB4
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(titleStringId, subtitleStringId, description, popupType, textureName, okLabel, cancelLabel);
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

	// Token: 0x06001023 RID: 4131 RVA: 0x0000C247 File Offset: 0x0000A447
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x0000C2CE File Offset: 0x0000A4CE
	private void OnCancel()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x0000C2DD File Offset: 0x0000A4DD
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnCancel();
		}
	}
}
