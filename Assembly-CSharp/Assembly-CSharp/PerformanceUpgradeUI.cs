using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000301 RID: 769
public class PerformanceUpgradeUI : MonoBehaviour
{
	// Token: 0x1700033C RID: 828
	// (get) Token: 0x060013E1 RID: 5089 RVA: 0x000825F4 File Offset: 0x000807F4
	private bool canUpgradeSelectedCategory
	{
		get
		{
			int num = Profile.Instance.Recipe._engineUpgradeList[(int)this._currentSelectedCategory];
			int num2 = this._carEngineUpgrade.TotalUpgrades(this._currentSelectedCategory);
			return num < num2;
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0000E346 File Offset: 0x0000C546
	// (set) Token: 0x060013E2 RID: 5090 RVA: 0x00082630 File Offset: 0x00080830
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

	// Token: 0x060013E4 RID: 5092 RVA: 0x00082680 File Offset: 0x00080880
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._gripBar, "FirstBar");
		this._progressBarMaxLength = objectExactMatch.transform.localScale.x;
		this._thumbnail = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		this.AddNewProgressBarItem(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP, this._gripBar);
		this.AddNewProgressBarItem(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER, this._powerBar);
		this.AddNewProgressBarItem(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT, this._weightBar);
		this.AddNewProgressBarItem(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX, this._gearboxBar);
		this.AddNewProgressBarItem(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION, this._suspensionBar);
		foreach (KeyValuePair<PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE, PerformanceUpgradeUI.ProgressBarItem> keyValuePair in this._progressBarList)
		{
			this._progressBarList[keyValuePair.Key]._progressBar.ResetAll();
		}
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this.InitializePerformanceUpgradeScrollList(this._scrollListItem);
		this._topInfo = Util.GetObjectExactMatch(base.gameObject, "TopInfo");
		this._iconBox = Util.GetObjectExactMatch(base.gameObject, "IconBox");
		this._upgradeLevel = Util.GetObjectExactMatch(base.gameObject, "Level");
		this._specBox = Util.GetObjectExactMatch(base.gameObject, "SpecBox");
		this._softCurrencyButton = Util.GetObjectExactMatch(base.gameObject, "SoftCur_btn");
		this._hardCurrencyButton = Util.GetObjectExactMatch(base.gameObject, "HardCur_btn");
		this._hardSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerHard");
		this._softSaleBanner = Util.GetObjectExactMatch(base.gameObject, "SaleBannerSoft");
		this._prestigeButton = Util.GetObjectExactMatch(base.gameObject, "Prestige_btn");
		this._freeButton = Util.GetObjectExactMatch(base.gameObject, "Free_btn");
		this._gachaButton = Util.GetObjectExactMatch(base.gameObject, "Gacha_panel");
		this._scrollBarBG = Util.GetObjectExactMatch(base.gameObject, "ScrollBarBG");
		this._originalPositions.Add(this._topInfo, this._topInfo.transform.localPosition);
		this._originalPositions.Add(this._iconBox, this._iconBox.transform.localPosition);
		this._originalPositions.Add(this._upgradeLevel, this._upgradeLevel.transform.localPosition);
		this._originalPositions.Add(this._specBox, this._specBox.transform.localPosition);
		this._originalPositions.Add(this._softCurrencyButton, this._softCurrencyButton.transform.localPosition);
		this._originalPositions.Add(this._hardCurrencyButton, this._hardCurrencyButton.transform.localPosition);
		this._originalPositions.Add(this._prestigeButton, this._prestigeButton.transform.localPosition);
		this._originalPositions.Add(this._freeButton, this._freeButton.transform.localPosition);
		this._originalPositions.Add(this._gachaButton, this._gachaButton.transform.localPosition);
		this._originalPositions.Add(this._deliveryTime, this._deliveryTime.transform.localPosition);
		this._originalPositions.Add(this._scrollBarBG, this._scrollBarBG.transform.localPosition);
		this._topInfo.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._iconBox.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._upgradeLevel.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._specBox.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._softCurrencyButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._hardCurrencyButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._prestigeButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._freeButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._gachaButton.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._deliveryTime.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._scrollBarBG.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._animBG = global::UnityEngine.Object.Instantiate(this._animBGPrefab) as GameObject;
		this._animBG.transform.parent = base.gameObject.transform;
		this._animBG.transform.localScale = Vector3.one;
		this._animBG.transform.localPosition = Vector3.zero;
		this._deliveryTimeLabel = Util.GetObjectExactMatch(this._deliveryTime, "LabelTime").GetComponent<UILabel>();
		this._lockPanel = Util.GetObjectExactMatch(base.gameObject, "Locked");
		this._purchasePanel = Util.GetObjectExactMatch(base.gameObject, "Purchase").GetComponent<UIPanel>();
		this._fadePanel = Util.GetObjectExactMatch(base.gameObject, "FadePanels");
		this._currentlyLockedCategory = -1;
		int deliveryCost = Tuning.Instance.GetDeliveryCost(this._currentUpgradeIndex);
		UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
		this._greenColor = this._hardDeliveryLbl.color;
		this._redColor = this._softDeliveryLbl.color;
		this._gachaTexture = Util.GetObjectExactMatch(this._gachaButton, "gacha_texture").GetComponent<UITexture>();
		if (this._gachaTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture("ui_gacha/Gacha_Icons_Perf", this, new global::EB.Action<Texture2D>(this.OnGachaTexture));
		}
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x00082D08 File Offset: 0x00080F08
	private void Start()
	{
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._carEngineUpgrade = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (this._carEngineUpgrade)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
			int carClass = (int)Profile.Instance.Recipe.CarClass;
			string text = ((carClass <= 0) ? string.Empty : carMetaData.prestigeUpgradeList[carClass]);
			this._carEngineUpgrade.LoadTuningData(text);
		}
		CarStatsDisplayHelper.Instance.Init();
		this.TogglePurchaseButtons(false);
		this.DisplayPerformanceUpgradeList();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnUpgradeScreenOpened", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine(this.SetClipping());
		this.ResetSpecBarsForInitialAnimation();
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x0000E34E File Offset: 0x0000C54E
	private void OnGachaTexture(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaTexture.mainTexture = texture;
		}
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x00082E00 File Offset: 0x00081000
	private IEnumerator AnimateIn()
	{
		yield return null;
		this._originalPositions.Add(this._scrollBar.gameObject, this._scrollBar.transform.localPosition);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(0f, 10000f, 0f);
		UIAnchor anchor = Util.FindComponent<UIAnchor>(this._scrollBar.gameObject);
		anchor.enabled = false;
		this._scrollBar.gameObject.transform.localPosition = new Vector3(0f, 10000f, 0f);
		while (!this._animBG.GetComponent<ClosingBG>().AnimationFinished)
		{
			yield return new WaitForFixedUpdate();
		}
		this._positionAnimations.Add(AnimatePosition.Do(this._topInfo, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._topInfo] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._topInfo], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this.UpdateSpecBars(false);
		})));
		this._positionAnimations.Add(AnimatePosition.Do(this._iconBox, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._iconBox] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._iconBox], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.2f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._upgradeLevel, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._upgradeLevel] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._upgradeLevel], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.2f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._specBox, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._specBox] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._specBox], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.4f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._softCurrencyButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._softCurrencyButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._softCurrencyButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._deliveryTime, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._deliveryTime] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._deliveryTime], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._freeButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._freeButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._freeButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._gachaButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._gachaButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._gachaButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.6f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._hardCurrencyButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._hardCurrencyButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._hardCurrencyButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.8f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._prestigeButton, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._prestigeButton] + new Vector3(2000f, 0f, 0f), this._originalPositions[this._prestigeButton], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0.8f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._scrollBarBG, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._scrollBarBG] + new Vector3(0f, -307f, 0f), this._originalPositions[this._scrollBarBG], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 1f, null, null));
		this._positionAnimations.Add(AnimatePosition.Do(this._scrollBar.gameObject, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._scrollBar.gameObject] + new Vector3(0f, -575f, 0f), this._originalPositions[this._scrollBar.gameObject], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 1f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			anchor.enabled = true;
			this._isAnimatingInComplete = true;
			this.RefreshScreen(this._currentSelectedCategory, false, true);
		})));
		yield break;
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x00082E1C File Offset: 0x0008101C
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = Util.GetObjectExactMatch(base.gameObject, "contents");
		GameObject[] ListItems = Util.GetObjects(contents, "ScrollListItem");
		UIPanel panel = Util.FindComponent<UIPanel>(contents);
		panel.clipping = UIDrawCall.Clipping.HardClip;
		int MovementCorrection = ListItems.Length - 6;
		panel.clipRange = new Vector4(441.68f, -58.9f, (float)(186 * (ListItems.Length + MovementCorrection)), 400f);
		yield break;
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x0000CB7F File Offset: 0x0000AD7F
	private void OnCloseScreen()
	{
		CarStatsDisplayHelper.Instance.Deinit();
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x00082E38 File Offset: 0x00081038
	private void AddNewProgressBarItem(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE upgradeType, GameObject progBarGameObj)
	{
		PerformanceUpgradeUI.ProgressBarItem progressBarItem = default(PerformanceUpgradeUI.ProgressBarItem);
		progressBarItem._value = Util.GetObjectExactMatch(progBarGameObj, "Value_lbl").GetComponent<UILabel>();
		progressBarItem._differenceLbl = Util.GetObjectExactMatch(progBarGameObj, "Difference_lbl").GetComponent<UILabel>();
		progressBarItem._progressBar = progBarGameObj.GetComponentInChildren<ProgressBar>();
		progressBarItem._difference_spr = Util.GetObjectExactMatch(progBarGameObj, "Difference_spr");
		this._progressBarList[upgradeType] = progressBarItem;
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x00082EA8 File Offset: 0x000810A8
	private void DisplayPerformanceUpgradeList()
	{
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		if (TutorialManager.Instance.IsTutorialCompleted() && UserGuideManager.Instance.MustLoadPerformanceUpgrade())
		{
			this._currentSelectedCategory = UserGuideManager.Instance.GetRecommendedEngineUpgrade();
			UserGuideManager.Instance.SetPerformanceUpgradeScreenLoaded();
		}
		else
		{
			this._currentSelectedCategory = CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE;
		}
		for (int i = 0; i < length; i++)
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)i;
			ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade = this._scrollBar.AddItemToPanel(base.gameObject, "OnEngineUpgradeListClicked", "ID_UI_PERF_UPGRADE_" + engine_UPGRADE_CATEGORY.ToString(), engine_UPGRADE_CATEGORY, this.GetSmallIconName(engine_UPGRADE_CATEGORY), 2f);
			scrollListItemPerformanceUpgrade.ShowTextureOnClick = true;
			scrollListItemPerformanceUpgrade.ToggleFullyUpgradeIcon(Profile.Instance.Recipe._engineUpgradeList[i] >= this._carEngineUpgrade.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i) - 1);
			this._scrollItemList.Add(scrollListItemPerformanceUpgrade);
			if (engine_UPGRADE_CATEGORY == this._currentSelectedCategory)
			{
				scrollListItemPerformanceUpgrade.OnScrollItemClicked();
			}
		}
		this.RefreshScreen(this._currentSelectedCategory, false, false);
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x00082FB8 File Offset: 0x000811B8
	public IEnumerator OnPartDelivered()
	{
		while (!this._isAnimatingInComplete)
		{
			yield return new WaitForEndOfFrame();
		}
		this.SelectPerformanceUpgradeItem(this.PartDelivered);
		yield return null;
		yield break;
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x00082FD4 File Offset: 0x000811D4
	private void InitializePerformanceUpgradeScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		this._scrollBar = (global::UnityEngine.Object.Instantiate(Resources.Load("UI/Widgets/ScrollList/ScrollListPanel")) as GameObject).GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.BottomLeft;
		uianchor.relativeOffset = new Vector2(0.099f, -0.25f);
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x000830E4 File Offset: 0x000812E4
	public ScrollListItemPerformanceUpgrade GetPerformanceUpgradeListItem(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		foreach (ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade in this._scrollItemList)
		{
			if (scrollListItemPerformanceUpgrade.EngineUpgradeCategory == engineUpgradeCategory)
			{
				return scrollListItemPerformanceUpgrade;
			}
		}
		return null;
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x00083150 File Offset: 0x00081350
	public void SelectPerformanceUpgradeItem(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		foreach (ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade in this._scrollItemList)
		{
			if (scrollListItemPerformanceUpgrade.EngineUpgradeCategory == engineUpgradeCategory)
			{
				scrollListItemPerformanceUpgrade.OnScrollItemClicked();
				break;
			}
		}
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x000831BC File Offset: 0x000813BC
	public void OnEngineUpgradeListClicked(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		this.deliveryTimeLabel.text = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TEXT", new object[] { engineUpgradeCategory.ToString().ToLower() });
		this.RefreshScreen(engineUpgradeCategory, false, true);
		if (!this._animBG.GetComponent<ClosingBG>().AnimationFinished)
		{
			this._animBG.GetComponent<ClosingBG>().FinishAnimations();
		}
		if (this._isAnimatingInComplete)
		{
			this.UpdateSpecBars(false);
		}
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x00083238 File Offset: 0x00081438
	private void UpdateLockedStatus(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, int nextUpgradeIndex)
	{
		if (nextUpgradeIndex >= Tuning.Instance.LockedUpgradeIndex)
		{
			int num = nextUpgradeIndex + 1;
			string text = "ID_UI_REWARD_" + engineUpgradeCategory.ToString() + "_UPGRADE_" + num.ToString();
			if (!UnlocksManager.Instance.IsUnlocked(text))
			{
				if (!this._lockPanel.activeSelf || this._lockPanel.transform.localScale == Vector3.zero || this._currentlyLockedCategory != (int)engineUpgradeCategory)
				{
					this._currentlyLockedCategory = (int)engineUpgradeCategory;
					NGUITools.SetActive(this._lockPanel, true);
					string text2 = string.Concat(new string[]
					{
						"ID_UI_",
						engineUpgradeCategory.ToString(),
						"_UPGRADE_",
						num.ToString(),
						"_LOCKED"
					});
					UIUtils.SetLabelContents(this._lockPanel, text2);
					this._purchasePanel.alpha = Tuning.Instance.LockedPriceAlpha;
					base.StopCoroutine("DoLockedAnim");
					base.StartCoroutine("DoLockedAnim", true);
				}
			}
			else
			{
				this.HideLockedPanel();
			}
		}
		else
		{
			this.HideLockedPanel();
		}
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x0008336C File Offset: 0x0008156C
	private IEnumerator DoLockedAnim(bool fadeOut)
	{
		while (!this._isAnimatingInComplete)
		{
			yield return new WaitForFixedUpdate();
		}
		if (fadeOut)
		{
			UIPanel lockpanel = this._lockPanel.GetComponent<UIPanel>();
			if (lockpanel != null)
			{
				lockpanel.alpha = 0.99f;
			}
			StampAnimation stampAnim = this._lockPanel.GetComponent<StampAnimation>();
			if (stampAnim != null)
			{
				stampAnim.Begin(1f, false);
			}
		}
		float alphaTarget = ((!fadeOut) ? 1f : 0.6f);
		UIPanel panel = this._fadePanel.GetComponent<UIPanel>();
		float alphaStart = panel.alpha;
		float timeElapsed = 0f;
		while (panel.alpha != alphaTarget)
		{
			if (ScreenManager.Instance.GetActiveScreen() == base.gameObject && !ScreenManager.Instance.PopupOpen)
			{
				timeElapsed += global::UnityEngine.Time.deltaTime;
				panel.alpha = Mathf.Lerp(alphaStart, alphaTarget, timeElapsed / this._fadeTimeWhenLocked);
			}
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x0000E368 File Offset: 0x0000C568
	private void HideLockedPanel()
	{
		NGUITools.SetActive(this._lockPanel, false);
		this._purchasePanel.alpha = 1f;
		base.StopCoroutine("DoLockedAnim");
		base.StartCoroutine("DoLockedAnim", false);
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x00083398 File Offset: 0x00081598
	public void RefreshScreen(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, bool bWasFromUpgrade = false, bool animateXp = true)
	{
		TexturePoolManager.Instance.ReleaseTexture(this.GetThumbnailPath(this._currentSelectedCategory));
		this._ignoreAnimCallbacks = true;
		foreach (AnimateText.TextAnimation textAnimation in this._textAnimations)
		{
			textAnimation.End();
		}
		this._ignoreAnimCallbacks = false;
		this._textAnimations.Clear();
		this._currentSelectedCategory = engineUpgradeCategory;
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)engineUpgradeCategory];
		int num2 = this._carEngineUpgrade.TotalUpgrades(engineUpgradeCategory);
		int num3 = num + 1;
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			ScrollListItemPerformanceUpgrade performanceUpgradeListItem = this.GetPerformanceUpgradeListItem(engine_UPGRADE_CATEGORY);
			if (performanceUpgradeListItem != null)
			{
				performanceUpgradeListItem.ToggleFullyUpgradeIcon(Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] >= this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1);
			}
		}
		if (num3 >= num2)
		{
			this.ToggleUpgradeIsWaitingDelivery(false);
			this.TogglePurchaseButtons(false);
			this._currentUpgradeIndex = num3 - 1;
			this._upgradeLevelLbl.text = "-";
			this._upgradeLevelLblCurrent.text = Mathf.Min(num3 + 1, num2).ToString();
			this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
			this._descriptionLbl.text = string.Empty;
			if (bWasFromUpgrade)
			{
				this.GlowText(this._upgradeLevelLbl, null, false);
			}
			this.HideLockedPanel();
		}
		else
		{
			this._currentUpgradeIndex = num3;
			CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(engineUpgradeCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
			int currentSelectedCategory = (int)this._currentSelectedCategory;
			if (Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory] == 0 || upgradeAttributes._HasBeenDelivered)
			{
				this.ToggleUpgradeIsWaitingDelivery(false);
				float num4 = 0f;
				if (Profile.Instance.Recipe.IsCurrentlyElite())
				{
					num4 = Tuning.Instance.EliteCarUpgradeDiscount;
				}
				int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num4);
				int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num4);
				this.SetupSaleBanner(upgradeAttributes.OnSoftCurrencySale(Profile.Instance.Recipe.CarClass), upgradeAttributes.GetOrigSoftCurrency(Profile.Instance.Recipe.CarClass), this._softSaleBanner);
				this.SetupSaleBanner(upgradeAttributes.OnHardCurrencySale(Profile.Instance.Recipe.CarClass), upgradeAttributes.GetOrigHardCurrency(Profile.Instance.Recipe.CarClass), this._hardSaleBanner);
				string text = Localizer.Format("ID_UI_HUD_BONUS", new object[0]);
				this._softCurrencyLbl.text = string.Format("{0:0}", softCurrency);
				this._softXPRewardLbl.text = string.Empty;
				float num5 = (float)Economy.CalculateXPForSoftSpent(softCurrency, false);
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumSoftXp = (float)Economy.CalculateXPForSoftSpent(softCurrency, true);
					global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (this._ignoreAnimCallbacks)
						{
							return;
						}
						this.GlowText(l, premiumSoftXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._softXPRewardLbl, num5, premiumSoftXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null));
				}
				else
				{
					this._softXPRewardLbl.text = text + " +" + num5;
				}
				this._softDeliveryLbl.text = ((Tuning.Instance.GetDeliveryTime(this._currentUpgradeIndex) != 0) ? Localizer.FormatTime(Tuning.Instance.GetDeliveryTime(this._currentUpgradeIndex), true) : "ID_UI_PERF_UPGRADES_DELIVERY_INSTANT");
				this._softDeliveryLbl.color = ((Tuning.Instance.GetDeliveryTime(this._currentUpgradeIndex) != 0) ? new Color(this._redColor.r, this._redColor.g, this._redColor.b, this._softDeliveryLbl.color.a) : new Color(this._greenColor.r, this._greenColor.g, this._greenColor.b, this._softDeliveryLbl.color.a));
				this._hardCurrencyLbl.text = string.Format("{0:0}", hardCurrency);
				this._hardXPRewardLbl.text = string.Empty;
				float num6 = (float)Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes, this._currentUpgradeIndex, false);
				if (PremiumAccountManager.Instance.IsMember())
				{
					float premiumHardXp = (float)Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes, this._currentUpgradeIndex, true);
					global::EB.Action<UILabel> action2 = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
					{
						if (this._ignoreAnimCallbacks)
						{
							return;
						}
						this.GlowText(l, premiumHardXp.ToString(), true);
					});
					this._textAnimations.Add(AnimateText.Do(this._hardXPRewardLbl, num6, premiumHardXp, text + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action2, null));
				}
				else
				{
					this._hardXPRewardLbl.text = text + " +" + num6;
				}
				this._hardDeliveryLbl.text = "ID_UI_PERF_UPGRADES_DELIVERY_INSTANT";
				this._hardDeliveryLbl.color = new Color(this._greenColor.r, this._greenColor.g, this._greenColor.b, this._softDeliveryLbl.color.a);
				NGUITools.SetActive(this._softCurrencyButton, softCurrency >= 0);
				NGUITools.SetActive(this._hardCurrencyButton, hardCurrency >= 0);
				this._descriptionLbl.text = Localizer.GetString(upgradeAttributes._description);
				this._titleLbl.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
				this.TogglePurchaseButtons(true);
				this._upgradeLevelLbl.text = (this._currentUpgradeIndex + 1).ToString();
				this._upgradeLevelLblCurrent.text = this._currentUpgradeIndex.ToString();
				if (bWasFromUpgrade)
				{
					this.GlowText(this._upgradeLevelLbl, null, false);
				}
			}
			else if (!upgradeAttributes._HasBeenDelivered)
			{
				this.ToggleUpgradeIsWaitingDelivery(true);
				this._upgradeLevelLbl.text = (this._currentUpgradeIndex + 1).ToString();
				this._upgradeLevelLblCurrent.text = this._currentUpgradeIndex.ToString();
				if (bWasFromUpgrade)
				{
					this.GlowText(this._upgradeLevelLbl, null, false);
				}
				int deliveryCost = Tuning.Instance.GetDeliveryCost(this._currentUpgradeIndex);
				UIUtils.SetLabelContents(this._deliveryTime, "Amount", deliveryCost);
				this._deliverNowXPRewardLbl.text = "ID_UI_HUD_BONUS";
				UILabel deliverNowXPRewardLbl = this._deliverNowXPRewardLbl;
				deliverNowXPRewardLbl.text = deliverNowXPRewardLbl.text + " +" + Economy.CalculateXPForHardSpent(Tuning.Instance.GetDeliveryCost(this._currentUpgradeIndex), false).ToString();
			}
			this.UpdateLockedStatus(engineUpgradeCategory, num3);
		}
		base.StartCoroutine(this.DelayedUpdateSpecBars(bWasFromUpgrade));
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(engineUpgradeCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x00083B5C File Offset: 0x00081D5C
	private void SetupSaleBanner(bool onSale, int cost, GameObject saleBannerGameObj)
	{
		string text = string.Format("{0:0}", cost);
		GameObject objectExactMatch = Util.GetObjectExactMatch(saleBannerGameObj, "LabelCostSale");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(saleBannerGameObj, "VipIcon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(saleBannerGameObj, "LabelSale");
		bool flag = false;
		bool flag2 = true;
		if (objectExactMatch != null)
		{
			UIUtils.SetLabelContents(objectExactMatch, text);
		}
		bool flag3 = false;
		if (PremiumAccountManager.Instance.IsMember())
		{
			if (onSale)
			{
				flag3 = true;
			}
			else
			{
				flag2 = false;
				flag = true;
				int num = Mathf.RoundToInt((float)cost * (1f - Tuning.Instance.PremiumAccountDiscount));
				if (num != cost)
				{
					flag3 = true;
				}
			}
		}
		else
		{
			flag3 = onSale;
		}
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			objectExactMatch3.GetComponent<UILabel>().text = "ID_INVENTORY_ELITE";
		}
		if (objectExactMatch3 != null)
		{
			NGUITools.SetActive(objectExactMatch3, flag2);
		}
		if (saleBannerGameObj != null)
		{
			NGUITools.SetActive(saleBannerGameObj, flag3);
		}
		if (objectExactMatch2 != null)
		{
			objectExactMatch2.SetActive(flag);
		}
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x00083C6C File Offset: 0x00081E6C
	private IEnumerator DelayedUpdateSpecBars(bool bWasFromUpgrade = false)
	{
		if (bWasFromUpgrade)
		{
			yield return new WaitForSeconds(0.5f);
		}
		this.UpdateSpecBars(bWasFromUpgrade);
		yield break;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x00083C98 File Offset: 0x00081E98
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
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x0000E3A3 File Offset: 0x0000C5A3
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x0000E3BD File Offset: 0x0000C5BD
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_gacha/Gacha_Icons_Perf");
		TexturePoolManager.Instance.ReleaseTexture(this.GetThumbnailPath(this._currentSelectedCategory));
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x00056B14 File Offset: 0x00054D14
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x00083E28 File Offset: 0x00082028
	private void ResetSpecBarsForInitialAnimation()
	{
		foreach (object obj in Enum.GetValues(typeof(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE)))
		{
			PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE performance_BAR_TYPE = (PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE)((int)obj);
			this._progressBarList[performance_BAR_TYPE]._progressBar.SetFirstBarValue(0f, 0f, 0f, false);
			this._progressBarList[performance_BAR_TYPE]._progressBar.SetSecondBarValue(0f, 0f, 0f, false);
		}
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x00083EE4 File Offset: 0x000820E4
	private void UpdateSpecBars(bool bFromPurchasedUpgrade = false)
	{
		PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE perfBarTypeFromEngineUpgradeCategory = this.GetPerfBarTypeFromEngineUpgradeCategory(this._currentSelectedCategory);
		CarDB.Recipe recipe = new CarDB.Recipe(Profile.Instance.Recipe.ToJson());
		foreach (object obj in Enum.GetValues(typeof(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE)))
		{
			PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE performance_BAR_TYPE = (PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE)((int)obj);
			int performanceStat = CarStatsDisplayHelper.Instance.GetPerformanceStat(performance_BAR_TYPE, recipe.quartermile, recipe._engineUpgradeList[8]);
			this._progressBarList[performance_BAR_TYPE]._value.text = performanceStat.ToString();
			float num = CarStatsDisplayHelper.Instance.GetFillAmount(performance_BAR_TYPE, performanceStat);
			this._progressBarList[performance_BAR_TYPE]._progressBar.SetFirstBarValue(num * this._progressBarMaxLength, 1f, 0f, true);
			bool flag = performance_BAR_TYPE == perfBarTypeFromEngineUpgradeCategory;
			NGUITools.SetActive(this._progressBarList[performance_BAR_TYPE]._difference_spr, flag);
			if (flag)
			{
				CarDB.Recipe recipe2 = new CarDB.Recipe(recipe.ToJson());
				int num2 = recipe._engineUpgradeList[(int)this._currentSelectedCategory];
				int num3 = this._carEngineUpgrade.TotalUpgrades(this._currentSelectedCategory);
				int num4 = num2 + 1;
				if (num4 < num3)
				{
					recipe2.SetUpgrade(this._currentSelectedCategory, num4);
					this._carEngineUpgrade.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe2, true);
					int performanceStat2 = CarStatsDisplayHelper.Instance.GetPerformanceStat(performance_BAR_TYPE, recipe2.quartermile, num4);
					int num5 = performanceStat2 - performanceStat;
					if (num5 > 0)
					{
						this._progressBarList[performance_BAR_TYPE]._difference_spr.transform.localRotation = Quaternion.identity;
					}
					else if (num5 < 0)
					{
						this._progressBarList[performance_BAR_TYPE]._difference_spr.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
					}
					else
					{
						NGUITools.SetActive(this._progressBarList[performance_BAR_TYPE]._difference_spr, false);
					}
					num = CarStatsDisplayHelper.Instance.GetFillAmount(performance_BAR_TYPE, performanceStat2);
					this._progressBarList[performance_BAR_TYPE]._progressBar.SetSecondBarValue(num * this._progressBarMaxLength, 1f, 0f, true);
					this._carEngineUpgrade.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
					this._progressBarList[performance_BAR_TYPE]._differenceLbl.text = num5.ToString();
					this.GlowText(this._progressBarList[performance_BAR_TYPE]._differenceLbl, null, false);
				}
				else
				{
					NGUITools.SetActive(this._progressBarList[performance_BAR_TYPE]._difference_spr, false);
					this._progressBarList[performance_BAR_TYPE]._differenceLbl.text = string.Empty;
					this._progressBarList[performance_BAR_TYPE]._progressBar.SetSecondBarValue(num * this._progressBarMaxLength, 1f, 0f, true);
				}
			}
			else
			{
				this._progressBarList[performance_BAR_TYPE]._differenceLbl.text = string.Empty;
				this._progressBarList[performance_BAR_TYPE]._progressBar.SetSecondBarValue(num * this._progressBarMaxLength, 1f, 0f, true);
			}
		}
		recipe.savingUpgrades();
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x00084284 File Offset: 0x00082484
	private PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE GetPerfBarTypeFromEngineUpgradeCategory(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		switch (engineUpgradeCategory)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER;
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX;
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP;
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT;
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION;
		default:
			global::EB.Debug.LogError("No Performance Bar Type exist for engine upgrade category: " + engineUpgradeCategory.ToString(), new object[0]);
			return PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER;
		}
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x000842F0 File Offset: 0x000824F0
	private void TogglePurchaseButtons(bool visible)
	{
		bool flag = this.CanShowPrestigeButton();
		NGUITools.SetActive(this._prestigeButton, flag);
		NGUITools.SetActive(this._softCurrencyButton, !flag);
		NGUITools.SetActive(this._hardCurrencyButton, !flag);
		NGUITools.SetActive(this._freeButton, !flag);
		NGUITools.SetActive(this._gachaButton, !flag);
		if (flag)
		{
			return;
		}
		if (visible)
		{
			int num = Convert.ToInt32(this._softCurrencyLbl.text);
			if (num >= 0)
			{
				NGUITools.SetActive(this._softCurrencyLbl.transform.parent.transform.parent.gameObject, true);
			}
			if (TutorialManager.Instance.IsTutorialCompleted() && Setup.Instance.InventoryListener.NumFreePerformanceUpgrades > 0 && this.canUpgradeSelectedCategory)
			{
				NGUITools.SetActive(this._gachaButton, true);
				UIUtils.SetLabelContents(this._gachaButton, "gacha_label", Localizer.Format("ID_UI_PERF_GACHA_COUNT", new object[] { Setup.Instance.InventoryListener.NumFreePerformanceUpgrades }));
				NGUITools.SetActive(this._freeButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, false);
				NGUITools.SetActive(this._softCurrencyButton, false);
			}
			else if (!TutorialManager.Instance.IsTutorialCompleted())
			{
				bool flag2 = !this.HasUpgradedCar() && !this._tutorialFreeUpgradePurchased;
				NGUITools.SetActive(this._freeButton, flag2);
				NGUITools.SetActive(this._gachaButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, false);
				NGUITools.SetActive(this._softCurrencyButton, false);
			}
			else
			{
				NGUITools.SetActive(this._freeButton, false);
				NGUITools.SetActive(this._gachaButton, false);
				NGUITools.SetActive(this._hardCurrencyButton, true);
				NGUITools.SetActive(this._softCurrencyButton, true);
			}
		}
		else
		{
			Util.GetObjectExactMatch(base.gameObject, "DeliveryTime").SetActive(false);
			NGUITools.SetActive(this._softCurrencyLbl.transform.parent.transform.parent.gameObject, false);
		}
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
	private string GetSmallIconName(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		return engineUpgradeCategory.ToString().ToLower() + "_small";
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
	private string GetBigIconName(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		return engineUpgradeCategory.ToString().ToLower() + "_small";
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x00084500 File Offset: 0x00082700
	private bool HasUpgradedCar()
	{
		int[] engineUpgradeList = Profile.Instance.Recipe._engineUpgradeList;
		foreach (int num in engineUpgradeList)
		{
			if (num >= 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x00084544 File Offset: 0x00082744
	private void OnBackClicked()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 14)
		{
			base.StopAllCoroutines();
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
			global::EB.Sequence.Component.Activate(base.gameObject, "OnUpgradeBackClicked", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x0008459C File Offset: 0x0008279C
	private void OnPurchaseWithToken()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithToken();
			}
		}));
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x000845F0 File Offset: 0x000827F0
	private void OnPurchaseWithSoftCurrency()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithSoftCurrency();
			}
		}));
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x00084644 File Offset: 0x00082844
	private void OnPrestige()
	{
		CarDB.CarMetaData metaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		CarDB.CarMetaData prestigeCarMetaData = CarDB.GetCarMetaData(metaData.prestigeUpgradeList[(int)(Profile.Instance.Recipe.CarClass + 1)]);
		bool canPrestige = this.CanPrestige();
		bool isElite = Profile.Instance.Recipe.IsCurrentlyElite();
		PrestigeUI component = ScreenManager.Instance.OpenPopup("PrestigeUI", true).GetComponent<PrestigeUI>();
		if (component != null)
		{
			string text = string.Empty;
			if (canPrestige)
			{
				text = string.Empty;
			}
			else if (!this.FullyUpgraded())
			{
				text = "ID_UI_PRESTIGE_NO_UPGRADE_DESCRIPTION";
			}
			else if (!MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass + 1))
			{
				text = Localizer.Format("ID_UI_PRESTIGE_NO_UPGRADE_UNLOCK", new object[]
				{
					metaData.friendlyName,
					(int)(Profile.Instance.Recipe.CarClass + 2)
				});
				component.SetDescriptionLockedColor();
			}
			else
			{
				text = Localizer.Format("ID_UI_PRESTIGE_NO_UPGRADE_LICENSE", new object[] { metaData.friendlyName });
			}
			int prestigeHardCost = ((prestigeCarMetaData.hardCostSale <= 0) ? prestigeCarMetaData.hardCost : prestigeCarMetaData.hardCostSale);
			int prestigeSoftCost = ((prestigeCarMetaData.softCostSale <= 0) ? prestigeCarMetaData.softCost : prestigeCarMetaData.softCostSale);
			string text2 = Localizer.Format("ID_UI_PRESTIGE_SUBTITLE", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) });
			PopupScript.POPUP_TYPE popup_TYPE = ((!canPrestige || isElite) ? PopupScript.POPUP_TYPE.OK : PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD);
			int softXPReward = ((!canPrestige || isElite) ? 0 : Tuning.Instance.SoftCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass]);
			int hardXPReward = ((!canPrestige || isElite) ? 0 : Tuning.Instance.HardCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass]);
			string text3 = ((!canPrestige) ? "ID_UI_COMMON_OK" : ((!isElite) ? string.Format("{0:0}", prestigeHardCost) : "ID_UI_PRESTIGE_PROMOTE"));
			string text4 = string.Format("{0:0}", prestigeSoftCost);
			component.FromClass = (int)(Profile.Instance.Recipe.CarClass + 1);
			component.SetXPReward(softXPReward, hardXPReward);
			component.SetupLevelLabels();
			component.SetupCategoryCheckboxes(!canPrestige || isElite, Profile.Instance.Recipe, this._carEngineUpgrade);
			if (isElite)
			{
				component.SetupEliteLicense(Profile.Instance.Recipe.CurrentEliteLicense, (int)(Profile.Instance.Recipe.CarClass + 1));
				component.OverrideMainTexture();
			}
			if (canPrestige && !isElite)
			{
				component.SetupSalePrices(prestigeCarMetaData);
			}
			else
			{
				component.ToggleSaleBanners(false);
			}
			component.SetParameters("ID_UI_PRESTIGE_YOUR_CAR", text2, text, "ui_performanceupgrade/prestige_upgrade", 0, false, popup_TYPE, text3, text4, "ID_UI_COMMON_CANCEL", delegate(PopupScript.CALLBACK_BUTTON pressedButton)
			{
				if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE || pressedButton == PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE || (pressedButton == PopupScript.CALLBACK_BUTTON.OK && isElite && canPrestige))
				{
					GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
					if (gameObject != null)
					{
						ConfirmationUI component2 = gameObject.GetComponent<ConfirmationUI>();
						if (component2 != null)
						{
							component2.SetParameters("ID_UI_PRESTIGE_YOUR_CAR", Localizer.Format("ID_UI_PRESTIGE_CONFIRMATION", new object[] { metaData.friendlyName }), PopupScript.POPUP_TYPE.OK_CANCEL, delegate(PopupScript.CALLBACK_BUTTON confirmedPressedButton)
							{
								if (confirmedPressedButton == PopupScript.CALLBACK_BUTTON.OK)
								{
									if (pressedButton == PopupScript.CALLBACK_BUTTON.HARD_PURCHASE)
									{
										ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
										global::WalletListener.Instance.Debit(prestigeHardCost, "prestigeUpgrade", Tuning.Instance.HardCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass], SafeAction.Wrap<bool>(this, delegate(bool result)
										{
											this.TransactionInProgress = false;
											ScreenManager.Instance.EnableQueue = true;
											if (result)
											{
												this._audioEmitter.Play(this._purchaseHard);
												this.PurchasePrestigeUpgrade(0, prestigeHardCost, hardXPReward);
											}
											else
											{
												ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
											}
											ScreenManager.Instance.HideBlockingOperationUI();
										}));
									}
									else if (pressedButton == PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE)
									{
										ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
										this.StartCoroutine(Profile.Instance.DebitSoftCurrency(prestigeSoftCost, "prestigeUpgrade", Tuning.Instance.SoftCurPrestigeXpRewardPerCarClass[prestigeCarMetaData.carClass], SafeAction.Wrap<bool>(this, delegate(bool result)
										{
											if (result)
											{
												this._audioEmitter.Play(this._purchaseSoft);
												this.PurchasePrestigeUpgrade(prestigeSoftCost, 0, softXPReward);
											}
											else
											{
												ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
											}
											ScreenManager.Instance.HideBlockingOperationUI();
										})));
									}
									else if (isElite)
									{
										ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
										if (Hub.Instance.InventoryManager.GetCount(global::InventoryListener.EliteCarLicenseName) >= Profile.Instance.Recipe.RequiredEliteLicenses)
										{
											Hub.Instance.InventoryManager.UseItem(global::InventoryListener.EliteCarLicenseName, Profile.Instance.Recipe.RequiredEliteLicenses);
											this._audioEmitter.Play(this._purchaseSoft);
											this.PurchasePrestigeUpgrade(prestigeSoftCost, 0, softXPReward);
										}
										else
										{
											ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
										}
										ScreenManager.Instance.HideBlockingOperationUI();
									}
								}
							});
						}
					}
				}
				else if (pressedButton == PopupScript.CALLBACK_BUTTON.CLOSE)
				{
					ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
				}
			});
			if (canPrestige && !isElite)
			{
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.SOFT_PURCHASE, prestigeCarMetaData.softCost != -1);
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.HARD_PURCHASE, prestigeCarMetaData.hardCost != -1);
			}
			else if (canPrestige && isElite)
			{
				component.ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON.OK, false);
				component.TogglePrestigeIcon(PopupScript.CALLBACK_BUTTON.OK, true);
			}
			else
			{
				component.ToggleButton(PopupScript.CALLBACK_BUTTON.HARD_PURCHASE, true);
				component.ToggleCurrencyIcon(PopupScript.CALLBACK_BUTTON.OK, false);
			}
			component.SetupDescriptions(canPrestige && !isElite, metaData.friendlyName, Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_A", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_B", new object[] { (int)(Profile.Instance.Recipe.CarClass + 2) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_C", new object[] { (int)(Profile.Instance.Recipe.CarClass + 1) }), Localizer.Format("ID_UI_PRESTIGE_DESCRIPTION_D", new object[] { (int)(Profile.Instance.Recipe.CarClass + 1) }), "ID_UI_PRESTIGE_DESCRIPTION_E");
		}
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x00084B98 File Offset: 0x00082D98
	private void PurchasePrestigeUpgrade(int softPaid, int hardPaid, int xp)
	{
		NGUITools.SetActive(this._prestigeButton, false);
		Profile.Instance.Recipe.ResetAllEngineUpgrades();
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		int num = (int)(Profile.Instance.Recipe.CarClass + 1);
		this._carEngineUpgrade.PrestigeUpgradeCar(carMetaData.prestigeUpgradeList[num], (CarClass.CAR_CLASS)num);
		if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && TournamentManager.Instance.Latest.isTestTrackEvent)
		{
			TournamentCarUseTracker.Instance.SetCarProgress(Profile.Instance.ActiveCarId, 0);
		}
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["class"] = num;
		hashtable["soft"] = softPaid;
		hashtable["hard"] = hardPaid;
		hashtable["isElite"] = Profile.Instance.Recipe.IsCurrentlyElite();
		hashtable["xp"] = xp;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		Telemetry.Event("custom/prestige_purchased", 1, hashtable);
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x00084D20 File Offset: 0x00082F20
	private void DoPurchaseWithSoftCurrency()
	{
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num);
		int num2 = Economy.CalculateXPForSoftSpent(softCurrency, true);
		base.StartCoroutine(Profile.Instance.DebitSoftCurrency(softCurrency, upgradeAttributes._description, num2, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				this._audioEmitter.Play(this._purchaseSoft);
				if (this._currentUpgradeIndex >= Tuning.Instance.UpgradeDeliveryStartIndex)
				{
					upgradeAttributes._deliveryTime = Tuning.Instance.GetDeliveryTime(this._currentUpgradeIndex);
				}
				if (upgradeAttributes._deliveryTime > 0)
				{
					ScreenManager.Instance.OpenPopup("DeliveryTimeUI", true);
					if (upgradeAttributes.StartDeliveryTime == 0)
					{
						upgradeAttributes.StartDeliveryTime = global::EB.Time.Now;
					}
					GameObject objectExactMatch = Util.GetObjectExactMatch(this.transform.parent.gameObject, "DeliveryTimeUI");
					DeliveryTimeUI deliveryTimeUI = Util.FindComponent<DeliveryTimeUI>(objectExactMatch);
					deliveryTimeUI.upgradeAttributes = upgradeAttributes;
					deliveryTimeUI._itemIndex = this._currentUpgradeIndex;
					deliveryTimeUI._SelectedCategory = this._currentSelectedCategory;
					deliveryTimeUI.isWaitingCallback = SafeAction.Wrap<bool>(this, delegate(bool waiting)
					{
						if (waiting)
						{
							this.RefreshScreen(this._currentSelectedCategory, false, true);
						}
					});
					this.RefreshScreen(this._currentSelectedCategory, false, true);
					this.TransactionInProgress = false;
				}
				else
				{
					this.UpgradeCar(this._currentSelectedCategory);
					this.TransactionInProgress = false;
				}
				this.PurchaseTelemetry(upgradeAttributes, true, false, false);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				this.TransactionInProgress = false;
			}
		})));
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x00084DE4 File Offset: 0x00082FE4
	private void DoPurchaseWithToken()
	{
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		Hub.Instance.InventoryManager.UseItem("pu", 1);
		UserGuideManager.Instance.ResetDisplayedGuideList();
		this._audioEmitter.Play(this._purchaseHard);
		this.UpgradeCar(this._currentSelectedCategory);
		this.PurchaseTelemetry(upgradeAttributes, false, false, true);
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x00084E60 File Offset: 0x00083060
	private void PurchaseTelemetry(CarEngineUpgrade.UpgradeAttributes upgradeData, bool softPaid, bool hardPaid, bool gachaTokenPaid)
	{
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["class"] = Profile.Instance.Recipe.CarClass;
		hashtable["type"] = this._currentSelectedCategory;
		hashtable["index"] = this._currentUpgradeIndex;
		hashtable["soft"] = ((!softPaid) ? 0 : Mathf.RoundToInt((float)upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num)));
		hashtable["hard"] = ((!hardPaid) ? 0 : Mathf.RoundToInt((float)upgradeData.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num)));
		hashtable["gacha"] = ((!gachaTokenPaid) ? 0 : 1);
		hashtable["delivery"] = ((!softPaid) ? 0 : upgradeData._deliveryTime);
		hashtable["eliteCostMultiplier"] = num;
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		int num2 = 0;
		if (softPaid)
		{
			num2 += Economy.CalculateXPForSoftSpent(upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num), true);
		}
		if (hardPaid)
		{
			num2 += Economy.CalculateXPForEngineUpgradeHardSpent(upgradeData, this._currentUpgradeIndex, true);
		}
		hashtable["xp"] = num2;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		Telemetry.Event("custom/pu_purchased", 1, hashtable);
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x00085088 File Offset: 0x00083288
	private void OnPurchaseWithHardCurrency()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._fadePanel, false);
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_UPGRADE_CONFIRM_TITLE", "ID_UI_UPGRADE_CONFIRM_DESC", true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			NGUITools.SetActive(this._fadePanel, true);
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseWithHardCurrency();
			}
		}));
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x000850DC File Offset: 0x000832DC
	private void DoPurchaseWithHardCurrency()
	{
		ScreenManager.Instance.EnableQueue = false;
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		float num = 0f;
		if (Profile.Instance.Recipe.IsCurrentlyElite())
		{
			num = Tuning.Instance.EliteCarUpgradeDiscount;
		}
		int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, this._currentUpgradeIndex, num);
		int num2 = Economy.CalculateXPForEngineUpgradeHardSpent(upgradeAttributes, this._currentUpgradeIndex, true);
		global::WalletListener.Instance.Debit(hardCurrency, upgradeAttributes._description, num2, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				UserGuideManager.Instance.ResetDisplayedGuideList();
				this._audioEmitter.Play(this._purchaseHard);
				this.UpgradeCar(this._currentSelectedCategory);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
				this.TransactionInProgress = false;
			}
			ScreenManager.Instance.EnableQueue = true;
			this.PurchaseTelemetry(upgradeAttributes, false, true, false);
		}));
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x000851B0 File Offset: 0x000833B0
	private void OnDeliverNow()
	{
		this.TransactionInProgress = true;
		CarEngineUpgrade.UpgradeAttributes upgradeAttributes = this._carEngineUpgrade.GetUpgradeDetails(this._currentSelectedCategory, this._currentUpgradeIndex) as CarEngineUpgrade.UpgradeAttributes;
		int deliveryCost = Tuning.Instance.GetDeliveryCost(this._currentUpgradeIndex);
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
		global::WalletListener.Instance.Debit(deliveryCost, "upgradetime", -1, SafeAction.Wrap<bool>(this, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["type"] = this._currentSelectedCategory;
				hashtable["index"] = this._currentUpgradeIndex;
				hashtable["hard"] = deliveryCost;
				hashtable["remaining"] = Profile.Instance.TimeToDelivery(upgradeAttributes.StartDeliveryTime + upgradeAttributes._deliveryTime);
				hashtable["xp"] = Economy.CalculateXPForHardSpent(deliveryCost, true);
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("custom/deliver", 1, hashtable);
				CarDB.Recipe recipe = Profile.Instance.Recipe;
				recipe._upgradeTimesList[(int)this._currentSelectedCategory] = global::EB.Time.Now;
				Profile.Instance.Recipe = recipe;
				Profile.Instance.Recipe.savingUpgrades();
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			this.TransactionInProgress = false;
			ScreenManager.Instance.HideBlockingOperationUI();
		})));
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x0008524C File Offset: 0x0008344C
	private void OnPurchaseForFree()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		NGUITools.SetActive(this._freeButton, false);
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			this._tutorialFreeUpgradePurchased = true;
		}
		this.UpgradeCar(this._currentSelectedCategory);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnFreeUpgrade", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x0000E400 File Offset: 0x0000C600
	private void OnRedeemToken()
	{
		if (this._lockPanel.activeSelf)
		{
			return;
		}
		this.UpgradeCar(this._currentSelectedCategory);
		this.TogglePurchaseButtons(true);
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0000E426 File Offset: 0x0000C626
	private void ToggleUpgradeIsWaitingDelivery(bool isBeingDelivering)
	{
		this.TogglePurchaseButtons(!isBeingDelivering);
		this._deliveryTime.SetActive(isBeingDelivering);
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x000852B4 File Offset: 0x000834B4
	private void Update()
	{
		if (this._UpdateDeliveryTime)
		{
			int currentSelectedCategory = (int)this._currentSelectedCategory;
			if (Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory] != 0)
			{
				this._UpdateDeliveryTime = false;
				base.StartCoroutine(this.DeliveryTimeUpdate());
				int num = Profile.Instance.TimeToDelivery(Profile.Instance.Recipe._upgradeTimesList[currentSelectedCategory]);
				if (num < 0)
				{
					num = 0;
				}
				UIUtils.SetLabelContents(this._deliveryTimeLabel.gameObject, Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TIME", new object[] { Localizer.FormatTime(num, true) }));
			}
		}
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x0008534C File Offset: 0x0008354C
	private IEnumerator DeliveryTimeUpdate()
	{
		yield return new WaitForSeconds(1f);
		this._UpdateDeliveryTime = true;
		yield break;
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x0000E43E File Offset: 0x0000C63E
	private void OnOpenLevelUpUI()
	{
		NGUITools.SetActive(this._fadePanel, false);
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x0000E44C File Offset: 0x0000C64C
	private void OnCloseLevelUpUI()
	{
		NGUITools.SetActive(this._fadePanel, true);
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x00085368 File Offset: 0x00083568
	public void UpgradeCar(CarDB.ENGINE_UPGRADE_CATEGORY _currentSelectedCategory)
	{
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)_currentSelectedCategory];
		int num2 = this._carEngineUpgrade.TotalUpgrades(_currentSelectedCategory);
		int num3 = num + 1;
		if (num3 >= num2)
		{
			return;
		}
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		recipe.SetUpgrade(_currentSelectedCategory, num3);
		AchievementManager.AddPurchasedEngineUpgrade();
		this._carEngineUpgrade.gameObject.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		Profile.Instance.Recipe = recipe;
		this._audioEmitter.Play(this._equipUpgrade);
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x0000E45A File Offset: 0x0000C65A
	private void OnRecipeChange()
	{
		this.RefreshScreen(this._currentSelectedCategory, true, true);
		this.TransactionInProgress = false;
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x000853EC File Offset: 0x000835EC
	private bool CanShowPrestigeButton()
	{
		return !(this._carEngineUpgrade == null) && Profile.Instance.Recipe.CarClass != (CarClass.CAR_CLASS)(Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length - 1) && Profile.Instance.Recipe._engineUpgradeList[(int)this._currentSelectedCategory] >= this._carEngineUpgrade.TotalUpgrades(this._currentSelectedCategory) - 1;
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0008546C File Offset: 0x0008366C
	private bool CanPrestige()
	{
		return !(this._carEngineUpgrade == null) && Profile.Instance.Recipe.CarClass != (CarClass.CAR_CLASS)(Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length - 1) && MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass + 1) && this.FullyUpgraded() && (!Profile.Instance.Recipe.IsCurrentlyElite() || Profile.Instance.Recipe.EliteLicenseComplete());
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x00085514 File Offset: 0x00083714
	private bool FullyUpgraded()
	{
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (Profile.Instance.Recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] < this._carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x0000E471 File Offset: 0x0000C671
	private void OnTournamentXPScore(int score)
	{
		base.StartCoroutine(this.AnimateTournamentXp(score));
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x000855A8 File Offset: 0x000837A8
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

	// Token: 0x0400152F RID: 5423
	public GameObject _scrollListItem;

	// Token: 0x04001530 RID: 5424
	public GameObject _animBGPrefab;

	// Token: 0x04001531 RID: 5425
	public UILabel _titleLbl;

	// Token: 0x04001532 RID: 5426
	public UILabel _descriptionLbl;

	// Token: 0x04001533 RID: 5427
	public UILabel _softCurrencyLbl;

	// Token: 0x04001534 RID: 5428
	public UILabel _hardCurrencyLbl;

	// Token: 0x04001535 RID: 5429
	public UILabel _upgradeLevelLbl;

	// Token: 0x04001536 RID: 5430
	public UILabel _upgradeLevelLblCurrent;

	// Token: 0x04001537 RID: 5431
	public UISprite _perfUpgradeSpr;

	// Token: 0x04001538 RID: 5432
	public UILabel _softXPRewardLbl;

	// Token: 0x04001539 RID: 5433
	public UILabel _hardXPRewardLbl;

	// Token: 0x0400153A RID: 5434
	public UILabel _softDeliveryLbl;

	// Token: 0x0400153B RID: 5435
	public UILabel _hardDeliveryLbl;

	// Token: 0x0400153C RID: 5436
	public UILabel _deliverNowXPRewardLbl;

	// Token: 0x0400153D RID: 5437
	private Color _greenColor;

	// Token: 0x0400153E RID: 5438
	private Color _redColor;

	// Token: 0x0400153F RID: 5439
	public GameObject _gripBar;

	// Token: 0x04001540 RID: 5440
	public GameObject _powerBar;

	// Token: 0x04001541 RID: 5441
	public GameObject _weightBar;

	// Token: 0x04001542 RID: 5442
	public GameObject _gearboxBar;

	// Token: 0x04001543 RID: 5443
	public GameObject _suspensionBar;

	// Token: 0x04001544 RID: 5444
	public GameObject _deliveryTime;

	// Token: 0x04001545 RID: 5445
	public AudioEvent _purchaseSoft;

	// Token: 0x04001546 RID: 5446
	public AudioEvent _purchaseHard;

	// Token: 0x04001547 RID: 5447
	public AudioEvent _equipUpgrade;

	// Token: 0x04001548 RID: 5448
	public float tournamentXpHoldTime = 1f;

	// Token: 0x04001549 RID: 5449
	private Dictionary<PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE, PerformanceUpgradeUI.ProgressBarItem> _progressBarList = new Dictionary<PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE, PerformanceUpgradeUI.ProgressBarItem>();

	// Token: 0x0400154A RID: 5450
	private ScrollListPanel _scrollBar;

	// Token: 0x0400154B RID: 5451
	private CarEngineUpgrade _carEngineUpgrade;

	// Token: 0x0400154C RID: 5452
	private CarDB.ENGINE_UPGRADE_CATEGORY _currentSelectedCategory;

	// Token: 0x0400154D RID: 5453
	private int _currentUpgradeIndex;

	// Token: 0x0400154E RID: 5454
	private bool _ignoreAnimCallbacks;

	// Token: 0x0400154F RID: 5455
	private List<ScrollListItemPerformanceUpgrade> _scrollItemList = new List<ScrollListItemPerformanceUpgrade>();

	// Token: 0x04001550 RID: 5456
	private float _progressBarMaxLength;

	// Token: 0x04001551 RID: 5457
	private UITexture _thumbnail;

	// Token: 0x04001552 RID: 5458
	private AudioEmitter _audioEmitter;

	// Token: 0x04001553 RID: 5459
	private UILabel _deliveryTimeLabel;

	// Token: 0x04001554 RID: 5460
	private GameObject _animBG;

	// Token: 0x04001555 RID: 5461
	private GameObject _topInfo;

	// Token: 0x04001556 RID: 5462
	private GameObject _iconBox;

	// Token: 0x04001557 RID: 5463
	private GameObject _upgradeLevel;

	// Token: 0x04001558 RID: 5464
	private GameObject _specBox;

	// Token: 0x04001559 RID: 5465
	private GameObject _softCurrencyButton;

	// Token: 0x0400155A RID: 5466
	private GameObject _hardCurrencyButton;

	// Token: 0x0400155B RID: 5467
	private GameObject _hardSaleBanner;

	// Token: 0x0400155C RID: 5468
	private GameObject _softSaleBanner;

	// Token: 0x0400155D RID: 5469
	private GameObject _prestigeButton;

	// Token: 0x0400155E RID: 5470
	private GameObject _freeButton;

	// Token: 0x0400155F RID: 5471
	private GameObject _gachaButton;

	// Token: 0x04001560 RID: 5472
	private GameObject _scrollBarBG;

	// Token: 0x04001561 RID: 5473
	private GameObject _fadePanel;

	// Token: 0x04001562 RID: 5474
	private UITexture _gachaTexture;

	// Token: 0x04001563 RID: 5475
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x04001564 RID: 5476
	private bool _isAnimatingInComplete;

	// Token: 0x04001565 RID: 5477
	private bool _UpdateDeliveryTime = true;

	// Token: 0x04001566 RID: 5478
	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();

	// Token: 0x04001567 RID: 5479
	private List<AnimatePosition> _positionAnimations = new List<AnimatePosition>();

	// Token: 0x04001568 RID: 5480
	public UILabel deliveryTimeLabel;

	// Token: 0x04001569 RID: 5481
	private GameObject _lockPanel;

	// Token: 0x0400156A RID: 5482
	private UIPanel _purchasePanel;

	// Token: 0x0400156B RID: 5483
	private int _currentlyLockedCategory;

	// Token: 0x0400156C RID: 5484
	private GameObject _tournamentXp;

	// Token: 0x0400156D RID: 5485
	public float _fadeTimeWhenLocked = 0.5f;

	// Token: 0x0400156E RID: 5486
	public bool _scaleGlowOnAnimation;

	// Token: 0x0400156F RID: 5487
	internal CarDB.ENGINE_UPGRADE_CATEGORY PartDelivered;

	// Token: 0x04001570 RID: 5488
	private bool _tutorialFreeUpgradePurchased;

	// Token: 0x04001571 RID: 5489
	private bool _transactionInProgress;

	// Token: 0x02000302 RID: 770
	public enum PERFORMANCE_BAR_TYPE
	{
		// Token: 0x04001574 RID: 5492
		GRIP,
		// Token: 0x04001575 RID: 5493
		POWER,
		// Token: 0x04001576 RID: 5494
		WEIGHT,
		// Token: 0x04001577 RID: 5495
		GEARBOX,
		// Token: 0x04001578 RID: 5496
		SUSPENSION
	}

	// Token: 0x02000303 RID: 771
	private struct ProgressBarItem
	{
		// Token: 0x04001579 RID: 5497
		public UILabel _differenceLbl;

		// Token: 0x0400157A RID: 5498
		public UILabel _value;

		// Token: 0x0400157B RID: 5499
		public ProgressBar _progressBar;

		// Token: 0x0400157C RID: 5500
		public GameObject _difference_spr;
	}
}
