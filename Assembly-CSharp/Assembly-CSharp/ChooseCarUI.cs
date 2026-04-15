using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200027B RID: 635
public class ChooseCarUI : PopupScript
{
	// Token: 0x06000FD6 RID: 4054 RVA: 0x00065F78 File Offset: 0x00064178
	protected override void OnAwake()
	{
		base.OnAwake();
		this._panel = Util.GetObjectExactMatch(base.gameObject, "Draggable Panel");
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this._panel);
		this._okButtonActiveBg = Util.GetObjectExactMatch(this._okGameObject, "bg_active");
		this._okActiveCollider = Util.FindComponent<BoxCollider>(this._okButtonActiveBg);
		this._okButtonInactiveBg = Util.GetObjectExactMatch(this._okGameObject, "bg_inactive");
		this._okInactiveCollider = Util.FindComponent<BoxCollider>(this._okButtonInactiveBg);
		this._okButtonLabelObj = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOk");
		this._okButtonWarningObj = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOkWarning");
		this._panelOrigPos = this._panel.transform.localPosition;
		this._repositionNow = false;
		this._selectedCarItem = null;
		this._mapClass = Profile.Instance.GetLastCompletedStoryClass();
		this._descLabel.text = Localizer.Format("ID_UI_CAR_REWARD_DESCRIPTION", new object[] { (int)(this._mapClass + 1) });
		UILabel uilabel = Util.FindComponent<UILabel>(this._okButtonWarningObj);
		uilabel.text = "*" + Localizer.GetString("ID_UI_CAR_REWARD_SUBTITLE");
		switch (this._mapClass)
		{
		case MapManager.Class.ONE:
			this.SetParams(CarClass.CAR_CLASS.TWO);
			break;
		case MapManager.Class.TWO:
			this.SetParams(CarClass.CAR_CLASS.THREE);
			break;
		case MapManager.Class.THREE:
			this.SetParams(CarClass.CAR_CLASS.FOUR);
			break;
		case MapManager.Class.FOUR:
			this.SetParams(CarClass.CAR_CLASS.FIVE);
			break;
		default:
			base.ClosePopup();
			break;
		}
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x0000C079 File Offset: 0x0000A279
	protected override void OnStart()
	{
		base.OnStart();
		this.ToggleOkButton(false);
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x0000C088 File Offset: 0x0000A288
	public void SetParams(CarClass.CAR_CLASS carClass)
	{
		this.Init(carClass);
		this._draggablePanel.transform.localPosition += new Vector3(1000f, 0f, 0f);
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x0006612C File Offset: 0x0006432C
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._panel, "Label");
			NGUITools.SetActive(objectExactMatch, true);
			BoxCollider component = this._panel.GetComponent<BoxCollider>();
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this._panel.transform);
			component.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
			base.transform.localPosition = new Vector3(22f, 0f, 0f);
			this.EnterAnimation();
		}
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x000661D4 File Offset: 0x000643D4
	private void EnterAnimation()
	{
		this._draggablePanel.enabled = false;
		this._panel.transform.localPosition += new Vector3(1500f, 0f, 0f);
		AnimatePosition.Do(this._panel, EZAnimation.ANIM_MODE.FromTo, this._panelOrigPos, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._draggablePanel.enabled = true;
			this._panel.transform.localPosition = this._panelOrigPos;
		}));
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x00066258 File Offset: 0x00064458
	private void OnOk(GameObject caller)
	{
		if (this._selectedCarItem != null)
		{
			base.ClosePopup();
		}
		else
		{
			TweenAlpha tweenAlpha = Util.FindComponent<TweenAlpha>(this._okButtonWarningObj);
			UILabel uilabel = Util.FindComponent<UILabel>(this._okButtonWarningObj);
			uilabel.alpha = tweenAlpha.from;
			tweenAlpha.enabled = false;
			tweenAlpha.Reset();
			tweenAlpha.Play(true);
		}
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x000662BC File Offset: 0x000644BC
	private void OnCarItemSelected(GameObject caller)
	{
		ChooseCarCarItem component = caller.GetComponent<ChooseCarCarItem>();
		if (component != null && component != this._selectedCarItem)
		{
			if (this._selectedCarItem == null)
			{
				this.ToggleOkButton(true);
			}
			else
			{
				this._selectedCarItem.Deselect();
			}
			component.Select();
			this._selectedCarItem = component;
		}
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
	public static int SortByPriority(MyCarsCarItem.MyCarInfo a, MyCarsCarItem.MyCarInfo b)
	{
		return a.carMetaData.sortPriority - b.carMetaData.sortPriority;
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x00066324 File Offset: 0x00064524
	public void Init(CarClass.CAR_CLASS carClass)
	{
		this._flagTitleLabel.text = ((int)(carClass + 1)).ToString();
		int num = Mathf.Clamp((int)carClass, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Flag_icon");
		if (objectExactMatch != null)
		{
			UISprite component = objectExactMatch.GetComponent<UISprite>();
			component.color = Tuning.Instance.TierColors[num];
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Flag_Glow");
		if (objectExactMatch2 != null)
		{
			UISprite component2 = objectExactMatch2.GetComponent<UISprite>();
			component2.color = Tuning.Instance.TierColors[num];
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Class_title");
		if (objectExactMatch3 != null)
		{
			UILabel component3 = objectExactMatch3.GetComponent<UILabel>();
			component3.color = Tuning.Instance.TierColors[num];
		}
		int num2 = 0;
		List<MyCarsCarItem.MyCarInfo> list = new List<MyCarsCarItem.MyCarInfo>();
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(carClass);
		for (int i = 0; i < carDataForClass.Count; i++)
		{
			MyCarsCarItem.MyCarInfo myCarInfo = new MyCarsCarItem.MyCarInfo();
			myCarInfo.carMetaData = carDataForClass[i];
			if (!myCarInfo.carMetaData.isHidden)
			{
				if (UnlocksManager.Instance.IsUnlocked(myCarInfo.carMetaData.name))
				{
					if (myCarInfo.carMetaData.softCost >= 0)
					{
						list.Add(myCarInfo);
						num2++;
					}
				}
			}
		}
		if (list.Count == 0)
		{
			global::EB.Debug.LogWarning("ChooseCarUI: No valid cars may be chosen at this time. Opening ClassUnlockUI instead", new object[0]);
			base.ClosePopup();
			ScreenManager.Instance.OpenPopup("ClassUnlockUI", true);
			return;
		}
		list.Sort(new Comparison<MyCarsCarItem.MyCarInfo>(ChooseCarUI.SortByPriority));
		for (int j = 0; j < list.Count; j++)
		{
			this.CreateItem(j, list[j]);
		}
		this._grid.Reposition();
		if (num2 < 4)
		{
			AnimatePosition.Do(this._draggablePanel.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, this._draggablePanel.transform.localPosition.y, this._draggablePanel.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 1f, 0.75f, null, null);
			this._draggablePanel.enabled = false;
		}
		else
		{
			AnimatePosition.Do(this._draggablePanel.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, this._draggablePanel.transform.localPosition.y, this._draggablePanel.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 1f, 0.75f, null, null);
			this._draggablePanel.enabled = true;
		}
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x00066638 File Offset: 0x00064838
	private void CreateItem(int counter, MyCarsCarItem.MyCarInfo info)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._carItemPrefab);
		gameObject.name = string.Format("MyCar_CarItem[{0}]", counter + 1);
		gameObject.transform.localPosition = Vector3.back * 5f;
		ChooseCarCarItem component = gameObject.GetComponent<ChooseCarCarItem>();
		if (component != null)
		{
			component.Init(info.carMetaData);
		}
		UICallback componentInChildren = gameObject.GetComponentInChildren<UICallback>();
		if (componentInChildren != null)
		{
			componentInChildren.Target = this;
		}
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x00065D14 File Offset: 0x00063F14
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
			if (objectExactMatch2 != null)
			{
				AnimatePosition.Do(objectExactMatch2, EZAnimation.ANIM_MODE.By, new Vector3(-2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
			if (objectExactMatch3 != null)
			{
				AnimatePosition.Do(objectExactMatch3, EZAnimation.ANIM_MODE.By, new Vector3(2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
		}
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x000666C8 File Offset: 0x000648C8
	private void ToggleOkButton(bool enable)
	{
		this._okActiveCollider.enabled = enable;
		this._okInactiveCollider.enabled = !enable;
		if (enable)
		{
			float num = 0.5f;
			UITweener.Begin<TweenAlpha>(this._okButtonActiveBg, num);
			UITweener.Begin<TweenAlpha>(this._okButtonInactiveBg, num);
			UITweener.Begin<TweenAlpha>(this._okButtonLabelObj, num);
			base.StartCoroutine(this.AddOkButton(num));
		}
		else
		{
			this._okButtonActiveBg.GetComponent<UISlicedSprite>().alpha = this._okButtonActiveBg.GetComponent<TweenAlpha>().from;
			this._okButtonLabelObj.GetComponent<UILabel>().alpha = this._okButtonLabelObj.GetComponent<TweenAlpha>().from;
		}
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x00066778 File Offset: 0x00064978
	private IEnumerator AddOkButton(float duration)
	{
		yield return new WaitForSeconds(duration);
		this._okButtonActiveBg.AddComponent<UIButton>();
		yield break;
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x0000C0D9 File Offset: 0x0000A2D9
	protected override void OnClose()
	{
		if (this._selectedCarItem != null)
		{
			base.StartCoroutine(this.DoAwardCar());
		}
		else
		{
			base.OnClose();
		}
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x000667A4 File Offset: 0x000649A4
	private IEnumerator DoAwardCar()
	{
		string unlock = "class_" + (int)(this._mapClass + 1);
		yield return UnlocksManager.Instance.Unlock(unlock);
		MyCarsCarItem.MyCarInfo info = new MyCarsCarItem.MyCarInfo();
		info.carMetaData = this._selectedCarItem.CarMetaData;
		info.record = new CarManager.CarRecord();
		info.record.recipe = CarDB.GetRecipe(info.carMetaData);
		this.AwardCar(info, new Callback(base.OnClose));
		yield break;
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x000667C0 File Offset: 0x000649C0
	private void AwardCar(MyCarsCarItem.MyCarInfo carInfo, Callback onComplete)
	{
		carInfo.record.recipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(carInfo.record.recipe.Name, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		carInfo.record.quartermile = carInfo.record.recipe.quartermile;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		CarManager.Instance.SaveCar(carInfo.record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (success)
			{
				this.SwapCar(carInfo.record.recipe);
				Profile.Instance.SetActiveRecipe(carInfo.carMetaData.hash, carInfo.record.carId);
				if (ScreenManager.Instance.IsScreenOpen("MapUI"))
				{
					ScreenManager.Instance.CloseScreen("MapUI");
				}
				UICameraController.Instance.SelectionMade("HOME");
				onComplete();
				GameObject gameObject = ScreenManager.Instance.OpenPopup("CarAwardedUI", true);
				if (gameObject != null)
				{
					CarAwardedUI component = gameObject.GetComponent<CarAwardedUI>();
					if (component != null)
					{
						component.SetParams(carInfo.carMetaData);
					}
				}
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = carInfo.record.recipe.Name.Replace("car_attribute_", string.Empty);
				Telemetry.Event("custom/car_awarded", 1, hashtable);
			}
		}));
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00066884 File Offset: 0x00064A84
	private void SwapCar(CarDB.Recipe recipe)
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator carCreator = gameObject2.GetComponent<CarCreator>();
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(gameObject2);
		gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(@object, gameObject.transform.position, gameObject.transform.rotation);
		gameObject2.transform.parent = gameObject.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + gameObject2.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in gameObject2.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in gameObject2.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in gameObject2.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		carCreator = gameObject2.GetComponent<CarCreator>();
		carCreator.BuildVisualUpgrade(recipe, gameObject2, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
		gameObject2.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			gameObject2.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject3 in array)
			{
				global::UnityEngine.Object.Destroy(gameObject3);
			}
			gameObject2.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject2);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x040010F5 RID: 4341
	public UILabel _flagTitleLabel;

	// Token: 0x040010F6 RID: 4342
	public UILabel _descLabel;

	// Token: 0x040010F7 RID: 4343
	public GameObject _carItemPrefab;

	// Token: 0x040010F8 RID: 4344
	private UIGrid _grid;

	// Token: 0x040010F9 RID: 4345
	private UIDraggablePanel _draggablePanel;

	// Token: 0x040010FA RID: 4346
	private GameObject _panel;

	// Token: 0x040010FB RID: 4347
	private Vector3 _panelOrigPos;

	// Token: 0x040010FC RID: 4348
	private bool _repositionNow;

	// Token: 0x040010FD RID: 4349
	private ChooseCarCarItem _selectedCarItem;

	// Token: 0x040010FE RID: 4350
	private Texture2D _checkmarkTexture;

	// Token: 0x040010FF RID: 4351
	private MapManager.Class _mapClass;

	// Token: 0x04001100 RID: 4352
	private BoxCollider _okActiveCollider;

	// Token: 0x04001101 RID: 4353
	private BoxCollider _okInactiveCollider;

	// Token: 0x04001102 RID: 4354
	private GameObject _okButtonActiveBg;

	// Token: 0x04001103 RID: 4355
	private GameObject _okButtonInactiveBg;

	// Token: 0x04001104 RID: 4356
	private GameObject _okButtonLabelObj;

	// Token: 0x04001105 RID: 4357
	private GameObject _okButtonWarningObj;
}
