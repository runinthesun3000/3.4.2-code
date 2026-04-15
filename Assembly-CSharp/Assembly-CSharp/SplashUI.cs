using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000357 RID: 855
public class SplashUI : MonoBehaviour
{
	// Token: 0x06001691 RID: 5777 RVA: 0x0009932C File Offset: 0x0009752C
	private void Awake()
	{
		this._bgTexture = Util.GetObjectExactMatch(base.gameObject, "Logo_Fast").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_splashscreen/" + this.GetScreenBGName(), this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x00070E44 File Offset: 0x0006F044
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began) || FastGamepad.ActivateButtonPressed())
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x0000F92A File Offset: 0x0000DB2A
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._bgTexture.mainTexture = texture;
			this._bgTexture.MakePixelPerfect();
			this._bgTexture.GetComponent<TextureFade>().SetTexture(this._bgTexture);
		}
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x0009937C File Offset: 0x0009757C
	private string GetScreenBGName()
	{
		switch (global::EB.Version.GetCountry())
		{
		case Country.Argentina:
		case Country.Bolivia:
		case Country.Chile:
		case Country.Colombia:
		case Country.CostaRica:
		case Country.DominicanRepublic:
		case Country.Ecuador:
		case Country.ElSalvador:
		case Country.Guatemala:
		case Country.Honduras:
		case Country.Mexico:
		case Country.Nicaragua:
		case Country.Panama:
		case Country.Paraguay:
		case Country.Peru:
		case Country.Uruguay:
		case Country.Venezuela:
			return "SplashLogo_SP_LATAM";
		case Country.Brazil:
			return "SplashLogo_BRZ";
		case Country.China:
			return "SplashLogo_SIM_CHN";
		case Country.France:
			return "SplashLogo_FR";
		case Country.Germany:
			return "SplashLogo_GER";
		case Country.HongKong:
			return "SplashLogo_HK";
		case Country.Italy:
			return "SplashLogo_ITY";
		case Country.Japon:
			return "SplashLogo_JAP";
		case Country.Korea:
			return "SplashLogo_KOR";
		case Country.Portugal:
			return "SplashLogo_POR";
		case Country.Russia:
			return "SplashLogo_RUS";
		case Country.Spain:
			return "SplashLogo_SP_SPAIN";
		case Country.Taiwan:
			return "SplashLogo_TRAD_CHN";
		case Country.Turkey:
			return "SplashLogo_TR";
		}
		return "SplashLogo_ENG";
	}

	// Token: 0x04001860 RID: 6240
	private UITexture _bgTexture;
}
