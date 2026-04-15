using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C9 RID: 713
public class LoginExistingUI : MonoBehaviour
{
	// Token: 0x06001218 RID: 4632 RVA: 0x0000D5CC File Offset: 0x0000B7CC
	public void SetEmail(string email)
	{
		this.email = email;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0000D5D5 File Offset: 0x0000B7D5
	public void SetPassword(string password)
	{
		this.password = password;
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x0000D5DE File Offset: 0x0000B7DE
	public void SetCanSkip(bool canSkip)
	{
		global::EB.Debug.Log("> LoginExistingUI > canSkip > " + canSkip, new object[0]);
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x00073408 File Offset: 0x00071608
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		this._sliderButton = Util.GetObjectExactMatch(base.gameObject, "SliderButtons");
		this._initialButtonPos = this._sliderButton.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(objectExactMatch);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonForgotPassword");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnForgotPassword;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonClose");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.Close;
		GameObject gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput2 = uiinput;
		uiinput2.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput2.onSubmit, new UIInput.OnSubmit(this.OnSubmitEmail));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForEmail);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput4 = uiinput;
		uiinput4.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput4.onSubmit, new UIInput.OnSubmit(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput5 = uiinput;
		uiinput5.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput5.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this._closing = false;
		this.UpdateLoginButton();
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x00073608 File Offset: 0x00071808
	private void OnLogin(GameObject caller)
	{
		this.enteredEmail = this.email;
		this.enteredPassword = this.password;
		global::EB.Debug.Log("> LoginExistingUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.LoginEmail(this.email, this.password);
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x0000D5FB File Offset: 0x0000B7FB
	private void OnForgotPassword(GameObject caller)
	{
		if (!string.IsNullOrEmpty(this.email))
		{
			Hub.Instance.LoginManager.ForgotPassword(this.email);
		}
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x00073658 File Offset: 0x00071858
	private void Close(GameObject go)
	{
		if (this._closing)
		{
			return;
		}
		global::EB.Debug.Log("> LoginExistingUI > OnBack", new object[0]);
		this._closing = true;
		ScreenManager.Instance.ClosePopup();
		if (this.onCloseCallback != null)
		{
			this.onCloseCallback();
		}
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x0000D622 File Offset: 0x0000B822
	private void OnSubmitEmail(string text)
	{
		global::UnityEngine.Debug.Log("submitting email");
		this.email = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x0000D63B File Offset: 0x0000B83B
	private void OnSubmitPassword(string text)
	{
		global::UnityEngine.Debug.Log("submitting password");
		this.password = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x000736A8 File Offset: 0x000718A8
	private bool HasValidData()
	{
		return (this.enteredEmail != this.email || this.password != this.enteredPassword) && !string.IsNullOrEmpty(this.email) && !string.IsNullOrEmpty(this.password);
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x00073704 File Offset: 0x00071904
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled || this.loginButtonEnabled)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x0000D591 File Offset: 0x0000B791
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x00073774 File Offset: 0x00071974
	private void OnLoggedIn()
	{
		User localUser = Hub.Instance.LoginManager.LocalUser;
		bool hasEmail = localUser.HasEmail;
		if (this._closing || hasEmail)
		{
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x000737B4 File Offset: 0x000719B4
	private void OnKeyboardDisplay(bool show)
	{
		if (this._slider == null)
		{
			return;
		}
		if (show)
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos + Vector3.up * this.keyboardSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._sliderButton, EZAnimation.ANIM_MODE.To, this._initialButtonPos + Vector3.up * this.buttonSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._sliderButton, EZAnimation.ANIM_MODE.To, this._initialButtonPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
	}

	// Token: 0x04001332 RID: 4914
	public Color disabledButtonTint;

	// Token: 0x04001333 RID: 4915
	private string email = string.Empty;

	// Token: 0x04001334 RID: 4916
	private string password = string.Empty;

	// Token: 0x04001335 RID: 4917
	private string enteredEmail = string.Empty;

	// Token: 0x04001336 RID: 4918
	private string enteredPassword = string.Empty;

	// Token: 0x04001337 RID: 4919
	private Color defaultLoginButtonTint;

	// Token: 0x04001338 RID: 4920
	private UISlicedSprite loginButtonBackground;

	// Token: 0x04001339 RID: 4921
	private bool loginButtonEnabled = true;

	// Token: 0x0400133A RID: 4922
	private GameObject _slider;

	// Token: 0x0400133B RID: 4923
	private GameObject _sliderButton;

	// Token: 0x0400133C RID: 4924
	public float keyboardSlideValue = 155f;

	// Token: 0x0400133D RID: 4925
	public float buttonSlideValue = 45f;

	// Token: 0x0400133E RID: 4926
	private Vector3 _initialSliderPos;

	// Token: 0x0400133F RID: 4927
	private Vector3 _initialButtonPos;

	// Token: 0x04001340 RID: 4928
	private bool _closing;

	// Token: 0x04001341 RID: 4929
	public global::EB.Action onCloseCallback;
}
