using System;
using EB;
using UnityEngine;

// Token: 0x020002DB RID: 731
public class ChooseCarCarItem : MonoBehaviour
{
	// Token: 0x060012E2 RID: 4834 RVA: 0x0007AF1C File Offset: 0x0007911C
	private void Awake()
	{
		this._thumbnailTexture = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		this._checkTexture = Util.GetObjectExactMatch(base.gameObject, "CheckTexture").GetComponent<UITexture>();
		this._piLabel = Util.GetObjectExactMatch(base.gameObject, "PILabel").GetComponent<UILabel>();
		this._nameLabel = Util.GetObjectExactMatch(base.gameObject, "NameLabel").GetComponent<UILabel>();
		this._logoIcon = Util.GetObjectExactMatch(base.gameObject, "LogoIcon").GetComponent<UISprite>();
		this._selectionHolder = Util.GetObjectExactMatch(base.gameObject, "SelectionHolder");
		this.Deselect();
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x0007AFCC File Offset: 0x000791CC
	public void Init(CarDB.CarMetaData metaData)
	{
		this._carMetaData = metaData;
		this._piLabel.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(CarDB.GetRecipe(metaData)).ToString();
		this._nameLabel.text = metaData.friendlyName;
		this._logoIcon.spriteName = metaData.logoSpriteName;
		this._logoIcon.MakePixelPerfect();
		this._logoIcon.transform.localScale *= 0.63f;
		TexturePoolManager.Instance.LoadTexture("ui_misc/checkmark", this, new global::EB.Action<Texture2D>(this.OnCheckmarkTextureLoaded));
		this.UpdateCarThumbnail(this._carMetaData);
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x0000DC13 File Offset: 0x0000BE13
	public void Select()
	{
		this._selectionHolder.SetActive(true);
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x0000DC21 File Offset: 0x0000BE21
	public void Deselect()
	{
		this._selectionHolder.SetActive(false);
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x0000DC2F File Offset: 0x0000BE2F
	private void UpdateCarThumbnail(CarDB.CarMetaData metaData)
	{
		this._curTexturePath = "ui_thumbnails/" + metaData.name;
		TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x0000DC64 File Offset: 0x0000BE64
	public void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("ChooseCarCarItem: failed to load thumbnail: " + this._curTexturePath, new object[0]);
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x0000DC9A File Offset: 0x0000BE9A
	public void OnCheckmarkTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("ChooseCarCarItem: failed to load checkmark texture!", new object[0]);
			return;
		}
		this._checkTexture.mainTexture = texture;
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x0000DCC5 File Offset: 0x0000BEC5
	public void OnTextureFadeInComplete(UITweener tweener)
	{
		global::UnityEngine.Object.Destroy(tweener);
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x0000DCCD File Offset: 0x0000BECD
	private void ReleaseTextures()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
		TexturePoolManager.Instance.ReleaseTexture("ui_misc/checkmark");
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x0000DCEE File Offset: 0x0000BEEE
	private void OnDestroy()
	{
		this.ReleaseTextures();
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x060012EC RID: 4844 RVA: 0x0000DCF6 File Offset: 0x0000BEF6
	public CarDB.CarMetaData CarMetaData
	{
		get
		{
			return this._carMetaData;
		}
	}

	// Token: 0x04001432 RID: 5170
	private GameObject _selectionHolder;

	// Token: 0x04001433 RID: 5171
	private string _curTexturePath;

	// Token: 0x04001434 RID: 5172
	private UITexture _thumbnailTexture;

	// Token: 0x04001435 RID: 5173
	private UITexture _checkTexture;

	// Token: 0x04001436 RID: 5174
	private UISprite _logoIcon;

	// Token: 0x04001437 RID: 5175
	private UILabel _piLabel;

	// Token: 0x04001438 RID: 5176
	private UILabel _nameLabel;

	// Token: 0x04001439 RID: 5177
	private CarDB.CarMetaData _carMetaData;
}
