using System;
using EB;
using UnityEngine;

// Token: 0x020003C1 RID: 961
public class PopupScript : MonoBehaviour
{
	// Token: 0x06001967 RID: 6503 RVA: 0x00010FD5 File Offset: 0x0000F1D5
	public void SetParentScreen(GameObject parentScreen)
	{
		this.parentScreen = parentScreen;
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x00010FDE File Offset: 0x0000F1DE
	public void ClosePopup()
	{
		this.OnClose();
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x00002A75 File Offset: 0x00000C75
	protected virtual void OnAwake()
	{
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x000AA8FC File Offset: 0x000A8AFC
	protected virtual void OnStart()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "CloseButton");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, this.showCloseButton);
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.Close;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch2);
		UIUtils.ResizeLabelForText(uilabel);
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x000AA96C File Offset: 0x000A8B6C
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName)
	{
		this.SetParameters(title, subtitle, desc, popupType, textureName, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", "ID_UI_VISUALCONFIRM_LEAVE");
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x000AA998 File Offset: 0x000A8B98
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName, string okLabel, string cancelLabel)
	{
		this.SetParameters(title, subtitle, desc, popupType, textureName, okLabel, cancelLabel, "ID_UI_VISUALCONFIRM_LEAVE");
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x000AA9BC File Offset: 0x000A8BBC
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName, string okLabel, string cancelLabel, string leaveLabel)
	{
		this._popupType = popupType;
		this.texName = textureName;
		UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", title);
		UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", subtitle);
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", desc);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnOk", okLabel);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnCancel", cancelLabel);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnLeave", leaveLabel);
		switch (popupType)
		{
		case PopupScript.POPUP_TYPE.OK:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._centerButtonPosition.x, this._okGameObject.transform.localPosition.y, this._centerButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, false);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, false);
			}
			break;
		case PopupScript.POPUP_TYPE.OK_CANCEL:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._rightButtonPosition.x, this._okGameObject.transform.localPosition.y, this._rightButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, true);
				this._cancelGameObject.transform.localPosition = new Vector3(this._leftButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._leftButtonPosition.z);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, false);
			}
			break;
		case PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._rightButtonPosition.x, this._okGameObject.transform.localPosition.y, this._rightButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, true);
				this._cancelGameObject.transform.localPosition = new Vector3(this._centerButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._centerButtonPosition.z);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, true);
				this._leaveGameObject.transform.localPosition = new Vector3(this._leftButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._leftButtonPosition.z);
			}
			break;
		}
		if (textureName != null)
		{
			TexturePoolManager.Instance.LoadTexture(textureName, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
		else
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "PopupImage");
			NGUITools.SetActive(objectExactMatch, false);
		}
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x000AAD44 File Offset: 0x000A8F44
	private void OnTextureLoaded(Texture2D tex)
	{
		if (tex == null)
		{
			return;
		}
		global::UnityEngine.Debug.Log("OnTextureLoaded: " + tex.name);
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		component.mainTexture = tex;
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x00010FE6 File Offset: 0x0000F1E6
	protected virtual void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this.texName))
		{
			TexturePoolManager.Instance.ReleaseTexture(this.texName);
		}
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x00002A75 File Offset: 0x00000C75
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x00011008 File Offset: 0x0000F208
	protected virtual void HandleOpenPopup()
	{
		this.OnTransitionInComplete();
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x00011010 File Offset: 0x0000F210
	protected virtual void OnClose()
	{
		this.OnTransitionOutComplete();
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x00002A75 File Offset: 0x00000C75
	protected virtual void OnTransitionInComplete()
	{
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x000AAD90 File Offset: 0x000A8F90
	protected virtual void OnTransitionOutComplete()
	{
		string text = base.GetType().ToString();
		if (text != "PopupScript")
		{
			ScreenManager.Instance.ClosePopup(text);
		}
		else
		{
			ScreenManager.Instance.ClosePopup();
		}
		if (this._callback != null)
		{
			this._callback(this._pressedButton);
		}
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x00011018 File Offset: 0x0000F218
	private void Start()
	{
		this.OnStart();
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x00011020 File Offset: 0x0000F220
	private void Awake()
	{
		this.OnAwake();
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x000AADF0 File Offset: 0x000A8FF0
	private void Update()
	{
		string text = base.GetType().ToString();
		this.OnUpdate();
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x00011028 File Offset: 0x0000F228
	private void OnOpenPopup()
	{
		this.HandleOpenPopup();
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x00010FDE File Offset: 0x0000F1DE
	protected virtual void Close(GameObject caller)
	{
		this.OnClose();
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x00002A75 File Offset: 0x00000C75
	private void UpdateLabelContents()
	{
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x00002A75 File Offset: 0x00000C75
	protected virtual void OnBackClicked()
	{
	}

	// Token: 0x04001BD3 RID: 7123
	public Vector3 _rightButtonPosition = new Vector3(194f, -76f, -1f);

	// Token: 0x04001BD4 RID: 7124
	public Vector3 _leftButtonPosition = new Vector3(-229f, -76f, -1f);

	// Token: 0x04001BD5 RID: 7125
	public Vector3 _centerButtonPosition = new Vector3(0f, -76f, -1f);

	// Token: 0x04001BD6 RID: 7126
	public global::EB.Action<PopupScript.CALLBACK_BUTTON> _callback;

	// Token: 0x04001BD7 RID: 7127
	public bool showCloseButton = true;

	// Token: 0x04001BD8 RID: 7128
	public GameObject parentScreen;

	// Token: 0x04001BD9 RID: 7129
	public GameObject _okGameObject;

	// Token: 0x04001BDA RID: 7130
	public GameObject _cancelGameObject;

	// Token: 0x04001BDB RID: 7131
	public GameObject _leaveGameObject;

	// Token: 0x04001BDC RID: 7132
	protected PopupScript.CALLBACK_BUTTON _pressedButton;

	// Token: 0x04001BDD RID: 7133
	protected bool _disableBackButton;

	// Token: 0x04001BDE RID: 7134
	private string texName;

	// Token: 0x04001BDF RID: 7135
	protected PopupScript.POPUP_TYPE _popupType;

	// Token: 0x020003C2 RID: 962
	public enum POPUP_TYPE
	{
		// Token: 0x04001BE1 RID: 7137
		OK,
		// Token: 0x04001BE2 RID: 7138
		OK_CANCEL,
		// Token: 0x04001BE3 RID: 7139
		LEAVE_SOFT_HARD
	}

	// Token: 0x020003C3 RID: 963
	public enum CALLBACK_BUTTON
	{
		// Token: 0x04001BE5 RID: 7141
		OK,
		// Token: 0x04001BE6 RID: 7142
		CANCEL,
		// Token: 0x04001BE7 RID: 7143
		CLOSE,
		// Token: 0x04001BE8 RID: 7144
		SOFT_PURCHASE,
		// Token: 0x04001BE9 RID: 7145
		HARD_PURCHASE
	}
}
