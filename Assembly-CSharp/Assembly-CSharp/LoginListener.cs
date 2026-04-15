using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000250 RID: 592
public class LoginListener : MonoBehaviour, global::EB.Sparx.LoginListener
{
	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x0000B766 File Offset: 0x00009966
	// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x0000B76E File Offset: 0x0000996E
	public global::LoginListener.LoginSelect LoginType { get; set; }

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x0000B777 File Offset: 0x00009977
	public bool IsLoggedIn
	{
		get
		{
			return Hub.Instance.State == HubState.Connected;
		}
	}

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x0000B786 File Offset: 0x00009986
	// (set) Token: 0x06000EAA RID: 3754 RVA: 0x0000B78E File Offset: 0x0000998E
	public bool IsLoggingIn
	{
		get
		{
			return this._isLoggingIn;
		}
		set
		{
			if (this._isLoggingIn != value)
			{
				this._isLoggingIn = value;
				ScreenManager.Instance.DisplayLoadingScreen(value, "Login");
			}
		}
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x0000B7B3 File Offset: 0x000099B3
	private void Awake()
	{
		this.LoginType = global::LoginListener.LoginSelect.Existing;
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x0000B7BC File Offset: 0x000099BC
	public void Login(bool silent)
	{
		this.IsLoggingIn = true;
		this._isNameChange = false;
		Hub.Instance.LoginManager.Login(false);
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0000B7DC File Offset: 0x000099DC
	public void Logout()
	{
		this.IsLoggingIn = true;
		this._isNameChange = false;
		Hub.Instance.LoginManager.Logout();
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0000B7FB File Offset: 0x000099FB
	public void ChangeName()
	{
		this._isNameChange = true;
		Hub.Instance.LoginManager.ChangeName();
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x0005EDA0 File Offset: 0x0005CFA0
	public void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error)
	{
		global::UnityEngine.Debug.Log("Show LoginScreen with flags: " + flags.ToString());
		this._flags = flags;
		this._data = data;
		switch (flags)
		{
		case LoginScreenFlags.NameSelect:
			this._isNameChange = true;
			ScreenManager.Instance.OpenScreen("LoginNameUI", false);
			break;
		default:
			if (flags != LoginScreenFlags.CreateAccount)
			{
				if (flags != LoginScreenFlags.InvalidCredential)
				{
					if (flags == LoginScreenFlags.AllowSkip)
					{
						Hub.Instance.LoginManager.LoginGuest();
					}
					else
					{
						global::UnityEngine.Debug.Log("Showing login screen for type: " + this.LoginType.ToString());
						global::LoginListener.LoginSelect loginType = this.LoginType;
						if (loginType != global::LoginListener.LoginSelect.Create)
						{
							if (loginType != global::LoginListener.LoginSelect.Existing)
							{
								global::UnityEngine.Debug.LogWarning("NOT IMPLEMENTED");
								Hub.Instance.LoginManager.LoginGuest();
							}
							else
							{
								ScreenManager.Instance.OpenPopup("LoginExistingUI", true);
							}
						}
						else
						{
							ScreenManager.Instance.OpenPopup("LoginCreateUI", true);
						}
						List<GameObject> loginScreens = this.GetLoginScreens();
						foreach (GameObject gameObject in loginScreens)
						{
							gameObject.SendMessage("SetEmail", PlayerPrefs.GetString("sparx-email", string.Empty));
							gameObject.SendMessage("SetPassword", PlayerPrefs.GetString("sparx-password", string.Empty));
						}
					}
				}
				else if (!string.IsNullOrEmpty(error))
				{
					ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
					{
						this.InvalidCredentialLogin();
					}));
				}
				else
				{
					this.InvalidCredentialLogin();
				}
			}
			else
			{
				GameObject gameObject2 = ScreenManager.Instance.GetPopup("LoginCreateUI");
				if (gameObject2 == null)
				{
					gameObject2 = ScreenManager.Instance.OpenPopup("LoginCreateUI", true);
				}
				LoginCreateUI component = gameObject2.GetComponent<LoginCreateUI>();
				component.SetData(data);
			}
			break;
		case LoginScreenFlags.AccountMerge:
			if (ScreenManager.Instance.GetPopup("LoginMergeUI") == null)
			{
				GameObject gameObject3 = ScreenManager.Instance.OpenPopup("LoginMergeUI", true);
				gameObject3.GetComponent<LoginMergeUI>().SetData(data);
			}
			break;
		}
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x0005EFFC File Offset: 0x0005D1FC
	private void InvalidCredentialLogin()
	{
		GameObject gameObject = ScreenManager.Instance.OpenPopup("LoginExistingUI", true);
		LoginExistingUI component = gameObject.GetComponent<LoginExistingUI>();
		component.onCloseCallback = SafeAction.Wrap(this, delegate
		{
			Hub.Instance.LoginManager.LoginGuest();
		});
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x0000B813 File Offset: 0x00009A13
	public void CloseLoginScreen()
	{
		global::UnityEngine.Debug.Log("CloseLoginScreen");
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x0005F04C File Offset: 0x0005D24C
	public void EnableInput(bool enabled)
	{
		if (!enabled)
		{
			List<GameObject> loginScreens = this.GetLoginScreens();
			if (loginScreens.Count > 0)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
			}
		}
		else
		{
			ScreenManager.Instance.HideBlockingOperationUI();
		}
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x0005F098 File Offset: 0x0005D298
	public void OnLoggedIn()
	{
		global::UnityEngine.Debug.Log("Logged In");
		Setup.Instance.LoadTuningData();
		ScreenManager.Instance.gameObject.BroadcastMessage("OnLoggedIn", SendMessageOptions.DontRequireReceiver);
		AchievementManager.OnLoggedInToKabam();
		this.IsLoggingIn = false;
		this._isNameChange = false;
		Setup.Instance.OnLoggedIn();
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x0005F0EC File Offset: 0x0005D2EC
	private IEnumerator HandleNameError()
	{
		if (ScreenManager.Instance.GetScreen("LoginNameUI") != null)
		{
			ScreenManager.Instance.CloseScreen("LoginNameUI");
		}
		yield return new WaitForFixedUpdate();
		Hub.Instance.LoginManager.ChangeName();
		yield break;
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x0005F100 File Offset: 0x0005D300
	public void OnLoginFailed(string error, bool silent, bool fatal)
	{
		this.IsLoggingIn = false;
		global::UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"[",
			global::UnityEngine.Time.frameCount,
			"] Login failed ",
			error,
			" flags is ",
			this._flags.ToString()
		}));
		ScreenManager.Instance.DisplayLoadingScreen(true, "LoginFail");
		base.StartCoroutine("HandleLoginFailed", error);
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x0005F180 File Offset: 0x0005D380
	private IEnumerator HandleLoginFailed(string error)
	{
		yield return new WaitForFixedUpdate();
		if (!this._isNameChange && string.IsNullOrEmpty(error))
		{
			global::UnityEngine.Debug.Log("Login as guest");
			this.IsLoggingIn = true;
			Hub.Instance.LoginManager.LoginGuest();
		}
		else
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (this._isNameChange)
				{
					base.StartCoroutine(this.HandleNameError());
				}
				else if (Hub.Instance.LoginManager.LoginState == LoginState.Disconnected)
				{
					global::UnityEngine.Debug.Log("Attempt to relogin");
					this.Login(false);
				}
			}));
		}
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoginFail");
		yield break;
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0005F1AC File Offset: 0x0005D3AC
	public void OnDisconnected(string error)
	{
		global::UnityEngine.Debug.Log(string.Concat(new object[] { "OnDisconnected: ", error, ", IsLoggingIn = ", this.IsLoggingIn }));
		if (!this.IsLoggingIn)
		{
			if (!string.IsNullOrEmpty(error))
			{
				ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					base.StartCoroutine(this.HandleDisconnect());
				}));
			}
		}
		else
		{
			ScreenManager.Instance.BroadcastMessage("OnLoggedOut", SendMessageOptions.DontRequireReceiver);
		}
		this.IsLoggingIn = false;
		this._isNameChange = false;
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x0005F244 File Offset: 0x0005D444
	private IEnumerator HandleDisconnect()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_ERROR_DISCONNECT_TITLE", "ID_UI_ERROR_DISCONNECT_DESC");
		ScreenManager.Instance.DisplayLoadingScreen(true, "Disconnect");
		ScreenManager.Instance.BroadcastMessage("OnDisconnect", SendMessageOptions.DontRequireReceiver);
		Setup.Instance.DestroyAllSequences();
		ScreenManager.Instance.CloseAllScreens();
		ScreenManager.Instance.CloseAllPopups();
		yield return new WaitForFixedUpdate();
		Setup.Instance.LoadMainSceneOnLogin = true;
		this.Login(false);
		ScreenManager.Instance.DisplayLoadingScreen(false, "Disconnect");
		yield break;
	}

	// Token: 0x06000EB9 RID: 3769 RVA: 0x00002A75 File Offset: 0x00000C75
	public void OnOfflineDataLoaded()
	{
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x0005F260 File Offset: 0x0005D460
	public void OnNewVersionRequired(string storeUrl)
	{
		ScreenManager.Instance.ShowConfirmation("ID_UI_NEW_BUILD_TITLE", "ID_UI_NEW_BUILD_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			Application.OpenURL(storeUrl);
			this.Login(false);
		});
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0005F2A4 File Offset: 0x0005D4A4
	private List<GameObject> GetLoginScreens()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (string text in this.loginScreenNames)
		{
			GameObject popup = ScreenManager.Instance.GetPopup(text);
			if (popup != null)
			{
				list.Add(popup);
			}
		}
		return list;
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x0005F2FC File Offset: 0x0005D4FC
	private GameObject GetTopLoginScreen()
	{
		foreach (string text in this.loginScreenNames)
		{
			GameObject popup = ScreenManager.Instance.GetPopup(text);
			if (popup != null)
			{
				return popup;
			}
		}
		return null;
	}

	// Token: 0x04000EC8 RID: 3784
	private LoginScreenFlags _flags;

	// Token: 0x04000EC9 RID: 3785
	private Hashtable _data;

	// Token: 0x04000ECA RID: 3786
	private string[] loginScreenNames = new string[] { "ChangeNameUI", "LoginCreateUI", "LoginExistingUI", "LoginMergeUI", "LoginSelectUI" };

	// Token: 0x04000ECB RID: 3787
	private bool _isLoggingIn;

	// Token: 0x04000ECC RID: 3788
	private bool _isNameChange;

	// Token: 0x02000251 RID: 593
	public enum LoginSelect
	{
		// Token: 0x04000ED0 RID: 3792
		Create,
		// Token: 0x04000ED1 RID: 3793
		Existing,
		// Token: 0x04000ED2 RID: 3794
		Facebook
	}
}
