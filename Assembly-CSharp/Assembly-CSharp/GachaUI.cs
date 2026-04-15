using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002A4 RID: 676
public class GachaUI : MonoBehaviour
{
	// Token: 0x06001101 RID: 4353 RVA: 0x0006CA68 File Offset: 0x0006AC68
	public void SetSelectedTable(GachaTableItem newSelection)
	{
		List<GachaTableItem> list = this.tableItems.FindAll((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected && item != newSelection);
		foreach (GachaTableItem gachaTableItem in list)
		{
			gachaTableItem.Selected = GachaTableItem.Selection.Unselected;
		}
		if (newSelection != null)
		{
			this.DisableInteractionForSpinner(true);
			this.SetSpinnerBgState(false);
			if (this.showConfirmationPopUp)
			{
				this.ConfirmPurchase();
			}
			else
			{
				this.DoPurchase();
			}
		}
		else
		{
			this.DisableInteractionForSpinner(false);
			this.SetSpinnerBgState(true);
		}
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x0006CB30 File Offset: 0x0006AD30
	public void OnClosingResultsUi()
	{
		GachaTableItem gachaTableItem = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		if (gachaTableItem != null)
		{
			gachaTableItem.RefreshCost();
		}
		this.SetSelectedTable(null);
		this.ToggleTopBarUI(true);
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x0006CB88 File Offset: 0x0006AD88
	private void Awake()
	{
		this.showConfirmationPopUp = Tuning.Instance.ShowGachaConfirmationPopUp;
		this.showInfoUI = Tuning.Instance.ShowGachaInfoPopUp;
		CarStatsDisplayHelper.Instance.Init();
		this.cr = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
		this.cr.DisableInput();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "GachaAttractHolder");
		GameObject gameObject = NGUITools.AddChild(objectExactMatch, this.gachaAttractItemPrefab);
		this.gachaAttract = Util.FindComponent<GachaSpinner>(gameObject);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "GachaSpinnerHolder");
		this.spinnerBg = Util.FindComponent<UISlicedSprite>(objectExactMatch2);
		this.spinnerBgAlphaLerp = Util.FindComponent<LerpAlphaAnimation>(objectExactMatch2);
		this.spinnerBgAlphaMax = this.spinnerBg.alpha;
		GameObject gameObject2 = NGUITools.AddChild(objectExactMatch2, this.gachaSpinnerItemPrefab);
		this.gachaSpinner = Util.FindComponent<GachaSpinner>(gameObject2);
		this.SetSpinnerBgState(true);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "GachaScrollerHolder");
		this.scrollerBg = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		this.scrollerBgAlphaLerp = Util.FindComponent<LerpAlphaAnimation>(objectExactMatch3);
		this.scrollerBgAlphaMax = this.scrollerBg.alpha;
		GameObject gameObject3 = NGUITools.AddChild(objectExactMatch3, this.gachaScrollerItemPrefab);
		this.gachaScroller = Util.FindComponent<GachaSpinner>(gameObject3);
		this.SetSpinnerBgState(true);
		this._waitingForServer = !FastGachaManager.Instance.IsReady();
		if (this._waitingForServer)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		}
		this.topBarUi = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		this.audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		this.ToggleTopBarGachaBar(true);
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Info_btn");
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(objectExactMatch4);
		uibuttonTextureOnClick.onButtonClick += this.OnInfoClicked;
		if (!Profile.Instance.ShowedGachaInfoUI && this.showInfoUI)
		{
			ScreenManager.Instance.OpenPopup("GachaInfoUI", true);
			Profile.Instance.ShowedGachaInfoUI = true;
		}
		this.topBarUi.ToggleGachaSaleBanner(false);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGachaStart", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0000CAC3 File Offset: 0x0000ACC3
	private void OnInfoClicked(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("GachaInfoUI", true);
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0000CAD6 File Offset: 0x0000ACD6
	private void ToggleTopBarGachaBar(bool enabled)
	{
		if (this.topBarUi != null)
		{
			this.topBarUi.ToggleGachaBar(enabled);
		}
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x0000CAF5 File Offset: 0x0000ACF5
	private void ToggleTopBarUI(bool enable)
	{
		if (this.topBarUi != null)
		{
			this.topBarUi.ToggleTopBar(enable);
		}
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x0006CDAC File Offset: 0x0006AFAC
	private void Update()
	{
		if (this.waitingToBuildTables && FastGachaManager.Instance.IsReady())
		{
			if (this._waitingForServer)
			{
				this._waitingForServer = false;
				ScreenManager.Instance.HideBlockingOperationUI();
			}
			this.waitingToBuildTables = false;
			this.BuildTables();
			List<string> attractImages = FastGachaManager.Instance.GetAttractImages("base");
			if (attractImages != null)
			{
				this.gachaAttract.SetAttractImages(attractImages);
				this.UpdateJackpotData();
			}
			else
			{
				global::EB.Debug.LogError("How can the gacha manager be ready if attract images is null ?!???", new object[0]);
			}
			if (this.gachaScroller)
			{
				this.gachaScroller.UpdateAttractImages("base");
			}
		}
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x0006CE5C File Offset: 0x0006B05C
	private void OnBackClicked()
	{
		if (this.allowBack)
		{
			this.topBarUi.checkSoftCurrency = true;
			this.topBarUi.checkCarTokenCurrency = true;
			ScreenManager.Instance.EnableQueue = true;
			this.cr.EnableInput();
			this.gachaAttract.Exit();
			this.gachaSpinner.Exit();
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				if (!ScreenManager.Instance.IsScreenOpen("PerformanceUpgradeUI"))
				{
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
				}
				ScreenManager.Instance.CloseScreen();
				this.ToggleTopBarGachaBar(false);
			}));
			if (CheckForSale.SaleOn())
			{
				this.topBarUi.ToggleGachaSaleBanner(true);
			}
		}
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x0006CEEC File Offset: 0x0006B0EC
	private void BuildTables()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "GachaTableHolder");
		this.tableItems = new List<GachaTableItem>();
		for (int i = 0; i < this.GachaTablesCount; i++)
		{
			GachaBox box = FastGachaManager.Instance.GetBox("base", i);
			if (box == null)
			{
				break;
			}
			GameObject gameObject = NGUITools.AddChild(objectExactMatch, this.gachaTableItemPrefab);
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.x += this.gachaTableItemOffset.x * (float)(i % 2);
			localPosition.y -= this.gachaTableItemOffset.y * (float)(i / 2);
			gameObject.transform.localPosition = localPosition;
			gameObject.name = this.gachaTableItemPrefab.name + " " + i;
			GachaTableItem gachaTableItem = Util.FindComponent<GachaTableItem>(gameObject);
			gachaTableItem.gachaUI = this;
			gachaTableItem.SetData(box);
			this.tableItems.Add(gachaTableItem);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "BoxNumber");
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch2);
			uilabel.text = (i + 1).ToString();
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Texture");
			Animation animation = Util.FindComponent<Animation>(objectExactMatch3);
			animation.AddClip(this.tableAnimations[i], this.tableAnimations[i].name);
			animation.clip = this.tableAnimations[i];
		}
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x0006D05C File Offset: 0x0006B25C
	private CarDB.CarMetaData GetCarMd(string path)
	{
		string text = "ui_thumbnails/";
		if (!path.StartsWith(text))
		{
			return null;
		}
		string text2 = path.Substring(text.Length);
		string text3 = "_large";
		if (text2.EndsWith(text3))
		{
			text2 = text2.Substring(0, text2.Length - text3.Length);
		}
		return CarDB.GetCarMetaData(text2);
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x0006D0B8 File Offset: 0x0006B2B8
	private void UpdateJackpotData()
	{
		UIWidget component = Util.GetObjectExactMatch(base.gameObject, "IconMaxPi").GetComponent<UIWidget>();
		component.color = Tuning.Instance.TierColors[Tuning.Instance.TierColors.Length - 1];
		List<string> attractImages = FastGachaManager.Instance.GetAttractImages("base");
		foreach (string text in attractImages)
		{
			CarDB.CarMetaData carMd = this.GetCarMd(text);
			if (carMd != null)
			{
				UIWidget component2 = Util.GetObjectExactMatch(base.gameObject, "IconPi").GetComponent<UIWidget>();
				int num = carMd.carClass;
				num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
				component2.color = Tuning.Instance.TierColors[num];
				UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "PiLabel").GetComponent<UILabel>();
				component3.text = CarStatsDisplayHelper.Instance.GetStockPI(carMd.name).ToString();
				UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "MaxPiLabel").GetComponent<UILabel>();
				component4.text = CarStatsDisplayHelper.Instance.GetMaxPI(carMd).ToString();
				if (!carMd.isLegendary)
				{
					GameObject objectExactMatch = Util.GetObjectExactMatch(this.gachaAttract.gameObject, "HeroCarLabel");
					NGUITools.SetActive(objectExactMatch, false);
					GameObject objectExactMatch2 = Util.GetObjectExactMatch(this.gachaAttract.gameObject, "HeroTagBG");
					NGUITools.SetActive(objectExactMatch2, false);
					GameObject objectExactMatch3 = Util.GetObjectExactMatch(this.gachaAttract.gameObject, "Glow");
					NGUITools.SetActive(objectExactMatch3, false);
				}
			}
		}
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x0006D29C File Offset: 0x0006B49C
	public void UpdatePILabels(string attractImage)
	{
		CarDB.CarMetaData carMd = this.GetCarMd(attractImage);
		if (carMd != null)
		{
			UILabel component = Util.GetObjectExactMatch(base.gameObject, "PiLabel").GetComponent<UILabel>();
			component.text = CarStatsDisplayHelper.Instance.GetStockPI(carMd.name).ToString();
			UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "MaxPiLabel").GetComponent<UILabel>();
			component2.text = CarStatsDisplayHelper.Instance.GetMaxPI(carMd).ToString();
		}
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x0006D31C File Offset: 0x0006B51C
	private void ConfirmPurchase()
	{
		GachaTableItem gachaTableItem = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		if (gachaTableItem == null)
		{
			return;
		}
		if (ScreenManager.Instance.GetActivePopup() != null)
		{
			this.SetSelectedTable(null);
			return;
		}
		string @string = Localizer.GetString("ID_UI_GACHA_PURCHASE_NAME");
		string text = Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { @string });
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", text, true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON btn)
		{
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				if (btn == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.DoPurchase();
				}
				else
				{
					this.SetSelectedTable(null);
				}
			}));
		}));
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0006D3C0 File Offset: 0x0006B5C0
	private void DoPurchase()
	{
		GachaTableItem selected = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		this.selectedTable = selected.gameObject;
		if (selected == null)
		{
			return;
		}
		string text = "gachaspin_" + selected._box.Index;
		switch (selected.Selected)
		{
		case GachaTableItem.Selection.SelectedHard:
		{
			int cost2 = selected._box.HardCurrency.Cost;
			ScreenManager.Instance.EnableQueue = false;
			if (Profile.Instance.HardCurrency >= cost2)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
				this.RequestServerPick("base", selected._box.Name, 0, "hc");
			}
			else
			{
				this.SetSelectedTable(null);
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			break;
		}
		case GachaTableItem.Selection.SelectedSoft:
		{
			int cost = selected._box.SoftCurrency.Cost;
			ScreenManager.Instance.EnableQueue = false;
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
			base.StartCoroutine(Profile.Instance.DebitSoftCurrency(cost, text, 0, SafeAction.Wrap<bool>(this, delegate(bool result)
			{
				if (result)
				{
					Coroutines.NextFrame(SafeAction.Wrap(this, delegate
					{
						this.RequestServerPick("base", selected._box.Name, cost, "sc");
					}));
				}
				else
				{
					ScreenManager.Instance.HideBlockingOperationUI();
					this.SetSelectedTable(null);
					ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
					ScreenManager.Instance.EnableQueue = true;
				}
			})));
			break;
		}
		case GachaTableItem.Selection.SelectedTokens:
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
			this.RequestServerPick("base", selected._box.Name, 0, "token");
			break;
		default:
			global::EB.Debug.LogError("GachaUI > DoPurchase > Unhandled selection: " + selected.Selected.ToString(), new object[0]);
			break;
		}
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0006D5E4 File Offset: 0x0006B7E4
	private void DoSpin()
	{
		if (this.gachaSpinner.state == GachaSpinner.State.Spinning)
		{
			this.gachaSpinner.SkipAnimation();
			return;
		}
		GachaTableItem gachaTableItem = this.tableItems.Find((GachaTableItem item) => item.Selected != GachaTableItem.Selection.Unselected);
		this.selectedTable = gachaTableItem.gameObject;
		if (gachaTableItem == null)
		{
			return;
		}
		this.gachaSpinner.StartCenterSpinning("base", gachaTableItem._box.Index, new global::EB.Action(this.HandleSpinAnimationComplete), new global::EB.Action(this.HandleMoveIconAnimationStart));
		this.ToggleTopBarUI(false);
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x0000CB14 File Offset: 0x0000AD14
	private void RequestServerPick(string group, string box, int softPaid, string payment)
	{
		this.topBarUi.checkSoftCurrency = false;
		this.topBarUi.checkCarTokenCurrency = false;
		FastGachaManager.Instance.DoGachaPick(group, box, softPaid, payment, delegate(FastGachaManager.GachaResult result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result != null)
			{
				this.gachaSpinner.SetSpinResult(result);
				this.DoSpin();
			}
			else
			{
				this.gachaSpinner.Exit();
				ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					this.SetSelectedTable(null);
				});
				ScreenManager.Instance.EnableQueue = true;
			}
		});
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x0006D68C File Offset: 0x0006B88C
	private void HandleSpinAnimationComplete()
	{
		if (!string.IsNullOrEmpty(this.gachaSpinner.GetSpinResult().carName) && this.audioEmitter != null && this.carPrizeAudioEvent != null)
		{
			this.audioEmitter.Play(this.carPrizeAudioEvent);
		}
		this.gachaSpinner.SetSpinResult(null);
		this.topBarUi.checkSoftCurrency = true;
		this.topBarUi.checkCarTokenCurrency = true;
		ScreenManager.Instance.EnableQueue = true;
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x0000CB49 File Offset: 0x0000AD49
	private void HandleMoveIconAnimationStart()
	{
		if (this.audioEmitter != null && this.prizeAudioEvent != null)
		{
			this.audioEmitter.Play(this.prizeAudioEvent);
		}
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0006D718 File Offset: 0x0006B918
	private void SetSpinnerBgState(bool isVisible)
	{
		this.spinnerBgAlphaLerp.startPoint = this.spinnerBg.alpha;
		this.spinnerBgAlphaLerp.endPoint = ((!isVisible) ? 0f : this.spinnerBgAlphaMax);
		this.spinnerBgAlphaLerp.BeginAnimation();
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x0006D768 File Offset: 0x0006B968
	private void DisableInteractionForSpinner(bool isSpinning)
	{
		this.allowBack = !isSpinning;
		this.gachaAttract.paused = isSpinning;
		foreach (GachaTableItem gachaTableItem in this.tableItems)
		{
			gachaTableItem.SetInteractive(!isSpinning);
		}
		if (this.topBarUi != null)
		{
			this.topBarUi.ToggleEnableBackButton(!isSpinning);
		}
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x0000CB7F File Offset: 0x0000AD7F
	private void OnDestroy()
	{
		CarStatsDisplayHelper.Instance.Deinit();
	}

	// Token: 0x04001212 RID: 4626
	public int GachaTablesCount = 4;

	// Token: 0x04001213 RID: 4627
	public GameObject gachaTableItemPrefab;

	// Token: 0x04001214 RID: 4628
	public GameObject gachaSpinnerItemPrefab;

	// Token: 0x04001215 RID: 4629
	public GameObject gachaAttractItemPrefab;

	// Token: 0x04001216 RID: 4630
	public GameObject gachaScrollerItemPrefab;

	// Token: 0x04001217 RID: 4631
	public Vector2 gachaTableItemOffset;

	// Token: 0x04001218 RID: 4632
	public AudioEvent prizeAudioEvent;

	// Token: 0x04001219 RID: 4633
	public AudioEvent carPrizeAudioEvent;

	// Token: 0x0400121A RID: 4634
	public GameObject selectedTable;

	// Token: 0x0400121B RID: 4635
	private CameraRotation cr;

	// Token: 0x0400121C RID: 4636
	private bool waitingToBuildTables = true;

	// Token: 0x0400121D RID: 4637
	private List<GachaTableItem> tableItems;

	// Token: 0x0400121E RID: 4638
	private GachaSpinner gachaAttract;

	// Token: 0x0400121F RID: 4639
	private GachaSpinner gachaSpinner;

	// Token: 0x04001220 RID: 4640
	private GachaSpinner gachaScroller;

	// Token: 0x04001221 RID: 4641
	private TopBarUI topBarUi;

	// Token: 0x04001222 RID: 4642
	private UISlicedSprite spinnerBg;

	// Token: 0x04001223 RID: 4643
	private LerpAlphaAnimation spinnerBgAlphaLerp;

	// Token: 0x04001224 RID: 4644
	private float spinnerBgAlphaMax;

	// Token: 0x04001225 RID: 4645
	public AnimationClip[] tableAnimations = new AnimationClip[4];

	// Token: 0x04001226 RID: 4646
	private bool showConfirmationPopUp;

	// Token: 0x04001227 RID: 4647
	private bool showInfoUI;

	// Token: 0x04001228 RID: 4648
	private bool allowBack = true;

	// Token: 0x04001229 RID: 4649
	private UISlicedSprite scrollerBg;

	// Token: 0x0400122A RID: 4650
	private LerpAlphaAnimation scrollerBgAlphaLerp;

	// Token: 0x0400122B RID: 4651
	private float scrollerBgAlphaMax;

	// Token: 0x0400122C RID: 4652
	private AudioEmitter audioEmitter;

	// Token: 0x0400122D RID: 4653
	private bool _waitingForServer;
}
