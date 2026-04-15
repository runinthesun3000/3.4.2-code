using System;
using EB;
using UnityEngine;

// Token: 0x020003C6 RID: 966
public class ScrollListItemOnline : MonoBehaviour
{
	// Token: 0x06001992 RID: 6546 RVA: 0x000AB058 File Offset: 0x000A9258
	private void Awake()
	{
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._separatorGameObj = Util.GetObjectExactMatch(base.gameObject, "Separator");
		this._wonLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconWon"));
		this._lostLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconLost"));
		this._softCurLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconCurrency"));
		this._respectLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "IconRespect"));
		this._iconTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "carTexture"));
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06001993 RID: 6547 RVA: 0x000AB134 File Offset: 0x000A9334
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x00011197 File Offset: 0x0000F397
	public void ToggleSeparator(bool enable)
	{
		NGUITools.SetActive(this._separatorGameObj, enable);
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x000AB16C File Offset: 0x000A936C
	public void SetParameters(float won, float lost, float currencyReward, float respect, string userTexturePath, string userOldTexturePath, string textureName)
	{
		this._wonLabel.text = string.Format("{0:0}", won);
		this._lostLabel.text = string.Format("{0:0}", lost);
		this._softCurLabel.text = string.Format("{0:0}", currencyReward);
		this._respectLabel.text = string.Format("{0:0}", respect);
		this._userTexturePath = userTexturePath;
		this._userOldTexturePath = userOldTexturePath;
		this._stockTexturePath = "ui_thumbnails/" + textureName;
		TexturePoolManager.Instance.LoadTexture(this._userTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x000AB228 File Offset: 0x000A9428
	private void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._userOldTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserOldTextureLoaded));
		}
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x000AB288 File Offset: 0x000A9488
	private void OnUserOldTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x000111A5 File Offset: 0x0000F3A5
	private void OnStockTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x000111E0 File Offset: 0x0000F3E0
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._userTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._userOldTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._stockTexturePath);
	}

	// Token: 0x04001BF7 RID: 7159
	private UILabel _wonLabel;

	// Token: 0x04001BF8 RID: 7160
	private UILabel _lostLabel;

	// Token: 0x04001BF9 RID: 7161
	private UILabel _softCurLabel;

	// Token: 0x04001BFA RID: 7162
	private UILabel _respectLabel;

	// Token: 0x04001BFB RID: 7163
	private GameObject _separatorGameObj;

	// Token: 0x04001BFC RID: 7164
	private UITexture _iconTexture;

	// Token: 0x04001BFD RID: 7165
	private BoxCollider _boxCollider;

	// Token: 0x04001BFE RID: 7166
	private string _userTexturePath;

	// Token: 0x04001BFF RID: 7167
	private string _userOldTexturePath;

	// Token: 0x04001C00 RID: 7168
	private string _stockTexturePath;
}
