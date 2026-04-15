using System;
using EB;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000352 RID: 850
public class SamsungRewardUI : MonoBehaviour
{
	// Token: 0x06001666 RID: 5734 RVA: 0x00098A70 File Offset: 0x00096C70
	private void Start()
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>();
		if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()) && this.IsGalaxyDevice())
		{
			component.text = "ID_UI_GALAXY_REWARD";
		}
		else
		{
			if (!SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()))
			{
				global::UnityEngine.Debug.LogWarning("SAMSUNG reward screen is displayed on a non-samsung device");
				this.OnOk();
				return;
			}
			component.text = "ID_UI_SAMSUNG_REWARD";
		}
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "GoldLabel").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "SamsungLabel").GetComponent<UILabel>();
		UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "SoftCurrencyLabel").GetComponent<UILabel>();
		component2.text = Localizer.FormatNumber(10f, true);
		component4.text = Localizer.FormatNumber(10000f, true);
		component3.text = "ID_UI_SAMSUNG_VINYL";
		this._coinCentTexture = Util.GetObjectExactMatch(base.gameObject, "CoinTexture").GetComponent<UITexture>();
		this._goldBarTexture = Util.GetObjectExactMatch(base.gameObject, "GoldTexture").GetComponent<UITexture>();
		this._samsungVinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/coin_cent", this, new global::EB.Action<Texture2D>(this.OnCoinCent));
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/gold_bars", this, new global::EB.Action<Texture2D>(this.OnGoldsBar));
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/samsung_vinyl", this, new global::EB.Action<Texture2D>(this.OnSamsungVinyl));
		this.Reward();
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00098C30 File Offset: 0x00096E30
	private void Reward()
	{
		if (!Profile.Instance.SamsungRewarded)
		{
			Hub.Instance.WalletManager.Credit(10, "samsung_reward");
			Profile.Instance.AddSoftCurrency(10000);
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-613453778));
			Profile.Instance.SamsungRewarded = true;
			Profile.Instance.Save();
		}
	}

	// Token: 0x06001668 RID: 5736 RVA: 0x0000F6C2 File Offset: 0x0000D8C2
	private void OnOk()
	{
		global::EB.Sequence.Runtime.Event.Activate(null, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x0000F6E3 File Offset: 0x0000D8E3
	private void OnBackClicked()
	{
		this.OnOk();
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x0000F6EB File Offset: 0x0000D8EB
	private void OnCoinCent(Texture2D texture)
	{
		if (texture != null)
		{
			this._coinCentTexture.mainTexture = texture;
			this._coinCentTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x0000F710 File Offset: 0x0000D910
	private void OnGoldsBar(Texture2D texture)
	{
		if (texture != null)
		{
			this._goldBarTexture.mainTexture = texture;
			this._goldBarTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x0000F735 File Offset: 0x0000D935
	private void OnSamsungVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._samsungVinylTexture.mainTexture = texture;
			this._samsungVinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x0000F75A File Offset: 0x0000D95A
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x0000F762 File Offset: 0x0000D962
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/coin_cent");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/gold_bars");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/samsung_vinyl");
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x00098CA8 File Offset: 0x00096EA8
	private bool IsGalaxyDevice()
	{
		string[] array = Tuning.Instance.SamsungGalaxyDeviceKeyName.Split(new char[] { '&' });
		foreach (string text in array)
		{
			if (SystemInfo.deviceModel.ToUpper().Contains(text.ToUpper()))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04001847 RID: 6215
	private const int SAMSUNG_VINYL_VISUAL_UPGRADE_HASH = -613453778;

	// Token: 0x04001848 RID: 6216
	private const int ANDROID_VINYL_VISUAL_UPGRADE_HASH = -172002896;

	// Token: 0x04001849 RID: 6217
	private UITexture _coinCentTexture;

	// Token: 0x0400184A RID: 6218
	private UITexture _goldBarTexture;

	// Token: 0x0400184B RID: 6219
	private UITexture _samsungVinylTexture;
}
