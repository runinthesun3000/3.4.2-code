using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200038F RID: 911
public class VisualUpgradeUI : MonoBehaviour
{
	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x06001848 RID: 6216 RVA: 0x0001043F File Offset: 0x0000E63F
	// (set) Token: 0x06001847 RID: 6215 RVA: 0x000A3B9C File Offset: 0x000A1D9C
	private bool TransactionInProgress
	{
		get
		{
			return this._transactionInProgress;
		}
		set
		{
			if (value == this._transactionInProgress)
			{
				return;
			}
			this._transactionInProgress = value;
			if (this._transactionInProgress)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
			}
			else
			{
				ScreenManager.Instance.HideBlockingOperationUI();
			}
		}
	}

	// Token: 0x06001849 RID: 6217 RVA: 0x000A3BEC File Offset: 0x000A1DEC
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "contents");
		this._nonCustomizableLabel = Util.GetObjectExactMatch(base.gameObject, "NonCustomizableLabel").GetComponent<UILabel>();
		this._nonCustomizableLabel.text = string.Empty;
		this._grid = Util.FindComponent<UIGrid>(objectExactMatch);
		this._info = Util.GetObjectExactMatch(base.gameObject, "VisualUpgradeItemInfo");
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this._uiCameraController = GameObject.Find("3D_UI_MANAGER(Clone)").GetComponent<UICameraController>();
		this._isElite = Profile.Instance.Recipe.IsEliteCar();
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x000A3CB0 File Offset: 0x000A1EB0
	private void Start()
	{
		this.InitializePlayerCar();
		this._record = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		this._rimPaintBarGameObj = Util.GetObjectExactMatch(base.gameObject, "RimPaintBar");
		NGUITools.SetActive(this._rimPaintBarGameObj, false);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Name_lbl");
		this._labelVUName = Util.FindComponent<UILabel>(gameObject);
		gameObject = Util.GetObjectExactMatch(base.gameObject, "CashAward_lbl");
		this._labelVUCashAward = Util.FindComponent<UILabel>(gameObject);
		this._hardCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "HardCur_btn");
		this._softCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "SoftCur_btn");
		this._gachaUpgradeBtn = Util.GetObjectExactMatch(base.gameObject, "GachaCur_btn");
		this._installBtn = Util.GetObjectExactMatch(base.gameObject, "Install_btn");
		this._removeBtn = Util.GetObjectExactMatch(base.gameObject, "Remove_btn");
		this._rightAnchor = Util.GetObjectExactMatch(base.gameObject, "Right").GetComponent<UIAnchor>();
		this._gachaTexture = Util.GetObjectExactMatch(base.gameObject, "gacha_texture").GetComponent<UITexture>();
		this._gachaLabel = Util.GetObjectExactMatch(base.gameObject, "gacha_label").GetComponent<UILabel>();
		this.ToggleButtons(false, false, false, false);
		this._cameraRotation = Camera.mainCamera.GetComponent<CameraRotation>();
		this._uiCamera = GameObject.Find("Camera").camera;
		this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
		this._carCurrentRecipe.savingUpgrades();
		NGUITools.SetActive(this._info, false);
		this.DisplayMainVisualUpgradeList();
		if (this._gachaTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture("ui_gacha/Gacha_Icons_Visual", this, new global::EB.Action<Texture2D>(this.OnGachaTexture));
		}
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x000A3E98 File Offset: 0x000A2098
	private void StopTextAnimations()
	{
		this._doGlowAfterTextAnimationsComplete = false;
		foreach (AnimateText.TextAnimation textAnimation in this._textAnimations)
		{
			textAnimation.End();
		}
		this._doGlowAfterTextAnimationsComplete = true;
		this._textAnimations.Clear();
	}

	// Token: 0x0600184C RID: 6220 RVA: 0x00010447 File Offset: 0x0000E647
	private void OnGachaTexture(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaTexture.mainTexture = texture;
		}
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x00010461 File Offset: 0x0000E661
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_gacha/Gacha_Icons_Visual");
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x000A3F0C File Offset: 0x000A210C
	private void ToggleButtons(bool softCur, bool hardCur, bool installVU, bool removeVU)
	{
		int num = Convert.ToInt32(this._softCurrencyLbl.text);
		int num2 = Convert.ToInt32(this._hardCurrencyLbl.text);
		int numFreeVisualUpgrades = Setup.Instance.InventoryListener.NumFreeVisualUpgrades;
		if (numFreeVisualUpgrades > 0 && (softCur || hardCur))
		{
			NGUITools.SetActive(this._gachaUpgradeBtn, true);
			NGUITools.SetActive(this._softCurrencyBtn, false);
			NGUITools.SetActive(this._hardCurrencyBtn, false);
			if (this._gachaLabel != null)
			{
				this._gachaLabel.text = Localizer.Format("ID_VISUAL_UPGRADE_GACHA_COUNT", new object[] { numFreeVisualUpgrades });
			}
		}
		else
		{
			NGUITools.SetActive(this._gachaUpgradeBtn, false);
			NGUITools.SetActive(this._softCurrencyBtn, num >= 0 && softCur);
			NGUITools.SetActive(this._hardCurrencyBtn, num2 >= 0 && hardCur);
		}
		NGUITools.SetActive(this._installBtn, installVU);
		NGUITools.SetActive(this._removeBtn, removeVU);
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x000A4010 File Offset: 0x000A2210
	private void DisplayMainVisualUpgradeList()
	{
		this.InitializeVisualUpgradeScrollList(this._scrollListItem);
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = null;
		for (int i = 0; i < length; i++)
		{
			if (i != 8)
			{
				if (i != 6)
				{
					scrollListItemVisualUpgrade = this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeListClicked", Localizer.GetString("ID_VISUAL_UPGRADE_" + ((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString()), "vu_icon_" + ((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString().ToLower(), (CarDB.VISUAL_UPGRADE_CATEGORY)i, 2f);
					scrollListItemVisualUpgrade.ShowTextureOnClick = true;
				}
			}
		}
		this._cameraRotation._touchYCutoff = this._uiCamera.GetScreenHeight() / 2f + this._uiCamera.WorldToScreenPoint(this._scrollBar.transform.position).y - scrollListItemVisualUpgrade.GetSize().y * 0.5f;
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x000A4128 File Offset: 0x000A2328
	private void OnVisualUpgradeListClicked(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		this._uiCameraController.MoveCameraToVisualUpgradeLocator(visualUpgradeCategory);
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("RotateCarToVisualUpgradeAngle", visualUpgradeCategory);
		}
		this._inMainMenu = false;
		List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList = CarDB.GetVisualUpgradeMetaDataList(visualUpgradeCategory);
		visualUpgradeMetaDataList.Sort(new Comparison<CarDB.VisualUpgradeMetaData>(this.CompareVUItems));
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = null;
		if (visualUpgradeCategory != CarDB.VISUAL_UPGRADE_CATEGORY.RIM)
		{
			if (visualUpgradeCategory != CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL)
			{
				this.InitializeVisualUpgradeScrollList(this._scrollListItem);
				this.AddDeleteVisualUpgradeButtonIfNeeded(visualUpgradeCategory);
				for (int i = 0; i < visualUpgradeMetaDataList.Count; i++)
				{
					if (this.MatchDeviceType((CarDB.VISUAL_UPGRADE_DEVICE_TYPE)visualUpgradeMetaDataList[i].visualUpgradeDeviceType))
					{
						if (visualUpgradeMetaDataList[i].visualUpgradeOEM)
						{
							if (this.IsStockPart(visualUpgradeMetaDataList[i]))
							{
								this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[i], true, 2f));
							}
						}
						else
						{
							bool flag = true;
							if (!this.IsStockPart(visualUpgradeMetaDataList[i]))
							{
								flag = Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[i]);
							}
							if ((flag || !visualUpgradeMetaDataList[i].visualUpgradeHidden || DebugMenu.debugUnlock) && (!this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory) || flag) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[i].Hash) && !this._isElite)
							{
								this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[i], flag, 2f));
							}
						}
						if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.BODY && this._visualUpgradeItems.Count > 0)
						{
							this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].MoveTextureUpOnSelection = true;
						}
						if (this._visualUpgradeItems.Count > 0)
						{
							this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowTextureOnClick = true;
							this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowShadow = visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.BODY;
							if (this.IsInstalledPart(visualUpgradeMetaDataList[i]) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[i].Hash))
							{
								scrollListItemVisualUpgrade = this._visualUpgradeItems[this._visualUpgradeItems.Count - 1];
							}
						}
					}
				}
			}
		}
		else
		{
			this.InitializeVisualUpgradeScrollList(this._scrollListItem);
			this.ToggleRimPaintBar(false, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
			for (int j = 0; j < visualUpgradeMetaDataList.Count; j++)
			{
				if (this.MatchDeviceType((CarDB.VISUAL_UPGRADE_DEVICE_TYPE)visualUpgradeMetaDataList[j].visualUpgradeDeviceType))
				{
					bool flag2 = true;
					if (!this.IsStockPart(visualUpgradeMetaDataList[j]))
					{
						flag2 = Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[j]);
					}
					if (visualUpgradeMetaDataList[j].visualUpgradeOEM)
					{
						if (this.IsStockPart(visualUpgradeMetaDataList[j]))
						{
							this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[j], true, 2f));
						}
					}
					else if ((flag2 || !visualUpgradeMetaDataList[j].visualUpgradeHidden || DebugMenu.debugUnlock) && !this._isElite && !this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory) && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[j].Hash))
					{
						this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaDataList[j], Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetaDataList[j]), 2f));
					}
					if (this.IsInstalledPart(visualUpgradeMetaDataList[j]) && this._visualUpgradeItems.Count > 0 && !this._carMetaData.nonCustomizableVUpgradeHashList.Contains(visualUpgradeMetaDataList[j].Hash))
					{
						scrollListItemVisualUpgrade = this._visualUpgradeItems[this._visualUpgradeItems.Count - 1];
					}
				}
			}
			this._setInitialRimMat = true;
			if (scrollListItemVisualUpgrade != null && this.IsStockPart(scrollListItemVisualUpgrade.VisualUpgradeMetadata) && this.IsInstalledPart(scrollListItemVisualUpgrade.VisualUpgradeMetadata) && this.IsCustomizable(scrollListItemVisualUpgrade.VisualUpgradeMetadata))
			{
				this.ToggleRimPaintBar(false, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
			}
			else
			{
				this.ToggleRimPaintBar(true, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
			}
		}
		if (scrollListItemVisualUpgrade != null)
		{
			scrollListItemVisualUpgrade.OnScrollItemClicked();
		}
		if (this._carMetaData.nonCustomizableVUpgradeList.Contains(visualUpgradeCategory))
		{
			NGUITools.SetActive(this._scrollBar.gameObject, false);
			this.ToggleRimPaintBar(false, null);
			this._nonCustomizableLabel.text = "ID_VISUAL_UPGRADE_NON_CUSTOMIZABLE_" + visualUpgradeCategory.ToString();
		}
		else if (Profile.Instance.Recipe.IsEliteCar())
		{
			NGUITools.SetActive(this._scrollBar.gameObject, false);
			this.ToggleRimPaintBar(false, null);
			this._nonCustomizableLabel.text = "ID_VISUAL_UPGRADE_NON_CUSTOMIZABLE_" + visualUpgradeCategory.ToString();
		}
		else
		{
			NGUITools.SetActive(this._scrollBar.gameObject, true);
			this._nonCustomizableLabel.text = string.Empty;
		}
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x000A4730 File Offset: 0x000A2930
	private bool MatchDeviceType(CarDB.VISUAL_UPGRADE_DEVICE_TYPE visualUpgradeDeviceType)
	{
		switch (visualUpgradeDeviceType)
		{
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.ALL:
			return true;
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.SAMSUNG:
			return SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper());
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.ANDROID:
			return true;
		case CarDB.VISUAL_UPGRADE_DEVICE_TYPE.APPLE:
			return false;
		default:
			return true;
		}
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x000A4780 File Offset: 0x000A2980
	private void AddDeleteVisualUpgradeButtonIfNeeded(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = new CarDB.VisualUpgradeMetaData();
		visualUpgradeMetaData.visualUpgradeCategory = (int)visualUpgradeCategory;
		visualUpgradeMetaData.visualUpgradeUIIconName = "Vinyl_Nothing";
		visualUpgradeMetaData.visualUpgradePrefabPath = string.Empty;
		switch (visualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY:
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD:
		case CarDB.VISUAL_UPGRADE_CATEGORY.VINYL:
		case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
		case CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER:
			this._visualUpgradeItems.Add(this._scrollBar.AddItemToPanel(base.gameObject, "OnVisualUpgradeClicked", string.Empty, visualUpgradeMetaData, false, 2f));
			this._visualUpgradeItems[this._visualUpgradeItems.Count - 1].ShowTextureOnClick = true;
			break;
		}
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x000A4824 File Offset: 0x000A2A24
	private void OnVisualUpgradeClicked(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		if (this._isElite)
		{
			return;
		}
		string text = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
		if (visualUpgradeMetadata.visualUpgradePrefabPath.Equals(string.Empty))
		{
			NGUITools.SetActive(this._info, false);
			this._labelVUName.text = string.Empty;
			this._labelVUCashAward.text = string.Format("{0}", 0);
			this._carCurrentRecipe.RemoveVisualUpgrade(visualUpgradeMetadata.VisualUpgradeCategory);
			this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
			this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
			this.ToggleButtons(false, false, false, true);
			return;
		}
		if (visualUpgradeMetadata.visualUpgradeCategory == 7 || visualUpgradeMetadata.visualUpgradeCategory == 8)
		{
			this.OnRimOrRimMaterialSelected(visualUpgradeMetadata);
			this._softCurrencyBtn.transform.localPosition = this._softButtonPositionRim;
			this._hardCurrencyBtn.transform.localPosition = this._hardButtonPositionRim;
			this._installBtn.transform.localPosition = this._installButtonPositionRim;
			this._removeBtn.transform.localPosition = this._installButtonPositionRim;
		}
		else
		{
			NGUITools.SetActive(this._info, true);
			this.StopTextAnimations();
			this._labelVUName.text = Localizer.GetString(visualUpgradeMetadata.visualUpgradeUIName);
			int num = Mathf.RoundToInt(Tuning.Instance.CashBonusCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrencyStyleBonus);
			this._labelVUCashAward.text = Localizer.Format("ID_UI_VIS_UPGRADE_AWARDTEXT", new object[] { num.ToString() });
			NGUITools.SetActive(this._softCurrencyBtn, visualUpgradeMetadata.visualUpgradeSoftCurrency >= 0f);
			NGUITools.SetActive(this._hardCurrencyBtn, visualUpgradeMetadata.visualUpgradeHardCurrency >= 0f);
			this._softCurrencyBtn.transform.localPosition = this._softButtonPositionDefault;
			this._hardCurrencyBtn.transform.localPosition = (this._softCurrencyBtn.activeSelf ? this._hardButtonPositionDefault : this._hardButtonPositionDefaultNoSoft);
			this._installBtn.transform.localPosition = this._installButtonPositionDefault;
			this._removeBtn.transform.localPosition = this._installButtonPositionDefault;
			if (visualUpgradeMetadata.visualUpgradeCategory == 0)
			{
				this._softCurrencyBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._hardCurrencyBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._installBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
				this._removeBtn.transform.localPosition += new Vector3(0f, 0.08f, 0f);
			}
			bool flag = visualUpgradeMetadata.visualUpgradeSoftCurrencySale > 0f;
			float num2 = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : (visualUpgradeMetadata.visualUpgradeSoftCurrency * Tuning.Instance.PremiumAccountDiscount));
			int num3 = ((!flag) ? ((int)visualUpgradeMetadata.visualUpgradeSoftCurrency) : ((int)visualUpgradeMetadata.visualUpgradeSoftCurrencySale));
			num3 -= (int)num2;
			this._softCurrencyLbl.text = string.Format("{0:0}", Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * (float)num3);
			int num4 = Mathf.RoundToInt(Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrency);
			float num5 = (float)Economy.CalculateXPForSoftSpent(num4, false);
			this._softXPRewardLbl.text = text + " +" + num5.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumSoftXp = (float)Economy.CalculateXPForSoftSpent(num4, true);
				global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumSoftXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, num5, premiumSoftXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null));
			}
			if ((float)num3 != visualUpgradeMetadata.visualUpgradeSoftCurrency)
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelSoftCostSale", Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrency);
			}
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, (float)num3 != visualUpgradeMetadata.visualUpgradeSoftCurrency);
			}
			bool flag2 = false;
			if (!flag)
			{
				UIUtils.SetLabelContents(objectExactMatch, "LabelSale", string.Empty);
				flag2 = true;
			}
			GameObject gameObject = Util.GetObjectExactMatch(objectExactMatch, "VipIcon");
			if (gameObject != null)
			{
				gameObject.SetActive(flag2);
			}
			bool flag3 = visualUpgradeMetadata.visualUpgradeHardCurrencySale > 0f;
			float num6 = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : (visualUpgradeMetadata.visualUpgradeHardCurrency * Tuning.Instance.PremiumAccountDiscount));
			int num7 = ((!flag3) ? ((int)visualUpgradeMetadata.visualUpgradeHardCurrency) : ((int)visualUpgradeMetadata.visualUpgradeHardCurrencySale));
			num7 -= (int)num6;
			this._hardCurrencyLbl.text = string.Format("{0:0}", Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * (float)num7);
			if ((float)num7 != visualUpgradeMetadata.visualUpgradeHardCurrency)
			{
				UIUtils.SetLabelContents(base.gameObject, "LabelHardCostSale", visualUpgradeMetadata.visualUpgradeHardCurrency);
			}
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
			if (objectExactMatch2 != null)
			{
				NGUITools.SetActive(objectExactMatch2, (float)num7 != visualUpgradeMetadata.visualUpgradeHardCurrency);
			}
			flag2 = false;
			if (!flag3)
			{
				UIUtils.SetLabelContents(objectExactMatch2, "LabelSale", string.Empty);
				flag2 = true;
			}
			gameObject = Util.GetObjectExactMatch(objectExactMatch2, "VipIcon");
			if (gameObject != null)
			{
				gameObject.SetActive(flag2);
			}
			this._hardXPRewardLbl.text = string.Empty;
			float num8 = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, false);
			this._hardXPRewardLbl.text = text + " +" + num8.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float premiumHardXp = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
				global::EB.Action<UILabel> action2 = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumHardXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, num8, premiumHardXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action2, null));
			}
			this._carCurrentRecipe.SetVisualUpgrade(visualUpgradeMetadata);
			this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
			this._curVUMetaData = visualUpgradeMetadata;
			this._curRimPaintVUMetaData = null;
			if (this.IsEquipped(visualUpgradeMetadata))
			{
				this.ToggleButtons(false, false, false, false);
			}
			else if (Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetadata) || this.IsStockPart(visualUpgradeMetadata))
			{
				this.ToggleButtons(false, false, true, false);
			}
			else
			{
				this.ToggleButtons(true, true, false, false);
			}
		}
		this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x000A4FD8 File Offset: 0x000A31D8
	private void OnRimOrRimMaterialSelected(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		string text = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
		if (visualUpgradeMetadata.visualUpgradeCategory == 7)
		{
			this.StopTextAnimations();
			this._curVUMetaData = visualUpgradeMetadata;
			if (this.IsStockPart(visualUpgradeMetadata))
			{
				this.ToggleRimPaintBar(false, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this._curRimPaintVUMetaData = this.GetStockVisualUpgardeMetadata(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL);
			}
			else if (!this.IsCustomizable(visualUpgradeMetadata))
			{
				this.ToggleRimPaintBar(false, null);
				this._curRimPaintVUMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeMetadata.visualUpgradeDefaultMaterialHash);
			}
			else
			{
				this.ToggleRimPaintBar(true, CarDB.GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL));
				this._curRimPaintVUMetaData = this._rimPaintPanelItems[0].VisualUpgradeMetadata;
			}
			this._carCurrentRecipe.SetVisualUpgrade(this._curRimPaintVUMetaData);
			this.ToggleOwnedIcons();
			NGUITools.SetActive(this._info, true);
			this._labelVUName.text = Localizer.GetString(visualUpgradeMetadata.visualUpgradeUIName);
			int num = Mathf.RoundToInt(Tuning.Instance.CashBonusCarClassMultiplier[(int)this._carCurrentRecipe.CarClass] * visualUpgradeMetadata.visualUpgradeSoftCurrencyStyleBonus);
			this._labelVUCashAward.text = Localizer.Format("ID_UI_VIS_UPGRADE_AWARDTEXT", new object[] { num.ToString() });
			float num2 = 0f;
			num2 += ((visualUpgradeMetadata.visualUpgradeSoftCurrencySale <= 0f) ? visualUpgradeMetadata.visualUpgradeSoftCurrency : visualUpgradeMetadata.visualUpgradeSoftCurrencySale);
			num2 += ((this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? this._curRimPaintVUMetaData.visualUpgradeSoftCurrency : this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale);
			num2 *= Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			float num3 = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : ((visualUpgradeMetadata.visualUpgradeSoftCurrency + this._curRimPaintVUMetaData.visualUpgradeSoftCurrency) * Tuning.Instance.PremiumAccountDiscount));
			num2 -= num3;
			float num4 = visualUpgradeMetadata.visualUpgradeSoftCurrency + this._curRimPaintVUMetaData.visualUpgradeSoftCurrency;
			num4 *= Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
			if (objectExactMatch != null)
			{
				bool flag = num2 != num4;
				NGUITools.SetActive(objectExactMatch, flag);
				if (flag)
				{
					UIUtils.SetLabelContents(objectExactMatch, "LabelSoftCostSale", string.Format("{0:0}", num4));
				}
				if (visualUpgradeMetadata.visualUpgradeSoftCurrencySale == 0f && this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale == 0f)
				{
					UIUtils.SetLabelContents(objectExactMatch, "LabelSale", string.Empty);
				}
			}
			float num5 = 0f;
			num5 += ((visualUpgradeMetadata.visualUpgradeHardCurrencySale <= 0f) ? visualUpgradeMetadata.visualUpgradeHardCurrency : visualUpgradeMetadata.visualUpgradeHardCurrencySale);
			num5 += ((this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? this._curRimPaintVUMetaData.visualUpgradeHardCurrency : this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale);
			num5 *= Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			float num6 = ((!PremiumAccountManager.Instance.IsMember()) ? 0f : ((visualUpgradeMetadata.visualUpgradeHardCurrency + this._curRimPaintVUMetaData.visualUpgradeHardCurrency) * Tuning.Instance.PremiumAccountDiscount));
			num5 -= num6;
			float num7 = visualUpgradeMetadata.visualUpgradeHardCurrency + this._curRimPaintVUMetaData.visualUpgradeHardCurrency;
			num7 *= Tuning.Instance.HardCurrencyCarClassMultiplier[(int)this._carCurrentRecipe.CarClass];
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
			if (objectExactMatch2 != null)
			{
				bool flag2 = num5 != num7;
				NGUITools.SetActive(objectExactMatch2, flag2);
				if (flag2)
				{
					UIUtils.SetLabelContents(objectExactMatch2, "LabelHardCostSale", string.Format("{0:0}", num7));
				}
				if (visualUpgradeMetadata.visualUpgradeHardCurrencySale == 0f && this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale == 0f)
				{
					UIUtils.SetLabelContents(objectExactMatch2, "LabelSale", string.Empty);
				}
			}
			NGUITools.SetActive(this._softCurrencyBtn, num2 >= 0f);
			NGUITools.SetActive(this._hardCurrencyBtn, num5 >= 0f);
			this._softCurrencyLbl.text = string.Format("{0:0}", num2);
			if (num2 >= 0f)
			{
				float num8 = (float)Economy.CalculateXPForSoftSpent((int)num4, true);
				this._softXPRewardLbl.text = text + " +" + num8.ToString();
				if (PremiumAccountManager.Instance.IsMember())
				{
					float num9 = 1f + Tuning.Instance.PremiumAccountXpBonus;
					float premiumSoftXp = Mathf.Round(num9 * num8);
					global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (!this._doGlowAfterTextAnimationsComplete)
						{
							return;
						}
						this.GlowText(l, premiumSoftXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, num8, premiumSoftXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null));
				}
			}
			int num10 = Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
			this._hardCurrencyLbl.text = string.Format("{0:0}", num5);
			this._hardXPRewardLbl.text = string.Empty;
			UILabel hardXPRewardLbl = this._hardXPRewardLbl;
			hardXPRewardLbl.text = hardXPRewardLbl.text + " +" + string.Format("{0:0}", num10);
			float num11 = (float)Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, visualUpgradeMetadata, true);
			this._hardXPRewardLbl.text = text + " +" + num11.ToString();
			if (PremiumAccountManager.Instance.IsMember())
			{
				float num12 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				float premiumHardXp = Mathf.Round(num12 * num11);
				global::EB.Action<UILabel> action2 = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
				{
					if (!this._doGlowAfterTextAnimationsComplete)
					{
						return;
					}
					this.GlowText(l, premiumHardXp.ToString(), true);
				});
				this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, num11, premiumHardXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action2, null));
			}
			this._carCurrentRecipe.SetVisualUpgrade(visualUpgradeMetadata);
			this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
			if (this._setInitialRimMat)
			{
				this._setInitialRimMat = false;
				for (int i = 0; i < this._rimPaintPanelItems.Count; i++)
				{
					CarDB.VisualUpgradeMetaData visualUpgradeMetadata2 = this._rimPaintPanelItems[i].VisualUpgradeMetadata;
					if (this.IsEquipped(this._curVUMetaData) && this.IsEquipped(visualUpgradeMetadata2))
					{
						this._rimPaintPanelItems[i].SelectItemWithNoCallback();
						this._curRimPaintVUMetaData = visualUpgradeMetadata2;
						this._carCurrentRecipe.SetVisualUpgrade(visualUpgradeMetadata2);
						this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
					}
				}
			}
			else
			{
				this._rimPaintPanelItems[0].SelectItemWithNoCallback();
			}
		}
		else if (visualUpgradeMetadata.visualUpgradeCategory == 8)
		{
			this._curRimPaintVUMetaData = visualUpgradeMetadata;
			this._carCurrentRecipe.SetVisualUpgrade(this._curRimPaintVUMetaData);
			this._carCreator.BuildVisualUpgrade(this._carCurrentRecipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
		}
		if (this.IsEquipped(this._curVUMetaData) && this.IsEquipped(this._curRimPaintVUMetaData))
		{
			this.ToggleButtons(false, false, false, false);
		}
		else if (Profile.RimOwned(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData) || this.IsStockPart(visualUpgradeMetadata))
		{
			this.ToggleButtons(false, false, true, false);
		}
		else
		{
			this.ToggleButtons(true, true, false, false);
		}
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x000A57C4 File Offset: 0x000A39C4
	private void ToggleOwnedIcons()
	{
		for (int i = 0; i < this._visualUpgradeItems.Count; i++)
		{
			if (this._visualUpgradeItems[i].VisualUpgradeMetadata.VisualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM)
			{
				for (int j = 0; j < this._rimPaintPanelItems.Count; j++)
				{
					if (this.RimOwned(this._visualUpgradeItems[i].VisualUpgradeMetadata, this._rimPaintPanelItems[j].VisualUpgradeMetadata))
					{
						this.ToggleOwnedIcon(this._visualUpgradeItems[i].VisualUpgradeMetadata, true);
						break;
					}
				}
			}
			else
			{
				this._visualUpgradeItems[i].ToggleOwned(this.ItemOwned(this._visualUpgradeItems[i].VisualUpgradeMetadata));
			}
		}
		if (this._curVUMetaData.VisualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM)
		{
			for (int k = 0; k < this._rimPaintPanelItems.Count; k++)
			{
				bool flag = this.RimOwned(this._curVUMetaData, this._rimPaintPanelItems[k].VisualUpgradeMetadata);
				this._rimPaintPanelItems[k].ToggleOwned(flag);
			}
		}
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x000A58FC File Offset: 0x000A3AFC
	private void ToggleOwnedIcon(CarDB.VisualUpgradeMetaData visualUpgradeMetadata, bool visible)
	{
		for (int i = 0; i < this._visualUpgradeItems.Count; i++)
		{
			if (this._visualUpgradeItems[i].VisualUpgradeMetadata == visualUpgradeMetadata)
			{
				this._visualUpgradeItems[i].ToggleOwned(visible);
				return;
			}
		}
		for (int j = 0; j < this._rimPaintPanelItems.Count; j++)
		{
			if (this._rimPaintPanelItems[j].VisualUpgradeMetadata == visualUpgradeMetadata)
			{
				this._rimPaintPanelItems[j].ToggleOwned(visible);
				return;
			}
		}
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x00010472 File Offset: 0x0000E672
	private bool ItemOwned(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return Profile.ItemOwned(Profile.Instance.Recipe.Name, visualUpgradeMetadata);
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x00010489 File Offset: 0x0000E689
	private bool RimOwned(CarDB.VisualUpgradeMetaData rimVUMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetadata)
	{
		return Profile.RimOwned(Profile.Instance.Recipe.Name, rimVUMetadata, rimPaintVUMetadata);
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x00051E04 File Offset: 0x00050004
	private void DoTakeScreenShot(string fileName)
	{
		Camera camera = GameObject.Find("UICarScreenShotCam").camera;
		if (!global::TextureUtils.SavePictureToFile(camera, 300, 152, fileName, null))
		{
			global::EB.Debug.LogWarning("Screenshot failed!", new object[0]);
		}
	}

	// Token: 0x0600185A RID: 6234 RVA: 0x000A5998 File Offset: 0x000A3B98
	private void InitializeVisualUpgradeScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(this._ScrollListPanel) as GameObject;
		this._scrollBar = gameObject.GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.BottomLeft;
		if (!this._inMainMenu || this._startAnimating)
		{
			uianchor.relativeOffset = new Vector2(0.099f, -0.25f);
		}
		else
		{
			uianchor.relativeOffset = new Vector2(0.099f, -0.41f);
			this._draggablePanelBg.transform.localPosition = new Vector3(0f, -435f, 0f);
		}
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x0600185B RID: 6235 RVA: 0x000A5B04 File Offset: 0x000A3D04
	private IEnumerator AnimateIn()
	{
		if (!this._inMainMenu || this._startAnimating)
		{
			yield return new WaitForSeconds(0.3f);
		}
		else
		{
			this._startAnimating = true;
		}
		yield return null;
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		AnimatePosition.Do(this._draggablePanelBg, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._draggablePanelBg.transform.localPosition.x, -307f, this._draggablePanelBg.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._scrollBar.transform.localPosition.x, -575f, this._scrollBar.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		anchor.relativeOffset = new Vector2(0.099f, -0.25f);
		anchor.enabled = true;
		yield break;
	}

	// Token: 0x0600185C RID: 6236 RVA: 0x000A5B20 File Offset: 0x000A3D20
	private IEnumerator AnimateOut()
	{
		yield return new WaitForEndOfFrame();
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		AnimatePosition.Do(this._draggablePanelBg, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._draggablePanelBg.transform.localPosition.x, -435f, this._draggablePanelBg.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(this._scrollBar.transform.localPosition.x, -699f, this._scrollBar.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		yield break;
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x000A5B3C File Offset: 0x000A3D3C
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
			this._vuBodyPaintIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.BODY, ref this._vuBodyPaintIndex);
		}
		else if (Input.GetKeyDown(KeyCode.B))
		{
			this._vuDecalBodyIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY, ref this._vuDecalBodyIndex);
		}
		else if (Input.GetKeyDown(KeyCode.H))
		{
			this._vuDecalHoodIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD, ref this._vuDecalHoodIndex);
		}
		else if (Input.GetKeyDown(KeyCode.V))
		{
			this._vuVinylIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.VINYL, ref this._vuVinylIndex);
		}
		else if (Input.GetKeyDown(KeyCode.S))
		{
			this._vuSpoilerIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL, ref this._vuSpoilerIndex);
		}
		else if (Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.G))
		{
			this._vuUnderglowIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW, ref this._vuUnderglowIndex);
		}
		else if (Input.GetKeyDown(KeyCode.W))
		{
			this._vuWheelIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.RIM, ref this._vuWheelIndex);
		}
		else if (Input.GetKeyDown(KeyCode.R))
		{
			this._vuRimPaintIndex++;
			this.DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL, ref this._vuRimPaintIndex);
		}
	}

	// Token: 0x0600185E RID: 6238 RVA: 0x000A5CB0 File Offset: 0x000A3EB0
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = this._scrollBar.contents.gameObject;
		UIPanel panel = this._scrollBar.contents;
		while (panel == null)
		{
			panel = contents.GetComponent<UIPanel>();
			yield return null;
		}
		GameObject[] ListItems = Util.GetObjects(contents, "ScrollListItem");
		panel.clipping = UIDrawCall.Clipping.HardClip;
		int MovementCorrection = ListItems.Length - 5;
		panel.clipRange = new Vector4(441.68f, -58.9f, 201.5f * (float)(ListItems.Length + MovementCorrection), 400f);
		yield break;
	}

	// Token: 0x0600185F RID: 6239 RVA: 0x000A5CCC File Offset: 0x000A3ECC
	private void InitializePlayerCar()
	{
		this._playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		this._playerCar = this._playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
		this._carModelAttributes = this._playerCar.GetComponent<CarModelAttributes>();
		this._carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x000A5D3C File Offset: 0x000A3F3C
	private void DebugVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY vuCategory, ref int upgradeIndex)
	{
		List<CarDB.VisualUpgradeMetaData> visualUpgradeMetaDataList = CarDB.GetVisualUpgradeMetaDataList(vuCategory);
		float num = (float)upgradeIndex;
		upgradeIndex %= visualUpgradeMetaDataList.Count;
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		if (num == (float)visualUpgradeMetaDataList.Count)
		{
			upgradeIndex = -1;
			recipe.RemoveVisualUpgrade(vuCategory);
		}
		else
		{
			recipe.SetVisualUpgrade(visualUpgradeMetaDataList[upgradeIndex]);
		}
		this._carCreator.BuildVisualUpgrade(recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
		string text = string.Concat(new string[]
		{
			"CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		base.StartCoroutine(this.TakeScreenShot(text));
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x000A5E24 File Offset: 0x000A4024
	private IEnumerator TakeScreenShot(string fileName)
	{
		yield return new WaitForFixedUpdate();
		this.DoTakeScreenShot(fileName);
		yield break;
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x000A5E50 File Offset: 0x000A4050
	private void OnBackClicked()
	{
		if (!this.TransactionInProgress)
		{
			this.DebugPrintVisualUpgradeList(this._carCurrentRecipe);
			string text = this.tempvisual;
			this.DebugPrintVisualUpgradeList(Profile.Instance.Recipe);
			string text2 = this.tempvisual;
			if (text != text2 && (this._softCurrencyBtn.activeSelf || this._hardCurrencyBtn.activeSelf))
			{
				ScreenManager.Instance.OpenPopup("VisualPurchaseConfirmUI", true);
			}
			else
			{
				this.CloseScreen();
			}
		}
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x000A5EDC File Offset: 0x000A40DC
	public void CloseScreen()
	{
		this._nonCustomizableLabel.text = string.Empty;
		this.ResetUnpurchasedVisualUpgradeChanges();
		this.ToggleButtons(false, false, false, false);
		if (this._rimPaintBarGameObj.activeSelf)
		{
			this.ToggleRimPaintBar(false, null);
		}
		this._visualUpgradeItems.Clear();
		NGUITools.SetActive(this._info, false);
		if (this._inMainMenu)
		{
			this._cameraRotation._touchYCutoff = 0f;
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
		else
		{
			this._inMainMenu = true;
			this.DisplayMainVisualUpgradeList();
			UICameraController.Instance.SendMessage("MoveCameraToVisualUpgradeLocator", CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW);
		}
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x000A5F94 File Offset: 0x000A4194
	private void ResetUnpurchasedVisualUpgradeChanges()
	{
		this._carCreator.BuildVisualUpgrade(Profile.Instance.Recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
		this._carCurrentRecipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
		this._carCurrentRecipe.savingUpgrades();
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x000A5FE4 File Offset: 0x000A41E4
	private void DebugPrintVisualUpgradeList(CarDB.Recipe playerRecipe)
	{
		string text = string.Empty;
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			text = text + playerRecipe.GetVisualUpgradeHash((CarDB.VISUAL_UPGRADE_CATEGORY)i).ToString() + "&";
		}
		text = text.TrimEnd(new char[] { '&' });
		global::UnityEngine.Debug.Log("Current Visual Upgrade String: " + text);
		this.tempvisual = text;
	}

	// Token: 0x06001866 RID: 6246 RVA: 0x000104A1 File Offset: 0x0000E6A1
	public void OnPurchaseWithSoftCurrency()
	{
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.Purchase(Profile.CURRENCY_TYPE.SOFT);
			}
		});
	}

	// Token: 0x06001867 RID: 6247 RVA: 0x000104C4 File Offset: 0x0000E6C4
	public void OnPurchaseWithHardCurrency()
	{
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.Purchase(Profile.CURRENCY_TYPE.HARD);
			}
		});
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x000104E7 File Offset: 0x0000E6E7
	public void OnPurchaseWithToken()
	{
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this._audioEmitter.Play(this._purchaseHard);
				Hub.Instance.InventoryManager.UseItem("vu", 1);
				this.DoPurchase(0, 0, 1, 0);
			}
		});
	}

	// Token: 0x06001869 RID: 6249 RVA: 0x000A6064 File Offset: 0x000A4264
	private void Purchase(Profile.CURRENCY_TYPE currencyType)
	{
		if (Profile.ItemOwned(Profile.Instance.Recipe.Name, this._curVUMetaData))
		{
			return;
		}
		if (this._curRimPaintVUMetaData != null && Profile.RimOwned(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData))
		{
			return;
		}
		int actualCurrencyAmount = 0;
		int num;
		if (currencyType == Profile.CURRENCY_TYPE.HARD)
		{
			num = (int)this._curVUMetaData.visualUpgradeHardCurrency;
			actualCurrencyAmount = ((this._curVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? ((int)this._curVUMetaData.visualUpgradeHardCurrency) : ((int)this._curVUMetaData.visualUpgradeHardCurrencySale));
		}
		else
		{
			num = (int)this._curVUMetaData.visualUpgradeSoftCurrency;
			actualCurrencyAmount = ((this._curVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? ((int)this._curVUMetaData.visualUpgradeSoftCurrency) : ((int)this._curVUMetaData.visualUpgradeSoftCurrencySale));
		}
		if (this._curRimPaintVUMetaData != null)
		{
			if (currencyType == Profile.CURRENCY_TYPE.HARD)
			{
				num += (int)this._curRimPaintVUMetaData.visualUpgradeHardCurrency;
				actualCurrencyAmount += ((this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale <= 0f) ? ((int)this._curRimPaintVUMetaData.visualUpgradeHardCurrency) : ((int)this._curRimPaintVUMetaData.visualUpgradeHardCurrencySale));
			}
			else
			{
				num += (int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrency;
				actualCurrencyAmount += ((this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale <= 0f) ? ((int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrency) : ((int)this._curRimPaintVUMetaData.visualUpgradeSoftCurrencySale));
			}
		}
		if (PremiumAccountManager.Instance.IsMember())
		{
			float num2 = Mathf.Max(0.05f, 1f - Tuning.Instance.PremiumAccountDiscount);
			global::UnityEngine.Debug.LogWarning("discount is " + num2);
			actualCurrencyAmount = Mathf.RoundToInt((float)actualCurrencyAmount * num2);
		}
		num *= (int)((currencyType != Profile.CURRENCY_TYPE.HARD) ? Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass] : Tuning.Instance.HardCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass]);
		actualCurrencyAmount *= (int)((currencyType != Profile.CURRENCY_TYPE.HARD) ? Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass] : Tuning.Instance.HardCurrencyCarClassMultiplier[(int)Profile.Instance.Recipe.CarClass]);
		if (currencyType == Profile.CURRENCY_TYPE.HARD)
		{
			this.TransactionInProgress = true;
			ScreenManager.Instance.EnableQueue = false;
			int xpAward2 = Economy.CalculateXPForVisualUpgradeHardSpent(this._carCurrentRecipe.CarClass, this._curVUMetaData, true);
			if (PremiumAccountManager.Instance.IsMember())
			{
				xpAward2 = Mathf.RoundToInt((float)xpAward2 * Mathf.Max(1f, 1f + Tuning.Instance.PremiumAccountXpBonus));
			}
			global::WalletListener.Instance.Debit(actualCurrencyAmount, this._curVUMetaData.visualUpgradeName, xpAward2, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				this.TransactionInProgress = false;
				ScreenManager.Instance.EnableQueue = true;
				if (result)
				{
					this._audioEmitter.Play(this._purchaseHard);
					this.DoPurchase(0, actualCurrencyAmount, 0, xpAward2);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
			}));
		}
		else
		{
			int xpAward = Economy.CalculateXPForSoftSpent(num, true);
			if (PremiumAccountManager.Instance.IsMember())
			{
				xpAward = Mathf.RoundToInt((float)xpAward * Mathf.Max(1f, 1f + Tuning.Instance.PremiumAccountXpBonus));
			}
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(actualCurrencyAmount, this._curVUMetaData.visualUpgradeName, xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					this._audioEmitter.Play(this._purchaseSoft);
					this.DoPurchase(actualCurrencyAmount, 0, 0, xpAward);
				}
				else
				{
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				}
				ScreenManager.Instance.HideBlockingOperationUI();
			})));
		}
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x000A6478 File Offset: 0x000A4678
	private void DoPurchase(int softPaid, int hardPaid, int tokensPaid, int xpAward)
	{
		if (this._curRimPaintVUMetaData == null)
		{
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData);
		}
		else
		{
			Profile.AddRimToInventory(Profile.Instance.Recipe.Name, this._curVUMetaData, this._curRimPaintVUMetaData);
		}
		AchievementManager.AddPurchasedVisualUpgrade(this._curVUMetaData);
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleOwnedIcon(this._curVUMetaData, true);
		if (this._curRimPaintVUMetaData != null)
		{
			this.ToggleOwnedIcon(this._curRimPaintVUMetaData, true);
		}
		this.ToggleButtons(false, false, false, false);
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		hashtable["part"] = this._curVUMetaData.hashName;
		hashtable["soft"] = softPaid;
		hashtable["hard"] = hardPaid;
		hashtable["gacha"] = tokensPaid;
		hashtable["type"] = this._curVUMetaData.VisualUpgradeCategory;
		hashtable["xp"] = xpAward;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		Telemetry.Event("custom/vu_purchased", 1, hashtable);
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x0001050A File Offset: 0x0000E70A
	private void OnInstallClicked()
	{
		this.UpgradeCarAndStoreNewRecipe();
		this.ToggleButtons(false, false, false, false);
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x000A6610 File Offset: 0x000A4810
	private void UpgradeCarAndStoreNewRecipe()
	{
		if (this._curVUMetaData == null)
		{
			return;
		}
		switch (this._curVUMetaData.visualUpgradeCategory)
		{
		case 0:
			this._audioEmitter.Play(this._equipSprayPaint);
			break;
		case 1:
		case 2:
		case 3:
			this._audioEmitter.Play(this._equipDecal);
			break;
		case 4:
			this._audioEmitter.Play(this._equipUnderglow);
			break;
		case 5:
			this._audioEmitter.Play(this._equipDecal);
			break;
		case 7:
			this._audioEmitter.Play(this._equipRims);
			break;
		}
		FileInfo fileInfo = new FileInfo(string.Concat(new string[]
		{
			Application.persistentDataPath,
			"/CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		}));
		if (fileInfo.Exists)
		{
			fileInfo.Delete();
		}
		Profile.Instance.Recipe = new CarDB.Recipe(this._carCurrentRecipe.ToJson());
		this._carCurrentRecipe.savingUpgrades();
		this._playerCarLocator.transform.localEulerAngles = this.CarRotationForScreenshot;
		string text = string.Concat(new string[]
		{
			"CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			this._record.carId,
			"_",
			this._record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		base.StartCoroutine(this.TakeScreenShot(text));
		if (ScreenManager.Instance.IsPopupOpen("VisualPurchaseConfirmUI"))
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.gameObject, "VisualPurchaseConfirmUI");
			VisualPurchaseConfirmUI visualPurchaseConfirmUI = Util.FindComponent<VisualPurchaseConfirmUI>(objectExactMatch);
			visualPurchaseConfirmUI.ClosePopup();
			this.CloseScreen();
		}
	}

	// Token: 0x0600186D RID: 6253 RVA: 0x0001051C File Offset: 0x0000E71C
	private void ToggleRimPaintBar(bool visible, List<CarDB.VisualUpgradeMetaData> visualUpgradeList)
	{
		this.CreateRimPaintGrid(visualUpgradeList);
		NGUITools.SetActive(this._rimPaintBarGameObj, visible);
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x000A6858 File Offset: 0x000A4A58
	private void CreateRimPaintGrid(List<CarDB.VisualUpgradeMetaData> visualUpgradeList)
	{
		if (this._rimPaintPanelItems.Count > 0)
		{
			return;
		}
		if (visualUpgradeList == null)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < visualUpgradeList.Count; i++)
		{
			if (!visualUpgradeList[i].visualUpgradeOEM)
			{
				GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._visualUpgradeRimPaintItem);
				gameObject.name = "visualUpgradeRimPaintItem";
				VisualUpgradeRimPaintItem visualUpgradeRimPaintItem = Util.FindComponent<VisualUpgradeRimPaintItem>(gameObject);
				this._grid.cellWidth = visualUpgradeRimPaintItem.GetSize().x;
				num += this._grid.cellWidth;
				num2 = this._grid.cellWidth;
				visualUpgradeRimPaintItem.SetParameters(base.gameObject, "OnVisualUpgradeClicked", visualUpgradeList[i]);
				this._rimPaintPanelItems.Add(visualUpgradeRimPaintItem);
			}
		}
		this._grid.repositionNow = true;
		this._grid.gameObject.transform.localPosition = new Vector3(this._grid.gameObject.transform.localPosition.x - num * 0.5f + num2, this._grid.gameObject.transform.localPosition.y, this._grid.gameObject.transform.localPosition.z);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._rimPaintBarGameObj.gameObject, "BG");
		objectExactMatch.gameObject.transform.localScale = new Vector3(num + 100f, objectExactMatch.gameObject.transform.localScale.y, objectExactMatch.gameObject.transform.localScale.z);
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x00010531 File Offset: 0x0000E731
	private bool IsStockPart(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x00010551 File Offset: 0x0000E751
	private bool IsCustomizable(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return visualUpgradeMetadata.visualUpgradeCustomizable;
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x000A6A30 File Offset: 0x000A4C30
	private CarDB.VisualUpgradeMetaData GetStockVisualUpgardeMetadata(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		int visualUpgradeHashFromString = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeCategory);
		return CarDB.GetVisualUpgradeMetaData(visualUpgradeHashFromString);
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x00010559 File Offset: 0x0000E759
	private bool IsInstalledPart(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return this._carCurrentRecipe.GetVisualUpgradeHash(visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x000A6A58 File Offset: 0x000A4C58
	private bool IsEquipped(CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		return recipe.GetVisualUpgradeHash(visualUpgradeMetadata.VisualUpgradeCategory) == visualUpgradeMetadata.Hash;
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x00010574 File Offset: 0x0000E774
	private int CompareVUItems(CarDB.VisualUpgradeMetaData x, CarDB.VisualUpgradeMetaData y)
	{
		if (x.visualUpgradeUIScreenOrder > y.visualUpgradeUIScreenOrder)
		{
			return 1;
		}
		if (x.visualUpgradeUIScreenOrder < y.visualUpgradeUIScreenOrder)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x0001059D File Offset: 0x0000E79D
	private void OnTournamentXPScore(int score)
	{
		base.StartCoroutine(this.AnimateTournamentXp(score));
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x000A6A84 File Offset: 0x000A4C84
	private IEnumerator AnimateTournamentXp(int score)
	{
		NGUITools.SetActive(this._tournamentXp, true);
		UIUtils.SetLabelContents(this._tournamentXp, "Label_TournamentXp", Localizer.Format("ID_UI_TOURNAMENT_XP", new object[] { score }));
		StampAnimation anim = this._tournamentXp.GetComponent<StampAnimation>();
		anim.Begin(1f, false);
		float waitTime = anim._downScaleDuration + anim._bounceDuration + this.tournamentXpHoldTime;
		yield return new WaitForSeconds(waitTime);
		NGUITools.SetActive(this._tournamentXp, false);
		yield break;
	}

	// Token: 0x06001877 RID: 6263 RVA: 0x000A6AB0 File Offset: 0x000A4CB0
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

	// Token: 0x04001A6C RID: 6764
	public GameObject _scrollListItem;

	// Token: 0x04001A6D RID: 6765
	public GameObject _visualUpgradeRimPaintItem;

	// Token: 0x04001A6E RID: 6766
	public GameObject _hardCurrencyBtn;

	// Token: 0x04001A6F RID: 6767
	public GameObject _softCurrencyBtn;

	// Token: 0x04001A70 RID: 6768
	public GameObject _gachaUpgradeBtn;

	// Token: 0x04001A71 RID: 6769
	public GameObject _installBtn;

	// Token: 0x04001A72 RID: 6770
	public GameObject _removeBtn;

	// Token: 0x04001A73 RID: 6771
	public GameObject _draggablePanelBg;

	// Token: 0x04001A74 RID: 6772
	public GameObject _ScrollListPanel;

	// Token: 0x04001A75 RID: 6773
	public UIAnchor _rightAnchor;

	// Token: 0x04001A76 RID: 6774
	private UITexture _gachaTexture;

	// Token: 0x04001A77 RID: 6775
	private UILabel _gachaLabel;

	// Token: 0x04001A78 RID: 6776
	public AudioEvent _equipSprayPaint;

	// Token: 0x04001A79 RID: 6777
	public AudioEvent _equipDecal;

	// Token: 0x04001A7A RID: 6778
	public AudioEvent _equipUnderglow;

	// Token: 0x04001A7B RID: 6779
	public AudioEvent _equipSpoiler;

	// Token: 0x04001A7C RID: 6780
	public AudioEvent _equipRims;

	// Token: 0x04001A7D RID: 6781
	public AudioEvent _purchaseSoft;

	// Token: 0x04001A7E RID: 6782
	public AudioEvent _purchaseHard;

	// Token: 0x04001A7F RID: 6783
	public Vector3 _softButtonPositionDefault;

	// Token: 0x04001A80 RID: 6784
	public Vector3 _hardButtonPositionDefault;

	// Token: 0x04001A81 RID: 6785
	public Vector3 _hardButtonPositionDefaultNoSoft;

	// Token: 0x04001A82 RID: 6786
	public Vector3 _installButtonPositionDefault;

	// Token: 0x04001A83 RID: 6787
	public Vector3 _softButtonPositionRim;

	// Token: 0x04001A84 RID: 6788
	public Vector3 _hardButtonPositionRim;

	// Token: 0x04001A85 RID: 6789
	public Vector3 _installButtonPositionRim;

	// Token: 0x04001A86 RID: 6790
	public float tournamentXpHoldTime = 1f;

	// Token: 0x04001A87 RID: 6791
	private GameObject _info;

	// Token: 0x04001A88 RID: 6792
	public UILabel _softCurrencyLbl;

	// Token: 0x04001A89 RID: 6793
	public UILabel _hardCurrencyLbl;

	// Token: 0x04001A8A RID: 6794
	public UILabel _softXPRewardLbl;

	// Token: 0x04001A8B RID: 6795
	public UILabel _hardXPRewardLbl;

	// Token: 0x04001A8C RID: 6796
	private UILabel _labelVUName;

	// Token: 0x04001A8D RID: 6797
	private UILabel _labelVUCashAward;

	// Token: 0x04001A8E RID: 6798
	public Vector3 CarRotationForScreenshot = new Vector3(0f, 135f, 0f);

	// Token: 0x04001A8F RID: 6799
	private GameObject _playerCarLocator;

	// Token: 0x04001A90 RID: 6800
	private GameObject _playerCar;

	// Token: 0x04001A91 RID: 6801
	private CarCreator _carCreator;

	// Token: 0x04001A92 RID: 6802
	private CarModelAttributes _carModelAttributes;

	// Token: 0x04001A93 RID: 6803
	private CarDB.CarMetaData _carMetaData;

	// Token: 0x04001A94 RID: 6804
	private GameObject _rimPaintBarGameObj;

	// Token: 0x04001A95 RID: 6805
	private UIGrid _grid;

	// Token: 0x04001A96 RID: 6806
	private bool _doGlowAfterTextAnimationsComplete = true;

	// Token: 0x04001A97 RID: 6807
	private bool _isElite;

	// Token: 0x04001A98 RID: 6808
	private List<VisualUpgradeRimPaintItem> _rimPaintPanelItems = new List<VisualUpgradeRimPaintItem>();

	// Token: 0x04001A99 RID: 6809
	private List<ScrollListItemVisualUpgrade> _visualUpgradeItems = new List<ScrollListItemVisualUpgrade>();

	// Token: 0x04001A9A RID: 6810
	private int _vuBodyPaintIndex = -1;

	// Token: 0x04001A9B RID: 6811
	private int _vuDecalBodyIndex = -1;

	// Token: 0x04001A9C RID: 6812
	private int _vuDecalHoodIndex = -1;

	// Token: 0x04001A9D RID: 6813
	private int _vuVinylIndex = -1;

	// Token: 0x04001A9E RID: 6814
	private int _vuUnderglowIndex = -1;

	// Token: 0x04001A9F RID: 6815
	private int _vuSpoilerIndex = -1;

	// Token: 0x04001AA0 RID: 6816
	private int _vuWheelIndex = -1;

	// Token: 0x04001AA1 RID: 6817
	private int _vuRimPaintIndex = -1;

	// Token: 0x04001AA2 RID: 6818
	private ScrollListPanel _scrollBar;

	// Token: 0x04001AA3 RID: 6819
	private bool _startAnimating;

	// Token: 0x04001AA4 RID: 6820
	private bool _setInitialRimMat;

	// Token: 0x04001AA5 RID: 6821
	private bool _inMainMenu = true;

	// Token: 0x04001AA6 RID: 6822
	private CameraRotation _cameraRotation;

	// Token: 0x04001AA7 RID: 6823
	private Camera _uiCamera;

	// Token: 0x04001AA8 RID: 6824
	private CarDB.VisualUpgradeMetaData _curVUMetaData;

	// Token: 0x04001AA9 RID: 6825
	private CarDB.VisualUpgradeMetaData _curRimPaintVUMetaData;

	// Token: 0x04001AAA RID: 6826
	private CarDB.Recipe _carCurrentRecipe;

	// Token: 0x04001AAB RID: 6827
	private CarManager.CarRecord _record;

	// Token: 0x04001AAC RID: 6828
	private AudioEmitter _audioEmitter;

	// Token: 0x04001AAD RID: 6829
	private Vector3 DraggablePanelSize;

	// Token: 0x04001AAE RID: 6830
	private ScrollListPanel listpanelscript;

	// Token: 0x04001AAF RID: 6831
	private UICameraController _uiCameraController;

	// Token: 0x04001AB0 RID: 6832
	private UILabel _nonCustomizableLabel;

	// Token: 0x04001AB1 RID: 6833
	private GameObject _tournamentXp;

	// Token: 0x04001AB2 RID: 6834
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x04001AB3 RID: 6835
	private bool _transactionInProgress;

	// Token: 0x04001AB4 RID: 6836
	private string tempvisual;
}
