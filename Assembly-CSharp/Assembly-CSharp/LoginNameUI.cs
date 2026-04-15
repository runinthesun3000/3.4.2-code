using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002CB RID: 715
public class LoginNameUI : MonoBehaviour
{
	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06001233 RID: 4659 RVA: 0x00073B9C File Offset: 0x00071D9C
	// (set) Token: 0x06001234 RID: 4660 RVA: 0x00073BC8 File Offset: 0x00071DC8
	private string Name
	{
		get
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			return uiinput.text;
		}
		set
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			uiinput.text = value;
		}
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x00073BF4 File Offset: 0x00071DF4
	private void Start()
	{
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoginNameUI");
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -290f);
		this.origPosition = base.transform.localPosition;
		if (Hub.Instance.LoginManager.LocalUser != null && !string.IsNullOrEmpty(Hub.Instance.LoginManager.LocalUser.Name))
		{
			this.Name = Hub.Instance.LoginManager.LocalUser.Name;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		this.label = Util.FindComponent<UIInput>(objectExactMatch);
		this.label.validator = new UIInput.Validator(UIUtils.TextValidatorForName);
		if (Hub.Instance.LoginManager.LocalUser != null && !string.IsNullOrEmpty(Hub.Instance.LoginManager.LocalUser.Name))
		{
			this.Name = Hub.Instance.LoginManager.LocalUser.Name;
		}
		this.cameraRotation = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x00073D40 File Offset: 0x00071F40
	public void OnSelect(GameObject caller)
	{
		string text = this.Name;
		string caratChar = this.label.caratChar;
		if (text.EndsWith(this.label.caratChar))
		{
			text = text.Remove(text.LastIndexOf(this.label.caratChar));
		}
		if (text.Equals(Localizer.GetString("ID_UI_LOGIN_NAME_INPUT")))
		{
			text = string.Empty;
		}
		Hub.Instance.LoginManager.SelectName(text);
		this.cameraRotation.EnableInput();
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		ScreenManager.Instance.DisplayLoadingScreen(true, "LoginNameUI");
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x0000D75E File Offset: 0x0000B95E
	private void OnDestroy()
	{
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoginNameUI");
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x0000D770 File Offset: 0x0000B970
	private string UppercaseFirst(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		return char.ToUpper(s[0]) + s.Substring(1);
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x0000D7A0 File Offset: 0x0000B9A0
	public void OnSubmit(string inputString)
	{
		this.Name = this.UppercaseFirst(inputString);
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x00073DE8 File Offset: 0x00071FE8
	private void Update()
	{
		this.cameraRotation.DisableInput();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		if (uiinput.selected && !this.hasMoved)
		{
			AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, 207f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			this.hasMoved = true;
		}
		else if (!uiinput.selected && this.hasMoved)
		{
			AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.FromTo, this.origPosition, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			this.hasMoved = false;
		}
	}

	// Token: 0x0400134F RID: 4943
	private UIInput label;

	// Token: 0x04001350 RID: 4944
	private bool hasMoved;

	// Token: 0x04001351 RID: 4945
	private Vector3 origPosition;

	// Token: 0x04001352 RID: 4946
	private CameraRotation cameraRotation;
}
