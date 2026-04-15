using System;
using EB;
using UnityEngine;

// Token: 0x020002DC RID: 732
public class ClassUnlockCarItem : MonoBehaviour
{
	// Token: 0x060012EE RID: 4846 RVA: 0x0007B078 File Offset: 0x00079278
	private void Awake()
	{
		this._thumbnailTexture = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "frameRegular");
		if (objectExactMatch != null)
		{
			this._bgSprite = objectExactMatch.GetComponent<UISprite>();
			if (this._bgSprite != null)
			{
				this._originalColor = this._bgSprite.color;
			}
		}
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x0000DCFE File Offset: 0x0000BEFE
	public void Init(CarDB.CarMetaData metaData)
	{
		this.UpdateCarThumbnail(metaData);
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x0000DD07 File Offset: 0x0000BF07
	private void UpdateCarThumbnail(CarDB.CarMetaData metaData)
	{
		this._curTexturePath = "ui_thumbnails/" + metaData.name;
		TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x0000DD3C File Offset: 0x0000BF3C
	public void OnTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("failed to load thumbnail: " + this._curTexturePath, new object[0]);
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x0000DD72 File Offset: 0x0000BF72
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x0000DD84 File Offset: 0x0000BF84
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x0400143A RID: 5178
	private MyCarsUI parent;

	// Token: 0x0400143B RID: 5179
	private UITexture _thumbnailTexture;

	// Token: 0x0400143C RID: 5180
	private string _curTexturePath;

	// Token: 0x0400143D RID: 5181
	private UISprite _bgSprite;

	// Token: 0x0400143E RID: 5182
	private Color _originalColor;
}
