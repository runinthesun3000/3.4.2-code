using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000297 RID: 663
public class GachaResultsUI : MonoBehaviour
{
	// Token: 0x0600109B RID: 4251 RVA: 0x0006A474 File Offset: 0x00068674
	public void SetResult(FastGachaManager.GachaResult result)
	{
		this.canClose = true;
		this.gachaResult = result;
		string text = result.rewardName;
		if (result.rewardType == "hc" || result.rewardType == "lc")
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "GachaSpinnerHolder");
			Animation animation = Util.FindComponent<Animation>(objectExactMatch);
			animation.Play();
		}
		else if (result.rewardType.StartsWith("all_"))
		{
			string text2 = result.rewardType.Substring(4);
			int num = 0;
			int.TryParse(text2, out num);
			CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num);
			if (visualUpgradeMetaData != null)
			{
				text = "ID_VISUAL_UPGRADE_" + visualUpgradeMetaData.VisualUpgradeCategory.ToString();
			}
		}
		else if (result.rewardType.Contains("ecl_"))
		{
			text = "ID_UI_RACEWARS_PROMO_LICENSE";
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Description");
		this.descriptionLabel = Util.FindComponent<UILabel>(objectExactMatch2);
		string text3;
		if (result.rewardCount > 1)
		{
			text3 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[] { result.rewardCount, text });
		}
		else
		{
			text3 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_SINGLE", new object[] { text });
		}
		this.descriptionLabel.text = text3;
		this.popupAnim.Play();
		this.checkingForPopupAnimEnd = true;
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x0006A5F8 File Offset: 0x000687F8
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DoneButton");
		UIEventListener.Get(objectExactMatch).onClick = new UIEventListener.VoidDelegate(this.OnDoneClicked);
		this.vipStampContainer = Util.GetObjectExactMatch(base.gameObject, "VipStampContainer");
		this.vipStampContainer.SetActive(false);
		this.popupAnim = Util.FindComponent<Animation>(base.gameObject);
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x0000C864 File Offset: 0x0000AA64
	private void Start()
	{
		base.StartCoroutine(this.DoFlareAnimation());
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x0006A660 File Offset: 0x00068860
	private IEnumerator DoFlareAnimation()
	{
		yield return new WaitForSeconds(1f);
		GameObject flare = Util.GetObjectExactMatch(base.gameObject, "Flare");
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play();
		yield break;
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x0006A67C File Offset: 0x0006887C
	private void Update()
	{
		if (this.checkingForPopupAnimEnd && !this.popupAnim.isPlaying)
		{
			this.checkingForPopupAnimEnd = false;
			if (this.gachaResult.rewardType == "sc" && PremiumAccountManager.Instance.IsMember())
			{
				this.vipStampContainer.SetActive(true);
				string text = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { Tuning.Instance.PremiumAccountCoinsBonus * 100f });
				UIUtils.SetLabelContents(this.vipStampContainer, "Label", text);
				StampAnimation stampAnimation = Util.FindComponent<StampAnimation>(this.vipStampContainer);
				stampAnimation.OnAnimationFinishedDelegate = new global::EB.Action<EZAnimation>(this.StampAnimComplete);
				stampAnimation.Begin(1f, false);
			}
		}
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x0000C873 File Offset: 0x0000AA73
	private void OnDoneClicked(GameObject caller)
	{
		if (this.canClose)
		{
			this.canClose = false;
			if (this.closeCallback != null)
			{
				this.closeCallback();
			}
			Coroutines.Run(this.AnimateOut());
		}
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x0006A744 File Offset: 0x00068944
	private IEnumerator AnimateOut()
	{
		this.popupAnim.Play("GachaResultsAnimOut");
		this.vipStampContainer.SetActive(false);
		while (this.popupAnim.isPlaying)
		{
			yield return null;
		}
		GameObject parentScreen = ScreenManager.Instance.GetScreen("GachaUI");
		GachaUI gachaUi = Util.FindComponent<GachaUI>(parentScreen);
		if (gachaUi != null)
		{
			gachaUi.OnClosingResultsUi();
		}
		ScreenManager.Instance.ClosePopup();
		yield break;
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x0006A760 File Offset: 0x00068960
	private void StampAnimComplete(EZAnimation eza)
	{
		int rewardCount = this.gachaResult.rewardCount;
		int num = Mathf.RoundToInt((float)this.gachaResult.rewardCount * (1f + Tuning.Instance.PremiumAccountCoinsBonus));
		string text = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[]
		{
			"{0:F0}",
			this.gachaResult.rewardName
		});
		AnimateText.Do(this.descriptionLabel, (float)rewardCount, (float)num, text, null, AnimateText.Formatting.CustomFormat, 0.4f, 0f, null, null);
	}

	// Token: 0x0400119A RID: 4506
	public global::EB.Action closeCallback;

	// Token: 0x0400119B RID: 4507
	private Animation popupAnim;

	// Token: 0x0400119C RID: 4508
	private bool canClose;

	// Token: 0x0400119D RID: 4509
	private bool checkingForPopupAnimEnd;

	// Token: 0x0400119E RID: 4510
	private FastGachaManager.GachaResult gachaResult;

	// Token: 0x0400119F RID: 4511
	private GameObject vipStampContainer;

	// Token: 0x040011A0 RID: 4512
	private UILabel descriptionLabel;
}
