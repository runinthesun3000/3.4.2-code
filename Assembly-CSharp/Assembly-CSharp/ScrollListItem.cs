using System;
using EB;
using UnityEngine;

// Token: 0x020003C5 RID: 965
public class ScrollListItem : MonoBehaviour
{
	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06001989 RID: 6537 RVA: 0x000110D8 File Offset: 0x0000F2D8
	// (set) Token: 0x0600198A RID: 6538 RVA: 0x000110E0 File Offset: 0x0000F2E0
	public bool ShowTextureOnClick { get; set; }

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x0600198B RID: 6539 RVA: 0x000110E9 File Offset: 0x0000F2E9
	// (set) Token: 0x0600198C RID: 6540 RVA: 0x000110F1 File Offset: 0x0000F2F1
	public ScrollListPanel ParentPanel
	{
		get
		{
			return this._parentPanel;
		}
		set
		{
			this._parentPanel = value;
		}
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x000110FA File Offset: 0x0000F2FA
	protected virtual void Awake()
	{
		this.ShowTextureOnClick = false;
		this._glow = Util.GetObjectExactMatch(base.gameObject, "Glow");
		if (this._glow != null)
		{
			NGUITools.SetActive(this._glow, false);
		}
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x00011136 File Offset: 0x0000F336
	private void OnClick()
	{
		this.OnScrollItemClicked();
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x0001113E File Offset: 0x0000F33E
	public virtual void OnScrollItemClicked()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this._parentPanel.OnNewItemSelected(this);
	}

	// Token: 0x06001990 RID: 6544 RVA: 0x0001116D File Offset: 0x0000F36D
	public virtual void ToggleItemSelected(bool selected)
	{
		if (this.ShowTextureOnClick && this._glow != null)
		{
			NGUITools.SetActive(this._glow, selected);
		}
	}

	// Token: 0x04001BF3 RID: 7155
	private ScrollListPanel _parentPanel;

	// Token: 0x04001BF4 RID: 7156
	protected GameObject _glow;

	// Token: 0x04001BF5 RID: 7157
	private bool _selected;
}
