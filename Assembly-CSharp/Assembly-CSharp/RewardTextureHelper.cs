using System;
using EB;
using UnityEngine;

// Token: 0x0200033D RID: 829
public class RewardTextureHelper : MonoBehaviour
{
	// Token: 0x060015B6 RID: 5558 RVA: 0x0000F2C8 File Offset: 0x0000D4C8
	private void Awake()
	{
		this._rewardTexture = Util.FindComponent<UITexture>(base.gameObject);
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x0000F2DB File Offset: 0x0000D4DB
	public void LoadTexture(string textureName)
	{
		this._texturePath = textureName;
		TexturePoolManager.Instance.LoadTexture(this._texturePath, this, new global::EB.Action<Texture2D>(this.OnRewardTextureLoaded));
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x0000F301 File Offset: 0x0000D501
	private void OnRewardTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._rewardTexture.mainTexture = texture;
		}
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x0000F31B File Offset: 0x0000D51B
	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this._texturePath))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._texturePath);
		}
	}

	// Token: 0x0400172B RID: 5931
	private UITexture _rewardTexture;

	// Token: 0x0400172C RID: 5932
	private string _texturePath;
}
