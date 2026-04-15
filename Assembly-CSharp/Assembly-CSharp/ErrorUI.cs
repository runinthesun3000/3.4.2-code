using System;
using EB;
using UnityEngine;

// Token: 0x0200028D RID: 653
public class ErrorUI : PopupScript
{
	// Token: 0x0600106D RID: 4205 RVA: 0x00069148 File Offset: 0x00067348
	public void ShowError(string error, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_ERROR_TITLE");
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", error);
		this._callback = callback;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.Close;
		}
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x00002A75 File Offset: 0x00000C75
	protected override void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName)
	{
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x0000C69B File Offset: 0x0000A89B
	protected override void OnTransitionOutComplete()
	{
		base.OnTransitionOutComplete();
	}
}
