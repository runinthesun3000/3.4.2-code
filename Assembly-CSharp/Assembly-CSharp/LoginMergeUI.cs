using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002CA RID: 714
public class LoginMergeUI : MonoBehaviour
{
	// Token: 0x06001227 RID: 4647 RVA: 0x0000D68F File Offset: 0x0000B88F
	public void SetData(Hashtable data)
	{
		this._data = data;
		this._email = Dot.String("email", data, string.Empty);
		UIUtils.SetLabelContents(base.gameObject, "LabelEmail", this._email);
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x000738B4 File Offset: 0x00071AB4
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
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch2);
		UIInput uiinput2 = uiinput;
		uiinput2.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput2.onSubmit, new UIInput.OnSubmit(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this.UpdateLoginButton();
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x0000D6C4 File Offset: 0x0000B8C4
	private void OnLogin(GameObject caller)
	{
		global::EB.Debug.Log("> LoginExistingUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.MergeAccount(this._email, this.password, this._data);
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x0000D6F7 File Offset: 0x0000B8F7
	private void OnForgotPassword(GameObject caller)
	{
		if (!string.IsNullOrEmpty(this._email))
		{
			Hub.Instance.LoginManager.ForgotPassword(this._email);
		}
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x0000D71E File Offset: 0x0000B91E
	private void Close(GameObject go)
	{
		global::EB.Debug.Log("> LoginMergeUI > OnBack", new object[0]);
		Hub.Instance.LoginManager.LoginGuest();
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x0000D73F File Offset: 0x0000B93F
	private void OnSubmitPassword(string text)
	{
		this.password = text;
		this.UpdateLoginButton();
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x0000D74E File Offset: 0x0000B94E
	private bool HasValidData()
	{
		return !string.IsNullOrEmpty(this.password);
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x00073A38 File Offset: 0x00071C38
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x0000D591 File Offset: 0x0000B791
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x0000BE31 File Offset: 0x0000A031
	private void OnLoggedIn()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x00073A9C File Offset: 0x00071C9C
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

	// Token: 0x04001342 RID: 4930
	public Color disabledButtonTint;

	// Token: 0x04001343 RID: 4931
	private string password = string.Empty;

	// Token: 0x04001344 RID: 4932
	private Color defaultLoginButtonTint;

	// Token: 0x04001345 RID: 4933
	private UISlicedSprite loginButtonBackground;

	// Token: 0x04001346 RID: 4934
	private bool loginButtonEnabled = true;

	// Token: 0x04001347 RID: 4935
	private string _email = string.Empty;

	// Token: 0x04001348 RID: 4936
	private Hashtable _data;

	// Token: 0x04001349 RID: 4937
	private GameObject _slider;

	// Token: 0x0400134A RID: 4938
	private GameObject _sliderButton;

	// Token: 0x0400134B RID: 4939
	public float keyboardSlideValue = 155f;

	// Token: 0x0400134C RID: 4940
	public float buttonSlideValue = 45f;

	// Token: 0x0400134D RID: 4941
	private Vector3 _initialSliderPos;

	// Token: 0x0400134E RID: 4942
	private Vector3 _initialButtonPos;
}
