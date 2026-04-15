using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002D2 RID: 722
public class CarDetailsUI : MonoBehaviour
{
	// Token: 0x06001292 RID: 4754 RVA: 0x000780B8 File Offset: 0x000762B8
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "XPBar");
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "FirstBar");
			this._progressBarMaxLength = objectExactMatch2.transform.localScale.x;
		}
		this._lockPanel = Util.GetObjectExactMatch(base.gameObject, "Locked");
		this._eliteIcon = Util.GetObjectExactMatch(base.gameObject, "EliteIcon");
		NGUITools.SetActive(this._eliteIcon, false);
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("EnableRender");
			Camera.mainCamera.SendMessage("EnableInput");
		}
		this._banner = Util.GetObjectExactMatch(base.gameObject, "Banner");
		if (this._banner != null)
		{
			if (!Profile.Instance.IsBeginnerSaleAvailable())
			{
				this._banner.SetActive(false);
			}
			else
			{
				this.RefreshBeginnerSaleInfo();
			}
		}
		string text = "ui_gacha/car_keys";
		this.texturesLoaded.Add(text);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnKeyTextureLoaded));
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x0000DA30 File Offset: 0x0000BC30
	private void OnOffersFetched()
	{
		this.RefreshBeginnerSaleInfo();
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x0000DA30 File Offset: 0x0000BC30
	private void OnOfferPurchaseSucceeded()
	{
		this.RefreshBeginnerSaleInfo();
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x000781F0 File Offset: 0x000763F0
	private void RefreshBeginnerSaleInfo()
	{
		if (BeginnerSaleManager.Instance.BeginnerSaleItems.Count > 0 && Profile.Instance.IsBeginnerSaleAvailable())
		{
			NGUITools.SetActive(this._banner, true);
			this._bannerTimerText = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_TITLE", new object[] { BeginnerSaleUI.GetSaleTime() });
			UIUtils.SetLabelContents(this._banner, "LabelTimer", this._bannerTimerText);
			string beginnerSaleSmallArtName = BeginnerSaleManager.Instance.BeginnerSaleSmallArtName;
			this.texturesLoaded.Add(beginnerSaleSmallArtName);
			TexturePoolManager.Instance.LoadTexture(beginnerSaleSmallArtName, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
			UIEventListener.Get(this._banner).onClick = new UIEventListener.VoidDelegate(this.OnClickBanner);
			this._bannerTimerLabel = Util.GetObjectExactMatch(this._banner, "LabelTimer").GetComponent<UILabel>();
			UIUtils.ResizeLabelForText(this._bannerTimerLabel);
			string text = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_FREE", new object[] { BeginnerSaleManager.Instance.BeginnerSaleMinValue });
			UIUtils.SetLabelContents(this._banner, "LabelDescription", text);
		}
		else
		{
			NGUITools.SetActive(this._banner, false);
		}
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x00078314 File Offset: 0x00076514
	private void OnDestroy()
	{
		foreach (string text in this.texturesLoaded)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x0000DA38 File Offset: 0x0000BC38
	public void Init(MyCarsCarItem.MyCarInfo info)
	{
		base.StartCoroutine(this.DoInit(info));
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x0000DA48 File Offset: 0x0000BC48
	public string GetCarViewed()
	{
		return this._carInfo.carMetaData.name;
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x00078374 File Offset: 0x00076574
	private IEnumerator DoInit(MyCarsCarItem.MyCarInfo info)
	{
		global::UnityEngine.Debug.Log("Car JSON:\n" + info.record.recipe.ToJson());
		string bonus = Localizer.GetString("ID_UI_HUD_BONUS");
		bool isMember = PremiumAccountManager.Instance.IsMember();
		if (info.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			string unlockPrereq = ((!string.IsNullOrEmpty(info.carMetaData.unlockPrereq)) ? info.carMetaData.unlockPrereq : "ID_UI_CAR_UNLOCK_DEFAULT");
			NGUITools.SetActive(this._lockPanel, true);
			UIUtils.SetLabelContents(this._lockPanel, unlockPrereq);
			base.StartCoroutine(this.DisplayLockedMessage());
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLockedCarSelected", typeof(SequenceEvent_GameEvent));
		}
		else
		{
			NGUITools.SetActive(this._lockPanel, false);
		}
		this._carInfo = info;
		GameObject purchaseBtn = Util.GetObjectExactMatch(base.gameObject, "Purchase");
		GameObject selectBtn = Util.GetObjectExactMatch(base.gameObject, "Select_btn");
		bool isOwned = Profile.Instance.IsRecipeOwned(info.record.carId, info.carMetaData.hash);
		if (isOwned)
		{
			NGUITools.SetActive(purchaseBtn, false);
		}
		else
		{
			NGUITools.SetActive(selectBtn, false);
		}
		GameObject labelCarNameObj = Util.GetObjectExactMatch(base.gameObject, "LabelCarName");
		if (labelCarNameObj != null)
		{
			UILabel labelCarName = labelCarNameObj.GetComponent<UILabel>();
			if (labelCarName != null)
			{
				labelCarName.text = this._carInfo.carMetaData.friendlyName;
			}
		}
		GameObject iconLogoObj = Util.GetObjectExactMatch(base.gameObject, "iconLogo");
		if (iconLogoObj != null)
		{
			UISprite iconLogo = iconLogoObj.GetComponent<UISprite>();
			if (iconLogo != null)
			{
				iconLogo.spriteName = this._carInfo.carMetaData.logoSpriteName;
				iconLogo.MakePixelPerfect();
				iconLogo.transform.localScale *= 0.8f;
			}
		}
		bool hardSale = this._carInfo.carMetaData.hardCostSale > 0;
		GameObject hardObj = Util.GetObjectExactMatch(base.gameObject, "LabelHardCost");
		if (hardObj != null)
		{
			UILabel hardLabel = hardObj.GetComponent<UILabel>();
			if (hardLabel != null)
			{
				hardLabel.text = ((!hardSale) ? this._carInfo.carMetaData.hardCost.ToString() : this._carInfo.carMetaData.hardCostSale.ToString());
			}
		}
		GameObject hardSaleObj = Util.GetObjectExactMatch(base.gameObject, "LabelHardCostSale");
		if (hardSaleObj != null)
		{
			if (hardSale)
			{
				UILabel saleLabel = hardSaleObj.GetComponent<UILabel>();
				if (saleLabel != null)
				{
					saleLabel.text = this._carInfo.carMetaData.hardCost.ToString();
				}
			}
			else
			{
				NGUITools.SetActive(hardSaleObj, false);
			}
		}
		GameObject hardBannerObj = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
		if (hardBannerObj != null && !hardSale)
		{
			NGUITools.SetActive(hardBannerObj, false);
		}
		UILabel tokenCostLbl = Util.GetObjectExactMatch(base.gameObject, "TokenCost").GetComponent<UILabel>();
		float numTokens = (float)Setup.Instance.InventoryListener.NumCarTokens;
		float tokenCost = (float)this._carInfo.carMetaData.carTokenCost;
		string strNumTokens = Localizer.FormatNumber(numTokens, true);
		string strTokenCost = Localizer.FormatNumber(tokenCost, true);
		string str = string.Format("[ffffff]{0}[-] / {1}", strNumTokens, strTokenCost);
		tokenCostLbl.text = str;
		if (tokenCost > 0f)
		{
			NGUITools.SetActive(this._lockPanel, false);
		}
		GameObject hardXPRewardObj = Util.GetObjectExactMatch(base.gameObject, "LabelHardXP");
		if (hardXPRewardObj != null)
		{
			UILabel hardLabel2 = hardXPRewardObj.GetComponent<UILabel>();
			int xpRewardBase = Economy.CalculateXPForHardSpent(this._carInfo.carMetaData.hardCost, false);
			if (hardLabel2 != null)
			{
				hardLabel2.text = bonus + " +" + xpRewardBase.ToString();
				if (isMember)
				{
					int xpRewardPremium = Economy.CalculateXPForHardSpent(this._carInfo.carMetaData.hardCost, true);
					global::EB.Action<UILabel> cbGlow = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (!this._doGlowAfterTextAnimationsComplete)
						{
							return;
						}
						this.GlowText(l, xpRewardPremium.ToString(), true);
					});
					AnimateText.Do(hardLabel2, (float)xpRewardBase, (float)xpRewardPremium, bonus + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, cbGlow, null);
				}
			}
		}
		if (info.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			GameObject btn = Util.GetObjectExactMatch(base.gameObject, "Soft");
			if (btn != null)
			{
				UIPanel panel = btn.GetComponent<UIPanel>();
				if (panel != null)
				{
					panel.alpha = Tuning.Instance.LockedPriceAlpha;
				}
			}
			btn = Util.GetObjectExactMatch(base.gameObject, "Hard");
			if (btn != null)
			{
				UIPanel panel2 = btn.GetComponent<UIPanel>();
				if (panel2 != null)
				{
					panel2.alpha = 0.2f;
				}
			}
		}
		bool isBeginnerSaleItem = BeginnerSaleManager.Instance.BeginnerSaleItems.Contains(this._carInfo.carMetaData.name);
		bool isBeginnerSale = Profile.Instance.IsBeginnerSaleAvailable() && isBeginnerSaleItem;
		GameObject btnBeginner = Util.GetObjectExactMatch(base.gameObject, "HardBeginnerSale");
		if (btnBeginner != null)
		{
			btnBeginner.SetActive(isBeginnerSale);
			if (isBeginnerSale)
			{
				Util.GetObjectExactMatch(base.gameObject, "Hard").SetActive(false);
				string descText = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_FREE", new object[] { BeginnerSaleManager.Instance.BeginnerSaleMinValue });
				UIUtils.SetLabelContents(btnBeginner, "LabelName", descText);
			}
			UILabel i = Util.GetObjectExactMatch(btnBeginner, "LabelBuyNow").GetComponent<UILabel>();
			i.text = i.text;
			UIUtils.ResizeLabelForText(i);
			i = Util.GetObjectExactMatch(btnBeginner, "LabelName").GetComponent<UILabel>();
			i.text = i.text;
			UIUtils.ResizeLabelForText(i);
		}
		btnBeginner = Util.GetObjectExactMatch(base.gameObject, "SoftBeginnerSale");
		if (btnBeginner != null)
		{
			NGUITools.SetActive(btnBeginner, isBeginnerSale);
			if (isBeginnerSale)
			{
				Util.GetObjectExactMatch(base.gameObject, "Soft").SetActive(false);
			}
		}
		GameObject softButton = Util.GetObjectExactMatch(base.gameObject, "Soft");
		this.SetSoftPrice(softButton);
		GameObject softBeginner = Util.GetObjectExactMatch(base.gameObject, "SoftBeginnerSale");
		this.SetSoftPrice(softBeginner);
		if (this._carInfo.carMetaData.softCost < 0)
		{
			GameObject soft = Util.GetObjectExactMatch(base.gameObject, "Soft");
			NGUITools.SetActive(soft, false);
			GameObject softBeginnerButton = Util.GetObjectExactMatch(base.gameObject, "SoftBeginnerSale");
			NGUITools.SetActive(softBeginnerButton, false);
		}
		if (this._carInfo.carMetaData.hardCost < 0)
		{
			GameObject hard = Util.GetObjectExactMatch(base.gameObject, "Hard");
			NGUITools.SetActive(hard, false);
		}
		GameObject carTokens = Util.GetObjectExactMatch(base.gameObject, "CarTokens");
		if (this._carInfo.carMetaData.carTokenCost <= 0)
		{
			NGUITools.SetActive(carTokens, false);
		}
		else
		{
			bool enoughTokens = numTokens >= tokenCost;
			NGUITools.SetActive(Util.GetObjectExactMatch(carTokens, "Redeem"), enoughTokens);
			NGUITools.SetActive(Util.GetObjectExactMatch(carTokens, "LabelGetTokens"), !enoughTokens);
			NGUITools.SetActive(Util.GetObjectExactMatch(carTokens, "GachaIcon"), !enoughTokens);
			NGUITools.SetActive(Util.GetObjectExactMatch(carTokens, "GetTokensPanel"), !enoughTokens);
			if (Profile.Instance.Language == Language.Turkish)
			{
				GameObject getTokensGameObj = Util.GetObjectExactMatch(base.gameObject, "LabelGetTokens");
				UILabel getTokensLabel = Util.FindComponent<UILabel>(getTokensGameObj);
				if (getTokensLabel != null)
				{
					getTokensLabel.font = this._smallerFont;
					getTokensLabel.MakePixelPerfect();
				}
			}
		}
		if (!this._carInfo.carMetaData.isLegendary)
		{
			GameObject legendary = Util.GetObjectExactMatch(base.gameObject, "Legendary");
			NGUITools.SetActive(legendary, false);
		}
		else
		{
			NGUITools.SetActive(this._lockPanel, false);
			List<string> rewardCars = FastGachaManager.Instance.GetRewardCars("base");
			if (!rewardCars.Contains(this._carInfo.record.recipe.Name))
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelWinThisCar", "ID_UI_OPTIONS_COMINGSOON");
			}
		}
		int tierIndex = this._carInfo.carMetaData.carClass;
		tierIndex = Mathf.Clamp(tierIndex, 0, Tuning.Instance.TierColors.Length - 1);
		int pi = CarStatsDisplayHelper.Instance.GetPI(info.carMetaData.name, info.record.carId, info.carMetaData.hash);
		GameObject iconObj = Util.GetObjectExactMatch(base.gameObject, "IconPI");
		if (iconObj != null)
		{
			UISprite icon = iconObj.GetComponent<UISprite>();
			if (icon != null)
			{
				icon.color = Tuning.Instance.TierColors[tierIndex];
			}
		}
		GameObject labelObj = Util.GetObjectExactMatch(base.gameObject, "LabelPI");
		if (labelObj != null)
		{
			UILabel label = labelObj.GetComponent<UILabel>();
			if (label != null && this._colorPILabel)
			{
				label.color = Tuning.Instance.TierColors[tierIndex];
			}
			label.text = pi.ToString();
		}
		if (this._carInfo.record.recipe.IsCurrentlyElite())
		{
			NGUITools.SetActive(this._eliteIcon, true);
			iconObj.transform.localPosition = new Vector3(iconObj.transform.localPosition.x + 32f, iconObj.transform.localPosition.y, iconObj.transform.localPosition.z);
			labelObj.transform.localPosition = new Vector3(labelObj.transform.localPosition.x + 32f, labelObj.transform.localPosition.y, labelObj.transform.localPosition.z);
			GameObject piBG = Util.GetObjectExactMatch(base.gameObject, "PI_bg");
			piBG.transform.localPosition = new Vector3(piBG.transform.localPosition.x + 32f, piBG.transform.localPosition.y, piBG.transform.localPosition.z);
		}
		yield return new WaitForFixedUpdate();
		CarStatsDisplayHelper.Instance.Init();
		GameObject gripObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_grip");
		if (gripObj != null)
		{
			int grip = CarStatsDisplayHelper.Instance.GetGrip();
			UIUtils.SetLabelContents(gripObj, "Value_lbl", grip.ToString());
			GameObject Bar = Util.GetObjectExactMatch(gripObj, "XPBar");
			if (Bar != null)
			{
				ProgressBar progBar = Bar.GetComponent<ProgressBar>();
				if (progBar != null)
				{
					float fillAmt = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP, grip);
					progBar.SetFirstBarValue(this._progressBarMaxLength * fillAmt, 0f, 0f, false);
				}
			}
		}
		GameObject hpObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_power");
		if (hpObj != null)
		{
			int hp = CarStatsDisplayHelper.Instance.GetHP(Profile.Instance.Recipe.quartermile);
			UIUtils.SetLabelContents(hpObj, "Value_lbl", hp.ToString());
			GameObject Bar2 = Util.GetObjectExactMatch(hpObj, "XPBar");
			if (Bar2 != null)
			{
				ProgressBar progBar2 = Bar2.GetComponent<ProgressBar>();
				if (progBar2 != null)
				{
					float fillAmt2 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER, hp);
					progBar2.SetFirstBarValue(this._progressBarMaxLength * fillAmt2, 0f, 0f, false);
				}
			}
		}
		GameObject weightObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_weight");
		if (weightObj != null)
		{
			int weight = CarStatsDisplayHelper.Instance.GetWeight();
			UIUtils.SetLabelContents(weightObj, "Value_lbl", weight.ToString());
			GameObject Bar3 = Util.GetObjectExactMatch(weightObj, "XPBar");
			if (Bar3 != null)
			{
				ProgressBar progBar3 = Bar3.GetComponent<ProgressBar>();
				if (progBar3 != null)
				{
					float fillAmt3 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT, weight);
					progBar3.SetFirstBarValue(this._progressBarMaxLength * fillAmt3, 0f, 0f, false);
				}
			}
		}
		GameObject gearObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_gearbox");
		if (gearObj != null)
		{
			int gb = CarStatsDisplayHelper.Instance.GetGearBox();
			UIUtils.SetLabelContents(gearObj, "Value_lbl", gb.ToString());
			GameObject Bar4 = Util.GetObjectExactMatch(gearObj, "XPBar");
			if (Bar4 != null)
			{
				ProgressBar progBar4 = Bar4.GetComponent<ProgressBar>();
				if (progBar4 != null)
				{
					float fillAmt4 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX, gb);
					progBar4.SetFirstBarValue(-1f, 0f, 0f, false);
					progBar4.SetFirstBarValue(this._progressBarMaxLength * fillAmt4, 0f, 0f, false);
				}
			}
		}
		GameObject suspObj = Util.GetObjectExactMatch(base.gameObject, "SpecItem_suspension");
		if (suspObj != null)
		{
			int susp = CarStatsDisplayHelper.Instance.GetSuspension(pi);
			UIUtils.SetLabelContents(suspObj, "Value_lbl", susp.ToString());
			GameObject Bar5 = Util.GetObjectExactMatch(suspObj, "XPBar");
			if (Bar5 != null)
			{
				ProgressBar progBar5 = Bar5.GetComponent<ProgressBar>();
				if (progBar5 != null)
				{
					float fillAmt5 = CarStatsDisplayHelper.Instance.GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION, susp);
					progBar5.SetFirstBarValue(this._progressBarMaxLength * fillAmt5, 0f, 0f, false);
				}
			}
		}
		GameObject.Find("TopBarUI").GetComponent<TopBarUI>().ToggleEnableBackButton(true);
		yield break;
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x000783A0 File Offset: 0x000765A0
	private void SetSoftPrice(GameObject go)
	{
		bool flag = this._carInfo.carMetaData.softCostSale > 0;
		GameObject objectExactMatch = Util.GetObjectExactMatch(go, "LabelSoftCost");
		if (objectExactMatch != null)
		{
			UILabel component = objectExactMatch.GetComponent<UILabel>();
			if (component != null)
			{
				component.text = ((!flag) ? this._carInfo.carMetaData.softCost.ToString() : this._carInfo.carMetaData.softCostSale.ToString());
			}
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(go, "LabelSoftCostSale");
		if (objectExactMatch2 != null)
		{
			if (flag)
			{
				UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
				if (component2 != null)
				{
					component2.text = this._carInfo.carMetaData.softCost.ToString();
				}
			}
			else
			{
				NGUITools.SetActive(objectExactMatch2, false);
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(go, "SaleBannerSoft");
		if (objectExactMatch3 != null && !flag)
		{
			NGUITools.SetActive(objectExactMatch3, false);
		}
		string @string = Localizer.GetString("ID_UI_HUD_BONUS");
		bool flag2 = PremiumAccountManager.Instance.IsMember();
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(go, "LabelSoftXP");
		if (objectExactMatch4 != null)
		{
			UILabel component3 = objectExactMatch4.GetComponent<UILabel>();
			int num = Economy.CalculateXPForSoftSpent(this._carInfo.carMetaData.softCost, false);
			if (component3 != null)
			{
				component3.text = Localizer.GetString("ID_UI_HUD_BONUS");
				UILabel uilabel = component3;
				uilabel.text = uilabel.text + " +" + num.ToString();
				if (flag2)
				{
					int xpRewardPremium = Economy.CalculateXPForSoftSpent(this._carInfo.carMetaData.softCost, true);
					global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (!this._doGlowAfterTextAnimationsComplete)
						{
							return;
						}
						this.GlowText(l, xpRewardPremium.ToString(), true);
					});
					AnimateText.Do(component3, (float)num, (float)xpRewardPremium, @string + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null);
				}
			}
		}
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x0000DA5A File Offset: 0x0000BC5A
	private void OnKeyTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			Util.GetObjectExactMatch(base.gameObject, "keyTexture").GetComponent<UITexture>().mainTexture = texture;
		}
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x000785B0 File Offset: 0x000767B0
	private IEnumerator DisplayLockedMessage()
	{
		yield break;
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x000785C4 File Offset: 0x000767C4
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._banner, "CarTexture");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
		}
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x00078608 File Offset: 0x00076808
	private void Update()
	{
		if (this._banner != null && this._banner.activeSelf)
		{
			string text = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_TITLE", new object[] { BeginnerSaleUI.GetSaleTime() });
			if (text != this._bannerTimerText)
			{
				this._bannerTimerText = text;
				this._bannerTimerLabel.text = this._bannerTimerText;
				UIUtils.ResizeLabelForText(this._bannerTimerLabel);
			}
		}
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x00078684 File Offset: 0x00076884
	private void OnPurchaseWithTokens()
	{
		float num = (float)Setup.Instance.InventoryListener.NumCarTokens;
		float num2 = (float)this._carInfo.carMetaData.carTokenCost;
		if (num >= num2)
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { this._carInfo.carMetaData.friendlyName }), true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
					Coroutines.NextFrame(SafeAction.Wrap(this, delegate
					{
						ScreenManager.Instance.HideBlockingOperationUI();
						this.DoPurchaseWithTokens();
					}));
				}
			});
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_INSUFFICIENT_TOKENS_TITLE", "ID_UI_INSUFFICIENT_TOKENS_BODY", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					ScreenManager.Instance.ClosePopup();
					ScreenManager.Instance.CloseScreen("MyCarsUI");
					if (ScreenManager.Instance.IsScreenOpen("MapUI"))
					{
						ScreenManager.Instance.CloseScreen("MapUI");
					}
					UICameraController.Instance.SelectionMade("HOME");
					ScreenManager.Instance.OpenScreen("GachaUI", false);
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
					base.transform.root.GetComponentInChildren<MyCarsUI>().SwapCar(Profile.Instance.Recipe);
				}
			});
		}
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x00078720 File Offset: 0x00076920
	private void DoPurchaseWithTokens()
	{
		int cost = this._carInfo.carMetaData.carTokenCost;
		if (Setup.Instance.InventoryListener.NumCarTokens >= cost)
		{
			Hub instance = Hub.Instance;
			Request request = instance.ApiEndPoint.Post("/cars/buyCarWithTokens");
			request.AddData("carName", this._carInfo.carMetaData.name);
			request.AddData("nonce", Nonce.Generate());
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
			instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				global::EB.Debug.Log("Got a server response - successful? " + response.sucessful, new object[0]);
				ScreenManager.Instance.HideBlockingOperationUI();
				if (response.sucessful)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["car"] = this._carInfo.record.recipe.Name.Replace("car_attribute_", string.Empty);
					hashtable["soft"] = 0;
					hashtable["hard"] = 0;
					hashtable["carTokens"] = cost;
					hashtable["xp"] = 0;
					Telemetry.Event("custom/car_purchased", 1, hashtable);
					Hub.Instance.InventoryManager.Sync();
					string text = Dot.String("_id", response.hashtable, string.Empty);
					global::EB.Debug.Log("> buyCarWithTokens granted car with _id: '" + text + "'", new object[0]);
					Profile.Instance.SetActiveRecipe(this._carInfo.carMetaData.hash, text);
					ScreenManager.Instance.CloseScreen("MyCarsUI");
					if (ScreenManager.Instance.IsScreenOpen("MapUI"))
					{
						ScreenManager.Instance.CloseScreen("MapUI");
					}
					UICameraController.Instance.SelectionMade("HOME");
					global::EB.Sequence.Component.Activate(this.gameObject, "OnCarPurchased", typeof(SequenceEvent_GameEvent));
					GameObject gameObject = ScreenManager.Instance.OpenPopup("CarPurchasedUI", true);
					if (gameObject != null)
					{
						CarPurchasedUI component = gameObject.GetComponent<CarPurchasedUI>();
						if (component != null)
						{
							component.SetParams(this._carInfo.carMetaData);
						}
					}
				}
			}));
			this._audioEmitter.Play(this._purchaseHard);
		}
		else
		{
			ScreenManager.Instance.ShowConfirmation("ID_UI_INSUFFICIENT_TOKENS_TITLE", "ID_UI_INSUFFICIENT_TOKENS_BODY", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
			});
		}
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x00078828 File Offset: 0x00076A28
	private void OnPurchaseSoft()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			return;
		}
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { this._carInfo.carMetaData.friendlyName }), true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseSoft();
			}
		});
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x00078888 File Offset: 0x00076A88
	private void DoPurchaseSoft()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			base.StopAllCoroutines();
			base.StartCoroutine(this.DisplayLockedMessage());
			return;
		}
		int cost = ((this._carInfo.carMetaData.softCostSale <= 0) ? this._carInfo.carMetaData.softCost : this._carInfo.carMetaData.softCostSale);
		int num = Economy.CalculateXPForSoftSpent(this._carInfo.carMetaData.softCost, true);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
		base.StartCoroutine(Profile.Instance.DebitSoftCurrency(cost, this._carInfo.carMetaData.name, num, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				this._audioEmitter.Play(this._purchaseSoft);
				this.DoPurchase(cost, 0);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("Insufficient funds. Bring up the buy more screen");
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			ScreenManager.Instance.HideBlockingOperationUI();
		})));
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x00078970 File Offset: 0x00076B70
	private void DoPurchase(int softPaid, int hardPaid)
	{
		this._carInfo.record.recipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(this._carInfo.record.recipe.Name, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		this._carInfo.record.quartermile = this._carInfo.record.recipe.quartermile;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		CarManager.Instance.SaveCar(this._carInfo.record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (success)
			{
				Profile.Instance.SetActiveRecipe(this._carInfo.carMetaData.hash, this._carInfo.record.carId);
				ScreenManager.Instance.CloseScreen("MyCarsUI");
				if (ScreenManager.Instance.IsScreenOpen("MapUI"))
				{
					ScreenManager.Instance.CloseScreen("MapUI");
				}
				UICameraController.Instance.SelectionMade("HOME");
				global::EB.Sequence.Component.Activate(this.gameObject, "OnCarPurchased", typeof(SequenceEvent_GameEvent));
				GameObject gameObject = ScreenManager.Instance.OpenPopup("CarPurchasedUI", true);
				if (gameObject != null)
				{
					CarPurchasedUI component = gameObject.GetComponent<CarPurchasedUI>();
					if (component != null)
					{
						component.SetParams(this._carInfo.carMetaData);
					}
				}
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = this._carInfo.record.recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["soft"] = softPaid;
				hashtable["hard"] = hardPaid;
				hashtable["xp"] = Economy.CalculateXPForHardSpent(hardPaid, true) + Economy.CalculateXPForSoftSpent(softPaid, true);
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("custom/car_purchased", 1, hashtable);
			}
		}));
		this._audioEmitter.Play(this._purchaseCar);
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x0000DA83 File Offset: 0x0000BC83
	private void OnOpenScreen()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "CarDetailsUIOpened", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x00078A44 File Offset: 0x00076C44
	private void OnPurchaseHard()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			return;
		}
		int num = ((this._carInfo.carMetaData.hardCostSale <= 0) ? this._carInfo.carMetaData.hardCost : this._carInfo.carMetaData.hardCostSale);
		bool flag = Tuning.Instance.BeginnerSaleFreeCarName.Contains(this._carInfo.carMetaData.name);
		if (Profile.Instance.HardCurrency < num && Profile.Instance.IsBeginnerSaleAvailable() && flag)
		{
			ScreenManager.Instance.OpenPopup("BeginnerSaleUI", true);
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { this._carInfo.carMetaData.friendlyName }), true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.DoPurchaseHard();
				}
			});
		}
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x00078B3C File Offset: 0x00076D3C
	private void DoPurchaseHard()
	{
		if (this._carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked)
		{
			base.StopAllCoroutines();
			base.StartCoroutine(this.DisplayLockedMessage());
			return;
		}
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
		int cost = ((this._carInfo.carMetaData.hardCostSale <= 0) ? this._carInfo.carMetaData.hardCost : this._carInfo.carMetaData.hardCostSale);
		int num = Economy.CalculateXPForHardSpent(this._carInfo.carMetaData.hardCost, true);
		ScreenManager.Instance.EnableQueue = false;
		global::WalletListener.Instance.Debit(cost, this._carInfo.carMetaData.name, num, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				this._audioEmitter.Play(this._purchaseHard);
				this.DoPurchase(0, cost);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			ScreenManager.Instance.EnableQueue = true;
		}));
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x00078C28 File Offset: 0x00076E28
	private void OnBonusBoxClicked()
	{
		ScreenManager.Instance.CloseScreen("MyCarsUI");
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			ScreenManager.Instance.CloseScreen("MapUI");
		}
		UICameraController.Instance.SelectionMade("HOME");
		ScreenManager.Instance.OpenScreen("GachaUI", false);
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		base.transform.root.GetComponentInChildren<MyCarsUI>().SwapCar(Profile.Instance.Recipe);
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x00078CBC File Offset: 0x00076EBC
	private void OnSelect()
	{
		Profile.Instance.SetActiveRecipe(this._carInfo.carMetaData.hash, this._carInfo.record.carId);
		ScreenManager.Instance.CloseScreen("MyCarsUI");
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			ScreenManager.Instance.CloseScreen("MapUI");
		}
		UICameraController.Instance.SelectionMade("HOME");
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x0000DA9F File Offset: 0x0000BC9F
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SelectionMade("MY_CARS");
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x0000CB7F File Offset: 0x0000AD7F
	private void OnCloseScreen()
	{
		CarStatsDisplayHelper.Instance.Deinit();
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x00004E1C File Offset: 0x0000301C
	private void OnClickBanner(GameObject button)
	{
		ScreenManager.Instance.OpenPopup("BeginnerSaleUI", true);
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x00078D34 File Offset: 0x00076F34
	private void GlowText(UILabel label, string labelText = null, bool scaleGlow = false)
	{
		if (label == null)
		{
			return;
		}
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		if (labelText != null)
		{
			gameObject2.GetComponent<UILabel>().text = labelText;
		}
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		if (scaleGlow)
		{
			TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
			tweenScale.from = gameObject2.transform.localScale * 1f;
			tweenScale.to = gameObject2.transform.localScale * 2.5f;
			tweenScale.duration = 0.4f;
			tweenScale.enabled = true;
		}
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.4f;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = SafeAction.Wrap<UITweener>(tweenAlpha, delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		});
	}

	// Token: 0x040013BD RID: 5053
	public AudioEvent _purchaseSoft;

	// Token: 0x040013BE RID: 5054
	public AudioEvent _purchaseHard;

	// Token: 0x040013BF RID: 5055
	public AudioEvent _purchaseCar;

	// Token: 0x040013C0 RID: 5056
	public bool _colorPILabel;

	// Token: 0x040013C1 RID: 5057
	public UIFontBase _smallerFont;

	// Token: 0x040013C2 RID: 5058
	private MyCarsCarItem.MyCarInfo _carInfo;

	// Token: 0x040013C3 RID: 5059
	private float _progressBarMaxLength;

	// Token: 0x040013C4 RID: 5060
	private GameObject _lockPanel;

	// Token: 0x040013C5 RID: 5061
	private AudioEmitter _audioEmitter;

	// Token: 0x040013C6 RID: 5062
	private GameObject _banner;

	// Token: 0x040013C7 RID: 5063
	private string _bannerTimerText;

	// Token: 0x040013C8 RID: 5064
	private UILabel _bannerTimerLabel;

	// Token: 0x040013C9 RID: 5065
	private GameObject _eliteIcon;

	// Token: 0x040013CA RID: 5066
	private UILabel softXPReward;

	// Token: 0x040013CB RID: 5067
	private UILabel hardXPReward;

	// Token: 0x040013CC RID: 5068
	private bool _doGlowAfterTextAnimationsComplete = true;

	// Token: 0x040013CD RID: 5069
	private List<string> texturesLoaded = new List<string>();
}
