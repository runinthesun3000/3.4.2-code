using System;
using EB;
using UnityEngine;

// Token: 0x020003CA RID: 970
public class ScrollListItemVisualUpgrade : ScrollListItem
{
	// Token: 0x060019B3 RID: 6579 RVA: 0x000AB950 File Offset: 0x000A9B50
	protected override void Awake()
	{
		base.Awake();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelMessage");
		this._labelMessage = Util.FindComponent<UILabel>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UITexture>(objectExactMatch2);
		this._shadowObj = Util.GetObjectExactMatch(base.gameObject, "Shadow");
		this._shadowTexture = Util.FindComponent<UITexture>(this._shadowObj);
		NGUITools.SetActive(this._shadowObj, false);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "panelInnerBg");
		this._bgTexture = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		this._ownedGameObj = Util.GetObjectExactMatch(base.gameObject, "Owned");
		this._saleGameObj = Util.GetObjectExactMatch(base.gameObject, "Sale");
		this.ToggleOwned(false);
		this.ToggleForSale(false);
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
		base.ShowTextureOnClick = true;
		this._defaultIconTexturePosition = this._iconTexture.transform.localPosition;
	}

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x060019B4 RID: 6580 RVA: 0x000113C2 File Offset: 0x0000F5C2
	public CarDB.VisualUpgradeMetaData VisualUpgradeMetadata
	{
		get
		{
			return this._vuMetaData;
		}
	}

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x060019B5 RID: 6581 RVA: 0x000ABA74 File Offset: 0x000A9C74
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._bgTexture.transform.localScale.x, this._bgTexture.transform.localScale.y);
		}
	}

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x060019B6 RID: 6582 RVA: 0x000113CA File Offset: 0x0000F5CA
	// (set) Token: 0x060019B7 RID: 6583 RVA: 0x000113D2 File Offset: 0x0000F5D2
	public bool MoveTextureUpOnSelection
	{
		get
		{
			return this._moveTextureUpOnSelection;
		}
		set
		{
			this._moveTextureUpOnSelection = value;
		}
	}

	// Token: 0x170003F9 RID: 1017
	// (set) Token: 0x060019B8 RID: 6584 RVA: 0x000113DB File Offset: 0x0000F5DB
	public bool ShowShadow
	{
		set
		{
			if (this._shadowObj != null)
			{
				NGUITools.SetActive(this._shadowObj, value);
			}
		}
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x000ABAB8 File Offset: 0x000A9CB8
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		this._texutrePath = "ui_visualupgrade/" + spriteName;
		this._labelMessage.text = label;
		UIUtils.ResizeLabelForText(this._labelMessage);
		this._iconTexture.MakePixelPerfect();
		this._vuCategory = visualUpgradeCategory;
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this.LoadTexture();
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x000ABB18 File Offset: 0x000A9D18
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VisualUpgradeMetaData metaData)
	{
		this._texutrePath = "ui_visualupgrade/" + spriteName;
		this._labelMessage.text = label;
		this._iconTexture.MakePixelPerfect();
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this._vuMetaData = metaData;
		this._vuCategory = metaData.VisualUpgradeCategory;
		this.LoadTexture();
		bool flag = this._vuMetaData.visualUpgradeSoftCurrencySale > 0f || this._vuMetaData.visualUpgradeHardCurrencySale > 0f;
		this.ToggleForSale(flag);
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x000113FA File Offset: 0x0000F5FA
	private void LoadTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._texutrePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		TexturePoolManager.Instance.LoadTexture("ui_visualupgrade/spheres_shadow", this, new global::EB.Action<Texture2D>(this.OnShadowLoaded));
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x00011435 File Offset: 0x0000F635
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._texutrePath);
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x00011447 File Offset: 0x0000F647
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x00011482 File Offset: 0x0000F682
	private void OnShadowLoaded(Texture2D texture)
	{
		if (texture != null && this._shadowTexture != null)
		{
			this._shadowTexture.mainTexture = texture;
			this._shadowTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060019BF RID: 6591 RVA: 0x000ABBAC File Offset: 0x000A9DAC
	public override void OnScrollItemClicked()
	{
		base.OnScrollItemClicked();
		this.ToggleItemSelected(true);
		if (this._vuMetaData != null)
		{
			this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuMetaData);
		}
		else
		{
			this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuCategory);
		}
	}

	// Token: 0x060019C0 RID: 6592 RVA: 0x000ABC0C File Offset: 0x000A9E0C
	public override void ToggleItemSelected(bool selected)
	{
		if (selected)
		{
			this._bgTexture.spriteName = "Customize_Tray_Button_Selected";
			if (this._moveTextureUpOnSelection)
			{
				this._iconTexture.transform.localPosition = new Vector3(this._defaultIconTexturePosition.x, this._defaultIconTexturePosition.y + 20f, this._defaultIconTexturePosition.z);
			}
		}
		else
		{
			this._bgTexture.spriteName = "Customize_Tray_Button";
			this._iconTexture.transform.localPosition = this._defaultIconTexturePosition;
		}
		base.ToggleItemSelected(selected);
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x000114B8 File Offset: 0x0000F6B8
	public void ToggleOwned(bool visible)
	{
		NGUITools.SetActive(this._ownedGameObj, visible);
	}

	// Token: 0x060019C2 RID: 6594 RVA: 0x000114C6 File Offset: 0x0000F6C6
	public void ToggleForSale(bool visible)
	{
		NGUITools.SetActive(this._saleGameObj, visible);
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x000114D4 File Offset: 0x0000F6D4
	public Vector3 GetSize()
	{
		return this._boxCollider.size;
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x000114E1 File Offset: 0x0000F6E1
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x04001C27 RID: 7207
	private const string BG_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x04001C28 RID: 7208
	private const string BG_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x04001C29 RID: 7209
	private UILabel _labelMessage;

	// Token: 0x04001C2A RID: 7210
	private UITexture _iconTexture;

	// Token: 0x04001C2B RID: 7211
	private UISlicedSprite _bgTexture;

	// Token: 0x04001C2C RID: 7212
	private GameObject _ownedGameObj;

	// Token: 0x04001C2D RID: 7213
	private GameObject _saleGameObj;

	// Token: 0x04001C2E RID: 7214
	private GameObject _callbackGameObject;

	// Token: 0x04001C2F RID: 7215
	private string _callbackFunctionName;

	// Token: 0x04001C30 RID: 7216
	private CarDB.VISUAL_UPGRADE_CATEGORY _vuCategory;

	// Token: 0x04001C31 RID: 7217
	private CarDB.VisualUpgradeMetaData _vuMetaData;

	// Token: 0x04001C32 RID: 7218
	private BoxCollider _boxCollider;

	// Token: 0x04001C33 RID: 7219
	private Vector3 _defaultIconTexturePosition;

	// Token: 0x04001C34 RID: 7220
	private string _texutrePath;

	// Token: 0x04001C35 RID: 7221
	private bool _moveTextureUpOnSelection;

	// Token: 0x04001C36 RID: 7222
	private GameObject _shadowObj;

	// Token: 0x04001C37 RID: 7223
	private UITexture _shadowTexture;

	// Token: 0x04001C38 RID: 7224
	private bool _showShadow;
}
