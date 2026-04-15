using System;
using EB;
using UnityEngine;

// Token: 0x020003C7 RID: 967
public class ScrollListItemPerformanceUpgrade : ScrollListItem
{
	// Token: 0x0600199B RID: 6555 RVA: 0x000AB2E8 File Offset: 0x000A94E8
	protected override void Awake()
	{
		base.Awake();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelMessage");
		this._labelMessage = Util.FindComponent<UILabel>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UISprite>(objectExactMatch2);
		this._fullyUpgradedIcon = Util.GetObjectExactMatch(base.gameObject, "FullyUpgradedIcon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "panelInnerBg");
		this._bgTexture = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		NGUITools.SetActive(this._fullyUpgradedIcon, false);
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x0600199C RID: 6556 RVA: 0x000AB394 File Offset: 0x000A9594
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._bgTexture.transform.localScale.x, this._bgTexture.transform.localScale.y);
		}
	}

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x0600199D RID: 6557 RVA: 0x0001121A File Offset: 0x0000F41A
	public CarDB.ENGINE_UPGRADE_CATEGORY EngineUpgradeCategory
	{
		get
		{
			return this._engineUpgradeCategory;
		}
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x000AB3D8 File Offset: 0x000A95D8
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, string textureName)
	{
		this._labelMessage.text = label;
		UIUtils.ResizeLabelForText(this._labelMessage);
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this._engineUpgradeCategory = engineUpgradeCategory;
		this._iconTexture.spriteName = textureName;
		this._iconTexture.MakePixelPerfect();
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x00011222 File Offset: 0x0000F422
	public override void OnScrollItemClicked()
	{
		base.OnScrollItemClicked();
		this._callbackGameObject.SendMessage(this._callbackFunctionName, this._engineUpgradeCategory);
		this.ToggleItemSelected(true);
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x0001124D File Offset: 0x0000F44D
	public override void ToggleItemSelected(bool selected)
	{
		this._bgTexture.spriteName = ((!selected) ? "Customize_Tray_Button" : "Customize_Tray_Button_Selected");
		base.ToggleItemSelected(selected);
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x00011276 File Offset: 0x0000F476
	public void ToggleFullyUpgradeIcon(bool enable)
	{
		if (this._fullyUpgradedIcon != null)
		{
			NGUITools.SetActive(this._fullyUpgradedIcon, enable);
		}
	}

	// Token: 0x04001C01 RID: 7169
	private const string BG_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x04001C02 RID: 7170
	private const string BG_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x04001C03 RID: 7171
	private UILabel _labelMessage;

	// Token: 0x04001C04 RID: 7172
	private UISprite _iconTexture;

	// Token: 0x04001C05 RID: 7173
	private UISlicedSprite _bgTexture;

	// Token: 0x04001C06 RID: 7174
	private GameObject _fullyUpgradedIcon;

	// Token: 0x04001C07 RID: 7175
	private GameObject _callbackGameObject;

	// Token: 0x04001C08 RID: 7176
	private string _callbackFunctionName;

	// Token: 0x04001C09 RID: 7177
	private CarDB.ENGINE_UPGRADE_CATEGORY _engineUpgradeCategory;
}
