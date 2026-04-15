using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200006A RID: 106
public class EngineUpgradeDB
{
	// Token: 0x060002B8 RID: 696 RVA: 0x00003D45 File Offset: 0x00001F45
	public static void Initialize()
	{
		Memory.Unlock(EngineUpgradeDB._engineUpgradeMetaDataDicByHash);
		EngineUpgradeDB._engineUpgradeMetaDataDicByHash.Clear();
		EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName.Clear();
		EngineUpgradeDB.LoadMetaData();
		Memory.Lock(EngineUpgradeDB._engineUpgradeMetaDataDicByHash, true);
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0001E1A0 File Offset: 0x0001C3A0
	public static void LoadMetaData()
	{
		string empty = string.Empty;
		TextAsset textAsset = CarDB.LoadTextAsset("Bundles/cars/engineupgradedb", ref empty);
		object obj = JSON.Parse(empty);
		List<EngineUpgradeDB.EngineUpgradeMetaData> list = null;
		if (Serialization.Deserialize<List<EngineUpgradeDB.EngineUpgradeMetaData>>(Dot.Array("epmt", obj, null), ref list))
		{
			foreach (EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData in list)
			{
				EngineUpgradeDB._engineUpgradeMetaDataDicByHash[engineUpgradeMetaData.Hash] = engineUpgradeMetaData;
				if (EngineUpgradeDB.GetEngineUpgradeMetaDataList(engineUpgradeMetaData.carPrefabName) == null)
				{
					EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName[engineUpgradeMetaData.carPrefabName] = new List<EngineUpgradeDB.EngineUpgradeMetaData>();
				}
				EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName[engineUpgradeMetaData.carPrefabName].Add(engineUpgradeMetaData);
			}
		}
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00003D75 File Offset: 0x00001F75
	public static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeMetaData(string carPrefabName, string engineUpgradeString)
	{
		return EngineUpgradeDB.GetEngineUpgradeMetaData(Hash.StringHash(carPrefabName + engineUpgradeString));
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0001E278 File Offset: 0x0001C478
	public static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeMetaData(int hash)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = null;
		if (EngineUpgradeDB._engineUpgradeMetaDataDicByHash.TryGetValue(hash, out engineUpgradeMetaData))
		{
			return engineUpgradeMetaData;
		}
		return null;
	}

	// Token: 0x060002BC RID: 700 RVA: 0x0001E29C File Offset: 0x0001C49C
	public static List<EngineUpgradeDB.EngineUpgradeMetaData> GetEngineUpgradeMetaDataList(string carPrefabName)
	{
		List<EngineUpgradeDB.EngineUpgradeMetaData> list = null;
		if (EngineUpgradeDB._engineUpgradeMetaDataDicByCarPrefabName.TryGetValue(carPrefabName, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0001E2C0 File Offset: 0x0001C4C0
	public static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeMetadataForQuarterMile(string carPrefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeForQuarterMile;
		for (;;)
		{
			engineUpgradeForQuarterMile = EngineUpgradeDB.GetEngineUpgradeForQuarterMile(carPrefabName, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax);
			if (engineUpgradeForQuarterMile != null)
			{
				break;
			}
			quarterMileTimeMin -= 0.1f;
			quarterMileTimeMax += 0.1f;
			if (quarterMileTimeMin < -20f)
			{
				goto Block_1;
			}
		}
		return engineUpgradeForQuarterMile;
		Block_1:
		global::UnityEngine.Debug.LogError("Error finding the engine upgrade for the given quarter mile. Please make sure quarterMile is calculated for " + carPrefabName);
		return engineUpgradeForQuarterMile;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0001E31C File Offset: 0x0001C51C
	private static EngineUpgradeDB.EngineUpgradeMetaData GetEngineUpgradeForQuarterMile(string carPrefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		List<EngineUpgradeDB.EngineUpgradeMetaData> engineUpgradeMetaDataList = EngineUpgradeDB.GetEngineUpgradeMetaDataList(carPrefabName);
		if (engineUpgradeMetaDataList == null)
		{
			return null;
		}
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = null;
		foreach (EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData2 in engineUpgradeMetaDataList)
		{
			if (engineUpgradeMetaData2.quarterMile >= quarterMileTimeMin && engineUpgradeMetaData2.quarterMile <= quarterMileTimeMax && (engineUpgradeMetaData == null || Mathf.Abs(engineUpgradeMetaData2.quarterMile - quarterMileTime) < Mathf.Abs(engineUpgradeMetaData.quarterMile - quarterMileTime)))
			{
				engineUpgradeMetaData = engineUpgradeMetaData2;
			}
		}
		return engineUpgradeMetaData;
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0001E3BC File Offset: 0x0001C5BC
	public static float SimulateQuarterMileForEngineUpgradeString(CarDB.Recipe carRecipe, string engineUpgradeIndexString, float timeIncrement, out float eBrakeMultiplier)
	{
		string text = ((!string.IsNullOrEmpty(carRecipe.PrestigeCar)) ? carRecipe.PrestigeCarPrefabPath : carRecipe.PrefabPath);
		if (!string.IsNullOrEmpty(carRecipe.PrestigeCar) && string.IsNullOrEmpty(carRecipe.PrestigeCarPrefabPath))
		{
			global::EB.Debug.LogError("prestige car prefab path for " + carRecipe.PrestigeCar + " is bad!", new object[0]);
			text = carRecipe.PrefabPath;
		}
		global::UnityEngine.Object @object = Assets.Load(text);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(@object) as GameObject;
		CarEngine component = gameObject.GetComponent<CarEngine>();
		CarEngineUpgrade component2 = gameObject.GetComponent<CarEngineUpgrade>();
		if (RaceWarsManager.Instance != null && carRecipe.IsCurrentlyElite())
		{
			float num = Tuning.Instance.EliteCarTransmissionUpgradePct[(int)carRecipe.CarClass];
			component.CarGear.UpgradeTransmissionEfficiency(num);
			carRecipe.EliteTransmissionApplied = num;
		}
		else if (carRecipe.IsEliteCar() && !carRecipe.IsCurrentlyElite())
		{
			component.CarGear.UpgradeTransmissionEfficiency(1f);
			carRecipe.EliteTransmissionApplied = 1f;
		}
		eBrakeMultiplier = component2.GetEBrakeMultiplier(engineUpgradeIndexString);
		CarData component3 = gameObject.GetComponent<CarData>();
		if (component3.IsPrestige)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate(Resources.Load("Misc/SimulationSampleModel"), Vector3.zero, Quaternion.identity) as GameObject;
			gameObject2.transform.parent = gameObject.transform;
			gameObject2.name = "Model";
		}
		component.Initialize();
		component.ToggleEngineOn(true);
		AiDragDriver aiDragDriver = gameObject.AddComponent(typeof(AiDragDriver)) as AiDragDriver;
		aiDragDriver.Initialize();
		aiDragDriver.UseNOS = false;
		gameObject.GetComponentInChildren<CarTorque>().Initialize();
		component2.UpgradeCar(engineUpgradeIndexString, component, null);
		float quarterMileTime = EngineUpgradeDB.GetQuarterMileTime(gameObject, component, aiDragDriver, timeIncrement, true);
		global::UnityEngine.Debug.Log(string.Concat(new object[] { text, " Quarter Mile Time: ", quarterMileTime, " ---- Upgrade String: ", engineUpgradeIndexString }));
		global::UnityEngine.Object.Destroy(gameObject);
		return quarterMileTime;
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00003D88 File Offset: 0x00001F88
	public static float GetQuarterMileTime(GameObject prefabParentObject, CarEngine carEngine, AiDragDriver aiDragDriver, float timeIncrement, bool useNOS)
	{
		return EngineUpgradeDB.GetRaceTime(prefabParentObject, carEngine, aiDragDriver, timeIncrement, useNOS, 402.336f);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00003D9A File Offset: 0x00001F9A
	public static float GetHalfMileTime(GameObject prefabParentObject, CarEngine carEngine, AiDragDriver aiDragDriver, float timeIncrement, bool useNOS)
	{
		return EngineUpgradeDB.GetRaceTime(prefabParentObject, carEngine, aiDragDriver, timeIncrement, useNOS, 804.672f);
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0001E5BC File Offset: 0x0001C7BC
	public static float GetRaceTime(GameObject prefabParentObject, CarEngine carEngine, AiDragDriver aiDragDriver, float timeIncrement, bool useNOS, float distance)
	{
		bool flag = false;
		prefabParentObject.transform.position = Vector3.zero;
		carEngine.CarNOS.SetAsAi();
		carEngine.DebugResetCarPosition();
		carEngine.StartRace(2f, carEngine.PerfectShiftRPM);
		float num = 0f;
		while (carEngine.GetForwardMagnitude(prefabParentObject.transform.position) <= distance)
		{
			aiDragDriver.ShiftIfNeeded();
			carEngine.UpdateEngine(timeIncrement);
			carEngine.CarNOS.UpdateNOS(timeIncrement);
			if (useNOS && !flag && carEngine.Gear == 2)
			{
				carEngine.CarNOS.Initialize(true);
				carEngine.CarNOS.SetAsAi();
				flag = true;
				carEngine.ApplyNOS();
			}
			num += timeIncrement;
		}
		prefabParentObject.transform.position = Vector3.zero;
		return num;
	}

	// Token: 0x040002C8 RID: 712
	public const string ENGINE_UPGRADE_METADATA_TAG = "epmt";

	// Token: 0x040002C9 RID: 713
	private static Dictionary<int, EngineUpgradeDB.EngineUpgradeMetaData> _engineUpgradeMetaDataDicByHash = new Dictionary<int, EngineUpgradeDB.EngineUpgradeMetaData>();

	// Token: 0x040002CA RID: 714
	private static Dictionary<string, List<EngineUpgradeDB.EngineUpgradeMetaData>> _engineUpgradeMetaDataDicByCarPrefabName = new Dictionary<string, List<EngineUpgradeDB.EngineUpgradeMetaData>>();

	// Token: 0x0200006B RID: 107
	[global::EB.Serializable]
	public class EngineUpgradeMetaData
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00003DAC File Offset: 0x00001FAC
		public int Hash
		{
			get
			{
				return global::EB.Hash.StringHash(this.carPrefabName + this.engineUpgradeString);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00003DC4 File Offset: 0x00001FC4
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0001E68C File Offset: 0x0001C88C
		public void SetEngineUpgradeString(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, float> engineUpgradeList)
		{
			this.engineUpgradeString = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				this.engineUpgradeString = this.engineUpgradeString + engineUpgradeList[(CarDB.ENGINE_UPGRADE_CATEGORY)i] + ",";
			}
			this.engineUpgradeString = this.engineUpgradeString.TrimEnd(new char[] { ',' });
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00003DCC File Offset: 0x00001FCC
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x040002CB RID: 715
		[global::EB.Serializable(Tag = "cpn")]
		public string carPrefabName;

		// Token: 0x040002CC RID: 716
		[global::EB.Serializable(Tag = "eus")]
		public string engineUpgradeString;

		// Token: 0x040002CD RID: 717
		[global::EB.Serializable(Tag = "qm")]
		public float quarterMile;
	}
}
