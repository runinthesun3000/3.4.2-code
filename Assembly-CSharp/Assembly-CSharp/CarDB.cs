using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class CarDB
{
	// Token: 0x060001E3 RID: 483 RVA: 0x0001B27C File Offset: 0x0001947C
	static CarDB()
	{
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			CarDB._carMetaDataByClass[car_CLASS] = new List<CarDB.CarMetaData>();
		}
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x000035FB File Offset: 0x000017FB
	public static void Initialize()
	{
		CarDB.LoadMetaData();
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0001B358 File Offset: 0x00019558
	public static void LoadTuningData()
	{
		Memory.Unlock(CarDB._carMetaData);
		Memory.Unlock(CarDB._defaultEngineUpgradeMetaDataDicByHash);
		Memory.Unlock(CarDB._partMetaDataDicByHash);
		Memory.Unlock(CarDB._visualUpgradeMetaDataDicByHash);
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			string text = "cardb." + StringUtil.SafeKey(carMetaData.name);
			tuningManager.Apply(carMetaData, text);
		}
		foreach (CarDB.VisualUpgradeMetaData visualUpgradeMetaData in CarDB._visualUpgradeMetaDataDicByHash.Values)
		{
			string text2 = "upgradedb." + StringUtil.SafeKey(visualUpgradeMetaData.hashName);
			tuningManager.Apply(visualUpgradeMetaData, text2);
		}
		CarManager.Instance.SanitizeRecipes();
		Memory.Lock(CarDB._carMetaData, true);
		Memory.Lock(CarDB._defaultEngineUpgradeMetaDataDicByHash, true);
		Memory.Lock(CarDB._partMetaDataDicByHash, true);
		Memory.Lock(CarDB._visualUpgradeMetaDataDicByHash, true);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0001B49C File Offset: 0x0001969C
	public static void LoadMetaData()
	{
		Memory.Unlock(CarDB._carMetaData);
		Memory.Unlock(CarDB._defaultEngineUpgradeMetaDataDicByHash);
		Memory.Unlock(CarDB._partMetaDataDicByHash);
		Memory.Unlock(CarDB._visualUpgradeMetaDataDicByHash);
		string empty = string.Empty;
		TextAsset textAsset = CarDB.LoadTextAsset("Bundles/cars/cardatadb", ref empty);
		object obj = JSON.Parse(empty);
		if (Serialization.Deserialize<List<CarDB.CarMetaData>>(obj, ref CarDB._carMetaData))
		{
			foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
			{
				CarDB._carMetaDataLookup[carMetaData.hash] = carMetaData;
				CarDB._carMetaDataByClass[(CarClass.CAR_CLASS)carMetaData.carClass].Add(carMetaData);
				if (carMetaData.isDefault)
				{
					if (string.IsNullOrEmpty(CarDB._defaultCarPrefabInfo._name))
					{
						CarDB._defaultCarPrefabInfo._name = carMetaData.name;
						CarDB._defaultCarPrefabInfo._carClass = (CarClass.CAR_CLASS)carMetaData.carClass;
						CarDB._defaultCarPrefabInfo._name = carMetaData.name;
					}
					else
					{
						global::UnityEngine.Debug.LogWarning("More than one default car! " + CarDB._defaultCarPrefabInfo._name + " and " + carMetaData.name);
					}
					CarDB._defaultCarHash = carMetaData.hash;
				}
				if (carMetaData.isUnlockedByDefault)
				{
					CarDB._startingCarsList.Add(carMetaData.name);
				}
			}
		}
		Assets.Unload(textAsset);
		string empty2 = string.Empty;
		TextAsset textAsset2 = CarDB.LoadTextAsset("Bundles/cars/cardb", ref empty2);
		object obj2 = JSON.Parse(empty2);
		List<CarDB.EngineUpgradeMetaData> list = null;
		if (Serialization.Deserialize<List<CarDB.EngineUpgradeMetaData>>(Dot.Array("eu", obj2, null), ref list))
		{
			foreach (CarDB.EngineUpgradeMetaData engineUpgradeMetaData in list)
			{
				CarDB._defaultEngineUpgradeMetaDataDicByHash[engineUpgradeMetaData.Hash] = engineUpgradeMetaData;
				CarDB._defaultEngineUpgradeMetaDataDicByCat[(CarDB.ENGINE_UPGRADE_CATEGORY)engineUpgradeMetaData.category] = engineUpgradeMetaData;
			}
		}
		List<CarDB.PartMetaData> list2 = null;
		if (Serialization.Deserialize<List<CarDB.PartMetaData>>(Dot.Array("p", obj2, null), ref list2))
		{
			foreach (CarDB.PartMetaData partMetaData in list2)
			{
				CarDB._partMetaDataDicByHash[partMetaData.Hash] = partMetaData;
				if (CarDB.GetPartMetaData(partMetaData.PartCategory) == null)
				{
					CarDB._partMetaDataDicByCat[partMetaData.PartCategory] = new List<CarDB.PartMetaData>();
				}
				CarDB._partMetaDataDicByCat[partMetaData.PartCategory].Add(partMetaData);
			}
		}
		List<CarDB.VisualUpgradeMetaData> list3 = null;
		if (Serialization.Deserialize<List<CarDB.VisualUpgradeMetaData>>(Dot.Array("vu", obj2, null), ref list3))
		{
			foreach (CarDB.VisualUpgradeMetaData visualUpgradeMetaData in list3)
			{
				CarDB._visualUpgradeMetaDataDicByHash[visualUpgradeMetaData.Hash] = visualUpgradeMetaData;
				if (CarDB.GetVisualUpgradeMetaDataList(visualUpgradeMetaData.VisualUpgradeCategory) == null)
				{
					CarDB._visualUpgradeMetaDataDicByCat[visualUpgradeMetaData.VisualUpgradeCategory] = new List<CarDB.VisualUpgradeMetaData>();
				}
				CarDB._visualUpgradeMetaDataDicByCat[visualUpgradeMetaData.VisualUpgradeCategory].Add(visualUpgradeMetaData);
			}
		}
		Memory.Lock(CarDB._carMetaData, true);
		Memory.Lock(CarDB._defaultEngineUpgradeMetaDataDicByHash, true);
		Memory.Lock(CarDB._partMetaDataDicByHash, true);
		Memory.Lock(CarDB._visualUpgradeMetaDataDicByHash, true);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0001B83C File Offset: 0x00019A3C
	public static TextAsset LoadTextAsset(string assetName, ref string text)
	{
		if (Application.isPlaying)
		{
			TextAsset textAsset = Assets.Load<TextAsset>(assetName);
			text = textAsset.text;
			return textAsset;
		}
		StreamReader streamReader = new StreamReader(Application.dataPath + "/Bundles/cars/" + assetName + ".txt");
		text = streamReader.ReadToEnd();
		streamReader.Close();
		return null;
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0001B890 File Offset: 0x00019A90
	public static CarDB.CarMetaData GetCarMetaData(int hash)
	{
		CarDB.CarMetaData carMetaData = null;
		if (CarDB._carMetaDataLookup.TryGetValue(hash, out carMetaData))
		{
			return carMetaData;
		}
		return null;
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00003602 File Offset: 0x00001802
	public static CarDB.CarMetaData GetCarMetaData(string carName)
	{
		return CarDB.GetCarMetaData(Hash.StringHash(carName));
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0001B8B4 File Offset: 0x00019AB4
	public static CarDB.PartMetaData GetPartMetaData(int hash)
	{
		CarDB.PartMetaData partMetaData = null;
		if (CarDB._partMetaDataDicByHash.TryGetValue(hash, out partMetaData))
		{
			return partMetaData;
		}
		return null;
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0001B8D8 File Offset: 0x00019AD8
	public static List<CarDB.PartMetaData> GetPartMetaData(CarDB.PART_CATEGORY category)
	{
		List<CarDB.PartMetaData> list = null;
		if (CarDB._partMetaDataDicByCat.TryGetValue(category, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000360F File Offset: 0x0000180F
	public static List<int> GetVisualUpgradeHashList()
	{
		return new List<int>(CarDB._visualUpgradeMetaDataDicByHash.Keys);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0001B8FC File Offset: 0x00019AFC
	public static CarDB.VisualUpgradeMetaData GetVisualUpgradeMetaData(int hash)
	{
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = null;
		if (CarDB._visualUpgradeMetaDataDicByHash.TryGetValue(hash, out visualUpgradeMetaData))
		{
			return visualUpgradeMetaData;
		}
		return null;
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0001B920 File Offset: 0x00019B20
	public static List<CarDB.VisualUpgradeMetaData> GetVisualUpgradeMetaDataList(CarDB.VISUAL_UPGRADE_CATEGORY category)
	{
		List<CarDB.VisualUpgradeMetaData> list = null;
		if (CarDB._visualUpgradeMetaDataDicByCat.TryGetValue(category, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0001B944 File Offset: 0x00019B44
	public static CarDB.EngineUpgradeMetaData GetEngineUpgradeMetaData(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		CarDB.EngineUpgradeMetaData engineUpgradeMetaData = null;
		if (CarDB._defaultEngineUpgradeMetaDataDicByCat.TryGetValue(category, out engineUpgradeMetaData))
		{
			return engineUpgradeMetaData;
		}
		return null;
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00003620 File Offset: 0x00001820
	public static int GetDefaultCarRecipeHash()
	{
		return CarDB._defaultCarHash;
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00003627 File Offset: 0x00001827
	public static List<string> GetAllVisualUpgradeListForCarName(string carName)
	{
		if (RandomVisualUpgrade.RandomVisualUpgradeList.ContainsKey(carName))
		{
			return RandomVisualUpgrade.RandomVisualUpgradeList[carName];
		}
		return null;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00003646 File Offset: 0x00001846
	public static string GetRandomVisualUpgradeListForCarName(string carName)
	{
		if (RandomVisualUpgrade.RandomVisualUpgradeList.ContainsKey(carName))
		{
			return RandomVisualUpgrade.RandomVisualUpgradeList[carName][global::UnityEngine.Random.Range(0, RandomVisualUpgrade.RandomVisualUpgradeList[carName].Count)];
		}
		return string.Empty;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00003684 File Offset: 0x00001884
	public static CarDB.Recipe GetDefaultRecipe()
	{
		return CarDB.GetRecipe(CarDB.GetCarMetaData(CarDB._defaultCarPrefabInfo._name));
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0001B968 File Offset: 0x00019B68
	private static int GetDefaultPartId(CarDB.PART_CATEGORY category)
	{
		if (!CarDB._partMetaDataDicByCat.ContainsKey(category))
		{
			return 0;
		}
		foreach (CarDB.PartMetaData partMetaData in CarDB._partMetaDataDicByCat[category])
		{
			if (partMetaData.isDefault)
			{
				return partMetaData.Hash;
			}
		}
		return 0;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000369A File Offset: 0x0000189A
	private static int GetDefaultEngineUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		return CarDB._defaultEngineUpgradeMetaDataDicByCat[category].upgradeValue;
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x000036AC File Offset: 0x000018AC
	public static List<CarDB.CarMetaData> GetCars()
	{
		return CarDB._carMetaData;
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x000036B3 File Offset: 0x000018B3
	public static List<string> GetStartingCars()
	{
		return CarDB._startingCarsList;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x000036BA File Offset: 0x000018BA
	public static List<CarDB.CarMetaData> GetCarDataForClass(CarClass.CAR_CLASS carClass)
	{
		return CarDB._carMetaDataByClass[carClass];
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0001B9EC File Offset: 0x00019BEC
	public static CarDB.Recipe GetRecipe(CarDB.CarMetaData carMetaData)
	{
		CarDB.Recipe recipe = new CarDB.Recipe();
		recipe.CarClass = (CarClass.CAR_CLASS)carMetaData.carClass;
		recipe.Name = carMetaData.name;
		for (int i = 0; i < Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length; i++)
		{
			recipe._partHashList[i] = CarDB.GetDefaultPartId((CarDB.PART_CATEGORY)i);
		}
		recipe.ResetAllEngineUpgrades();
		recipe.SetVisualUpgradeFromVUString(carMetaData.defaultVisualUpgrade);
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(recipe.Name, CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList));
		if (engineUpgradeMetaData != null)
		{
			recipe.quartermile = engineUpgradeMetaData.quarterMile;
		}
		return recipe;
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0001BA88 File Offset: 0x00019C88
	public static int TotalVisibleCars(CarClass.CAR_CLASS carClass)
	{
		int num = 0;
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaDataByClass[carClass])
		{
			if (!carMetaData.isHidden)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0001BAF4 File Offset: 0x00019CF4
	public static CarDB.Recipe GetRandomRecipe(CarClass.CAR_CLASS carClass)
	{
		List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>();
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaDataByClass[carClass])
		{
			if (!carMetaData.isHidden)
			{
				list.Add(carMetaData);
			}
		}
		if (list.Count == 0)
		{
			global::UnityEngine.Debug.LogError("No cars can be found for class: " + carClass);
			return null;
		}
		int num = global::UnityEngine.Random.Range(0, list.Count);
		return CarDB.GetRecipe(list[num]);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0001BBA0 File Offset: 0x00019DA0
	public static CarDB.Recipe GetRandomRecipe()
	{
		List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>();
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			if (!carMetaData.isHidden)
			{
				list.Add(carMetaData);
			}
		}
		int num = global::UnityEngine.Random.Range(0, list.Count);
		return CarDB.GetRecipe(list[num]);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x000036C7 File Offset: 0x000018C7
	public static CarDB.Recipe GetRecipe(string prefabName)
	{
		return CarDB.GetRecipe(CarDB.GetCarMetaData(prefabName));
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0001BC24 File Offset: 0x00019E24
	public static CarDB.Recipe GetRecipeForQuarterMile(string prefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		CarDB.Recipe recipe = CarDB.GetRecipe(prefabName);
		return CarDB.AddEngineUpgradeToRecipe(prefabName, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, recipe);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0001BC44 File Offset: 0x00019E44
	public static CarDB.Recipe GetRandomRecipeForQuarterMile(float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		CarDB.Recipe randomRecipe = CarDB.GetRandomRecipe();
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(randomRecipe.PrefabPath);
		return CarDB.AddEngineUpgradeToRecipe(fileNameWithoutExtension, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, randomRecipe);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0001BC70 File Offset: 0x00019E70
	public static CarDB.Recipe GetRandomRecipeForQuarterMile(CarClass.CAR_CLASS carClass, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		CarDB.Recipe randomRecipe = CarDB.GetRandomRecipe(carClass);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(randomRecipe.PrefabPath);
		return CarDB.AddEngineUpgradeToRecipe(fileNameWithoutExtension, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, randomRecipe);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0001BC9C File Offset: 0x00019E9C
	public static CarDB.Recipe GetRandomPrestigeRecipeForQuarterMile(CarClass.CAR_CLASS carClass, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax)
	{
		CarDB.Recipe randomRecipe = CarDB.GetRandomRecipe();
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(randomRecipe.hash);
		if (carClass >= (CarClass.CAR_CLASS)carMetaData.prestigeUpgradeList.Count)
		{
			global::UnityEngine.Debug.LogWarning(string.Concat(new object[] { "Prestige level ", carClass, " isn't set for ", randomRecipe.Name, ". Using a different random recipe." }));
			return CarDB.GetRandomRecipeForQuarterMile(carClass, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax);
		}
		string text = carMetaData.prestigeUpgradeList[(int)carClass];
		randomRecipe.PrestigeCar = text;
		randomRecipe.CarClass = carClass;
		return CarDB.AddEngineUpgradeToRecipe(text, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax, randomRecipe);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0001BD38 File Offset: 0x00019F38
	private static CarDB.Recipe AddEngineUpgradeToRecipe(string carPrefabName, float quarterMileTime, float quarterMileTimeMin, float quarterMileTimeMax, CarDB.Recipe carRecipe)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetadataForQuarterMile = EngineUpgradeDB.GetEngineUpgradeMetadataForQuarterMile(carPrefabName, quarterMileTime, quarterMileTimeMin, quarterMileTimeMax);
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(engineUpgradeMetadataForQuarterMile.engineUpgradeString);
		for (int i = 0; i < engineUpgradeIndexListFromUpgradeString.Count; i++)
		{
			carRecipe.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexListFromUpgradeString[i]);
		}
		carRecipe.quartermile = engineUpgradeMetadataForQuarterMile.quarterMile;
		return carRecipe;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0001BD90 File Offset: 0x00019F90
	public static string GetPrefabPath(string prefabName)
	{
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(prefabName);
		if (carMetaData != null)
		{
			return "Bundles/cars/attributes/" + carMetaData.name;
		}
		return null;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0001BDBC File Offset: 0x00019FBC
	public static int GetVisualUpgradeHashFromString(string visualUpgradeString, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (visualUpgradeString.Equals(string.Empty))
		{
			global::UnityEngine.Debug.Log("Empty string is passed for visual upgrade string");
			return 0;
		}
		string[] array = visualUpgradeString.Split(new char[] { '&' });
		if ((CarDB.VISUAL_UPGRADE_CATEGORY)array.Length < visualUpgradeCategory)
		{
			global::UnityEngine.Debug.Log("Visual upgrade string passed is not in the right format");
			return 0;
		}
		return Convert.ToInt32(array[(int)visualUpgradeCategory]);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x000036D4 File Offset: 0x000018D4
	public static string TrimCarNamePrefix(string carName)
	{
		if (string.IsNullOrEmpty(carName))
		{
			return carName;
		}
		return carName.Remove(0, "car_attribute_".Length);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x000036F4 File Offset: 0x000018F4
	public static string AddCarNamePrefix(string carName)
	{
		if (!carName.StartsWith("car_attribute_"))
		{
			return "car_attribute_" + carName;
		}
		return carName;
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0001BE14 File Offset: 0x0001A014
	public static void DebugPrintCarHash()
	{
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			global::UnityEngine.Debug.Log(carMetaData.name + " " + carMetaData.hash);
		}
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0001BE88 File Offset: 0x0001A088
	public static void DebugPrintCarRecipes()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			if (carMetaData.isHidden)
			{
				text = text + CarDB.GetRecipe(carMetaData).ToJson() + "\n";
			}
			else
			{
				text2 = text2 + CarDB.GetRecipe(carMetaData).ToJson() + "\n";
			}
		}
		global::UnityEngine.Debug.Log("Non-Hidden Recipes:\n" + text2 + "\n\nHidden Recipes:\n" + text);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0001BF3C File Offset: 0x0001A13C
	public static void BuildCSCarList(Hashtable eBrakeUpgrades)
	{
		if (!Directory.Exists("../work/sparx-fast/sparx-fast/config/parts"))
		{
			Directory.CreateDirectory("../work/sparx-fast/sparx-fast/config/parts");
		}
		string text = Path.Combine("../work/sparx-fast/sparx-fast/config/parts", "cars.json");
		List<Hashtable> list = new List<Hashtable>();
		foreach (CarDB.CarMetaData carMetaData in CarDB._carMetaData)
		{
			list.Add(CarDB.GetRecipe(carMetaData).ToHashtable());
		}
		File.WriteAllText(text, JSON.Stringify(new Hashtable
		{
			{ "recipes", list },
			{ "eBrakeUpgrades", eBrakeUpgrades }
		}));
	}

	// Token: 0x040001C7 RID: 455
	public const string CAR_NAME_PREFIX = "car_attribute_";

	// Token: 0x040001C8 RID: 456
	private static Dictionary<int, CarDB.PartMetaData> _partMetaDataDicByHash = new Dictionary<int, CarDB.PartMetaData>();

	// Token: 0x040001C9 RID: 457
	private static Dictionary<CarDB.PART_CATEGORY, List<CarDB.PartMetaData>> _partMetaDataDicByCat = new Dictionary<CarDB.PART_CATEGORY, List<CarDB.PartMetaData>>();

	// Token: 0x040001CA RID: 458
	private static Dictionary<int, CarDB.VisualUpgradeMetaData> _visualUpgradeMetaDataDicByHash = new Dictionary<int, CarDB.VisualUpgradeMetaData>();

	// Token: 0x040001CB RID: 459
	private static Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, List<CarDB.VisualUpgradeMetaData>> _visualUpgradeMetaDataDicByCat = new Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, List<CarDB.VisualUpgradeMetaData>>();

	// Token: 0x040001CC RID: 460
	private static Dictionary<int, CarDB.EngineUpgradeMetaData> _defaultEngineUpgradeMetaDataDicByHash = new Dictionary<int, CarDB.EngineUpgradeMetaData>();

	// Token: 0x040001CD RID: 461
	private static Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CarDB.EngineUpgradeMetaData> _defaultEngineUpgradeMetaDataDicByCat = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CarDB.EngineUpgradeMetaData>();

	// Token: 0x040001CE RID: 462
	private static int _defaultCarHash;

	// Token: 0x040001CF RID: 463
	private static CarDB.CarPrefabInfo _defaultCarPrefabInfo;

	// Token: 0x040001D0 RID: 464
	private static List<CarDB.CarMetaData> _carMetaData = new List<CarDB.CarMetaData>();

	// Token: 0x040001D1 RID: 465
	private static Dictionary<int, CarDB.CarMetaData> _carMetaDataLookup = new Dictionary<int, CarDB.CarMetaData>();

	// Token: 0x040001D2 RID: 466
	private static Dictionary<CarClass.CAR_CLASS, List<CarDB.CarMetaData>> _carMetaDataByClass = new Dictionary<CarClass.CAR_CLASS, List<CarDB.CarMetaData>>();

	// Token: 0x040001D3 RID: 467
	private static List<string> _startingCarsList = new List<string>();

	// Token: 0x02000048 RID: 72
	public enum PART_CATEGORY
	{
		// Token: 0x040001D5 RID: 469
		BODY,
		// Token: 0x040001D6 RID: 470
		RIM_FRONT,
		// Token: 0x040001D7 RID: 471
		RIM_BLUR_FRONT,
		// Token: 0x040001D8 RID: 472
		BRAKE_FRONT,
		// Token: 0x040001D9 RID: 473
		BRAKE_REAR,
		// Token: 0x040001DA RID: 474
		SPOILER,
		// Token: 0x040001DB RID: 475
		LENS_FLARE_COLLIDER,
		// Token: 0x040001DC RID: 476
		SHADOW,
		// Token: 0x040001DD RID: 477
		UNDERGLOW,
		// Token: 0x040001DE RID: 478
		LICENSE_PLATE,
		// Token: 0x040001DF RID: 479
		TIRE_FRONT,
		// Token: 0x040001E0 RID: 480
		TIRE_REAR,
		// Token: 0x040001E1 RID: 481
		RIM_REAR,
		// Token: 0x040001E2 RID: 482
		RIM_BLUR_REAR
	}

	// Token: 0x02000049 RID: 73
	public enum BODY_PART_SIDE
	{
		// Token: 0x040001E4 RID: 484
		FL,
		// Token: 0x040001E5 RID: 485
		FR,
		// Token: 0x040001E6 RID: 486
		RL,
		// Token: 0x040001E7 RID: 487
		RR
	}

	// Token: 0x0200004A RID: 74
	public enum ENGINE_UPGRADE_CATEGORY
	{
		// Token: 0x040001E9 RID: 489
		ENGINE,
		// Token: 0x040001EA RID: 490
		INTAKE,
		// Token: 0x040001EB RID: 491
		EXHAUST,
		// Token: 0x040001EC RID: 492
		GEARBOX,
		// Token: 0x040001ED RID: 493
		FLYWHEEL,
		// Token: 0x040001EE RID: 494
		TIRES,
		// Token: 0x040001EF RID: 495
		BODY,
		// Token: 0x040001F0 RID: 496
		NITROUS,
		// Token: 0x040001F1 RID: 497
		SUSPENSION
	}

	// Token: 0x0200004B RID: 75
	public enum VISUAL_UPGRADE_CATEGORY
	{
		// Token: 0x040001F3 RID: 499
		BODY,
		// Token: 0x040001F4 RID: 500
		DECAL_BODY,
		// Token: 0x040001F5 RID: 501
		DECAL_HOOD,
		// Token: 0x040001F6 RID: 502
		VINYL,
		// Token: 0x040001F7 RID: 503
		UNDERGLOW,
		// Token: 0x040001F8 RID: 504
		SPOILER,
		// Token: 0x040001F9 RID: 505
		SPOILER_MATERIAL,
		// Token: 0x040001FA RID: 506
		RIM,
		// Token: 0x040001FB RID: 507
		RIM_MATERIAL
	}

	// Token: 0x0200004C RID: 76
	public enum VISUAL_UPGRADE_DEVICE_TYPE
	{
		// Token: 0x040001FD RID: 509
		ALL,
		// Token: 0x040001FE RID: 510
		SAMSUNG,
		// Token: 0x040001FF RID: 511
		ANDROID,
		// Token: 0x04000200 RID: 512
		APPLE
	}

	// Token: 0x0200004D RID: 77
	public enum ENVIRONMENT_TYPE
	{
		// Token: 0x04000202 RID: 514
		GARAGE,
		// Token: 0x04000203 RID: 515
		CITY,
		// Token: 0x04000204 RID: 516
		WAREHOUSE,
		// Token: 0x04000205 RID: 517
		AIRPORT
	}

	// Token: 0x0200004E RID: 78
	public struct CarPrefabInfo
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00003713 File Offset: 0x00001913
		public int hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = Hash.StringHash(this._name);
				}
				return this._hash;
			}
		}

		// Token: 0x04000206 RID: 518
		public string _name;

		// Token: 0x04000207 RID: 519
		public string _prestigeCar;

		// Token: 0x04000208 RID: 520
		public string _tournamentID;

		// Token: 0x04000209 RID: 521
		public float _eliteLTransmissionApplied;

		// Token: 0x0400020A RID: 522
		public CarClass.CAR_CLASS _carClass;

		// Token: 0x0400020B RID: 523
		private int _hash;
	}

	// Token: 0x0200004F RID: 79
	[global::EB.Serializable(Tag = "carmd")]
	public class CarMetaData
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00003760 File Offset: 0x00001960
		public int carTokenCost
		{
			get
			{
				return FastGachaManager.Instance.GetCarTokenCost(this.name);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00003772 File Offset: 0x00001972
		public bool isLegendary
		{
			get
			{
				return this.hardCost < 1 && this.carTokenCost < 1;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000378C File Offset: 0x0000198C
		public bool isHero
		{
			get
			{
				return this.carTokenCost > 0;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0001C000 File Offset: 0x0001A200
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0001C0B4 File Offset: 0x0001A2B4
		public List<CarDB.VISUAL_UPGRADE_CATEGORY> nonCustomizableVUpgradeList
		{
			get
			{
				if ((this._nonCustomizableVUpgradeList != null && this._nonCustomizableVUpgradeList.Count > 0) || string.IsNullOrEmpty(this.nonCustomizableVUpgrades))
				{
					return this._nonCustomizableVUpgradeList;
				}
				string[] array = this.nonCustomizableVUpgrades.Split(new char[] { '&' });
				foreach (string text in array)
				{
					int num = 0;
					if (int.TryParse(text, out num))
					{
						this._nonCustomizableVUpgradeList.Add((CarDB.VISUAL_UPGRADE_CATEGORY)num);
					}
					else
					{
						global::EB.Debug.LogError("Bad nonCustomizableVUpgrades string for " + this.name, new object[0]);
					}
				}
				return this._nonCustomizableVUpgradeList;
			}
			set
			{
				this.nonCustomizableVUpgrades = string.Empty;
				foreach (CarDB.VISUAL_UPGRADE_CATEGORY visual_UPGRADE_CATEGORY in value)
				{
					string text = this.nonCustomizableVUpgrades;
					int num = (int)visual_UPGRADE_CATEGORY;
					this.nonCustomizableVUpgrades = text + num.ToString() + "&";
				}
				this.nonCustomizableVUpgrades = this.nonCustomizableVUpgrades.TrimEnd(new char[] { '&' });
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0001C148 File Offset: 0x0001A348
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		public List<int> nonCustomizableVUpgradeHashList
		{
			get
			{
				if ((this._nonCustomizableVUpgradeHashList != null && this._nonCustomizableVUpgradeHashList.Count > 0) || string.IsNullOrEmpty(this.nonCustomizableVUpgradeHashes))
				{
					return this._nonCustomizableVUpgradeHashList;
				}
				string[] array = this.nonCustomizableVUpgradeHashes.Split(new char[] { '&' });
				foreach (string text in array)
				{
					int num = 0;
					int.TryParse(text, out num);
					this._nonCustomizableVUpgradeHashList.Add(num);
				}
				return this._nonCustomizableVUpgradeHashList;
			}
			set
			{
				this.nonCustomizableVUpgradeHashes = string.Empty;
				foreach (int num in value)
				{
					this.nonCustomizableVUpgradeHashes = this.nonCustomizableVUpgradeHashes + num.ToString() + '&';
				}
				this.nonCustomizableVUpgradeHashes = this.nonCustomizableVUpgradeHashes.TrimEnd(new char[] { '&' });
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0001C26C File Offset: 0x0001A46C
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0001C2FC File Offset: 0x0001A4FC
		public List<string> prestigeUpgradeList
		{
			get
			{
				if ((this._prestigeUpgrade != null && this._prestigeUpgrade.Count > 0) || string.IsNullOrEmpty(this.prestigeUpgrade))
				{
					return this._prestigeUpgrade;
				}
				string[] array = this.prestigeUpgrade.Split(new char[] { '&' });
				foreach (string text in array)
				{
					this._prestigeUpgrade.Add("car_attribute_prestige_" + text);
				}
				return this._prestigeUpgrade;
			}
			set
			{
				this.prestigeUpgrade = string.Empty;
				foreach (string text in value)
				{
					if (!string.IsNullOrEmpty(text))
					{
						this.prestigeUpgrade += text.Substring("car_attribute_prestige_".Length);
					}
					this.prestigeUpgrade += "&";
				}
				this.prestigeUpgrade = this.prestigeUpgrade.TrimEnd(new char[] { '&' });
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00003797 File Offset: 0x00001997
		public int hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = Hash.StringHash(this.name);
				}
				return this._hash;
			}
		}

		// Token: 0x0400020C RID: 524
		[global::EB.Serializable(Tag = "n")]
		public string name;

		// Token: 0x0400020D RID: 525
		[global::EB.Serializable(Tag = "fn")]
		public string friendlyName;

		// Token: 0x0400020E RID: 526
		[global::EB.Serializable(Tag = "l")]
		public string logoSpriteName;

		// Token: 0x0400020F RID: 527
		[global::EB.Serializable(Tag = "sc")]
		public int softCost;

		// Token: 0x04000210 RID: 528
		[global::EB.Serializable(Tag = "scs")]
		public int softCostSale;

		// Token: 0x04000211 RID: 529
		[global::EB.Serializable(Tag = "hc")]
		public int hardCost;

		// Token: 0x04000212 RID: 530
		[global::EB.Serializable(Tag = "hcs")]
		public int hardCostSale;

		// Token: 0x04000213 RID: 531
		[global::EB.Serializable(Tag = "c")]
		public int carClass;

		// Token: 0x04000214 RID: 532
		[global::EB.Serializable(Tag = "e")]
		public int engineType;

		// Token: 0x04000215 RID: 533
		[global::EB.Serializable(Tag = "id")]
		public bool isDefault;

		// Token: 0x04000216 RID: 534
		[global::EB.Serializable(Tag = "iu")]
		public bool isUnlockedByDefault;

		// Token: 0x04000217 RID: 535
		[global::EB.Serializable(Tag = "up")]
		public string unlockPrereq;

		// Token: 0x04000218 RID: 536
		[global::EB.Serializable(Tag = "ih")]
		public bool isHidden;

		// Token: 0x04000219 RID: 537
		[global::EB.Serializable(Tag = "shf")]
		public bool ShowHeroFlag;

		// Token: 0x0400021A RID: 538
		[global::EB.Serializable(Tag = "sp")]
		public int sortPriority;

		// Token: 0x0400021B RID: 539
		[global::EB.Serializable(Tag = "dvu")]
		public string defaultVisualUpgrade;

		// Token: 0x0400021C RID: 540
		[global::EB.Serializable(Tag = "ipc")]
		public bool isPrestige;

		// Token: 0x0400021D RID: 541
		[global::EB.Serializable(Tag = "ncvu")]
		public string nonCustomizableVUpgrades;

		// Token: 0x0400021E RID: 542
		[global::EB.Serializable(Tag = "ncvuh")]
		public string nonCustomizableVUpgradeHashes;

		// Token: 0x0400021F RID: 543
		private List<CarDB.VISUAL_UPGRADE_CATEGORY> _nonCustomizableVUpgradeList = new List<CarDB.VISUAL_UPGRADE_CATEGORY>();

		// Token: 0x04000220 RID: 544
		private List<int> _nonCustomizableVUpgradeHashList = new List<int>();

		// Token: 0x04000221 RID: 545
		[global::EB.Serializable(Tag = "pru")]
		public string prestigeUpgrade;

		// Token: 0x04000222 RID: 546
		private List<string> _prestigeUpgrade = new List<string>();

		// Token: 0x04000223 RID: 547
		private int _hash;
	}

	// Token: 0x02000050 RID: 80
	[global::EB.Serializable]
	public class PartMetaData
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000217 RID: 535 RVA: 0x000037BB File Offset: 0x000019BB
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(this.partName);
				}
				return this._hash;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000218 RID: 536 RVA: 0x000037DF File Offset: 0x000019DF
		public CarDB.PART_CATEGORY PartCategory
		{
			get
			{
				return (CarDB.PART_CATEGORY)this.partCategory;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000037E7 File Offset: 0x000019E7
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000037EF File Offset: 0x000019EF
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000224 RID: 548
		[global::EB.Serializable(Tag = "pc")]
		public int partCategory;

		// Token: 0x04000225 RID: 549
		[global::EB.Serializable(Tag = "pn")]
		public string partName;

		// Token: 0x04000226 RID: 550
		[global::EB.Serializable(Tag = "isd")]
		public bool isDefault;

		// Token: 0x04000227 RID: 551
		private int _hash;
	}

	// Token: 0x02000051 RID: 81
	[global::EB.Serializable]
	public class EngineUpgradeMetaData
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600021C RID: 540 RVA: 0x000037FF File Offset: 0x000019FF
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(((CarDB.ENGINE_UPGRADE_CATEGORY)this.category).ToString());
				}
				return this._hash;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000382D File Offset: 0x00001A2D
		public CarDB.ENGINE_UPGRADE_CATEGORY UpgradeCategory
		{
			get
			{
				return (CarDB.ENGINE_UPGRADE_CATEGORY)this.category;
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00003835 File Offset: 0x00001A35
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000383D File Offset: 0x00001A3D
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000228 RID: 552
		[global::EB.Serializable(Tag = "un")]
		public int category;

		// Token: 0x04000229 RID: 553
		[global::EB.Serializable(Tag = "uv")]
		public int upgradeValue;

		// Token: 0x0400022A RID: 554
		private int _hash;
	}

	// Token: 0x02000052 RID: 82
	[global::EB.Serializable(Tag = "upgrademd")]
	public class VisualUpgradeMetaData
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000384D File Offset: 0x00001A4D
		public string hashName
		{
			get
			{
				return this.visualUpgradeName + this.visualUpgradeCategory.ToString();
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00003865 File Offset: 0x00001A65
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(this.hashName);
				}
				return this._hash;
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00003889 File Offset: 0x00001A89
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00003891 File Offset: 0x00001A91
		public CarDB.VISUAL_UPGRADE_CATEGORY VisualUpgradeCategory
		{
			get
			{
				return (CarDB.VISUAL_UPGRADE_CATEGORY)this.visualUpgradeCategory;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00003899 File Offset: 0x00001A99
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x0400022B RID: 555
		[global::EB.Serializable(Tag = "vuc")]
		public int visualUpgradeCategory;

		// Token: 0x0400022C RID: 556
		[global::EB.Serializable(Tag = "vun")]
		public string visualUpgradeName;

		// Token: 0x0400022D RID: 557
		[global::EB.Serializable(Tag = "vupp")]
		public string visualUpgradePrefabPath;

		// Token: 0x0400022E RID: 558
		[global::EB.Serializable(Tag = "vuuin")]
		public string visualUpgradeUIName;

		// Token: 0x0400022F RID: 559
		[global::EB.Serializable(Tag = "vuhc")]
		public float visualUpgradeHardCurrency;

		// Token: 0x04000230 RID: 560
		[global::EB.Serializable(Tag = "vuhcs")]
		public float visualUpgradeHardCurrencySale;

		// Token: 0x04000231 RID: 561
		[global::EB.Serializable(Tag = "vusc")]
		public float visualUpgradeSoftCurrency;

		// Token: 0x04000232 RID: 562
		[global::EB.Serializable(Tag = "vuscs")]
		public float visualUpgradeSoftCurrencySale;

		// Token: 0x04000233 RID: 563
		[global::EB.Serializable(Tag = "vuuiin")]
		public string visualUpgradeUIIconName;

		// Token: 0x04000234 RID: 564
		[global::EB.Serializable(Tag = "vuuiinl")]
		public string visualUpgradeUIIconNameLarge;

		// Token: 0x04000235 RID: 565
		[global::EB.Serializable(Tag = "vul")]
		public bool visualUpgradeLocked;

		// Token: 0x04000236 RID: 566
		[global::EB.Serializable(Tag = "vuscsb")]
		public float visualUpgradeSoftCurrencyStyleBonus;

		// Token: 0x04000237 RID: 567
		[global::EB.Serializable(Tag = "vuoem")]
		public bool visualUpgradeOEM;

		// Token: 0x04000238 RID: 568
		[global::EB.Serializable(Tag = "vuuiso")]
		public int visualUpgradeUIScreenOrder;

		// Token: 0x04000239 RID: 569
		[global::EB.Serializable(Tag = "vudt")]
		public int visualUpgradeDeviceType;

		// Token: 0x0400023A RID: 570
		[global::EB.Serializable(Tag = "vuh")]
		public bool visualUpgradeHidden;

		// Token: 0x0400023B RID: 571
		[global::EB.Serializable(Tag = "cust")]
		public bool visualUpgradeCustomizable;

		// Token: 0x0400023C RID: 572
		[global::EB.Serializable(Tag = "new")]
		public bool visualUpgradeNew;

		// Token: 0x0400023D RID: 573
		[global::EB.Serializable(Tag = "mat")]
		public int visualUpgradeDefaultMaterialHash;

		// Token: 0x0400023E RID: 574
		private int _hash;
	}

	// Token: 0x02000053 RID: 83
	public class Recipe
	{
		// Token: 0x06000226 RID: 550 RVA: 0x0001C3B4 File Offset: 0x0001A5B4
		public Recipe()
		{
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000038A9 File Offset: 0x00001AA9
		public Recipe(string data)
			: this(JSON.Parse(data) as Hashtable)
		{
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0001C444 File Offset: 0x0001A644
		public Recipe(Hashtable obj)
		{
			this.CarClass = (CarClass.CAR_CLASS)Dot.Integer("c", obj, 0);
			this.Name = CarDB.AddCarNamePrefix(Dot.String("n", obj, string.Empty));
			this.TournamentID = Dot.String("tid", obj, string.Empty);
			int num = Dot.Integer("dc", obj, -1);
			this.DemotedCarClass = (CarClass.CAR_CLASS)((num != -1) ? num : ((int)this.CarClass));
			string text = Dot.String("pc", obj, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				this.PrestigeCar = CarDB.AddCarNamePrefix(Dot.String("pc", obj, string.Empty));
			}
			this._partHashList = Util.GetIntArray(Dot.Array("p", obj, null));
			int length = Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length;
			if (this._partHashList.Length < length)
			{
				int[] array = new int[length];
				Array.Copy(this._partHashList, array, Mathf.Min(array.Length, this._partHashList.Length));
				this._partHashList = array;
			}
			this._visualUpgradeHashList = Util.GetIntArray(Dot.Array("vu", obj, null));
			int length2 = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
			if (this._visualUpgradeHashList.Length < length2)
			{
				int[] array2 = new int[length2];
				Array.Copy(this._visualUpgradeHashList, array2, Mathf.Min(array2.Length, this._visualUpgradeHashList.Length));
				this._visualUpgradeHashList = array2;
			}
			this._engineUpgradeList = Util.GetIntArray(Dot.Array("eu", obj, null));
			int length3 = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			if (this._engineUpgradeList.Length < length3)
			{
				int[] array3 = new int[length3];
				Array.Copy(this._engineUpgradeList, array3, Mathf.Min(array3.Length, this._engineUpgradeList.Length));
				this._engineUpgradeList = array3;
			}
			this._upgradeTimesList = Util.GetIntArray(Dot.Array("ut", obj, null));
			if (this._upgradeTimesList.Length < length3)
			{
				int[] array4 = new int[length3];
				Array.Copy(this._upgradeTimesList, array4, Mathf.Min(array4.Length, this._upgradeTimesList.Length));
				this._upgradeTimesList = array4;
			}
			this.quartermile = Dot.Single("q", obj, 0f);
			this.EliteTransmissionApplied = Dot.Single("et", obj, 1f);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0001C730 File Offset: 0x0001A930
		public void savingUpgrades()
		{
			if (Hub.Instance.State != HubState.Connected)
			{
				return;
			}
			if (ScreenManager.Instance.GetPopup("ItemDeliveredUI") != null)
			{
				return;
			}
			if (ScreenManager.Instance.GetScreen("VisualUpgradeUI") != null)
			{
				return;
			}
			if (ScreenManager.Instance.IsLoadingScreenOn())
			{
				return;
			}
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			bool flag = PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountInstantDelivery;
			if (gameObject != null)
			{
				CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
				if (componentInChildren != null)
				{
					for (int i = 0; i < this._upgradeTimesList.Length; i++)
					{
						if (this._upgradeTimesList[i] != 0 && (global::EB.Time.Now >= this._upgradeTimesList[i] || flag))
						{
							int num = Profile.Instance.Recipe._engineUpgradeList[i];
							int num2 = Mathf.Min(num + 1, componentInChildren.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i));
							if (num > -1 && num != num2)
							{
								CarEngineUpgrade.UpgradeAttributes upgradeAttributes = componentInChildren.GetUpgradeDetails((CarDB.ENGINE_UPGRADE_CATEGORY)i, num) as CarEngineUpgrade.UpgradeAttributes;
								upgradeAttributes._HasBeenDelivered = true;
								this.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, num2);
								if (ScreenManager.Instance.IsPopupOpen("DeliveryTimeUI"))
								{
									ScreenManager.Instance.ClosePopup("DeliveryTimeUI");
								}
								ItemDeliveredUI component = ScreenManager.Instance.OpenPopup("ItemDeliveredUI", true).GetComponent<ItemDeliveredUI>();
								component.engineUpgradeCategory = (CarDB.ENGINE_UPGRADE_CATEGORY)i;
							}
							else
							{
								global::EB.Debug.LogError(string.Concat(new object[]
								{
									"Unexpected result - upgrade index is ",
									num,
									", with upgradeTime ",
									this._upgradeTimesList[i]
								}), new object[0]);
								this.SetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i, 0);
							}
							this._upgradeTimesList[i] = 0;
							Profile.Instance.Recipe = this;
							break;
						}
					}
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000038BC File Offset: 0x00001ABC
		// (set) Token: 0x0600022B RID: 555 RVA: 0x000038C9 File Offset: 0x00001AC9
		public string Name
		{
			get
			{
				return this._carPrefabInfo._name;
			}
			set
			{
				this._carPrefabInfo._name = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600022C RID: 556 RVA: 0x000038D7 File Offset: 0x00001AD7
		// (set) Token: 0x0600022D RID: 557 RVA: 0x000038E4 File Offset: 0x00001AE4
		public string PrestigeCar
		{
			get
			{
				return this._carPrefabInfo._prestigeCar;
			}
			set
			{
				this._carPrefabInfo._prestigeCar = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600022E RID: 558 RVA: 0x000038F2 File Offset: 0x00001AF2
		// (set) Token: 0x0600022F RID: 559 RVA: 0x000038FF File Offset: 0x00001AFF
		public string TournamentID
		{
			get
			{
				return this._carPrefabInfo._tournamentID;
			}
			set
			{
				this._carPrefabInfo._tournamentID = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000390D File Offset: 0x00001B0D
		public int CurrentEliteLicense
		{
			get
			{
				return Hub.Instance.InventoryManager.GetCount(global::InventoryListener.EliteCarLicenseName);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0001C918 File Offset: 0x0001AB18
		public int RequiredEliteLicenses
		{
			get
			{
				int carClass = (int)this.CarClass;
				if (carClass >= 0 && Tuning.Instance.EliteRequiredLicensesPerClass.Length > carClass)
				{
					int num = Tuning.Instance.EliteRequiredLicensesPerClass[carClass];
					return Mathf.Min(num, 5);
				}
				global::EB.Debug.LogError("Could not get license requirement for car class " + this.CarClass, new object[0]);
				return 5;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00003923 File Offset: 0x00001B23
		public bool EliteLicenseComplete()
		{
			return this.CurrentEliteLicense >= this.RequiredEliteLicenses;
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00003936 File Offset: 0x00001B36
		// (set) Token: 0x06000234 RID: 564 RVA: 0x00003943 File Offset: 0x00001B43
		public float EliteTransmissionApplied
		{
			get
			{
				return this._carPrefabInfo._eliteLTransmissionApplied;
			}
			set
			{
				this._carPrefabInfo._eliteLTransmissionApplied = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00003951 File Offset: 0x00001B51
		public string PrestigeCarPrefabPath
		{
			get
			{
				return CarDB.GetPrefabPath(this.PrestigeCar);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000395E File Offset: 0x00001B5E
		public int hash
		{
			get
			{
				return this._carPrefabInfo.hash;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000396B File Offset: 0x00001B6B
		public string PrefabPath
		{
			get
			{
				return CarDB.GetPrefabPath(this.Name);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00003978 File Offset: 0x00001B78
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00003985 File Offset: 0x00001B85
		public CarClass.CAR_CLASS CarClass
		{
			get
			{
				return this._carPrefabInfo._carClass;
			}
			set
			{
				this._carPrefabInfo._carClass = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00003993 File Offset: 0x00001B93
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000399B File Offset: 0x00001B9B
		public CarClass.CAR_CLASS DemotedCarClass
		{
			get
			{
				return this._demotedClass;
			}
			set
			{
				this._demotedClass = value;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000039A4 File Offset: 0x00001BA4
		public bool IsEliteCar()
		{
			return this.TournamentID != null && this.TournamentID != string.Empty;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0001C97C File Offset: 0x0001AB7C
		public bool IsCurrentlyElite()
		{
			string text = ((!(RaceWarsManager.Instance != null) || !RaceWarsManager.Instance.RaceWarsOn) ? string.Empty : RaceWarsManager.Instance.EventID);
			return this.TournamentID != null && !(this.TournamentID == string.Empty) && !(text == string.Empty) && text == this.TournamentID;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000039C4 File Offset: 0x00001BC4
		public string GetEliteStatusString()
		{
			if (this.IsCurrentlyElite())
			{
				return "elite";
			}
			if (this.IsEliteCar())
			{
				return "former_elite";
			}
			return "standard";
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0001C9FC File Offset: 0x0001ABFC
		public override bool Equals(object obj)
		{
			if (obj is CarDB.Recipe)
			{
				CarDB.Recipe recipe = (CarDB.Recipe)obj;
				return this.ToJson() == recipe.ToJson();
			}
			return false;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0001CA30 File Offset: 0x0001AC30
		private int[] Copy(int[] src)
		{
			int[] array = new int[src.Length];
			for (int i = 0; i < src.Length; i++)
			{
				array[i] = src[i];
			}
			return array;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0001CA64 File Offset: 0x0001AC64
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["c"] = (int)this.CarClass;
			hashtable["pc"] = CarDB.TrimCarNamePrefix(this.PrestigeCar);
			hashtable["n"] = CarDB.TrimCarNamePrefix(this.Name);
			hashtable["p"] = this.Copy(this._partHashList);
			hashtable["vu"] = this.Copy(this._visualUpgradeHashList);
			hashtable["eu"] = this.Copy(this._engineUpgradeList);
			hashtable["q"] = this.quartermile;
			hashtable["ut"] = this.Copy(this._upgradeTimesList);
			hashtable["tid"] = this.TournamentID;
			hashtable["et"] = this.EliteTransmissionApplied;
			hashtable["dc"] = (int)((this.DemotedCarClass != this.CarClass) ? this.DemotedCarClass : ((CarClass.CAR_CLASS)(-1)));
			return hashtable;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000039ED File Offset: 0x00001BED
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000039FA File Offset: 0x00001BFA
		public void SetPart(CarDB.PartMetaData info)
		{
			this._partHashList[info.partCategory] = info.Hash;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00003A0F File Offset: 0x00001C0F
		public int GetPart(CarDB.PART_CATEGORY category)
		{
			return this._partHashList[(int)category];
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0001CB80 File Offset: 0x0001AD80
		public bool ValidateRecipe()
		{
			if (CarDB.GetPrefabPath(this.Name) == null)
			{
				return false;
			}
			if (this._visualUpgradeHashList.Length != Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length)
			{
				return false;
			}
			foreach (int num in this._visualUpgradeHashList)
			{
				if (num != -1)
				{
					if (CarDB.GetVisualUpgradeMetaData(num) == null)
					{
						return false;
					}
				}
			}
			return this._engineUpgradeList.Length == Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0001CC20 File Offset: 0x0001AE20
		public void SanitizeRecipe()
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(this.hash);
			for (int i = 0; i < this._visualUpgradeHashList.Length; i++)
			{
				int num = this._visualUpgradeHashList[i];
				if (carMetaData.nonCustomizableVUpgradeHashList.Contains(num))
				{
					this._visualUpgradeHashList[i] = -1;
				}
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0001CC78 File Offset: 0x0001AE78
		public string GetVisualUpgradeString()
		{
			string text = string.Empty;
			foreach (object obj in Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)))
			{
				CarDB.VISUAL_UPGRADE_CATEGORY visual_UPGRADE_CATEGORY = (CarDB.VISUAL_UPGRADE_CATEGORY)((int)obj);
				text = text + this._visualUpgradeHashList[(int)visual_UPGRADE_CATEGORY] + "&";
			}
			return text.TrimEnd(new char[] { '&' });
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0001CD10 File Offset: 0x0001AF10
		public void SetVisualUpgradeFromVUString(string visualUpgradeString)
		{
			if (visualUpgradeString.Equals(string.Empty))
			{
				return;
			}
			string[] array = visualUpgradeString.Split(new char[] { '&' });
			for (int i = 0; i < array.Length; i++)
			{
				this._visualUpgradeHashList[i] = Convert.ToInt32(array[i]);
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00003A19 File Offset: 0x00001C19
		public void SetVisualUpgrade(CarDB.VisualUpgradeMetaData info)
		{
			this._visualUpgradeHashList[info.visualUpgradeCategory] = info.Hash;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00003A2E File Offset: 0x00001C2E
		public void RemoveVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY category)
		{
			this._visualUpgradeHashList[(int)category] = -1;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00003A39 File Offset: 0x00001C39
		public int GetVisualUpgradeHash(CarDB.VISUAL_UPGRADE_CATEGORY category)
		{
			return this._visualUpgradeHashList[(int)category];
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0001CD64 File Offset: 0x0001AF64
		public void ResetAllEngineUpgrades()
		{
			for (int i = 0; i < Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length; i++)
			{
				this._engineUpgradeList[i] = CarDB.GetDefaultEngineUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i);
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00003A43 File Offset: 0x00001C43
		public void SetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgrade)
		{
			this._engineUpgradeList[(int)category] = upgrade;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00003A4E File Offset: 0x00001C4E
		public int GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY category)
		{
			return this._engineUpgradeList[(int)category];
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0001CDA4 File Offset: 0x0001AFA4
		public CarDB.Recipe Clone()
		{
			CarDB.Recipe recipe = new CarDB.Recipe();
			recipe.CopyFrom(this);
			return recipe;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0001CDC0 File Offset: 0x0001AFC0
		public static string GetResourceAssetPath(string path)
		{
			if (DebugSettings.UseBundles)
			{
				path = path.Remove(0, "Assets/Resources/Bundles/".Length);
			}
			else
			{
				path = path.Remove(0, "Assets/Resources/".Length);
			}
			return path.Remove(path.IndexOf(".prefab"));
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0001CE14 File Offset: 0x0001B014
		public void CopyFrom(CarDB.Recipe src)
		{
			Array.Copy(src._partHashList, this._partHashList, this._partHashList.Length);
			Array.Copy(src._visualUpgradeHashList, this._visualUpgradeHashList, this._visualUpgradeHashList.Length);
			Array.Copy(src._engineUpgradeList, this._engineUpgradeList, this._engineUpgradeList.Length);
			this._carPrefabInfo = src._carPrefabInfo;
		}

		// Token: 0x0400023F RID: 575
		public const int ELITE_CAR_MAX_LICENSES = 5;

		// Token: 0x04000240 RID: 576
		public const string CAR_PART_TAG = "p";

		// Token: 0x04000241 RID: 577
		public const string CAR_VISUAL_UPGRADE_TAG = "vu";

		// Token: 0x04000242 RID: 578
		public const string CAR_PREFAB_NAME_TAG = "n";

		// Token: 0x04000243 RID: 579
		public const string CAR_ENGINE_UPGRADE_TAG = "eu";

		// Token: 0x04000244 RID: 580
		public const string CAR_CLASS_TAG = "c";

		// Token: 0x04000245 RID: 581
		public const string CAR_DEFAULT_VISUAL_UPGRADE_TAG = "dvu";

		// Token: 0x04000246 RID: 582
		public const string CAR_QUARTER_MILE_TIME_TAG = "q";

		// Token: 0x04000247 RID: 583
		public const string CAR_UPGRADETIME_TAG = "ut";

		// Token: 0x04000248 RID: 584
		public const string CAR_PRESTIGE_CAR_TAG = "pc";

		// Token: 0x04000249 RID: 585
		public const string CAR_TOURNAMENT_ID_TAG = "tid";

		// Token: 0x0400024A RID: 586
		public const string CAR_ELITE_TRANSMISSION_TAG = "et";

		// Token: 0x0400024B RID: 587
		public const string DEMOTED_CAR_CLASS_TAG = "dc";

		// Token: 0x0400024C RID: 588
		public const int NO_VISUAL_UPGRADE = -1;

		// Token: 0x0400024D RID: 589
		public int[] _partHashList = new int[Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length];

		// Token: 0x0400024E RID: 590
		public int[] _visualUpgradeHashList = new int[Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length];

		// Token: 0x0400024F RID: 591
		public int[] _engineUpgradeList = new int[Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length];

		// Token: 0x04000250 RID: 592
		public int[] _upgradeTimesList = new int[Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length];

		// Token: 0x04000251 RID: 593
		public float quartermile;

		// Token: 0x04000252 RID: 594
		private CarClass.CAR_CLASS _demotedClass;

		// Token: 0x04000253 RID: 595
		private CarDB.CarPrefabInfo _carPrefabInfo;
	}
}
