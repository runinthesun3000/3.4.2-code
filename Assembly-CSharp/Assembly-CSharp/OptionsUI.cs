using System;
using System.Collections;
using System.Collections.Specialized;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002F6 RID: 758
public class OptionsUI : MonoBehaviour
{
	// Token: 0x0600138C RID: 5004 RVA: 0x00080294 File Offset: 0x0007E494
	private void Awake()
	{
		this.cr = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
		this.cr.DisableInput();
		this._title = Util.GetObjectExactMatch(base.gameObject, "Title");
		this._topBox = Util.GetObjectExactMatch(base.gameObject, "TopBox");
		this._gameBox = Util.GetObjectExactMatch(base.gameObject, "GamesBox");
		this._forumBox = Util.GetObjectExactMatch(base.gameObject, "ForumBox");
		this._supportBox = Util.GetObjectExactMatch(base.gameObject, "SupportBox");
		this._controls = Util.GetObjectExactMatch(base.gameObject, "ButtonControls");
		this._topBarUI = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.NONE)
		{
			NGUITools.SetActive(this._controls, false);
		}
		this._accountButtons = Util.GetObjectExactMatch(base.gameObject, "AccountButtons");
		this._login = Util.GetObjectExactMatch(this._accountButtons, "ButtonLogin");
		this._logout = Util.GetObjectExactMatch(this._accountButtons, "ButtonLogout");
		this._create = Util.GetObjectExactMatch(base.gameObject, "ButtonCreate");
		this._Legal = Util.GetObjectExactMatch(base.gameObject, "ButtonLegal");
		this._fbLogout = Util.GetObjectExactMatch(base.gameObject, "ButtonFBLogout");
		this._anchorFbLoginCreate = Util.GetObjectExactMatch(base.gameObject, "Anchor_FbLoginCreate");
		this._anchorLoginOnly = Util.GetObjectExactMatch(base.gameObject, "Anchor_LoginOnly");
		this._anchorLoginCreate = Util.GetObjectExactMatch(base.gameObject, "Anchor_LoginCreate");
		this._anchorFbLogin = Util.GetObjectExactMatch(base.gameObject, "Anchor_FbLogin");
		this._unitToggle = Util.GetObjectExactMatch(base.gameObject, "ToggleIcon");
		this._locatorMetric = Util.GetObjectExactMatch(base.gameObject, "LocatorMetric");
		this._locatorImperial = Util.GetObjectExactMatch(base.gameObject, "LocatorImperial");
		this._unitToggle.transform.localPosition = ((!Options.UseImperial) ? this._locatorMetric.transform.localPosition : this._locatorImperial.transform.localPosition);
		this._animBG = global::UnityEngine.Object.Instantiate(Resources.Load("UI/ClosingBG")) as GameObject;
		this._animBG.transform.parent = base.gameObject.transform;
		this._animBG.transform.localScale = Vector3.one;
		this._animBG.transform.localPosition = Vector3.zero;
		this.Refresh();
		this._originalPositions.Add(this._title, this._title.transform.localPosition);
		this._originalPositions.Add(this._topBox, this._topBox.transform.localPosition);
		this._originalPositions.Add(this._gameBox, this._gameBox.transform.localPosition);
		this._originalPositions.Add(this._forumBox, this._forumBox.transform.localPosition);
		this._originalPositions.Add(this._supportBox, this._supportBox.transform.localPosition);
		this._originalPositions.Add(this._Legal, this._Legal.transform.localPosition);
		this._originalPositions.Add(this._fbLogout, this._fbLogout.transform.localPosition);
		this._originalPositions.Add(this._accountButtons, this._accountButtons.transform.localPosition);
		this._originalPositions.Add(this._create, this._create.transform.localPosition);
		if (EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE)
		{
			this._originalPositions.Add(this._controls, this._controls.transform.localPosition);
		}
		foreach (object obj in this._originalPositions.Keys)
		{
			GameObject gameObject = (GameObject)obj;
			gameObject.transform.localPosition = new Vector3(0f, 5000f, 0f);
		}
		this._playerId = Hub.Instance.LoginManager.LocalUserId;
		this._flagDoubleIcon1 = Util.GetObjectExactMatch(base.gameObject, "FlagDoubleIcon1").GetComponent<UITexture>();
		this._flagDoubleIcon2 = Util.GetObjectExactMatch(base.gameObject, "FlagDoubleIcon2").GetComponent<UITexture>();
		this._flagSingleIcon = Util.GetObjectExactMatch(base.gameObject, "FlagSingleIcon").GetComponent<UITexture>();
		UIUtils.SetAllAlphaValues(this._gameBox, 1f);
		NGUITools.SetActive(this._flagSingleIcon.transform.parent.parent.gameObject, false);
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x000807CC File Offset: 0x0007E9CC
	private void Start()
	{
		this._musicSlider = Util.FindComponent<UISlider>(Util.GetObjectExactMatch(base.gameObject, "MusicSlider"));
		this._sfxSlider = Util.FindComponent<UISlider>(Util.GetObjectExactMatch(base.gameObject, "SFXSlider"));
		this._musicSlider.sliderValue = AudioControl.MusicLevel;
		this._sfxSlider.sliderValue = AudioControl.SFXLevel;
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x0008083C File Offset: 0x0007EA3C
	private IEnumerator AnimateIn()
	{
		ClosingBG closingBG = this._animBG.GetComponent<ClosingBG>();
		while (!closingBG.AnimationFinished)
		{
			yield return new WaitForFixedUpdate();
		}
		float duration = 0.4f;
		float curDelay = 0f;
		float delaySpacer = duration * 0.2f;
		foreach (object obj2 in this._originalPositions.Keys)
		{
			GameObject obj = (GameObject)obj2;
			Vector3 origPos = (Vector3)this._originalPositions[obj];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, origPos + new Vector3(3000f, 0f, 0f), origPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x00080858 File Offset: 0x0007EA58
	private IEnumerator AnimateInButtons()
	{
		float duration = 0.4f;
		float curDelay = 0f;
		float delaySpacer = duration * 0.2f;
		foreach (object obj2 in this._buttonPositions.Keys)
		{
			GameObject obj = (GameObject)obj2;
			Vector3 origPos = (Vector3)this._buttonPositions[obj];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, origPos + new Vector3(3000f, 0f, 0f), origPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x00080874 File Offset: 0x0007EA74
	private void OnTextureLoaded(Texture2D texture)
	{
		UITexture uitexture = ((Profile.Instance.Language != Language.English) ? this._flagSingleIcon : this._flagDoubleIcon1);
		if (texture != null)
		{
			uitexture.mainTexture = texture;
			uitexture.MakePixelPerfect();
			uitexture.GetComponent<TextureFade>().SetTexture(uitexture);
		}
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x0000E11D File Offset: 0x0000C31D
	private void OnSecondaryTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._flagDoubleIcon2.mainTexture = texture;
			this._flagDoubleIcon2.MakePixelPerfect();
			this._flagDoubleIcon2.GetComponent<TextureFade>().SetTexture(this._flagDoubleIcon2);
		}
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x00002A75 File Offset: 0x00000C75
	private void OnOpenScreen()
	{
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x0000E158 File Offset: 0x0000C358
	private void OnLoggedIn()
	{
		this.Refresh();
		this.AnimateInButtons();
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x0000E167 File Offset: 0x0000C367
	private void OnLoggedOut()
	{
		this.Refresh();
		this.AnimateInButtons();
		if (this._topBarUI != null)
		{
			this._topBarUI.ToggleGachaSaleBanner(false);
		}
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x000808C8 File Offset: 0x0007EAC8
	private void Refresh()
	{
		bool flag = Hub.Instance.State == HubState.Connected;
		global::EB.Debug.Log("loggedIn: " + flag, new object[0]);
		bool flag2 = flag;
		if (flag)
		{
			string text = "ID_UI_OPTIONS_GUEST";
			User localUser = Hub.Instance.LoginManager.LocalUser;
			flag2 = localUser.HasEmail;
			if (localUser.HasEmail)
			{
				text = localUser.Email;
				NGUITools.SetActive(this._create, false);
				NGUITools.SetActive(this._login, false);
				NGUITools.SetActive(this._logout, true);
			}
			else
			{
				NGUITools.SetActive(this._create, true);
				NGUITools.SetActive(this._login, true);
				NGUITools.SetActive(this._logout, false);
			}
			UIUtils.SetLabelContents(base.gameObject, "KabamId", text);
		}
		else
		{
			NGUITools.SetActive(this._create, true);
			NGUITools.SetActive(this._login, true);
			NGUITools.SetActive(this._logout, false);
		}
		if (Hub.Instance.FacebookManager.HasAccessToken)
		{
			NGUITools.SetActive(this._fbLogout, true);
			if (flag2)
			{
				global::UnityEngine.Debug.Log("FbLogout");
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._anchorFbLogin, "Anchor_Fb");
				this._fbLogout.transform.position = objectExactMatch.transform.position;
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._anchorFbLogin, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch2.transform.position;
			}
			else
			{
				global::UnityEngine.Debug.Log("FbLoginCreate");
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch3.transform.position;
				GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_Fb");
				this._fbLogout.transform.position = objectExactMatch4.transform.position;
				GameObject objectExactMatch5 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_Create");
				this._create.transform.position = objectExactMatch5.transform.position;
			}
		}
		else
		{
			NGUITools.SetActive(this._fbLogout, false);
			if (flag2)
			{
				global::UnityEngine.Debug.Log("LoginOnly");
				this._accountButtons.transform.position = this._anchorLoginOnly.transform.position;
			}
			else
			{
				global::UnityEngine.Debug.Log("LoginCreate");
				GameObject objectExactMatch6 = Util.GetObjectExactMatch(this._anchorLoginCreate, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch6.transform.position;
				GameObject objectExactMatch7 = Util.GetObjectExactMatch(this._anchorLoginCreate, "Anchor_Create");
				this._create.transform.position = objectExactMatch7.transform.position;
			}
		}
		this._buttonPositions.Clear();
		this._buttonPositions.Add(this._fbLogout, this._fbLogout.transform.localPosition);
		this._buttonPositions.Add(this._accountButtons, this._fbLogout.transform.localPosition);
		this._buttonPositions.Add(this._create, this._fbLogout.transform.localPosition);
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x0000E193 File Offset: 0x0000C393
	private void OnChangeLanguage()
	{
		ScreenManager.Instance.OpenScreen("SelectLanguageUI", false);
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x00080C0C File Offset: 0x0007EE0C
	private void OnLogin()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Existing;
		Hub.Instance.LoginManager.Upgrade();
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x00080C3C File Offset: 0x0007EE3C
	private void OnCreate()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Create;
		Hub.Instance.LoginManager.Upgrade();
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x0000D1CD File Offset: 0x0000B3CD
	private void OnControlsClicked()
	{
		ScreenManager.Instance.OpenPopup("ControlsUI", true);
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x00080C6C File Offset: 0x0007EE6C
	private void OnBackClicked()
	{
		if (Hub.Instance.LoginManager.LoginState != LoginState.LoggedIn)
		{
			Setup.Instance.Login(false);
		}
		this.cr.EnableInput();
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
		ScreenManager.Instance.CloseScreen();
		if (this._playerId != Hub.Instance.LoginManager.LocalUserId)
		{
			Setup.Instance.LoadMainScene();
		}
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x0000E1A6 File Offset: 0x0000C3A6
	private void OnLogout()
	{
		Setup.Instance.Logout();
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x00080CF0 File Offset: 0x0007EEF0
	private void OnMusicSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._musicSlider.gameObject, "NoSoundIcon");
		if (this._musicSlider.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.MusicLevel = this._musicSlider.sliderValue;
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x00080D58 File Offset: 0x0007EF58
	private void OnSFXSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._sfxSlider.gameObject, "NoSoundIcon");
		if (this._sfxSlider.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.SFXLevel = this._sfxSlider.sliderValue;
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x0000E1B2 File Offset: 0x0000C3B2
	private void OnSupport()
	{
		Hub.Instance.GetManager<LoginManagerKabam>().GetSupportUrl(delegate(string err, string url)
		{
			Application.OpenURL(url);
		});
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x0000D394 File Offset: 0x0000B594
	private void OnComingSoon()
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x0000E1E0 File Offset: 0x0000C3E0
	private void OnLegal()
	{
		ScreenManager.Instance.OpenScreen("LegalTextUI", true);
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x0000E1F3 File Offset: 0x0000C3F3
	private void OnMoreGames()
	{
		MobileXPromoPlugin.ViewMoreGames();
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x00080DC0 File Offset: 0x0007EFC0
	private void OnForum()
	{
		string text = Tuning.Instance.ForumUrl;
		switch (Localizer.Current)
		{
		case Language.French:
			text = "http://community.kabam.com/forums/forumdisplay.php?944-Français";
			break;
		case Language.Italian:
			text = "http://community.kabam.com/forums/forumdisplay.php?945-Italiano";
			break;
		case Language.German:
			text = "http://community.kabam.com/forums/forumdisplay.php?986-Deutsch";
			break;
		case Language.Spanish:
			text = "http://community.kabam.com/forums/forumdisplay.php?946-Español";
			break;
		case Language.Russian:
			text = "http://community.kabam.com/forums/forumdisplay.php?948-Pусский";
			break;
		case Language.Korean:
			text = "http://community.kabam.com/forums/forumdisplay.php?949-한국어";
			break;
		}
		Application.OpenURL(text);
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x00080E54 File Offset: 0x0007F054
	private void OnToggleUnit()
	{
		Options.UseImperial = !Options.UseImperial;
		AnimatePosition.Do(this._unitToggle, EZAnimation.ANIM_MODE.To, (!Options.UseImperial) ? this._locatorMetric.transform.localPosition : this._locatorImperial.transform.localPosition, new EZAnimation.Interpolator(EZAnimation.sinusIn), Tuning.Instance.ToggleDuration, Tuning.Instance.ToggleDelay, null, null);
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x0000E1FA File Offset: 0x0000C3FA
	private void OnFBLogout()
	{
		Hub.Instance.FacebookManager.Disconnect(true);
		this.Refresh();
		this.AnimateInButtons();
	}

	// Token: 0x040014E5 RID: 5349
	public UIFontBase smallerFontSelector;

	// Token: 0x040014E6 RID: 5350
	private GameObject _animBG;

	// Token: 0x040014E7 RID: 5351
	private GameObject _title;

	// Token: 0x040014E8 RID: 5352
	private GameObject _topBox;

	// Token: 0x040014E9 RID: 5353
	private GameObject _gameBox;

	// Token: 0x040014EA RID: 5354
	private GameObject _forumBox;

	// Token: 0x040014EB RID: 5355
	private GameObject _supportBox;

	// Token: 0x040014EC RID: 5356
	private GameObject _controls;

	// Token: 0x040014ED RID: 5357
	private GameObject _accountButtons;

	// Token: 0x040014EE RID: 5358
	private GameObject _login;

	// Token: 0x040014EF RID: 5359
	private GameObject _logout;

	// Token: 0x040014F0 RID: 5360
	private GameObject _create;

	// Token: 0x040014F1 RID: 5361
	private GameObject _Legal;

	// Token: 0x040014F2 RID: 5362
	private GameObject _fbLogout;

	// Token: 0x040014F3 RID: 5363
	private TopBarUI _topBarUI;

	// Token: 0x040014F4 RID: 5364
	private UITexture _flagDoubleIcon1;

	// Token: 0x040014F5 RID: 5365
	private UITexture _flagDoubleIcon2;

	// Token: 0x040014F6 RID: 5366
	private UITexture _flagSingleIcon;

	// Token: 0x040014F7 RID: 5367
	private CameraRotation cr;

	// Token: 0x040014F8 RID: 5368
	private UISlider _musicSlider;

	// Token: 0x040014F9 RID: 5369
	private UISlider _sfxSlider;

	// Token: 0x040014FA RID: 5370
	private GameObject _unitToggle;

	// Token: 0x040014FB RID: 5371
	private GameObject _locatorMetric;

	// Token: 0x040014FC RID: 5372
	private GameObject _locatorImperial;

	// Token: 0x040014FD RID: 5373
	private OrderedDictionary _originalPositions = new OrderedDictionary();

	// Token: 0x040014FE RID: 5374
	private OrderedDictionary _buttonPositions = new OrderedDictionary();

	// Token: 0x040014FF RID: 5375
	private Id _playerId;

	// Token: 0x04001500 RID: 5376
	private GameObject _anchorFbLoginCreate;

	// Token: 0x04001501 RID: 5377
	private GameObject _anchorLoginOnly;

	// Token: 0x04001502 RID: 5378
	private GameObject _anchorLoginCreate;

	// Token: 0x04001503 RID: 5379
	private GameObject _anchorFbLogin;
}
