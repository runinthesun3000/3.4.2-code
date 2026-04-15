using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000056 RID: 86
public class CarEngineUpgrade : MonoBehaviour
{
	// Token: 0x06000255 RID: 597 RVA: 0x0001CE78 File Offset: 0x0001B078
	private void Awake()
	{
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			this._upgradeIndexList.Add((CarDB.ENGINE_UPGRADE_CATEGORY)i, -1);
		}
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0001CEBC File Offset: 0x0001B0BC
	public void LoadTuningData(string prestige = "")
	{
		string text;
		if (prestige == string.Empty)
		{
			text = "pi." + StringUtil.SafeKey(base.name.Replace("(Clone)", string.Empty));
		}
		else
		{
			text = "pi." + prestige;
		}
		TuningManager tuningManager = Hub.Instance.TuningManager;
		this.LoadTuning<CarEngineUpgrade.EngineUpgradeValue>(tuningManager, this._engineUpgrade, text + "_e_");
		this.LoadTuning<CarEngineUpgrade.IntakeUpgradeValue>(tuningManager, this._intakeUpgrade, text + "_i_");
		this.LoadTuning<CarEngineUpgrade.ExhaustUpgradeValue>(tuningManager, this._exhaustUpgrade, text + "_x_");
		this.LoadTuning<CarEngineUpgrade.GearboxUpgradeValue>(tuningManager, this._gearboxUpgrade, text + "_g_");
		this.LoadTuning<CarEngineUpgrade.FlywheelUpgradeValue>(tuningManager, this._flywheelUpgrade, text + "_f_");
		this.LoadTuning<CarEngineUpgrade.TireUpgradeValue>(tuningManager, this._tireUpgrade, text + "_t_");
		this.LoadTuning<CarEngineUpgrade.BodyUpgradeValue>(tuningManager, this._bodyUpgrade, text + "_b_");
		this.LoadTuning<CarEngineUpgrade.NosUpgradeValue>(tuningManager, this._nosUpgrade, text + "_n_");
		this.LoadTuning<CarEngineUpgrade.SuspensionUpgradeValue>(tuningManager, this._suspensionUpgrade, text + "_s_");
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0001CFF4 File Offset: 0x0001B1F4
	private void LoadTuning<T>(TuningManager tm, T[] list, string baseKey) where T : CarEngineUpgrade.UpgradeAttributes
	{
		int num = 0;
		foreach (T t in list)
		{
			t.BaseHardCurrency = tm.GetFloat(baseKey + num + ".h", t.BaseHardCurrency);
			t.BaseSoftCurrency = tm.GetFloat(baseKey + num + ".s", t.BaseSoftCurrency);
			t.BaseSaleHardCurrency = tm.GetFloat(baseKey + num + ".sh", t.BaseSaleHardCurrency);
			t.BaseSaleSoftCurrency = tm.GetFloat(baseKey + num + ".ss", t.BaseSaleSoftCurrency);
			num++;
		}
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0001D0EC File Offset: 0x0001B2EC
	public int TotalUpgrades(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return this._engineUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return this._intakeUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return this._exhaustUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return this._gearboxUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return this._flywheelUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return this._tireUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return this._bodyUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return this._nosUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return this._suspensionUpgrade.Length;
		default:
			return -1;
		}
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0001D17C File Offset: 0x0001B37C
	public object GetUpgradeDetails(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeIndex)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return this._engineUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return this._intakeUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return this._exhaustUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return this._gearboxUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return this._flywheelUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return this._tireUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return this._bodyUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return this._nosUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return this._suspensionUpgrade[upgradeIndex];
		default:
			return null;
		}
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0001D20C File Offset: 0x0001B40C
	public CarEngineUpgrade.UpgradeAttributes[] GetUpgradeIndexList(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return this._engineUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return this._intakeUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return this._exhaustUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return this._gearboxUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return this._flywheelUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return this._tireUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return this._bodyUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return this._nosUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return this._suspensionUpgrade;
		default:
			return null;
		}
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0001D28C File Offset: 0x0001B48C
	public static int GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY category, string upgradeIndexString)
	{
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(upgradeIndexString);
		return engineUpgradeIndexListFromUpgradeString[(int)category];
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0001D2A8 File Offset: 0x0001B4A8
	public static List<int> GetEngineUpgradeIndexListFromUpgradeString(string upgradeIndexString)
	{
		string[] array = upgradeIndexString.Split(new char[] { ',' });
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add((int)Convert.ToInt16(array[i]));
		}
		return list;
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0001D2F0 File Offset: 0x0001B4F0
	public static string GetEngineUpgradeStringFromUpgradeList(int[] engineUpgradeIndexList)
	{
		string text = string.Empty;
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			text = text + engineUpgradeIndexList[i] + ",";
		}
		return text.TrimEnd(new char[] { ',' });
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0001D350 File Offset: 0x0001B550
	public float GetEBrakeMultiplier(string upgradeIndexString)
	{
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(upgradeIndexString);
		return this.GetEBrakeMultiplier(engineUpgradeIndexListFromUpgradeString);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0001D36C File Offset: 0x0001B56C
	public float GetEBrakeMultiplier(List<int> engineUpgradeIndexList)
	{
		float num = 0f;
		float num2 = 0f;
		if (engineUpgradeIndexList.Count >= 5)
		{
			CarEngineUpgrade.TireUpgradeValue tireUpgradeValue = new CarEngineUpgrade.TireUpgradeValue();
			int num3 = engineUpgradeIndexList[5];
			if (num3 >= 0 && num3 < this.TotalUpgrades(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES))
			{
				tireUpgradeValue = this.GetUpgradeDetails(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, num3) as CarEngineUpgrade.TireUpgradeValue;
				num = tireUpgradeValue._driftEBrakeDecPercentage;
			}
		}
		if (engineUpgradeIndexList.Count >= 8)
		{
			CarEngineUpgrade.SuspensionUpgradeValue suspensionUpgradeValue = new CarEngineUpgrade.SuspensionUpgradeValue();
			int num4 = engineUpgradeIndexList[8];
			if (num4 >= 0 && num4 < this.TotalUpgrades(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION))
			{
				suspensionUpgradeValue = this.GetUpgradeDetails(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, num4) as CarEngineUpgrade.SuspensionUpgradeValue;
				num2 = suspensionUpgradeValue._driftEBrakeMultiplierPercentageDecrease;
			}
		}
		return num + num2 - num2 * num;
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0001D420 File Offset: 0x0001B620
	public void UpgradeCar(string upgradeIndexString, CarEngine carEngine, RevEngineModel soundEngine)
	{
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(upgradeIndexString);
		for (int i = 0; i < engineUpgradeIndexListFromUpgradeString.Count; i++)
		{
			this.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexListFromUpgradeString[i], carEngine, soundEngine);
		}
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0001D45C File Offset: 0x0001B65C
	public void UpgradeCar(List<int> engineUpgradeIndexList, CarEngine carEngine, RevEngineModel soundEngine)
	{
		for (int i = 0; i < engineUpgradeIndexList.Count; i++)
		{
			this.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexList[i], carEngine, soundEngine);
		}
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0001D490 File Offset: 0x0001B690
	public void UpgradeCar(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeIndex, CarEngine carEngine, RevEngineModel soundEngine)
	{
		if (upgradeIndex >= this.TotalUpgrades(category))
		{
			return;
		}
		this._upgradeIndexList[category] = upgradeIndex;
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
		{
			CarEngineUpgrade.EngineUpgradeValue engineUpgradeValue = new CarEngineUpgrade.EngineUpgradeValue();
			if (upgradeIndex != -1)
			{
				engineUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.EngineUpgradeValue;
			}
			carEngine.CarTorque.UpgradeRedZone(engineUpgradeValue._redZoneIncrease);
			carEngine.CarTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.ENGINE, engineUpgradeValue._torqueIncrease);
			if (soundEngine != null)
			{
				soundEngine.Initialize(engineUpgradeValue._engineSoundModFileName, engineUpgradeValue._engineSoundVolume);
			}
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
		{
			CarEngineUpgrade.IntakeUpgradeValue intakeUpgradeValue = new CarEngineUpgrade.IntakeUpgradeValue();
			if (upgradeIndex != -1)
			{
				intakeUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.IntakeUpgradeValue;
			}
			carEngine.CarTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.INTAKE, intakeUpgradeValue._torqueIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
		{
			CarEngineUpgrade.ExhaustUpgradeValue exhaustUpgradeValue = new CarEngineUpgrade.ExhaustUpgradeValue();
			if (upgradeIndex != -1)
			{
				exhaustUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.ExhaustUpgradeValue;
			}
			carEngine.CarTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.EXHAUST, exhaustUpgradeValue._torqueIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
		{
			CarEngineUpgrade.GearboxUpgradeValue gearboxUpgradeValue = new CarEngineUpgrade.GearboxUpgradeValue();
			if (upgradeIndex != -1)
			{
				gearboxUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.GearboxUpgradeValue;
			}
			carEngine.CarDifferential.UpgradeDifferentialRatio(gearboxUpgradeValue._differentialRatioIncrease);
			carEngine.CarTorque.UpgradeShiftWindow(gearboxUpgradeValue._shiftWindowPercentageIncrease, gearboxUpgradeValue._startShiftWindowPercentageIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
		{
			CarEngineUpgrade.FlywheelUpgradeValue flywheelUpgradeValue = new CarEngineUpgrade.FlywheelUpgradeValue();
			if (upgradeIndex != -1)
			{
				flywheelUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.FlywheelUpgradeValue;
			}
			carEngine.CarGear.UpgradeFlywheelShiftDelay(flywheelUpgradeValue._flywheelShiftDelayDecrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
		{
			CarEngineUpgrade.TireUpgradeValue tireUpgradeValue = new CarEngineUpgrade.TireUpgradeValue();
			if (upgradeIndex != -1)
			{
				tireUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.TireUpgradeValue;
			}
			carEngine.CarWheels.UpgradeFrictionCoefficient(tireUpgradeValue._frictionCoefficientIncrease);
			carEngine.CarNOS.UpgradePerfectLaunchBoostIncPercentage(tireUpgradeValue._perfectLaunchBoostIncPercentage);
			carEngine.CarBrake.UpgradeDriftEBrakeDecPercentage(tireUpgradeValue._driftEBrakeDecPercentage);
			carEngine.CarBrake.UpgradeLaunchBrakingForceDecPercentage(tireUpgradeValue._launchBrakingForceDecPercentage);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
		{
			CarEngineUpgrade.BodyUpgradeValue bodyUpgradeValue = new CarEngineUpgrade.BodyUpgradeValue();
			if (upgradeIndex != -1)
			{
				bodyUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.BodyUpgradeValue;
			}
			carEngine.CarWeight.UpgradeWeight(bodyUpgradeValue._weightDecrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
		{
			CarEngineUpgrade.NosUpgradeValue nosUpgradeValue = new CarEngineUpgrade.NosUpgradeValue();
			if (upgradeIndex != -1)
			{
				nosUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.NosUpgradeValue;
			}
			carEngine.CarNOS.UpgradeNOS(nosUpgradeValue._torqueIncrease, nosUpgradeValue._durationIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
		{
			CarEngineUpgrade.SuspensionUpgradeValue suspensionUpgradeValue = new CarEngineUpgrade.SuspensionUpgradeValue();
			if (upgradeIndex != -1)
			{
				suspensionUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.SuspensionUpgradeValue;
			}
			carEngine.CarBrake.UpgradeEBrakeMultiplier(suspensionUpgradeValue._driftEBrakeMultiplierPercentageDecrease);
			carEngine.CarBrake.UpgradeDriftGreenWindow(suspensionUpgradeValue._driftGreenWindowPercentageIncrease);
			carEngine.CarWeight.UpgradeMaxWeightShiftAngle(suspensionUpgradeValue._pitchAngleDecrease, suspensionUpgradeValue._rollAngleDecrease);
			break;
		}
		}
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0001D76C File Offset: 0x0001B96C
	public void ResetAllUpgrades(CarEngine carEngine)
	{
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			this.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, -1, carEngine, null);
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x06000264 RID: 612 RVA: 0x0001D7AC File Offset: 0x0001B9AC
	public static string StockEngineUpgradeIndexString
	{
		get
		{
			string text = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				text = text + -1 + ",";
			}
			return text.TrimEnd(new char[] { ',' });
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000265 RID: 613 RVA: 0x0001D80C File Offset: 0x0001BA0C
	public static string MaxEngineUpgradeIndexString
	{
		get
		{
			string text = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				text = text + CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL + ",";
			}
			return text.TrimEnd(new char[] { ',' });
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000266 RID: 614 RVA: 0x0001D870 File Offset: 0x0001BA70
	public string EngineUpgradeIndexString
	{
		get
		{
			string text = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				text = text + this._upgradeIndexList[(CarDB.ENGINE_UPGRADE_CATEGORY)i] + ",";
			}
			return text.TrimEnd(new char[] { ',' });
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000267 RID: 615 RVA: 0x0001D8D8 File Offset: 0x0001BAD8
	public int MaxUpgradeIndex
	{
		get
		{
			int num = 0;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				int num2 = this.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i) - 1;
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00003AA5 File Offset: 0x00001CA5
	public void LoadPrestigeUpgrade(CarDB.Recipe recipe)
	{
		this.PrestigeCar(base.gameObject, recipe.PrestigeCar, recipe.CarClass);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0001D924 File Offset: 0x0001BB24
	public void PrestigeUpgradeCar(string prestigeCarPrefabName, CarClass.CAR_CLASS prestigeCarClass)
	{
		if (string.IsNullOrEmpty(prestigeCarPrefabName))
		{
			return;
		}
		Profile.Instance.Recipe.PrestigeCar = prestigeCarPrefabName;
		Profile.Instance.Recipe.CarClass = prestigeCarClass;
		this.PrestigeCar(base.gameObject, prestigeCarPrefabName, prestigeCarClass);
		Profile.Instance.Recipe = Profile.Instance.Recipe;
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0001D980 File Offset: 0x0001BB80
	private void PrestigeCar(GameObject carAttributeObj, string prestigeCarPrefabName, CarClass.CAR_CLASS prestigeCarClass)
	{
		GameObject @object = Util.GetObject(carAttributeObj.transform.root.gameObject, prestigeCarPrefabName);
		if (@object != null && @object.tag.Equals("Prestige"))
		{
			global::UnityEngine.Object.Destroy(@object);
		}
		if (string.IsNullOrEmpty(CarDB.GetPrefabPath(prestigeCarPrefabName)))
		{
			global::EB.Debug.LogError("prestige car prefab path for " + prestigeCarPrefabName + " is bad!", new object[0]);
			return;
		}
		global::UnityEngine.Object object2 = Assets.Load(CarDB.GetPrefabPath(prestigeCarPrefabName));
		GameObject gameObject = global::UnityEngine.Object.Instantiate(object2) as GameObject;
		gameObject.tag = "Prestige";
		gameObject.hideFlags = HideFlags.DontSave;
		gameObject.transform.parent = carAttributeObj.transform.root;
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarEngine>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarController>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<PlayerController>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarModelAttributes>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarData>());
		global::UnityEngine.Object.Destroy(Util.GetObjectExactMatch(gameObject, "Collider"));
		CarClass.CAR_CLASS @class = gameObject.GetComponent<CarClass>()._class;
		if (@class != prestigeCarClass)
		{
			global::UnityEngine.Debug.LogError(string.Concat(new object[] { "The prestige car prefab does not have the matching car class. Class required: ", prestigeCarClass, " --- Prestige prefab car class: ", @class }));
		}
		carAttributeObj.GetComponent<CarClass>()._class = prestigeCarClass;
		carAttributeObj.GetComponent<RevEngineModel>().CopyFrom(gameObject.GetComponentInChildren<RevEngineModel>());
		carAttributeObj.GetComponentInChildren<CarBrake>().CopyFrom(gameObject.GetComponentInChildren<CarBrake>());
		carAttributeObj.GetComponentInChildren<CarDifferential>().CopyFrom(gameObject.GetComponentInChildren<CarDifferential>());
		carAttributeObj.GetComponentInChildren<CarGear>().CopyFrom(gameObject.GetComponentInChildren<CarGear>());
		carAttributeObj.GetComponentInChildren<CarNOS>().CopyFrom(gameObject.GetComponentInChildren<CarNOS>());
		carAttributeObj.GetComponentInChildren<CarSuspension>().CopyFrom(gameObject.GetComponentInChildren<CarSuspension>());
		carAttributeObj.GetComponentInChildren<CarTorque>().CopyFrom(gameObject.GetComponentInChildren<CarTorque>());
		carAttributeObj.GetComponentInChildren<CarWeight>().CopyFrom(gameObject.GetComponentInChildren<CarWeight>());
		carAttributeObj.GetComponentInChildren<CarWheels>().CopyFrom(gameObject.GetComponentInChildren<CarWheels>());
		CarEngineUpgrade component = gameObject.GetComponent<CarEngineUpgrade>();
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			CarEngineUpgrade.UpgradeAttributes[] upgradeIndexList = component.GetUpgradeIndexList(engine_UPGRADE_CATEGORY);
			CarEngineUpgrade.UpgradeAttributes[] upgradeIndexList2 = this.GetUpgradeIndexList(engine_UPGRADE_CATEGORY);
			for (int i = 0; i <= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL; i++)
			{
				upgradeIndexList2[i] = upgradeIndexList[i];
			}
		}
		CarEngine component2 = carAttributeObj.GetComponent<CarEngine>();
		component2.SetupEngineUpgrades(Profile.Instance.Recipe, false);
		global::UnityEngine.Object.Destroy(gameObject);
	}

	// Token: 0x04000268 RID: 616
	public static readonly int MAXIMUM_UPGRADE_LEVEL = 4;

	// Token: 0x04000269 RID: 617
	public CarEngineUpgrade.EngineUpgradeValue[] _engineUpgrade;

	// Token: 0x0400026A RID: 618
	public CarEngineUpgrade.IntakeUpgradeValue[] _intakeUpgrade;

	// Token: 0x0400026B RID: 619
	public CarEngineUpgrade.ExhaustUpgradeValue[] _exhaustUpgrade;

	// Token: 0x0400026C RID: 620
	public CarEngineUpgrade.GearboxUpgradeValue[] _gearboxUpgrade;

	// Token: 0x0400026D RID: 621
	public CarEngineUpgrade.FlywheelUpgradeValue[] _flywheelUpgrade;

	// Token: 0x0400026E RID: 622
	public CarEngineUpgrade.TireUpgradeValue[] _tireUpgrade;

	// Token: 0x0400026F RID: 623
	public CarEngineUpgrade.BodyUpgradeValue[] _bodyUpgrade;

	// Token: 0x04000270 RID: 624
	public CarEngineUpgrade.NosUpgradeValue[] _nosUpgrade;

	// Token: 0x04000271 RID: 625
	public CarEngineUpgrade.SuspensionUpgradeValue[] _suspensionUpgrade;

	// Token: 0x04000272 RID: 626
	private Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> _upgradeIndexList = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int>();

	// Token: 0x02000057 RID: 87
	[global::System.Serializable]
	public class UpgradeAttributes
	{
		// Token: 0x0600026C RID: 620 RVA: 0x0001DC2C File Offset: 0x0001BE2C
		public int GetHardCurrency(CarClass.CAR_CLASS carClass, int upgradeIndex, float eliteCarModifier = 0f)
		{
			int num = this.GetSaleHardCurrency(carClass);
			num = ((num == 0) ? Mathf.RoundToInt(Tuning.Instance.PUHardCurCarClassMultiplier[(int)carClass] * this._hardCurrency) : num);
			float num2 = 1f - Tuning.Instance.PUHardCurDiscPerUpgradeLevel(upgradeIndex);
			if (PremiumAccountManager.Instance.IsMember())
			{
				num2 += Tuning.Instance.PremiumAccountDiscount;
			}
			num2 = Mathf.Min(num2, 0.99f);
			float num3 = Mathf.Min(eliteCarModifier, 0.99f);
			int num4 = Mathf.RoundToInt(Mathf.Min((float)num * (1f - num2), this._hardCurrency * (1f - num3)));
			return Mathf.Max(1, num4);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0001DCDC File Offset: 0x0001BEDC
		public int GetSoftCurrency(CarClass.CAR_CLASS carClass, int upgradeIndex, float eliteCarModifier = 0f)
		{
			int num = this.GetSaleSoftCurrency(carClass);
			num = ((num == 0) ? Mathf.RoundToInt(Tuning.Instance.PUSoftCurCarClassMultiplier[(int)carClass] * this._softCurrency) : num);
			float num2 = 1f - Tuning.Instance.PUSoftCurDiscPerUpgradeLevel(upgradeIndex);
			if (PremiumAccountManager.Instance.IsMember())
			{
				num2 += Tuning.Instance.PremiumAccountDiscount;
			}
			num2 = Mathf.Min(num2, 0.99f);
			float num3 = Mathf.Min(eliteCarModifier, 0.99f);
			int num4 = Mathf.RoundToInt(Mathf.Min((float)num * (1f - num2), this._softCurrency * (1f - num3)));
			return Mathf.Max(1, num4);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00003AD2 File Offset: 0x00001CD2
		public int GetOrigHardCurrency(CarClass.CAR_CLASS carClass)
		{
			return Mathf.RoundToInt(Tuning.Instance.PUHardCurCarClassMultiplier[(int)carClass] * this._hardCurrency);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00003AEC File Offset: 0x00001CEC
		public int GetOrigSoftCurrency(CarClass.CAR_CLASS carClass)
		{
			return Mathf.RoundToInt(Tuning.Instance.PUSoftCurCarClassMultiplier[(int)carClass] * this._softCurrency);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00003B06 File Offset: 0x00001D06
		public bool OnSoftCurrencySale(CarClass.CAR_CLASS carClass)
		{
			return this._saleSoftCurrency != 0f || Tuning.Instance.PUSoftCurDiscPerCarClass((int)carClass) != 1f;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00003B30 File Offset: 0x00001D30
		public bool OnHardCurrencySale(CarClass.CAR_CLASS carClass)
		{
			return this._saleHardCurrency != 0f || Tuning.Instance.PUHardCurDiscPerCarClass((int)carClass) != 1f;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001DD8C File Offset: 0x0001BF8C
		private int GetSaleHardCurrency(CarClass.CAR_CLASS carClass)
		{
			if (this._saleHardCurrency != 0f)
			{
				return Mathf.RoundToInt(Tuning.Instance.PUHardCurCarClassMultiplier[(int)carClass] * this._saleHardCurrency);
			}
			if (Tuning.Instance.PUHardCurDiscPerCarClass((int)carClass) != 1f)
			{
				return Mathf.RoundToInt((float)this.GetOrigHardCurrency(carClass) * Tuning.Instance.PUHardCurDiscPerCarClass((int)carClass));
			}
			return 0;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0001DDF4 File Offset: 0x0001BFF4
		private int GetSaleSoftCurrency(CarClass.CAR_CLASS carClass)
		{
			if (this._saleSoftCurrency != 0f)
			{
				return Mathf.RoundToInt(Tuning.Instance.PUSoftCurCarClassMultiplier[(int)carClass] * this._saleSoftCurrency);
			}
			if (Tuning.Instance.PUSoftCurDiscPerCarClass((int)carClass) != 1f)
			{
				return Mathf.RoundToInt((float)this.GetOrigSoftCurrency(carClass) * Tuning.Instance.PUSoftCurDiscPerCarClass((int)carClass));
			}
			return 0;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00003B5A File Offset: 0x00001D5A
		// (set) Token: 0x06000275 RID: 629 RVA: 0x00003B62 File Offset: 0x00001D62
		public float BaseHardCurrency
		{
			get
			{
				return this._hardCurrency;
			}
			set
			{
				this._hardCurrency = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00003B6B File Offset: 0x00001D6B
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00003B73 File Offset: 0x00001D73
		public float BaseSoftCurrency
		{
			get
			{
				return this._softCurrency;
			}
			set
			{
				this._softCurrency = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00003B7C File Offset: 0x00001D7C
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00003B84 File Offset: 0x00001D84
		public float BaseSaleHardCurrency
		{
			get
			{
				return this._saleHardCurrency;
			}
			set
			{
				this._saleHardCurrency = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00003B8D File Offset: 0x00001D8D
		// (set) Token: 0x0600027B RID: 635 RVA: 0x00003B95 File Offset: 0x00001D95
		public float BaseSaleSoftCurrency
		{
			get
			{
				return this._saleSoftCurrency;
			}
			set
			{
				this._saleSoftCurrency = value;
			}
		}

		// Token: 0x04000273 RID: 627
		public string _description;

		// Token: 0x04000274 RID: 628
		[SerializeField]
		private float _hardCurrency;

		// Token: 0x04000275 RID: 629
		[SerializeField]
		private float _softCurrency;

		// Token: 0x04000276 RID: 630
		[SerializeField]
		private float _saleHardCurrency;

		// Token: 0x04000277 RID: 631
		[SerializeField]
		private float _saleSoftCurrency;

		// Token: 0x04000278 RID: 632
		public int _deliveryTime = 300;

		// Token: 0x04000279 RID: 633
		internal int StartDeliveryTime;

		// Token: 0x0400027A RID: 634
		internal bool _HasBeenDelivered;
	}

	// Token: 0x02000058 RID: 88
	[global::System.Serializable]
	public class EngineUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x0400027B RID: 635
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE;

		// Token: 0x0400027C RID: 636
		public float _torqueIncrease;

		// Token: 0x0400027D RID: 637
		public float _redZoneIncrease;

		// Token: 0x0400027E RID: 638
		public string _engineSoundModFileName;

		// Token: 0x0400027F RID: 639
		public float _engineSoundVolume;
	}

	// Token: 0x02000059 RID: 89
	[global::System.Serializable]
	public class IntakeUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000280 RID: 640
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE;

		// Token: 0x04000281 RID: 641
		public float _torqueIncrease;
	}

	// Token: 0x0200005A RID: 90
	[global::System.Serializable]
	public class ExhaustUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000282 RID: 642
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST;

		// Token: 0x04000283 RID: 643
		public float _torqueIncrease;
	}

	// Token: 0x0200005B RID: 91
	[global::System.Serializable]
	public class GearboxUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000284 RID: 644
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX;

		// Token: 0x04000285 RID: 645
		public float _differentialRatioIncrease;

		// Token: 0x04000286 RID: 646
		public float _shiftWindowPercentageIncrease;

		// Token: 0x04000287 RID: 647
		public float _startShiftWindowPercentageIncrease;
	}

	// Token: 0x0200005C RID: 92
	[global::System.Serializable]
	public class FlywheelUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000288 RID: 648
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL;

		// Token: 0x04000289 RID: 649
		public float _flywheelShiftDelayDecrease;
	}

	// Token: 0x0200005D RID: 93
	[global::System.Serializable]
	public class TireUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x0400028A RID: 650
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.TIRES;

		// Token: 0x0400028B RID: 651
		public float _frictionCoefficientIncrease;

		// Token: 0x0400028C RID: 652
		public float _driftEBrakeDecPercentage;

		// Token: 0x0400028D RID: 653
		public float _launchBrakingForceDecPercentage;

		// Token: 0x0400028E RID: 654
		public float _perfectLaunchBoostIncPercentage;
	}

	// Token: 0x0200005E RID: 94
	[global::System.Serializable]
	public class BodyUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x0400028F RID: 655
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;

		// Token: 0x04000290 RID: 656
		public float _weightDecrease;
	}

	// Token: 0x0200005F RID: 95
	[global::System.Serializable]
	public class NosUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000291 RID: 657
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS;

		// Token: 0x04000292 RID: 658
		public float _torqueIncrease;

		// Token: 0x04000293 RID: 659
		public float _durationIncrease;
	}

	// Token: 0x02000060 RID: 96
	[global::System.Serializable]
	public class SuspensionUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000294 RID: 660
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION;

		// Token: 0x04000295 RID: 661
		public float _driftGreenWindowPercentageIncrease;

		// Token: 0x04000296 RID: 662
		public float _driftEBrakeMultiplierPercentageDecrease;

		// Token: 0x04000297 RID: 663
		public float _pitchAngleDecrease;

		// Token: 0x04000298 RID: 664
		public float _rollAngleDecrease;

		// Token: 0x04000299 RID: 665
		public float _animationWeighting = 1f;
	}
}
