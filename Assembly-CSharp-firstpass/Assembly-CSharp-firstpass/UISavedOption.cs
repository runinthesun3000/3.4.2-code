using System;
using UnityEngine;

// Token: 0x02000263 RID: 611
[AddComponentMenu("NGUI/Interaction/Saved Option")]
public class UISavedOption : MonoBehaviour
{
	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0000EF73 File Offset: 0x0000D173
	private string key
	{
		get
		{
			return (!string.IsNullOrEmpty(this.keyName)) ? this.keyName : ("NGUI State: " + base.name);
		}
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x00047F48 File Offset: 0x00046148
	private void Awake()
	{
		this.mList = base.GetComponent<UIPopupList>();
		this.mCheck = base.GetComponent<UICheckbox>();
		if (this.mList != null)
		{
			UIPopupList uipopupList = this.mList;
			uipopupList.onSelectionChange = (UIPopupList.OnSelectionChange)Delegate.Combine(uipopupList.onSelectionChange, new UIPopupList.OnSelectionChange(this.SaveSelection));
		}
		if (this.mCheck != null)
		{
			UICheckbox uicheckbox = this.mCheck;
			uicheckbox.onStateChange = (UICheckbox.OnStateChange)Delegate.Combine(uicheckbox.onStateChange, new UICheckbox.OnStateChange(this.SaveState));
		}
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x00047FE0 File Offset: 0x000461E0
	private void OnDestroy()
	{
		if (this.mCheck != null)
		{
			UICheckbox uicheckbox = this.mCheck;
			uicheckbox.onStateChange = (UICheckbox.OnStateChange)Delegate.Remove(uicheckbox.onStateChange, new UICheckbox.OnStateChange(this.SaveState));
		}
		if (this.mList != null)
		{
			UIPopupList uipopupList = this.mList;
			uipopupList.onSelectionChange = (UIPopupList.OnSelectionChange)Delegate.Remove(uipopupList.onSelectionChange, new UIPopupList.OnSelectionChange(this.SaveSelection));
		}
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x00048060 File Offset: 0x00046260
	private void OnEnable()
	{
		if (this.mList != null)
		{
			string @string = PlayerPrefs.GetString(this.key);
			if (!string.IsNullOrEmpty(@string))
			{
				this.mList.selection = @string;
			}
			return;
		}
		if (this.mCheck != null)
		{
			this.mCheck.isChecked = PlayerPrefs.GetInt(this.key, 1) != 0;
		}
		else
		{
			string string2 = PlayerPrefs.GetString(this.key);
			UICheckbox[] componentsInChildren = base.GetComponentsInChildren<UICheckbox>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				UICheckbox uicheckbox = componentsInChildren[i];
				uicheckbox.isChecked = uicheckbox.name == string2;
				i++;
			}
		}
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x0004811C File Offset: 0x0004631C
	private void OnDisable()
	{
		if (this.mCheck == null && this.mList == null)
		{
			UICheckbox[] componentsInChildren = base.GetComponentsInChildren<UICheckbox>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				UICheckbox uicheckbox = componentsInChildren[i];
				if (uicheckbox.isChecked)
				{
					this.SaveSelection(uicheckbox.name);
					break;
				}
				i++;
			}
		}
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x0000EFA0 File Offset: 0x0000D1A0
	private void SaveSelection(string selection)
	{
		PlayerPrefs.SetString(this.key, selection);
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x0000EFAE File Offset: 0x0000D1AE
	private void SaveState(bool state)
	{
		PlayerPrefs.SetInt(this.key, (!state) ? 0 : 1);
	}

	// Token: 0x04000AEA RID: 2794
	public string keyName;

	// Token: 0x04000AEB RID: 2795
	private UIPopupList mList;

	// Token: 0x04000AEC RID: 2796
	private UICheckbox mCheck;
}
