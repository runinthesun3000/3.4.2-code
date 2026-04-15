using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002DD RID: 733
public class MyCarsCarItem : MonoBehaviour
{
	// Token: 0x060012F5 RID: 4853 RVA: 0x0007B160 File Offset: 0x00079360
	private void Awake()
	{
		this.labelName = Util.GetObjectExactMatch(base.gameObject, "Label").GetComponent<UILabel>();
		this.unknownObj = Util.GetObjectExactMatch(base.gameObject, "Unknown");
		this.knownObj = Util.GetObjectExactMatch(base.gameObject, "Known");
		this.bannerObj = Util.GetObjectExactMatch(base.gameObject, "MiniBanner");
		this.saleBannerObj = Util.GetObjectExactMatch(base.gameObject, "SaleBanner");
		this.lockedObj = Util.GetObjectExactMatch(this.knownObj, "Locked");
		this.lockedLabelName = Util.GetObjectExactMatch(this.lockedObj, "LabelName").GetComponent<UILabel>();
		this.selectedObj = Util.GetObjectExactMatch(this.knownObj, "Selected");
		this.unselectedObj = Util.GetObjectExactMatch(this.knownObj, "Unselected");
		this.hardcurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "HardCurrency");
		this.softcurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "SoftCurrency");
		this.tokencurrencyobj = Util.GetObjectExactMatch(this.unselectedObj, "CarTokenCurrency");
		this._prestigeObj = Util.GetObjectExactMatch(base.gameObject, "PrestigeIcon");
		this._testTrackBox = Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale");
		this._testTrackCheckmark = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale"), "CompletedCheckmark");
		this._testTrackCheckmarkBorder = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "bgTestTrack_scale"), "CheckBoxBorder");
		this.legendaryCarHint = Util.GetObjectExactMatch(base.gameObject, "LegendaryCarHint");
		this._eliteIcon = Util.GetObjectExactMatch(base.gameObject, "EliteIcon");
		this._trialProgressLabel = Util.GetObjectExactMatch(base.gameObject, "ProgressLabel").GetComponent<UILabel>();
		this._thumbnailTexture = Util.GetObjectExactMatch(this.knownObj, "Texture").GetComponent<UITexture>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "frameRegular");
		if (objectExactMatch != null)
		{
			this._bgSprite = objectExactMatch.GetComponent<UISprite>();
			if (this._bgSprite != null)
			{
				this._originalColor = this._bgSprite.color;
			}
		}
		this.parent = null;
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x0000DD8C File Offset: 0x0000BF8C
	private void Start()
	{
		Coroutines.NextFrame(SafeAction.Wrap(this, delegate
		{
			UILabel component = Util.GetObjectExactMatch(this.bannerObj, "LabelName").GetComponent<UILabel>();
			UIUtils.ResizeLabelForText(component);
		}));
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x0007B3A0 File Offset: 0x000795A0
	public void Init(MyCarsUI parentScreen, MyCarsCarItem.MyCarInfo info)
	{
		this.parent = parentScreen;
		global::UnityEngine.Debug.Log("Creating tutorial hook for " + info.carMetaData.name);
		TutorialHook component = base.GetComponent<TutorialHook>();
		if (component != null)
		{
			component._tutorialId = info.carMetaData.name;
		}
		this.carInfo = info;
		this.labelName.text = this.carInfo.carMetaData.friendlyName;
		if ((double)this.labelName.relativeSize.y > 1.1)
		{
			this.labelName.font = this.fontSelector;
			this.labelName.MakePixelPerfect();
		}
		this.lockedLabelName.text = this.carInfo.carMetaData.friendlyName;
		if ((double)this.lockedLabelName.relativeSize.y > 1.1)
		{
			this.lockedLabelName.font = this.fontSelector;
			this.lockedLabelName.MakePixelPerfect();
		}
		UIUtils.CenterSpriteAndLabel(this.lockedObj, "IconLock", "LabelName");
		UIUtils.CenterSpriteAndLabel(this.hardcurrencyobj, "spriteHardCurrency", "LabelHardCurrency");
		UIUtils.CenterSpriteAndLabel(this.softcurrencyobj, "spriteSoftCurrency", "LabelSoftCurrency");
		UIUtils.CenterSpriteAndLabel(this.unselectedObj, "HardCurrency", "SoftCurrency");
		int num = (int)this.carInfo.record.recipe.CarClass;
		num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.knownObj, "PI");
		if (objectExactMatch != null)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "iconPI");
			if (objectExactMatch2 != null)
			{
				UISprite component2 = objectExactMatch2.GetComponent<UISprite>();
				if (component2 != null)
				{
					component2.color = Tuning.Instance.TierColors[num];
				}
			}
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "Label");
			if (objectExactMatch3 != null)
			{
				UILabel component3 = objectExactMatch3.GetComponent<UILabel>();
				if (component3 != null && info.state != MyCarsCarItem.MyCarInfo.CarState.Unknown)
				{
					component3.text = CarStatsDisplayHelper.Instance.GetPI(info.carMetaData.name, info.record.carId, info.carMetaData.hash).ToString();
				}
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "iconLogo");
		if (objectExactMatch4 != null)
		{
			UISprite component4 = objectExactMatch4.GetComponent<UISprite>();
			if (component4 != null)
			{
				component4.spriteName = this.carInfo.carMetaData.logoSpriteName;
				component4.MakePixelPerfect();
				component4.transform.localScale *= 0.63f;
			}
		}
		bool flag = this.carInfo.carMetaData.softCostSale > 0 || this.carInfo.carMetaData.hardCostSale > 0;
		bool flag2 = this.carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Unselected || this.carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked;
		if (flag && flag2)
		{
			GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "bgBottom");
			if (objectExactMatch5 != null)
			{
				NGUITools.SetActive(objectExactMatch5, false);
			}
		}
		else
		{
			if (this.saleBannerObj != null)
			{
				NGUITools.SetActive(this.saleBannerObj, false);
			}
			GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "bgBottomSale");
			if (objectExactMatch6 != null)
			{
				NGUITools.SetActive(objectExactMatch6, false);
			}
		}
		bool flag3 = TutorialManager.Instance.IsTutorialCompleted();
		if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.isTestTrackEvent && TournamentManager.Instance.Latest.IsActive() && flag3)
		{
			NGUITools.SetActive(this._testTrackBox, true);
			if (TournamentManager.Instance.Latest.IsActive())
			{
				bool flag4 = TournamentCarUseTracker.Instance.IsCarComplete(this.carInfo.record.carId);
				NGUITools.SetActive(this._testTrackCheckmark, flag4);
				NGUITools.SetActive(this._testTrackCheckmarkBorder, flag4);
				NGUITools.SetActive(this._trialProgressLabel.gameObject, !flag4);
				if (!flag4)
				{
					this._trialProgressLabel.text = TournamentCarUseTracker.Instance.GetCarProgress(this.carInfo.record.carId).ToString() + "/" + 6.ToString();
				}
			}
		}
		else
		{
			NGUITools.SetActive(this._testTrackBox, false);
		}
		if (info.record.recipe.IsCurrentlyElite())
		{
			NGUITools.SetActive(this._eliteIcon, true);
			TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
		}
		bool flag5 = Profile.Instance.IsRecipeOwned(this.carInfo.record.carId, this.carInfo.record.recipe.hash) && this.carInfo.record.recipe.CarClass > (CarClass.CAR_CLASS)CarDB.GetCarMetaData(this.carInfo.record.recipe.hash).carClass;
		NGUITools.SetActive(this._prestigeObj, flag5);
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(base.gameObject, "LabelSoftCurrency");
		if (objectExactMatch7 != null)
		{
			UILabel component5 = objectExactMatch7.GetComponent<UILabel>();
			if (component5 != null)
			{
				bool flag6 = this.carInfo.carMetaData.softCostSale > 0;
				int num2 = ((!flag6) ? this.carInfo.carMetaData.softCost : this.carInfo.carMetaData.softCostSale);
				component5.text = Localizer.FormatNumber((float)num2, true);
			}
		}
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "LabelHardCurrency");
		if (objectExactMatch8 != null)
		{
			UILabel component6 = objectExactMatch8.GetComponent<UILabel>();
			if (component6 != null)
			{
				bool flag7 = this.carInfo.carMetaData.hardCostSale > 0;
				int num3 = ((!flag7) ? this.carInfo.carMetaData.hardCost : this.carInfo.carMetaData.hardCostSale);
				component6.text = Localizer.FormatNumber((float)num3, true);
			}
		}
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "CarTokenCurrency");
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(objectExactMatch9, "CarTokenProgress");
		if (objectExactMatch9 != null)
		{
			int numCarTokens = Setup.Instance.InventoryListener.NumCarTokens;
			int carTokenCost = this.carInfo.carMetaData.carTokenCost;
			if (objectExactMatch10)
			{
				UISlider component7 = objectExactMatch10.GetComponent<UISlider>();
				if (component7 != null)
				{
					float num4 = (float)numCarTokens;
					if (this.carInfo.carMetaData.carTokenCost == 0)
					{
						component7.sliderValue = 0f;
					}
					else
					{
						num4 /= (float)carTokenCost;
						num4 = Mathf.Clamp(num4, 0f, 1f);
						component7.sliderValue = num4;
					}
				}
			}
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch9);
			string text = Localizer.FormatNumber((float)numCarTokens, true);
			string text2 = Localizer.FormatNumber((float)carTokenCost, true);
			string text3 = string.Format("[ffffff]{0}[-] / {1}", text, text2);
			uilabel.text = text3;
			UIUtils.CenterSpriteAndLabel(objectExactMatch9, "spriteCarTokenCurrency", "CarTokenLabel");
		}
		if ((float)this.carInfo.carMetaData.softCost < 0f)
		{
			NGUITools.SetActive(this.softcurrencyobj, false);
		}
		if ((float)this.carInfo.carMetaData.hardCost < 0f)
		{
			NGUITools.SetActive(this.hardcurrencyobj, false);
		}
		if (!this.carInfo.carMetaData.isHero)
		{
			NGUITools.SetActive(this.tokencurrencyobj, false);
		}
		if (!this.carInfo.carMetaData.isLegendary)
		{
			NGUITools.SetActive(this.legendaryCarHint, false);
		}
		GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "HeroTag");
		NGUITools.SetActive(objectExactMatch11, this.carInfo.carMetaData.name.Contains("ff6") || this.carInfo.carMetaData.ShowHeroFlag);
		this.UpdateState();
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x0007BC10 File Offset: 0x00079E10
	private void UpdateCarThumbnail()
	{
		if (this.carInfo.record.recipe.IsEliteCar())
		{
			TexturePoolManager.Instance.LoadTexture(this.EliteThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteTextureLoaded));
		}
		else if (Profile.Instance.IsRecipeOwned(this.carInfo.record.carId, this.carInfo.record.recipe.hash))
		{
			TexturePoolManager.Instance.LoadTexture(this.UserThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this.StockThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x060012F9 RID: 4857 RVA: 0x0000DDA6 File Offset: 0x0000BFA6
	private string StockThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this.carInfo.carMetaData.name;
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x060012FA RID: 4858 RVA: 0x0000DDC2 File Offset: 0x0000BFC2
	private string EliteThumbnailTexturePath
	{
		get
		{
			return "ui_elite_thumbnails/" + this.carInfo.carMetaData.name;
		}
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x060012FB RID: 4859 RVA: 0x0007BCCC File Offset: 0x00079ECC
	private string UserThumbnailTexturePath
	{
		get
		{
			return string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				this.carInfo.record.carId,
				"_",
				this.carInfo.record.recipe.GetVisualUpgradeString(),
				".jpg"
			});
		}
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x060012FC RID: 4860 RVA: 0x0007BD60 File Offset: 0x00079F60
	private string UserOldThumbnailTexturePath
	{
		get
		{
			return string.Concat(new object[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				this.carInfo.record.recipe.hash,
				".jpg"
			});
		}
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x0000DDDE File Offset: 0x0000BFDE
	private void OnOffersFetched()
	{
		this.UpdateState();
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x0007BDDC File Offset: 0x00079FDC
	private void UpdateState()
	{
		bool flag = BeginnerSaleManager.Instance.BeginnerSaleItems.Contains(this.carInfo.carMetaData.name);
		string text = Localizer.Format("ID_UI_BEGINNERSALE_BANNER_FREE", new object[] { BeginnerSaleManager.Instance.BeginnerSaleMinValue });
		UIUtils.SetLabelContents(this.bannerObj, "LabelName", text);
		this._bgSprite.color = this._originalColor;
		NGUITools.SetActive(this.labelName.gameObject, true);
		if (this.carInfo.carMetaData.isLegendary || this.carInfo.carMetaData.ShowHeroFlag)
		{
			this._bgSprite.color = this.legendaryCarColor;
		}
		else if (this.carInfo.carMetaData.isHero)
		{
			this._bgSprite.color = this.heroCarColor;
		}
		else
		{
			this._bgSprite.color = this._originalColor;
		}
		MyCarsCarItem.MyCarInfo.CarState carState = this.carInfo.state;
		if (this.carInfo.state == MyCarsCarItem.MyCarInfo.CarState.Locked && this.carInfo.carMetaData.isLegendary)
		{
			carState = MyCarsCarItem.MyCarInfo.CarState.Unselected;
		}
		switch (carState)
		{
		case MyCarsCarItem.MyCarInfo.CarState.Unselected:
			NGUITools.SetActive(this.bannerObj, Profile.Instance.IsBeginnerSaleAvailable() && flag);
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this.selectedObj, false);
			NGUITools.SetActive(this.unselectedObj, true);
			this.UpdateCarThumbnail();
			break;
		case MyCarsCarItem.MyCarInfo.CarState.Selected:
			this._bgSprite.color = this.selectedColor;
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this.selectedObj, true);
			NGUITools.SetActive(this.unselectedObj, false);
			NGUITools.SetActive(this.bannerObj, false);
			this.UpdateCarThumbnail();
			break;
		case MyCarsCarItem.MyCarInfo.CarState.Locked:
		{
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, !this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.labelName.gameObject, this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.selectedObj, false);
			NGUITools.SetActive(this.unselectedObj, this.carInfo.carMetaData.isHero);
			NGUITools.SetActive(this.bannerObj, Profile.Instance.IsBeginnerSaleAvailable() && flag);
			GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "bgBottom");
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, true);
			}
			gameObject = Util.GetObjectExactMatch(base.gameObject, "bgBottomSale");
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, false);
			}
			this.UpdateCarThumbnail();
			break;
		}
		case MyCarsCarItem.MyCarInfo.CarState.Owned:
		{
			NGUITools.SetActive(this.unknownObj, false);
			NGUITools.SetActive(this.knownObj, true);
			NGUITools.SetActive(this.lockedObj, false);
			NGUITools.SetActive(this.selectedObj, true);
			NGUITools.SetActive(this.unselectedObj, false);
			NGUITools.SetActive(this.bannerObj, false);
			this._bgSprite.color = this.ownedColor;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.selectedObj, "LabelSelected");
			if (objectExactMatch != null)
			{
				UILabel component = objectExactMatch.GetComponent<UILabel>();
				if (component != null)
				{
					component.text = "ID_UI_MYCAR_OWNED";
					component.color = this.ownedLabelColor;
				}
			}
			this.UpdateCarThumbnail();
			break;
		}
		case MyCarsCarItem.MyCarInfo.CarState.Unknown:
			NGUITools.SetActive(this.unknownObj, true);
			NGUITools.SetActive(this.knownObj, false);
			break;
		}
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.carInfo.carMetaData.name))
		{
			CarDB.Recipe recipe = this.carInfo.record.recipe;
			if (recipe == null)
			{
				global::UnityEngine.Debug.LogWarning("Getting default recipe!");
				this.carInfo.record.recipe = CarDB.GetRecipe(this.carInfo.carMetaData);
				recipe = this.carInfo.record.recipe;
				recipe.quartermile = this.carInfo.record.quartermile;
			}
			if (this.parent != null)
			{
				this.parent.SwapCar(recipe);
			}
			else
			{
				global::UnityEngine.Debug.LogError("No parent screen! Sending message instead, but this will break the details screen!");
				base.SendMessageUpwards("SwapCar", recipe);
			}
			Hashtable hashtable = new Hashtable();
			hashtable.Add("CarSelected", true);
			UICameraController.Instance.SendMessage("BackSelectedParam", hashtable);
			GameObject gameObject = ScreenManager.Instance.OpenScreen("CarDetailsUI", false);
			if (gameObject != null)
			{
				CarDetailsUI component = gameObject.GetComponent<CarDetailsUI>();
				if (component != null)
				{
					component.Init(this.carInfo);
				}
			}
		}
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x0007C2E0 File Offset: 0x0007A4E0
	public void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			TexturePoolManager.Instance.LoadTexture(this.UserOldThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserOldTextureLoaded));
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
		this._thumbnailTexture.MakePixelPerfect();
		this._curTexturePath = this.UserThumbnailTexturePath;
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x0007C33C File Offset: 0x0007A53C
	public void OnUserOldTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			TexturePoolManager.Instance.LoadTexture(this.StockThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
		this._thumbnailTexture.MakePixelPerfect();
		this._curTexturePath = this.UserOldThumbnailTexturePath;
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x0007C398 File Offset: 0x0007A598
	public void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnailTexture.mainTexture = texture;
			this._curTexturePath = this.StockThumbnailTexturePath;
		}
		else
		{
			global::UnityEngine.Debug.LogWarning("failed to load thumbnail for " + this.carInfo.carMetaData.name);
		}
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x0007C3F0 File Offset: 0x0007A5F0
	public void OnEliteTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnailTexture.mainTexture = texture;
			this._curTexturePath = this.EliteThumbnailTexturePath;
		}
		else
		{
			global::UnityEngine.Debug.LogWarning("failed to load thumbnail for " + this.carInfo.carMetaData.name);
		}
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x0000DDE6 File Offset: 0x0000BFE6
	private void OnEliteIconLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteIcon.GetComponent<UITexture>().mainTexture = texture;
		}
		else
		{
			global::EB.Debug.LogWarning("Could not load elite car Icon texture", new object[0]);
		}
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x0000DE1A File Offset: 0x0000C01A
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x0000DE2C File Offset: 0x0000C02C
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x0400143F RID: 5183
	private UILabel labelName;

	// Token: 0x04001440 RID: 5184
	private UILabel lockedLabelName;

	// Token: 0x04001441 RID: 5185
	private MyCarsCarItem.MyCarInfo carInfo;

	// Token: 0x04001442 RID: 5186
	private GameObject bannerObj;

	// Token: 0x04001443 RID: 5187
	private GameObject unknownObj;

	// Token: 0x04001444 RID: 5188
	private GameObject knownObj;

	// Token: 0x04001445 RID: 5189
	private GameObject lockedObj;

	// Token: 0x04001446 RID: 5190
	private GameObject selectedObj;

	// Token: 0x04001447 RID: 5191
	private GameObject unselectedObj;

	// Token: 0x04001448 RID: 5192
	private GameObject hardcurrencyobj;

	// Token: 0x04001449 RID: 5193
	private GameObject softcurrencyobj;

	// Token: 0x0400144A RID: 5194
	private GameObject tokencurrencyobj;

	// Token: 0x0400144B RID: 5195
	private GameObject saleBannerObj;

	// Token: 0x0400144C RID: 5196
	private GameObject _prestigeObj;

	// Token: 0x0400144D RID: 5197
	private GameObject _testTrackCheckmark;

	// Token: 0x0400144E RID: 5198
	private GameObject _testTrackCheckmarkBorder;

	// Token: 0x0400144F RID: 5199
	private GameObject _testTrackBox;

	// Token: 0x04001450 RID: 5200
	private GameObject _eliteIcon;

	// Token: 0x04001451 RID: 5201
	private GameObject legendaryCarHint;

	// Token: 0x04001452 RID: 5202
	public Color ownedColor = Color.cyan;

	// Token: 0x04001453 RID: 5203
	public Color selectedColor = Color.green;

	// Token: 0x04001454 RID: 5204
	public Color heroCarColor = new Color(1f, 0.6509804f, 0f);

	// Token: 0x04001455 RID: 5205
	public Color legendaryCarColor = new Color(0.623529434f, 1f, 1f);

	// Token: 0x04001456 RID: 5206
	public Color ownedLabelColor = Color.green;

	// Token: 0x04001457 RID: 5207
	public Color saleColor = Color.red;

	// Token: 0x04001458 RID: 5208
	public UIFontBase fontSelector;

	// Token: 0x04001459 RID: 5209
	private MyCarsUI parent;

	// Token: 0x0400145A RID: 5210
	private UILabel _trialProgressLabel;

	// Token: 0x0400145B RID: 5211
	private UITexture _thumbnailTexture;

	// Token: 0x0400145C RID: 5212
	private string _curTexturePath;

	// Token: 0x0400145D RID: 5213
	private UISprite _bgSprite;

	// Token: 0x0400145E RID: 5214
	private Color _originalColor;

	// Token: 0x020002DE RID: 734
	public class MyCarInfo
	{
		// Token: 0x0400145F RID: 5215
		public CarDB.CarMetaData carMetaData;

		// Token: 0x04001460 RID: 5216
		public MyCarsCarItem.MyCarInfo.CarState state;

		// Token: 0x04001461 RID: 5217
		public CarManager.CarRecord record;

		// Token: 0x020002DF RID: 735
		public enum CarState
		{
			// Token: 0x04001463 RID: 5219
			Unselected,
			// Token: 0x04001464 RID: 5220
			Selected,
			// Token: 0x04001465 RID: 5221
			Locked,
			// Token: 0x04001466 RID: 5222
			Owned,
			// Token: 0x04001467 RID: 5223
			Unknown
		}
	}
}
