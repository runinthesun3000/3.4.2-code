using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200031B RID: 795
public class RaceWarsChallengePopupUI : MonoBehaviour
{
	// Token: 0x060014A9 RID: 5289 RVA: 0x000889BC File Offset: 0x00086BBC
	private void Awake()
	{
		this._useOneFuelBtn = Util.GetObjectExactMatch(base.gameObject, "Button_UseOneFuel");
		this._footerButtons[0] = this._useOneFuelBtn;
		this._doubleNOSBtn = Util.GetObjectExactMatch(base.gameObject, "Button_DoubleNOS");
		this._footerButtons[1] = this._doubleNOSBtn;
		this._superNOSBtn = Util.GetObjectExactMatch(base.gameObject, "Button_SuperNOS");
		this._footerButtons[2] = this._superNOSBtn;
		this._footerHolder = Util.GetObjectExactMatch(base.gameObject, "ButtonsFooter");
		this._raceButton = Util.GetObjectExactMatch(base.gameObject, "Button_Race");
		this._globalHolder = Util.GetObjectExactMatch(base.gameObject, "Layer1");
		this._myCarsHolder = Util.GetObjectExactMatch(base.gameObject, "CarSelectSlider");
		this._opponentsHolder = Util.GetObjectExactMatch(base.gameObject, "OpponentsSlider");
		this._bonusStampHolder = Util.GetObjectExactMatch(this._opponentsHolder, "BonusStamp");
		NGUITools.SetActive(this._bonusStampHolder, false);
		this._globalHolder.transform.localPosition = this._globalHolder.transform.localPosition + new Vector3(1500f, 0f, 0f);
		this._opponentsHolder.transform.localPosition = this._opponentsHolder.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._myCarsHolder.transform.localPosition = this._myCarsHolder.transform.localPosition - new Vector3(4000f, 0f, 0f);
		this._useOneFuelBtn.transform.localPosition = this._useOneFuelBtn.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._doubleNOSBtn.transform.localPosition = this._doubleNOSBtn.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._superNOSBtn.transform.localPosition = this._superNOSBtn.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._raceButton.transform.localPosition = this._raceButton.transform.localPosition + new Vector3(4000f, 0f, 0f);
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo.shouldDisplayChallenge = true;
		if (this._challengeInfo != null && this._challengeInfo.challengeDisplayedTime == 0)
		{
			this._challengeInfo.SetChallengeDisplayedTimeNow();
		}
		UICameraController.Instance.ToggleEnableInput(false);
		this._opponentNameLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "LabelOpponentName"));
		if (MapUI.Instance != null)
		{
			MapUI.Instance.UpdateRaceInfo(RaceDB.GetRaceDB(this._raceID));
		}
		UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._useOneFuelBtn, "PvP_Label"));
		uilabel.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { 1 });
		UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._doubleNOSBtn, "DoubleNOS_Cost_Label"));
		uilabel2.text = Localizer.Format("ID_UI_RACEWARS_CHALLENGE_USE_PVP_FUEL", new object[] { Tuning.Instance.RaceWarsDoubleNosFuelCost });
		UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "CurrentStreak_number_Label"));
		uilabel3.text = RaceWarsManager.Instance.PlayerInfo.currentStreak.ToString();
		this._elegibleCars = this.OwnedCarsInClass(this._challengeInfo.carClass);
		this._opponentCars = RaceWarsManager.Instance.RWChallengeInfo.currOpponents;
		this.InitializeSelectCarScrollList(this._scrollListItemOwnedCars, this._scrollListItemOpponents);
		this.PopulateCarPanels();
		base.StartCoroutine(this.DoOpenAnimations());
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x0000E973 File Offset: 0x0000CB73
	private void Start()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsChallengePopupUIStart", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x00088DE8 File Offset: 0x00086FE8
	private IEnumerator DoOpenAnimations()
	{
		base.StartCoroutine(this.SlideInOutAnimation(this._globalHolder, this._animationDuration * 0.15f, this._globalHolder.transform.localPosition, this._globalHolder.transform.localPosition - new Vector3(1500f, 0f, 0f), 0f));
		yield return new WaitForSeconds(this._animationDuration * 0.15f);
		base.StartCoroutine(this.SlideInOutAnimation(this._myCarsHolder, this._animationDuration * 0.75f, this._myCarsHolder.transform.localPosition, this._myCarsHolder.transform.localPosition + new Vector3(4000f, 0f, 0f), -30f));
		base.StartCoroutine(this.SlideInOutAnimation(this._opponentsHolder, this._animationDuration * 0.75f, this._opponentsHolder.transform.localPosition, this._opponentsHolder.transform.localPosition - new Vector3(4000f, 0f, 0f), 30f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		base.StartCoroutine(this.AlphaAnimation(Util.GetObjectExactMatch(this._footerHolder, "frame"), this._animationDuration * 0.75f, 0f, 1f));
		base.StartCoroutine(this.SlideInOutAnimation(this._useOneFuelBtn, this._animationDuration * 0.5f, this._useOneFuelBtn.transform.localPosition, this._useOneFuelBtn.transform.localPosition - new Vector3(4000f, 0f, 0f), 30f));
		base.StartCoroutine(this.AlphaAnimation(this._useOneFuelBtn, this._animationDuration, 0f, 1f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		StampAnimation stampVS = Util.FindComponent<StampAnimation>(Util.GetObjectExactMatch(base.gameObject, "VS_Label"));
		base.StartCoroutine(this.AlphaAnimation(stampVS.gameObject, this._animationDuration * 0.25f, 0f, 1f));
		stampVS.Begin(this._animationDuration * 0.5f, false);
		base.StartCoroutine(this.SlideInOutAnimation(this._doubleNOSBtn, this._animationDuration * 0.5f, this._doubleNOSBtn.transform.localPosition, this._doubleNOSBtn.transform.localPosition - new Vector3(4000f, 0f, 0f), 30f));
		base.StartCoroutine(this.AlphaAnimation(this._doubleNOSBtn, this._animationDuration, 0f, 1f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		base.StartCoroutine(this.SlideInOutAnimation(this._superNOSBtn, this._animationDuration * 0.5f, this._superNOSBtn.transform.localPosition, this._superNOSBtn.transform.localPosition - new Vector3(4000f, 0f, 0f), 30f));
		base.StartCoroutine(this.AlphaAnimation(this._superNOSBtn, this._animationDuration, 0f, 1f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		base.StartCoroutine(this.SlideInOutAnimation(this._raceButton, this._animationDuration * 0.5f, this._raceButton.transform.localPosition, this._raceButton.transform.localPosition - new Vector3(4000f, 0f, 0f), 30f));
		yield return new WaitForSeconds(this._animationDuration * 0.5f);
		this._allowInput = true;
		this._anchorMyCars.enabled = true;
		this._anchorOpponent.enabled = true;
		yield break;
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x00088E04 File Offset: 0x00087004
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint, float bounceDisplacement)
	{
		LerpAnimation slideAnim = Util.FindComponent<LerpAnimation>(objectToAnimate);
		if (slideAnim == null)
		{
			slideAnim = objectToAnimate.AddComponent<LerpAnimation>();
		}
		slideAnim.animationDuration = duration;
		slideAnim.startPoint = startPoint;
		slideAnim.endPoint = endPoint;
		slideAnim.BeginAnimation();
		while (slideAnim.IsAnimating())
		{
			yield return null;
		}
		if (bounceDisplacement != 0f)
		{
			yield return new WaitForFixedUpdate();
			slideAnim.startPoint = objectToAnimate.transform.localPosition;
			slideAnim.endPoint = objectToAnimate.transform.localPosition + new Vector3(bounceDisplacement, 0f, 0f);
			slideAnim.animationDuration = 0.2f;
			slideAnim.BeginAnimation();
			while (slideAnim.IsAnimating())
			{
				yield return null;
			}
			yield return new WaitForFixedUpdate();
			slideAnim.startPoint = objectToAnimate.transform.localPosition;
			slideAnim.endPoint = objectToAnimate.transform.localPosition - new Vector3(bounceDisplacement, 0f, 0f);
			slideAnim.animationDuration = 0.05f;
			slideAnim.BeginAnimation();
			while (slideAnim.IsAnimating())
			{
				yield return null;
			}
		}
		yield break;
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x00088E64 File Offset: 0x00087064
	private IEnumerator AlphaAnimation(GameObject objectToAnimate, float duration, float startValue, float endValue)
	{
		LerpAlphaAnimation alphaAnim = Util.FindComponent<LerpAlphaAnimation>(objectToAnimate);
		if (alphaAnim == null)
		{
			alphaAnim = objectToAnimate.AddComponent<LerpAlphaAnimation>();
		}
		alphaAnim.animationDuration = duration;
		alphaAnim.startPoint = startValue;
		alphaAnim.endPoint = endValue;
		alphaAnim.BeginAnimation();
		while (alphaAnim.IsAnimating())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x00088EB4 File Offset: 0x000870B4
	private void InitializeSelectCarScrollList(GameObject scrollListItemMyCars, GameObject scrollListItemOpponents)
	{
		if (this._selectCarPanel != null)
		{
			global::UnityEngine.Object.Destroy(this._selectCarPanel.gameObject);
		}
		if (this._selectOpponentPanel != null)
		{
			global::UnityEngine.Object.Destroy(this._selectOpponentPanel.gameObject);
		}
		this._selectCarPanel = (global::UnityEngine.Object.Instantiate(Assets.Load("UI/Widgets/ScrollList/ScrollListPanelSimplified")) as GameObject).GetComponent<ScrollListPanel>();
		this._selectCarPanel.GridItemPrefab = scrollListItemMyCars;
		Util.GetObjectExactMatch(this._selectCarPanel.gameObject, "contents").GetComponent<UIDraggablePanel>().restrictWithinPanel = false;
		this._selectOpponentPanel = (global::UnityEngine.Object.Instantiate(Assets.Load("UI/Widgets/ScrollList/ScrollListPanelSimplified")) as GameObject).GetComponent<ScrollListPanel>();
		this._selectOpponentPanel.GridItemPrefab = scrollListItemOpponents;
		Util.GetObjectExactMatch(this._selectOpponentPanel.gameObject, "contents").GetComponent<UIDraggablePanel>().restrictWithinPanel = false;
		this._selectCarPanel.gameObject.transform.parent = this._myCarsHolder.transform;
		this._selectCarPanel.gameObject.transform.localScale = Vector3.one;
		this._selectCarPanel.gameObject.transform.localPosition = new Vector3(-380f, -530f, 0f);
		this._selectOpponentPanel.gameObject.transform.parent = this._opponentsHolder.transform;
		this._selectOpponentPanel.gameObject.transform.localScale = Vector3.one;
		this._selectOpponentPanel.gameObject.transform.localPosition = new Vector3(-380f, -530f, 0f);
		this._anchorMyCars = this._selectCarPanel.gameObject.AddComponent<UIAnchor>();
		this._anchorMyCars.uiCamera = GameObject.Find("Camera").camera;
		this._anchorMyCars.panelContainer = Util.FindComponent<UIPanel>(base.gameObject);
		this._anchorMyCars.side = UIAnchor.Side.Center;
		this._anchorMyCars.relativeOffset = new Vector2(0f, -0.1f);
		this._anchorMyCars.enabled = false;
		this._anchorOpponent = this._selectOpponentPanel.gameObject.AddComponent<UIAnchor>();
		this._anchorOpponent.uiCamera = GameObject.Find("Camera").camera;
		this._anchorOpponent.panelContainer = Util.FindComponent<UIPanel>(base.gameObject);
		this._anchorOpponent.side = UIAnchor.Side.Center;
		this._anchorOpponent.relativeOffset = new Vector2(0f, 0.195f);
		this._anchorOpponent.enabled = false;
		this._selectCarPanel.contents.clipRange = new Vector4(0f, 0f, 736f, 0f);
		this._selectOpponentPanel.contents.clipRange = new Vector4(0f, 0f, 736f, 0f);
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000891A4 File Offset: 0x000873A4
	private void PopulateCarPanels()
	{
		for (int i = 0; i < this._elegibleCars.Count; i++)
		{
			CarManager.CarRecord carRecord = this._elegibleCars[i];
			string text = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				carRecord.carId,
				"_",
				carRecord.recipe.GetVisualUpgradeString(),
				".jpg"
			});
			ScrollListItemRaceWars scrollListItemRaceWars = this._selectCarPanel.AddItemToPanel(ScrollListItemRaceWars.ITEM_TYPE.MYCAR, text, carRecord.recipe.Name, 8f);
			this._scrollItemListMyCars.Add(scrollListItemRaceWars);
			scrollListItemRaceWars._myIndex = i;
			scrollListItemRaceWars._myCarRecord = carRecord;
			scrollListItemRaceWars._myPI = CarStatsDisplayHelper.Instance.GetPI(carRecord.recipe.Name, carRecord.carId, carRecord.recipe.hash);
			global::UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"my name is  = ",
				scrollListItemRaceWars._myCarRecord.recipe.Name,
				" and my type is = ",
				scrollListItemRaceWars._myType
			}));
			scrollListItemRaceWars.LoadTextures();
			if (i == 0)
			{
				this.OnCarClicked(scrollListItemRaceWars.gameObject);
			}
			UIGrid uigrid = Util.FindComponent<UIGrid>(this._selectCarPanel.contents.gameObject);
			uigrid.Reposition();
		}
		for (int j = 0; j < this._opponentCars.Count; j++)
		{
			CarManager.CarRecord carRecord2 = this._opponentCars[j].carRecord;
			string text2 = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				carRecord2.carId,
				"_",
				carRecord2.recipe.GetVisualUpgradeString(),
				".jpg"
			});
			ScrollListItemRaceWars scrollListItemRaceWars2 = this._selectOpponentPanel.AddItemToPanel(ScrollListItemRaceWars.ITEM_TYPE.OPPONENT, text2, carRecord2.recipe.Name, 8f);
			this._scrollItemListOpponents.Add(scrollListItemRaceWars2);
			User user = Hub.Instance.UserManager.GetUser(carRecord2.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				scrollListItemRaceWars2._myName = user.Name;
			}
			scrollListItemRaceWars2._opponentInfo = this._opponentCars[j];
			scrollListItemRaceWars2._myIndex = j;
			scrollListItemRaceWars2._myCarRecord = carRecord2;
			scrollListItemRaceWars2._myPI = this._opponentCars[j].opponentPI;
			global::UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"my name is  = ",
				scrollListItemRaceWars2._myCarRecord.recipe.Name,
				" and my type is = ",
				scrollListItemRaceWars2._myType
			}));
			scrollListItemRaceWars2.LoadTextures();
			scrollListItemRaceWars2.ToggleIcons();
			if (j == 0)
			{
				RaceWarsManager.Instance.CurrentOpponent = this._opponentCars[0];
				this.OnCarClicked(scrollListItemRaceWars2.gameObject);
			}
			UIGrid uigrid2 = Util.FindComponent<UIGrid>(this._selectOpponentPanel.contents.gameObject);
			uigrid2.Reposition();
		}
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x00089518 File Offset: 0x00087718
	private List<CarManager.CarRecord> OwnedCarsInClass(CarClass.CAR_CLASS targetClass)
	{
		if (!Enum.IsDefined(typeof(CarClass.CAR_CLASS), targetClass))
		{
			global::EB.Debug.Log("Requested car class : " + targetClass + "does not exist.", new object[0]);
			return null;
		}
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		foreach (CarManager.CarRecord carRecord in CarManager.Instance.OwnedCars)
		{
			if (carRecord.recipe.CarClass == targetClass)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x0000E98F File Offset: 0x0000CB8F
	private void OnUseSuperNosClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._allowInput = false;
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.SUPER_NOS;
		ScreenManager.Instance.OpenPopup("RaceWarsSuperNosPopupUI", true);
		this.ToggleFooterButtons(caller);
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x0000E9C3 File Offset: 0x0000CBC3
	private void OnUseDoubleNosClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NOS;
		if (this.CheckOnlineFuel((int)this._selectedBonus))
		{
			this.ToggleFooterButtons(caller);
		}
		else
		{
			this.ToggleFooterButtons(caller);
			this.OpenRaceWarsInventoryUI();
		}
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x0000EA02 File Offset: 0x0000CC02
	private void OnUseOnePvPFuelClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;
		if (this.CheckOnlineFuel((int)this._selectedBonus))
		{
			this.ToggleFooterButtons(caller);
		}
		else
		{
			this.ToggleFooterButtons(caller);
			this.OpenRaceWarsInventoryUI();
		}
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x000895CC File Offset: 0x000877CC
	private void OnRaceClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		if (RaceWarsManager.Instance.CurrentOpponent == null)
		{
			return;
		}
		if (this.CheckOnlineFuel((int)this._selectedBonus))
		{
			if (this._selectedBonus == RaceWarsChallengePopupUI.SELECTED_BONUS.DOUBLE_NOS)
			{
				RaceManager.Instance.EnableDoubleNOS = true;
				Profile.Instance.UseOnlineFuel(3, "DoubleNos");
			}
			else if (this._selectedBonus == RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL)
			{
				Profile.Instance.UseOnlineFuel(1, "UseOneFuel");
			}
			if (RaceWarsManager.Instance.CurrentOpponent.doubleNOS)
			{
				RaceManager.Instance.EnableAiDoubleNOS = true;
			}
			ScreenManager.Instance.ClearPersistentScreens();
			this.StartRace();
			this.OnClose();
		}
		else
		{
			this.OpenRaceWarsInventoryUI();
		}
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x00089690 File Offset: 0x00087890
	private void OnCarClicked(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		ScrollListItemRaceWars scrollListItemRaceWars = Util.FindComponent<ScrollListItemRaceWars>(caller);
		int myIndex = scrollListItemRaceWars._myIndex;
		if (scrollListItemRaceWars._myType == ScrollListItemRaceWars.ITEM_TYPE.MYCAR)
		{
			if (myIndex < this._scrollItemListMyCars.Count)
			{
				scrollListItemRaceWars = this._scrollItemListMyCars[myIndex];
			}
			float num = scrollListItemRaceWars.transform.parent.localPosition.x + scrollListItemRaceWars.transform.localPosition.x;
			SpringPanel.Begin(this._selectCarPanel.contents.gameObject, this._selectCarPanel.contents.transform.localPosition - new Vector3(num, 0f, 0f), 8f, false);
			this._selectedCar = scrollListItemRaceWars;
			bool flag = scrollListItemRaceWars._myCarRecord.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS) > -1;
			this.ToggleDoubleNosButton(flag);
		}
		else if (scrollListItemRaceWars._myType == ScrollListItemRaceWars.ITEM_TYPE.OPPONENT)
		{
			if (myIndex < this._scrollItemListOpponents.Count)
			{
				scrollListItemRaceWars = this._scrollItemListOpponents[myIndex];
			}
			float num2 = scrollListItemRaceWars.transform.parent.localPosition.x + scrollListItemRaceWars.transform.localPosition.x;
			SpringPanel.Begin(this._selectOpponentPanel.contents.gameObject, this._selectOpponentPanel.contents.transform.localPosition - new Vector3(num2, 0f, 0f), 8f, false);
			RaceWarsManager.Instance.CurrentOpponent = scrollListItemRaceWars._opponentInfo;
			this._selectedOpponent = scrollListItemRaceWars;
			this._opponentNameLabel.text = scrollListItemRaceWars._myName;
		}
		if (this._selectedCar != null && this._selectedOpponent != null)
		{
			if (this._selectedCar._myCarRecord.recipe.IsCurrentlyElite())
			{
				NGUITools.SetActive(this._bonusStampHolder, true);
				StampAnimation stampAnimation = Util.FindComponent<StampAnimation>(this._bonusStampHolder);
				base.StartCoroutine(this.AlphaAnimation(this._bonusStampHolder, this._animationDuration * 0.25f, 0f, 1f));
				stampAnimation.Begin(this._animationDuration * 0.5f, false);
				UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._bonusStampHolder, "LabelEventPoints_Bonus"));
				uilabel.text = ((int)((float)RaceWarsManager.Instance.CurrentOpponent.eventPointScore * Tuning.Instance.EliteCarEventPointBonus)).ToString();
			}
			else
			{
				NGUITools.SetActive(this._bonusStampHolder, false);
			}
			UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "LabelEventPoints_Number"));
			uilabel2.text = RaceWarsManager.Instance.CurrentOpponent.eventPointScore.ToString();
			global::UnityEngine.Debug.Log(RaceWarsManager.Instance.CurrentOpponent.eventPointScore);
		}
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x0000EA41 File Offset: 0x0000CC41
	private void OnCarsRightClicked()
	{
		if (!this._allowInput || this._scrollItemListMyCars.Count == 0)
		{
			return;
		}
		this.CarScroll(1, this._scrollItemListMyCars, this._selectedCar);
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x0000EA72 File Offset: 0x0000CC72
	private void OnCarsLeftClicked()
	{
		if (!this._allowInput || this._scrollItemListMyCars.Count == 0)
		{
			return;
		}
		this.CarScroll(-1, this._scrollItemListMyCars, this._selectedCar);
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x0000EAA3 File Offset: 0x0000CCA3
	private void OnOpponentsRightClicked()
	{
		if (!this._allowInput || this._scrollItemListOpponents.Count == 0)
		{
			return;
		}
		this.CarScroll(1, this._scrollItemListOpponents, this._selectedOpponent);
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x0000EAD4 File Offset: 0x0000CCD4
	private void OnOpponentsLeftClicked()
	{
		if (!this._allowInput || this._scrollItemListOpponents.Count == 0)
		{
			return;
		}
		this.CarScroll(-1, this._scrollItemListOpponents, this._selectedOpponent);
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00089978 File Offset: 0x00087B78
	private void CarScroll(int increment, List<ScrollListItemRaceWars> itemList, ScrollListItemRaceWars currentSelection)
	{
		int i;
		for (i = 0; i < itemList.Count; i++)
		{
			if (currentSelection == itemList[i])
			{
				break;
			}
		}
		if (increment > 0)
		{
			if (i + increment < itemList.Count - 1)
			{
				this.OnCarClicked(itemList[i + increment].gameObject);
			}
			else
			{
				this.OnCarClicked(itemList[itemList.Count - 1].gameObject);
			}
		}
		else if (increment < 0)
		{
			if (i + increment > 0)
			{
				this.OnCarClicked(itemList[i + increment].gameObject);
			}
			else
			{
				this.OnCarClicked(itemList[0].gameObject);
			}
		}
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x0000EB05 File Offset: 0x0000CD05
	private bool CheckOnlineFuel(int minRequired)
	{
		return Profile.Instance.OnlineFuel >= minRequired;
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00089A3C File Offset: 0x00087C3C
	private void OpenRaceWarsInventoryUI()
	{
		AudioControl.PlayOutOfFuel();
		GameObject gameObject = ScreenManager.Instance.OpenPopup("RaceWarsInventoryPopupUI", true);
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x0000EB17 File Offset: 0x0000CD17
	private void OnCloseButtonClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsChallengePopupMinimized", typeof(SequenceEvent_GameEvent));
		this.OnClose();
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x0000EB45 File Offset: 0x0000CD45
	private void OnClose()
	{
		ScreenManager.Instance.BroadcastMessage("OnRaceWarsChallengeClosed", SendMessageOptions.DontRequireReceiver);
		UICameraController.Instance.ToggleEnableInput(true);
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x00089A60 File Offset: 0x00087C60
	private void ToggleFooterButtons(GameObject selectedItem)
	{
		bool flag = false;
		if (this._selectedCar != null)
		{
			flag = this._selectedCar._myCarRecord.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS) > -1;
		}
		foreach (GameObject gameObject in this._footerButtons)
		{
			UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(gameObject, "BG"));
			GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Glow");
			if (!(gameObject == this._doubleNOSBtn) || flag)
			{
				if (gameObject == selectedItem || selectedItem.transform.IsChildOf(gameObject.transform))
				{
					if (objectExactMatch != null)
					{
						uislicedSprite.spriteName = "Customize_Tray_Button_Selected";
						NGUITools.SetActive(objectExactMatch, true);
					}
				}
				else if (objectExactMatch != null)
				{
					uislicedSprite.spriteName = "Customize_Tray_Button";
					NGUITools.SetActive(objectExactMatch, false);
				}
			}
		}
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x00089B60 File Offset: 0x00087D60
	private void ToggleDoubleNosButton(bool enable)
	{
		UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(this._doubleNOSBtn, "BG"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._doubleNOSBtn, "DoubleNOS_Label");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._doubleNOSBtn, "DoubleNOS_Cost_Label");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._doubleNOSBtn, "Disabled_Label");
		uislicedSprite.gameObject.collider.enabled = enable;
		NGUITools.SetActive(objectExactMatch, enable);
		NGUITools.SetActive(objectExactMatch2, enable);
		NGUITools.SetActive(objectExactMatch3, !enable);
		this.ToggleFooterButtons(this._useOneFuelBtn);
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;
		if (enable)
		{
			uislicedSprite.spriteName = "Customize_Tray_Button";
			uislicedSprite.color = Color.white;
		}
		else
		{
			uislicedSprite.spriteName = "PerformanceScr_Level_Flipboard";
		}
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x0000EB6C File Offset: 0x0000CD6C
	private void OnSuperNosPurchaseFailed()
	{
		this._allowInput = true;
		this.ToggleFooterButtons(this._useOneFuelBtn);
		this._selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x0000EB88 File Offset: 0x0000CD88
	public void OnSuperNosPurchaseSucceeded()
	{
		global::UnityEngine.Debug.Log("SuperNOSpurchaseSucceded");
		this.StartRace();
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x00089C20 File Offset: 0x00087E20
	public void StartRace()
	{
		this._challengeInfo.SetRaceStarted();
		Profile.Instance.SetActiveRecipe(this._selectedCar._myCarRecord.recipe.hash, this._selectedCar._myCarRecord.carId);
		RaceWarsManager.Instance.SetNextRacewarsTrack();
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		Camera.mainCamera.transform.position = new Vector3(Camera.mainCamera.transform.position.x, 400f, Camera.mainCamera.transform.position.z);
		Camera.mainCamera.transform.eulerAngles = new Vector3(90f, -90f, 0f);
		global::EB.Sequence.Runtime.Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
		this.OnClose();
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x00089D0C File Offset: 0x00087F0C
	private void DebugPrintObjectsPositions()
	{
		for (int i = 0; i < this._scrollItemListMyCars.Count; i++)
		{
			global::UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"My index is: ",
				i,
				"; my localPosition is: ",
				this._scrollItemListMyCars[i].transform.localPosition,
				"; my OnScreenPosition is: ",
				this._scrollItemListMyCars[i].transform.parent.localPosition + this._scrollItemListMyCars[i].transform.localPosition
			}));
		}
	}

	// Token: 0x060014C5 RID: 5317 RVA: 0x0000EB9A File Offset: 0x0000CD9A
	public void OnDrag()
	{
		this.HandleScrollListDrag(this._scrollItemListOpponents);
		this.HandleScrollListDrag(this._scrollItemListMyCars);
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x00089DC4 File Offset: 0x00087FC4
	private void HandleScrollListDrag(List<ScrollListItemRaceWars> scrollList)
	{
		global::UnityEngine.Debug.Log("HandleScrollListDrag");
		GameObject gameObject = null;
		foreach (ScrollListItemRaceWars scrollListItemRaceWars in scrollList)
		{
			float x = scrollListItemRaceWars.transform.parent.localPosition.x;
			if (gameObject == null || Mathf.Abs(gameObject.transform.localPosition.x + x) - Mathf.Abs(scrollListItemRaceWars.gameObject.transform.localPosition.x + x) > 0f)
			{
				global::UnityEngine.Debug.Log("Selecting " + scrollListItemRaceWars.name);
				gameObject = scrollListItemRaceWars.gameObject;
			}
		}
		if (gameObject != null)
		{
			this.OnCarClicked(gameObject);
		}
	}

	// Token: 0x040015EF RID: 5615
	private const string BG_TEXTURE_NAME_SELECTED = "Customize_Tray_Button_Selected";

	// Token: 0x040015F0 RID: 5616
	private const string BG_TEXTURE_NAME_UNSELECTED = "Customize_Tray_Button";

	// Token: 0x040015F1 RID: 5617
	private const string BG_TEXTURE_NAME_DISABLED = "PerformanceScr_Level_Flipboard";

	// Token: 0x040015F2 RID: 5618
	public GameObject _scrollListItemOwnedCars;

	// Token: 0x040015F3 RID: 5619
	public GameObject _scrollListItemOpponents;

	// Token: 0x040015F4 RID: 5620
	private RaceWarsChallengePopupUI.SELECTED_BONUS _selectedBonus = RaceWarsChallengePopupUI.SELECTED_BONUS.USE_ONE_FUEL;

	// Token: 0x040015F5 RID: 5621
	private GameObject seqObj;

	// Token: 0x040015F6 RID: 5622
	private GameObject _globalHolder;

	// Token: 0x040015F7 RID: 5623
	private GameObject _myCarsHolder;

	// Token: 0x040015F8 RID: 5624
	private GameObject _opponentsHolder;

	// Token: 0x040015F9 RID: 5625
	private GameObject _footerHolder;

	// Token: 0x040015FA RID: 5626
	private GameObject _bonusStampHolder;

	// Token: 0x040015FB RID: 5627
	private UIAnchor _anchorOpponent;

	// Token: 0x040015FC RID: 5628
	private UIAnchor _anchorMyCars;

	// Token: 0x040015FD RID: 5629
	private GameObject _useOneFuelBtn;

	// Token: 0x040015FE RID: 5630
	private GameObject _doubleNOSBtn;

	// Token: 0x040015FF RID: 5631
	private GameObject _superNOSBtn;

	// Token: 0x04001600 RID: 5632
	private GameObject _raceButton;

	// Token: 0x04001601 RID: 5633
	private GameObject[] _footerButtons = new GameObject[3];

	// Token: 0x04001602 RID: 5634
	private UILabel _opponentNameLabel;

	// Token: 0x04001603 RID: 5635
	private List<ScrollListItemRaceWars> _scrollItemListMyCars = new List<ScrollListItemRaceWars>();

	// Token: 0x04001604 RID: 5636
	private List<ScrollListItemRaceWars> _scrollItemListOpponents = new List<ScrollListItemRaceWars>();

	// Token: 0x04001605 RID: 5637
	private ScrollListPanel _selectCarPanel;

	// Token: 0x04001606 RID: 5638
	private ScrollListPanel _selectOpponentPanel;

	// Token: 0x04001607 RID: 5639
	private bool _repositionNow;

	// Token: 0x04001608 RID: 5640
	private bool _allowInput = true;

	// Token: 0x04001609 RID: 5641
	private float _animationDuration = 1.25f;

	// Token: 0x0400160A RID: 5642
	private ScrollListItemRaceWars _selectedCar;

	// Token: 0x0400160B RID: 5643
	private ScrollListItemRaceWars _selectedOpponent;

	// Token: 0x0400160C RID: 5644
	private string _raceID = "e_online_01";

	// Token: 0x0400160D RID: 5645
	private List<CarManager.CarRecord> _elegibleCars = new List<CarManager.CarRecord>();

	// Token: 0x0400160E RID: 5646
	private List<RaceWarsManager.RaceWarsOpponent> _opponentCars = new List<RaceWarsManager.RaceWarsOpponent>();

	// Token: 0x0400160F RID: 5647
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04001610 RID: 5648
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x0200031C RID: 796
	public enum SELECTED_BONUS
	{
		// Token: 0x04001612 RID: 5650
		SUPER_NOS,
		// Token: 0x04001613 RID: 5651
		USE_ONE_FUEL,
		// Token: 0x04001614 RID: 5652
		NONE,
		// Token: 0x04001615 RID: 5653
		DOUBLE_NOS
	}
}
