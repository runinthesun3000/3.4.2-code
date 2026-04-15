using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200024C RID: 588
public class InventoryListener : MonoBehaviour, global::EB.Sparx.InventoryListener
{
	// Token: 0x170002AB RID: 683
	// (get) Token: 0x06000E8A RID: 3722 RVA: 0x0000B652 File Offset: 0x00009852
	// (set) Token: 0x06000E8B RID: 3723 RVA: 0x0000B659 File Offset: 0x00009859
	public static global::InventoryListener Instance { get; set; }

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06000E8C RID: 3724 RVA: 0x0000B661 File Offset: 0x00009861
	public int NumCarTokens
	{
		get
		{
			return this._numCarTokens;
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06000E8D RID: 3725 RVA: 0x0000B66E File Offset: 0x0000986E
	public int NumFreePerformanceUpgrades
	{
		get
		{
			return this._numFreePerformanceUpgrades;
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06000E8E RID: 3726 RVA: 0x0000B67B File Offset: 0x0000987B
	public int NumFreeVisualUpgrades
	{
		get
		{
			return this._numFreeVisualUpgrades;
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0000B688 File Offset: 0x00009888
	public int NumFuelTokens
	{
		get
		{
			return this._numFuelTokens;
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06000E90 RID: 3728 RVA: 0x0000B695 File Offset: 0x00009895
	public static string EliteCarLicenseName
	{
		get
		{
			if (RaceWarsManager.Instance != null && RaceWarsManager.Instance.RaceWarsOn)
			{
				return "ecl_" + RaceWarsManager.Instance.EventID;
			}
			return "ecl";
		}
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0000B6D0 File Offset: 0x000098D0
	private void Awake()
	{
		global::InventoryListener.Instance = this;
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0000B6D8 File Offset: 0x000098D8
	private void SendInventoryUpdated()
	{
		PremiumAccountManager.Instance.OnInventoryUpdated();
		ScreenManager.Instance.BroadcastMessage("OnInventoryUpdated", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0005E534 File Offset: 0x0005C734
	public void OnInventorySynced(int requestId)
	{
		this.CheckInventory();
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Ok);
		}
		this.SendInventoryUpdated();
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0005E574 File Offset: 0x0005C774
	public void OnInventoryItemsAdded(int requestId, Hashtable items)
	{
		this.UpdateGachaCounts();
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Ok);
		}
		this.SendInventoryUpdated();
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x0005E5B4 File Offset: 0x0005C7B4
	public void OnInventoryPurchaseFailed(int requestId)
	{
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Failed);
		}
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0000B6F4 File Offset: 0x000098F4
	public static Coroutine PurchaseHard(Hashtable items, string src, int cost, global::EB.Action<global::InventoryListener.PurchaseResult> callback)
	{
		return Coroutines.Run(global::InventoryListener.Instance._PurchaseHard(items, src, cost, callback));
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x0005E5E8 File Offset: 0x0005C7E8
	private IEnumerator _PurchaseHard(Hashtable items, string src, int cost, global::EB.Action<global::InventoryListener.PurchaseResult> callback)
	{
		InventoryManager manager = Hub.Instance.InventoryManager;
		float wait = global::UnityEngine.Time.realtimeSinceStartup + 0.6f;
		global::InventoryListener.PurchaseResult result = global::InventoryListener.PurchaseResult.Failed;
		int transId = manager.PurchaseItems(items, cost);
		bool done = false;
		this._callbacks[transId] = delegate(global::InventoryListener.PurchaseResult r)
		{
			result = r;
			done = true;
		};
		while (!done)
		{
			yield return 1;
		}
		if (result == global::InventoryListener.PurchaseResult.Ok)
		{
			Profile.Instance.HardCurrencySpent(cost, src, 0);
		}
		while (global::UnityEngine.Time.realtimeSinceStartup < wait)
		{
			yield return 1;
		}
		callback(result);
		yield break;
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x0005E640 File Offset: 0x0005C840
	public void CheckInventory()
	{
		if (Hub.Instance.SaveLoadManager.State == SubSystemState.Connected)
		{
			this._carGranted = false;
			string[] array = Tuning.Instance.BeginnerSaleFreeCarName.Split(new char[] { '&' });
			foreach (string text in array)
			{
				if (Hub.Instance.InventoryManager.GetCount(text) > 0 && !this._consuming.Contains(text))
				{
					global::UnityEngine.Debug.Log("InventoryListener > OnInventorySynced > CAR TOKEN for " + text + " FOUND!");
					this.GiveFreeCar(text);
				}
			}
			int count = Hub.Instance.InventoryManager.GetCount("coins");
			if (count > 0)
			{
				global::UnityEngine.Debug.Log("Adding Coins from the inventory " + count);
				Hub.Instance.InventoryManager.UseItem("coins", count);
				Profile.Instance.AddSoftCurrency(count);
			}
			this.UpdateGachaCounts();
		}
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x0005E740 File Offset: 0x0005C940
	private void UpdateGachaCounts()
	{
		this._numCarTokens = Hub.Instance.InventoryManager.GetCount("ct");
		this._numFreePerformanceUpgrades = Hub.Instance.InventoryManager.GetCount("pu");
		this._numFreeVisualUpgrades = Hub.Instance.InventoryManager.GetCount("vu");
		this._numFuelTokens = Hub.Instance.InventoryManager.GetCount("fuel");
		if (this._freeGachaSpins == null)
		{
			this._freeGachaSpins = new SafeInt[4];
		}
		for (int i = 0; i < this._freeGachaSpins.Length; i++)
		{
			this._freeGachaSpins[i] = Hub.Instance.InventoryManager.GetCount("gs_" + i.ToString());
		}
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x0005E830 File Offset: 0x0005CA30
	private void GiveFreeCar(string freeCarName)
	{
		this._consuming.Add(freeCarName);
		global::UnityEngine.Debug.Log("InventoryListener > GiveFreeCar: " + freeCarName);
		if (Profile.Instance.IsMinOneRecipeOwned(CarDB.GetCarMetaData(freeCarName).hash))
		{
			global::UnityEngine.Debug.Log("We already have one of these cars!");
			if (Hub.Instance.InventoryManager.GetCount(freeCarName) > 0)
			{
				Hub.Instance.InventoryManager.UseItem(freeCarName, 1);
			}
			return;
		}
		CarDB.Recipe newRecipe = CarDB.GetRecipe(freeCarName);
		CarManager.CarRecord record = new CarManager.CarRecord();
		global::UnityEngine.Debug.Log("Getting engine upgrade metadata");
		newRecipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(freeCarName, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		record.recipe = newRecipe;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		CarManager.Instance.SaveCar(record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			bool flag = false;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				global::UnityEngine.Debug.Log("No owned cars yet - use the new recipe as our active car");
				Profile.Instance.SetActiveRecipe(newRecipe.hash, record.carId);
				flag = true;
			}
			ScreenManager.Instance.HideBlockingOperationUI();
			if (success)
			{
				if (flag && ScreenManager.Instance.IsScreenOpen("GarageUI"))
				{
					this.SwapCar(newRecipe);
				}
				if (TutorialManager.Instance.CurrentTutorialId == 0 && ScreenManager.Instance.IsScreenOpen("MyCarsUI"))
				{
					ScreenManager.Instance.CloseScreen("MyCarsUI");
					if (ScreenManager.Instance.IsScreenOpen("MapUI"))
					{
						ScreenManager.Instance.CloseScreen("MapUI");
					}
				}
				if (!this._carGranted)
				{
					this._carGranted = true;
					global::EB.Sequence.Component.Activate(this.gameObject, "OnCarPurchased", typeof(SequenceEvent_GameEvent));
					global::EB.Sequence.Component.Activate(this.gameObject, "OnBeginnerSaleCar", typeof(SequenceEvent_GameEvent));
				}
				if (Hub.Instance.InventoryManager.GetCount(freeCarName) > 0)
				{
					Hub.Instance.InventoryManager.UseItem(freeCarName, 1);
				}
			}
		}));
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x0005E964 File Offset: 0x0005CB64
	public void SwapCar(CarDB.Recipe recipe)
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
		if (gameObject2 == null)
		{
			return;
		}
		CarCreator carCreator = gameObject2.GetComponent<CarCreator>();
		if (carCreator == null)
		{
			return;
		}
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(gameObject2);
		gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(@object, gameObject.transform.position, gameObject.transform.rotation);
		gameObject2.transform.parent = gameObject.transform;
		global::UnityEngine.Debug.LogWarning("Instantiating new car " + gameObject2.name);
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
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject2);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x04000E9A RID: 3738
	public const string CarTokensInventoryName = "ct";

	// Token: 0x04000E9B RID: 3739
	public const string FreePerformanceUpgradesInventoryName = "pu";

	// Token: 0x04000E9C RID: 3740
	public const string FreeVisualUpgradesInventoryName = "vu";

	// Token: 0x04000E9D RID: 3741
	public const string HeroCarInventoryName = "hc";

	// Token: 0x04000E9E RID: 3742
	public const string LegendaryCarInventoryName = "lc";

	// Token: 0x04000E9F RID: 3743
	public const string SoftCurrencyInventoryName = "sc";

	// Token: 0x04000EA0 RID: 3744
	public const string FuelInventoryName = "fuel";

	// Token: 0x04000EA1 RID: 3745
	public const string PvpFuelBasicInventoryName = "pvp_f_b";

	// Token: 0x04000EA2 RID: 3746
	public const string PvpFuelPremiumInventoryName = "pvp_f_p";

	// Token: 0x04000EA3 RID: 3747
	public const string GachaSpinInventoryNamePrefix = "gs_";

	// Token: 0x04000EA4 RID: 3748
	public const string JerryCanInventoryName = "jcan";

	// Token: 0x04000EA5 RID: 3749
	public const string ReFillInventoryName = "refill";

	// Token: 0x04000EA6 RID: 3750
	public const string _eliteCarLicenseName = "ecl";

	// Token: 0x04000EA7 RID: 3751
	public const float minTime = 0.6f;

	// Token: 0x04000EA8 RID: 3752
	private SafeInt _numCarTokens;

	// Token: 0x04000EA9 RID: 3753
	private SafeInt _numFreePerformanceUpgrades;

	// Token: 0x04000EAA RID: 3754
	private SafeInt _numFreeVisualUpgrades;

	// Token: 0x04000EAB RID: 3755
	private SafeInt _numFuelTokens;

	// Token: 0x04000EAC RID: 3756
	private SafeInt[] _freeGachaSpins;

	// Token: 0x04000EAD RID: 3757
	private bool _carGranted;

	// Token: 0x04000EAE RID: 3758
	private List<string> _consuming = new List<string>();

	// Token: 0x04000EAF RID: 3759
	private Dictionary<int, global::EB.Action<global::InventoryListener.PurchaseResult>> _callbacks = new Dictionary<int, global::EB.Action<global::InventoryListener.PurchaseResult>>();

	// Token: 0x0200024D RID: 589
	public enum PurchaseResult
	{
		// Token: 0x04000EB2 RID: 3762
		Ok,
		// Token: 0x04000EB3 RID: 3763
		Failed
	}
}
