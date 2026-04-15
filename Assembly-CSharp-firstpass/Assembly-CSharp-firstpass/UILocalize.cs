using System;
using UnityEngine;

// Token: 0x020002BE RID: 702
[AddComponentMenu("NGUI/UI/Localize")]
[RequireComponent(typeof(UIWidget))]
public class UILocalize : MonoBehaviour
{
	// Token: 0x0600120D RID: 4621 RVA: 0x00010D11 File Offset: 0x0000EF11
	private void OnLocalize(Localization loc)
	{
		if (this.mLanguage != loc.currentLanguage)
		{
			this.Localize();
		}
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x00010D2F File Offset: 0x0000EF2F
	private void OnEnable()
	{
		if (this.mStarted && Localization.instance != null)
		{
			this.Localize();
		}
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x00010D52 File Offset: 0x0000EF52
	private void Start()
	{
		this.mStarted = true;
		if (Localization.instance != null)
		{
			this.Localize();
		}
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00055994 File Offset: 0x00053B94
	public void Localize()
	{
		Localization instance = Localization.instance;
		UIWidget component = base.GetComponent<UIWidget>();
		UILabel uilabel = component as UILabel;
		UISprite uisprite = component as UISprite;
		if (string.IsNullOrEmpty(this.mLanguage) && string.IsNullOrEmpty(this.key) && uilabel != null)
		{
			this.key = uilabel.text;
		}
		string text = ((!string.IsNullOrEmpty(this.key)) ? instance.Get(this.key) : instance.Get(component.name));
		if (uilabel != null)
		{
			UIInput uiinput = NGUITools.FindInParents<UIInput>(uilabel.gameObject);
			if (uiinput != null && uiinput.label == uilabel)
			{
				uiinput.defaultText = text;
			}
			else
			{
				uilabel.text = text;
			}
		}
		else if (uisprite != null)
		{
			uisprite.spriteName = text;
			uisprite.MakePixelPerfect();
		}
		this.mLanguage = instance.currentLanguage;
	}

	// Token: 0x04000CED RID: 3309
	public string key;

	// Token: 0x04000CEE RID: 3310
	private string mLanguage;

	// Token: 0x04000CEF RID: 3311
	private bool mStarted;
}
