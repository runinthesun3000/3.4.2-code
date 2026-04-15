using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002E1 RID: 737
public class MyCarsUI : MonoBehaviour
{
	// Token: 0x06001311 RID: 4881 RVA: 0x0007CB40 File Offset: 0x0007AD40
	private void Awake()
	{
		this.panel = Util.GetObjectExactMatch(base.gameObject, "Draggable Panel");
		this._arrowObj = Util.GetObjectExactMatch(base.gameObject, "Arrow");
		this._classItems = new List<GameObject>();
		this._repositionNow = false;
		this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this.panel);
		this._panelOrigPos = this.panel.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.panel, "Label");
		NGUITools.SetActive(objectExactMatch, false);
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x0000DE5C File Offset: 0x0000C05C
	private void Start()
	{
		ScreenManager.Instance.AddPersistentScreen("TopBarUI", 0f);
		this.InitializePlayerCar();
		this.InitGrid();
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0000DE7F File Offset: 0x0000C07F
	private void InitializePlayerCar()
	{
		this._playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		this._playerCar = this._playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x0007CBCC File Offset: 0x0007ADCC
	private void OnOpenScreen()
	{
		if (this._playerCarLocator != null)
		{
			this.SwapCar(Profile.Instance.Recipe);
		}
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
			Camera.mainCamera.SendMessage("DisableRender");
		}
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x0007CC28 File Offset: 0x0007AE28
	private void OnBackClicked()
	{
		bool flag = ScreenManager.Instance.IsScreenOpen("GarageUI");
		if (flag)
		{
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableRender");
				Camera.mainCamera.SendMessage("EnableInput");
			}
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x0007CC94 File Offset: 0x0007AE94
	private void InitGrid()
	{
		bool flag = TutorialManager.Instance.CurrentTutorialId == 7;
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			GameObject gameObject = NGUITools.AddChild(this.panel, this.classPrefab);
			gameObject.transform.localPosition = new Vector3(10000f, 10000f, 1f);
			MyCarsClassItem component = gameObject.GetComponent<MyCarsClassItem>();
			component.Init(this, car_CLASS, !flag);
			this._classItems.Add(gameObject);
			if (flag)
			{
				break;
			}
		}
		this._repositionNow = true;
		global::EB.Sequence.Component.Activate(base.gameObject, "MyCarsUIOpened", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x0007CD88 File Offset: 0x0007AF88
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.panel, "Label");
			NGUITools.SetActive(objectExactMatch, true);
			float num = this.InitialGridPosition.y;
			foreach (GameObject gameObject in this._classItems)
			{
				Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(gameObject.transform);
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "Label");
				Bounds bounds2 = NGUIMath.CalculateRelativeWidgetBounds(objectExactMatch2.transform);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Grid");
				Bounds bounds3 = NGUIMath.CalculateRelativeWidgetBounds(objectExactMatch3.transform);
				gameObject.transform.localPosition = new Vector3(this.InitialGridPosition.x, num, -1f);
				num -= bounds.size.y + this.spaceBetweenTiers;
			}
			BoxCollider component = this.panel.GetComponent<BoxCollider>();
			Bounds bounds4 = NGUIMath.CalculateRelativeWidgetBounds(this.panel.transform);
			component.center = new Vector3(bounds4.center.x, bounds4.center.y, 0f);
			component.size = new Vector3(bounds4.size.x, bounds4.size.y, 0f);
			base.transform.localPosition = new Vector3(22f, 0f, 0f);
			this.EnterAnimation();
		}
		this.ManageArrow();
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x0007CF3C File Offset: 0x0007B13C
	private void ManageArrow()
	{
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			if (this._draggablePanel.transform.localPosition.y > 3000f)
			{
				NGUITools.SetActive(this._arrowObj, false);
			}
			else if (this._draggablePanel.transform.localPosition.y < 2750f)
			{
				NGUITools.SetActive(this._arrowObj, true);
			}
		}
		else
		{
			NGUITools.SetActive(this._arrowObj, false);
		}
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x0007CFCC File Offset: 0x0007B1CC
	private void EnterAnimation()
	{
		this._draggablePanel.enabled = false;
		this.panel.transform.localPosition += new Vector3(0f, -650f, 0f);
		AnimatePosition.Do(this.panel, EZAnimation.ANIM_MODE.FromTo, this._panelOrigPos, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._draggablePanel.enabled = true;
			this.panel.transform.localPosition = this._panelOrigPos;
		}));
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x0007D050 File Offset: 0x0007B250
	public void SwapCar(CarDB.Recipe recipe)
	{
		if (this._playerCarLocator == null)
		{
			global::UnityEngine.Debug.LogError("car locator is null");
			return;
		}
		if (this._playerCar == null)
		{
			this.InitializePlayerCar();
		}
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(this._playerCar);
		this._playerCar = (GameObject)global::UnityEngine.Object.Instantiate(@object, this._playerCarLocator.transform.position, this._playerCarLocator.transform.rotation);
		this._playerCar.transform.parent = this._playerCarLocator.transform;
		global::UnityEngine.Debug.LogWarning("Instantiating new car " + this._playerCar.name);
		foreach (MonoBehaviour monoBehaviour in this._playerCar.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in this._playerCar.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in this._playerCar.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
		this._carCreator.BuildVisualUpgrade(recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
		this._playerCar.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			this._playerCar.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject in array)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			this._playerCar.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(this._playerCar);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x0400146C RID: 5228
	public GameObject classPrefab;

	// Token: 0x0400146D RID: 5229
	private GameObject panel;

	// Token: 0x0400146E RID: 5230
	private bool _repositionNow;

	// Token: 0x0400146F RID: 5231
	private List<GameObject> _classItems;

	// Token: 0x04001470 RID: 5232
	private GameObject _playerCarLocator;

	// Token: 0x04001471 RID: 5233
	private GameObject _playerCar;

	// Token: 0x04001472 RID: 5234
	private CarCreator _carCreator;

	// Token: 0x04001473 RID: 5235
	public float spaceBetweenTiers = 80f;

	// Token: 0x04001474 RID: 5236
	public Vector2 InitialGridPosition = new Vector2(30f, -40f);

	// Token: 0x04001475 RID: 5237
	private Vector3 _panelOrigPos;

	// Token: 0x04001476 RID: 5238
	private UIDraggablePanel _draggablePanel;

	// Token: 0x04001477 RID: 5239
	private GameObject _arrowObj;
}
