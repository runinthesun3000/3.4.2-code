using System;
using EB;
using UnityEngine;

// Token: 0x02000353 RID: 851
public class LanguageItem : MonoBehaviour
{
	// Token: 0x06001671 RID: 5745 RVA: 0x00098D08 File Offset: 0x00096F08
	private void Awake()
	{
		this._background = Util.GetObjectExactMatch(base.gameObject, "Background").GetComponent<UISlicedSprite>();
		this._background_dropShadow = Util.GetObjectExactMatch(base.gameObject, "BG_Dropshadow").GetComponent<UISlicedSprite>();
		this._iconTexture = Util.GetObjectExactMatch(base.gameObject, "Icon").GetComponent<UITexture>();
		this._curLanCheckMark = Util.GetObjectExactMatch(base.gameObject, "CurLanCheckMark");
		NGUITools.SetActive(this._curLanCheckMark, false);
		if (this._language == Language.English)
		{
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/English_US", this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/English_UK", this, new global::EB.Action<Texture2D>(this.OnSecondaryTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture("ui_languageicons/" + this._language, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x0000F791 File Offset: 0x0000D991
	public void Select()
	{
		this.OnClicked();
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x0000F799 File Offset: 0x0000D999
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x00098E00 File Offset: 0x00097000
	private void OnSecondaryTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "Icon2").GetComponent<UITexture>();
			component.mainTexture = texture;
			component.MakePixelPerfect();
			component.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x0000F7D4 File Offset: 0x0000D9D4
	private void OnClicked()
	{
		base.transform.parent.BroadcastMessage("OnLanguageItemClicked", this._language);
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x00098E50 File Offset: 0x00097050
	private void OnLanguageItemClicked(Language language)
	{
		if (this._language == language)
		{
			this._background.color = new Color(1f, 1f, 1f, 0.15f);
			NGUITools.SetActive(this._background_dropShadow.gameObject, true);
			NGUITools.SetActive(this._curLanCheckMark, true);
		}
		else
		{
			this._background.color = new Color(1f, 1f, 1f, 1f);
			NGUITools.SetActive(this._background_dropShadow.gameObject, false);
			NGUITools.SetActive(this._curLanCheckMark, false);
		}
	}

	// Token: 0x0400184C RID: 6220
	public Language _language;

	// Token: 0x0400184D RID: 6221
	private UISlicedSprite _background;

	// Token: 0x0400184E RID: 6222
	private UISlicedSprite _background_dropShadow;

	// Token: 0x0400184F RID: 6223
	private UITexture _iconTexture;

	// Token: 0x04001850 RID: 6224
	private GameObject _curLanCheckMark;
}
