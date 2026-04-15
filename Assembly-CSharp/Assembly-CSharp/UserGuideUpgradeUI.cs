using System;
using EB;
using UnityEngine;

// Token: 0x0200038D RID: 909
public class UserGuideUpgradeUI : PopupScript
{
	// Token: 0x0600183B RID: 6203 RVA: 0x000A37A8 File Offset: 0x000A19A8
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.SetParameters(titleStringId, subtitleStringId, description, textureName, currency, popupType, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", callback);
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x000A37D0 File Offset: 0x000A19D0
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(titleStringId, subtitleStringId, description, PopupScript.POPUP_TYPE.OK_CANCEL, textureName, okLabel, cancelLabel);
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

	// Token: 0x0600183D RID: 6205 RVA: 0x000A3934 File Offset: 0x000A1B34
	public void SetUpgradeLevel(bool visible, int level)
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "level_lbl").GetComponent<UILabel>();
		component.text = level.ToString();
		NGUITools.SetActive(component.gameObject, visible);
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x0000C247 File Offset: 0x0000A447
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x0000C2CE File Offset: 0x0000A4CE
	private void OnCancel()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}
}
