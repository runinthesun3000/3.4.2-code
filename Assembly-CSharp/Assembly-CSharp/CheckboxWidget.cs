using System;
using EB;
using UnityEngine;

// Token: 0x020003A7 RID: 935
public class CheckboxWidget : MonoBehaviour
{
	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x060018DF RID: 6367 RVA: 0x00010991 File Offset: 0x0000EB91
	// (set) Token: 0x060018E0 RID: 6368 RVA: 0x00010999 File Offset: 0x0000EB99
	public Color OverrideCheckedLabelColor
	{
		get
		{
			return this._overrideColor;
		}
		set
		{
			this._overrideColor = value;
			this._checkboxLabel.color = this._overrideColor;
		}
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x000A85B4 File Offset: 0x000A67B4
	private void Awake()
	{
		this._checkboxLabel = Util.GetObjectExactMatch(base.gameObject, "LabelMessage").GetComponent<UILabel>();
		this._checkbox = Util.GetObjectExactMatch(base.gameObject, "CheckBox").GetComponent<UISlicedSprite>();
		this._checkmark = Util.GetObjectExactMatch(base.gameObject, "CheckMark").GetComponent<UISprite>();
		this._overrideColor = this._checkedColor;
		this.UnCheck();
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x000109B3 File Offset: 0x0000EBB3
	public void SetLabelText(string text)
	{
		this._checkboxLabel.text = text;
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x000109C1 File Offset: 0x0000EBC1
	public void Check()
	{
		this._checkbox.color = this._checkedColor;
		this._checkboxLabel.color = this.OverrideCheckedLabelColor;
		NGUITools.SetActive(this._checkmark.gameObject, true);
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x000109F6 File Offset: 0x0000EBF6
	public void UnCheck()
	{
		NGUITools.SetActive(this._checkmark.gameObject, false);
		this._checkbox.color = this._uncheckedColor;
	}

	// Token: 0x04001B22 RID: 6946
	private UILabel _checkboxLabel;

	// Token: 0x04001B23 RID: 6947
	private UISlicedSprite _checkbox;

	// Token: 0x04001B24 RID: 6948
	private UISprite _checkmark;

	// Token: 0x04001B25 RID: 6949
	private Color _checkedColor = new Color(0.11f, 0.72f, 0.03f, 1f);

	// Token: 0x04001B26 RID: 6950
	private Color _uncheckedColor = Color.white;

	// Token: 0x04001B27 RID: 6951
	private Color _overrideColor;
}
