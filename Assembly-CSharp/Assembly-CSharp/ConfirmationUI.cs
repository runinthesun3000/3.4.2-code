using System;
using EB;

// Token: 0x02000281 RID: 641
public class ConfirmationUI : PopupScript
{
	// Token: 0x0600100D RID: 4109 RVA: 0x0000C211 File Offset: 0x0000A411
	public void SetParameters(string title, string desc, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null);
		this._callback = callback;
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x0000C22A File Offset: 0x0000A42A
	public void SetParameters(string title, string desc, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null, okLabel, cancelLabel);
		this._callback = callback;
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x0000C247 File Offset: 0x0000A447
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x0000C256 File Offset: 0x0000A456
	private void OnCancel()
	{
		if (this._popupType == PopupScript.POPUP_TYPE.OK)
		{
			this.OnOk();
			return;
		}
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}
}
