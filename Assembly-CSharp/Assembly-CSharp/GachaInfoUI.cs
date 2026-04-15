using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000296 RID: 662
public class GachaInfoUI : PopupScript
{
	// Token: 0x0600108C RID: 4236 RVA: 0x0006A0B0 File Offset: 0x000682B0
	private void Start()
	{
		this._visUpgradeIcons = Util.GetObjects(base.gameObject, "VisUpgrade");
		this._perfUpgradeIcons = Util.GetObjects(base.gameObject, "PerfUpgrade");
		this._tokens3Icon = Util.GetObjectExactMatch(base.gameObject, "Token3").GetComponent<UITexture>();
		this._tokens4Icon = Util.GetObjectExactMatch(base.gameObject, "Token4").GetComponent<UITexture>();
		this._coins3Icon = Util.GetObjectExactMatch(base.gameObject, "Coin3").GetComponent<UITexture>();
		this._coins4Icon = Util.GetObjectExactMatch(base.gameObject, "Coin4").GetComponent<UITexture>();
		this._gachaBox1Icon = Util.GetObjectExactMatch(base.gameObject, "Box1").GetComponent<UITexture>();
		this._gachaBox2Icon = Util.GetObjectExactMatch(base.gameObject, "Box2").GetComponent<UITexture>();
		this._gachaBox3Icon = Util.GetObjectExactMatch(base.gameObject, "Box3").GetComponent<UITexture>();
		this._gachaBox4Icon = Util.GetObjectExactMatch(base.gameObject, "Box4").GetComponent<UITexture>();
		this.LoadTextures();
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x0006A1C8 File Offset: 0x000683C8
	private void LoadTextures()
	{
		string text = "ui_gacha/Gacha_Icons_Perf";
		string text2 = "ui_gacha/Gacha_Icons_Visual";
		string text3 = "ui_gacha/tokens_3";
		string text4 = "ui_gacha/tokens_4";
		string text5 = "ui_gacha/coins_3";
		string text6 = "ui_gacha/coins_4";
		string text7 = "ui_gacha/Gacha_Box_0";
		string text8 = "ui_gacha/Gacha_Box_1";
		string text9 = "ui_gacha/Gacha_Box_2";
		string text10 = "ui_gacha/Gacha_Box_3";
		this.gachaInfoTextures.Add(text);
		this.gachaInfoTextures.Add(text2);
		this.gachaInfoTextures.Add(text3);
		this.gachaInfoTextures.Add(text4);
		this.gachaInfoTextures.Add(text5);
		this.gachaInfoTextures.Add(text6);
		this.gachaInfoTextures.Add(text7);
		this.gachaInfoTextures.Add(text8);
		this.gachaInfoTextures.Add(text9);
		this.gachaInfoTextures.Add(text10);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnPerfUpgradeTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnVisUpgradeTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text3, this, new global::EB.Action<Texture2D>(this.OnTokens3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text4, this, new global::EB.Action<Texture2D>(this.OnTokens4TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text5, this, new global::EB.Action<Texture2D>(this.OnCoins3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text6, this, new global::EB.Action<Texture2D>(this.OnCoins4TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text7, this, new global::EB.Action<Texture2D>(this.OnGachaBox1TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text8, this, new global::EB.Action<Texture2D>(this.OnGachaBox2TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text9, this, new global::EB.Action<Texture2D>(this.OnGachaBox3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text10, this, new global::EB.Action<Texture2D>(this.OnGachaBox4TextureLoaded));
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x0006A38C File Offset: 0x0006858C
	private void OnPerfUpgradeTextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			foreach (GameObject gameObject in this._perfUpgradeIcons)
			{
				gameObject.GetComponent<UITexture>().mainTexture = texture;
			}
		}
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x0006A3D0 File Offset: 0x000685D0
	private void OnVisUpgradeTextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			foreach (GameObject gameObject in this._visUpgradeIcons)
			{
				gameObject.GetComponent<UITexture>().mainTexture = texture;
			}
		}
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x0000C762 File Offset: 0x0000A962
	private void OnTokens3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._tokens3Icon.mainTexture = texture;
			this._tokens3Icon.MakePixelPerfect();
		}
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x0000C786 File Offset: 0x0000A986
	private void OnTokens4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._tokens4Icon.mainTexture = texture;
			this._tokens4Icon.MakePixelPerfect();
		}
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x0000C7AA File Offset: 0x0000A9AA
	private void OnCoins3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._coins3Icon.mainTexture = texture;
			this._coins3Icon.MakePixelPerfect();
		}
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x0000C7CE File Offset: 0x0000A9CE
	private void OnCoins4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._coins4Icon.mainTexture = texture;
			this._coins4Icon.MakePixelPerfect();
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x0000C7F2 File Offset: 0x0000A9F2
	private void OnGachaBox1TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox1Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x0000C80B File Offset: 0x0000AA0B
	private void OnGachaBox2TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox2Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x0000C824 File Offset: 0x0000AA24
	private void OnGachaBox3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox3Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x0000C83D File Offset: 0x0000AA3D
	private void OnGachaBox4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox4Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x0000C856 File Offset: 0x0000AA56
	private void OnOKClicked()
	{
		this.ReleaseTextures();
		base.OnClose();
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x0006A414 File Offset: 0x00068614
	private void ReleaseTextures()
	{
		foreach (string text in this.gachaInfoTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x0400118F RID: 4495
	private GameObject[] _perfUpgradeIcons = new GameObject[5];

	// Token: 0x04001190 RID: 4496
	private GameObject[] _visUpgradeIcons = new GameObject[5];

	// Token: 0x04001191 RID: 4497
	private UITexture _tokens3Icon;

	// Token: 0x04001192 RID: 4498
	private UITexture _tokens4Icon;

	// Token: 0x04001193 RID: 4499
	private UITexture _coins3Icon;

	// Token: 0x04001194 RID: 4500
	private UITexture _coins4Icon;

	// Token: 0x04001195 RID: 4501
	private UITexture _gachaBox1Icon;

	// Token: 0x04001196 RID: 4502
	private UITexture _gachaBox2Icon;

	// Token: 0x04001197 RID: 4503
	private UITexture _gachaBox3Icon;

	// Token: 0x04001198 RID: 4504
	private UITexture _gachaBox4Icon;

	// Token: 0x04001199 RID: 4505
	private List<string> gachaInfoTextures = new List<string>();
}
