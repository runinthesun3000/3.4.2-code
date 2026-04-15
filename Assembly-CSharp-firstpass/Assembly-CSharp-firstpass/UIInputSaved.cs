using System;
using UnityEngine;

// Token: 0x020002BB RID: 699
[AddComponentMenu("NGUI/UI/Input (Saved)")]
public class UIInputSaved : UIInput
{
	// Token: 0x060011E4 RID: 4580 RVA: 0x00054B70 File Offset: 0x00052D70
	private void Awake()
	{
		this.onSubmit = new UIInput.OnSubmit(this.SaveToPlayerPrefs);
		if (!string.IsNullOrEmpty(this.playerPrefsField) && PlayerPrefs.HasKey(this.playerPrefsField))
		{
			base.text = PlayerPrefs.GetString(this.playerPrefsField);
		}
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x00010AB0 File Offset: 0x0000ECB0
	private void SaveToPlayerPrefs(string val)
	{
		if (!string.IsNullOrEmpty(this.playerPrefsField))
		{
			PlayerPrefs.SetString(this.playerPrefsField, val);
		}
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x00010ACE File Offset: 0x0000ECCE
	private void OnApplicationQuit()
	{
		this.SaveToPlayerPrefs(base.text);
	}

	// Token: 0x04000CCE RID: 3278
	public string playerPrefsField;
}
