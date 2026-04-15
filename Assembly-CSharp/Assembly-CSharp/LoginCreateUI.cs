using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C8 RID: 712
public class LoginCreateUI : MonoBehaviour
{
	// Token: 0x06001208 RID: 4616 RVA: 0x0000D521 File Offset: 0x0000B721
	public void SetEmail(string email)
	{
		this.email = email;
		global::EB.Debug.LogWarning("Why is the server trying to set the user's email on a screen where we're asking the user for their input?", new object[0]);
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x0000D53A File Offset: 0x0000B73A
	public void SetPassword(string password)
	{
		this.password = password;
		global::EB.Debug.LogWarning("Why is the server trying to set the user's password on a screen where we're asking the user for their input?", new object[0]);
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x0000D553 File Offset: 0x0000B753
	public void SetCanSkip(bool canSkip)
	{
		global::EB.Debug.Log("> LoginCreateUI > canSkip > " + canSkip, new object[0]);
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00072E9C File Offset: 0x0007109C
	public void SetData(Hashtable data)
	{
		this._loginData = data;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		string text = Dot.String("email", this._loginData, string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			this.email = text;
			uiinput.text = text;
			uiinput.enabled = false;
		}
		else
		{
			this.email = string.Empty;
			uiinput.text = this.email;
			uiinput.enabled = true;
		}
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x00072F24 File Offset: 0x00071124
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		this._loginButton = gameObject;
		this._initialLoginButtonPos = this._loginButton.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(objectExactMatch);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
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
		gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_PasswordRepeat");
		uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput6 = uiinput;
		uiinput6.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput6.onSubmit, new UIInput.OnSubmit(this.OnSubmitPasswordRepeat));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput7 = uiinput;
		uiinput7.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput7.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this.UpdateLoginButton();
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x00073154 File Offset: 0x00071354
	private void OnLogin(GameObject caller)
	{
		this.enteredEmail = this.email;
		this.enteredPassword = this.password;
		this.enteredPasswordRepeat = this.passwordRepeat;
		global::EB.Debug.Log("> LoginCreateUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.CreateAccount(this.email, this.password, this.passwordRepeat, this._loginData);
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x0000D570 File Offset: 0x0000B770
	private void Close(GameObject go)
	{
		global::EB.Debug.Log("> LoginCreateUI > OnBack", new object[0]);
		Hub.Instance.LoginManager.LoginGuest();
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x000731BC File Offset: 0x000713BC
	private bool HasValidData()
	{
		return (this.enteredEmail != this.email || (this.enteredPassword != this.password && this.passwordRepeat == this.password)) && (!string.IsNullOrEmpty(this.email) && !string.IsNullOrEmpty(this.password)) && !string.IsNullOrEmpty(this.passwordRepeat);
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x0000D591 File Offset: 0x0000B791
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x06001211 RID: 4625 RVA: 0x0000D59F File Offset: 0x0000B79F
	private void OnSubmitEmail(string text)
	{
		this.email = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x0000D5AE File Offset: 0x0000B7AE
	private void OnSubmitPassword(string text)
	{
		this.password = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x0000D5BD File Offset: 0x0000B7BD
	private void OnSubmitPasswordRepeat(string text)
	{
		this.passwordRepeat = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x00073240 File Offset: 0x00071440
	private void OnKeyboardDisplay(bool show)
	{
		if (this._slider == null)
		{
			return;
		}
		if (show)
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos + Vector3.up * this.keyboardSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._loginButton, EZAnimation.ANIM_MODE.To, this._initialLoginButtonPos + Vector3.up * this.buttonSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._loginButton, EZAnimation.ANIM_MODE.To, this._initialLoginButtonPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00073340 File Offset: 0x00071540
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled || flag)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x0000BE31 File Offset: 0x0000A031
	private void OnLoggedIn()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x04001321 RID: 4897
	public Color disabledButtonTint;

	// Token: 0x04001322 RID: 4898
	private Color defaultLoginButtonTint;

	// Token: 0x04001323 RID: 4899
	private UISlicedSprite loginButtonBackground;

	// Token: 0x04001324 RID: 4900
	private bool loginButtonEnabled = true;

	// Token: 0x04001325 RID: 4901
	private string email = string.Empty;

	// Token: 0x04001326 RID: 4902
	private string password = string.Empty;

	// Token: 0x04001327 RID: 4903
	private string passwordRepeat = string.Empty;

	// Token: 0x04001328 RID: 4904
	private string enteredEmail = string.Empty;

	// Token: 0x04001329 RID: 4905
	private string enteredPassword = string.Empty;

	// Token: 0x0400132A RID: 4906
	private string enteredPasswordRepeat = string.Empty;

	// Token: 0x0400132B RID: 4907
	private Hashtable _loginData;

	// Token: 0x0400132C RID: 4908
	private GameObject _slider;

	// Token: 0x0400132D RID: 4909
	private GameObject _loginButton;

	// Token: 0x0400132E RID: 4910
	public float keyboardSlideValue = 155f;

	// Token: 0x0400132F RID: 4911
	public float buttonSlideValue = 45f;

	// Token: 0x04001330 RID: 4912
	private Vector3 _initialSliderPos;

	// Token: 0x04001331 RID: 4913
	private Vector3 _initialLoginButtonPos;
}
