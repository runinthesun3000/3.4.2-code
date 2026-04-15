using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000246 RID: 582
public class CarManager : SubSystem
{
	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06000E5F RID: 3679 RVA: 0x0000B523 File Offset: 0x00009723
	public List<CarManager.CarRecord> OwnedCars
	{
		get
		{
			return this._cars;
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06000E60 RID: 3680 RVA: 0x0000B52B File Offset: 0x0000972B
	// (set) Token: 0x06000E61 RID: 3681 RVA: 0x0000B533 File Offset: 0x00009733
	public CarManager.CarRecord OnlinePlayerRecord { get; set; }

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x06000E62 RID: 3682 RVA: 0x0000B53C File Offset: 0x0000973C
	// (set) Token: 0x06000E63 RID: 3683 RVA: 0x0000B543 File Offset: 0x00009743
	public static CarManager Instance { get; private set; }

	// Token: 0x06000E64 RID: 3684 RVA: 0x0000B54B File Offset: 0x0000974B
	public override void Connect()
	{
		this.OnLoadCars(string.Empty, Dot.Array("cars", base.Hub.LoginManager.LoginData, null));
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x0000B57A File Offset: 0x0000977A
	public override void Disconnect(bool isLogout)
	{
		this._cars.Clear();
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x0000B587 File Offset: 0x00009787
	public override void Initialize(Config config)
	{
		CarManager.Instance = this;
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0005D708 File Offset: 0x0005B908
	public override IEnumerator LoadOfflineData()
	{
		yield break;
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x0005D71C File Offset: 0x0005B91C
	private void OnLoadCars(string err, ArrayList cars)
	{
		if (cars != null)
		{
			this._cars.Clear();
			foreach (object obj in cars)
			{
				this._cars.Add(new CarManager.CarRecord(obj));
			}
			this.UpdateEliteTuningData();
			Profile.Instance.FixupDefaultCar();
		}
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x0005D7A0 File Offset: 0x0005B9A0
	public Coroutine SaveCar(CarManager.CarRecord record, global::EB.Action<bool> onComplete)
	{
		global::UnityEngine.Debug.LogWarning("SaveCar " + record.recipe.Name);
		record.userId = base.Hub.LoginManager.LocalUserId;
		Request request = base.Hub.ApiEndPoint.Post("/cars/save");
		request.AddData("car", record.ToHashtable());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response resp)
		{
			if (resp.sucessful)
			{
				record.carId = Dot.String("_id", resp.hashtable, record.carId);
				this.AddOrUpdateCarInternal(record);
				AchievementManager.AddPurchasedCar(record);
				ScreenManager.Instance.gameObject.BroadcastMessage("OnRecipeChange", record.recipe, SendMessageOptions.DontRequireReceiver);
				if (onComplete != null)
				{
					onComplete(true);
				}
			}
			else
			{
				if (onComplete != null)
				{
					onComplete(false);
				}
				this.FatalError(resp.localizedError);
			}
		});
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x0005D84C File Offset: 0x0005BA4C
	public Coroutine FindCars(float minQMile, float maxQMile, CarClass.CAR_CLASS carClass, int number, Action<CarClass.CAR_CLASS, float, float, List<CarManager.CarRecord>, List<User>> callback)
	{
		Request request = base.Hub.ApiEndPoint.Get("/cars/find");
		request.AddData("min", minQMile);
		request.AddData("max", maxQMile);
		request.AddData("num", number);
		request.AddData("class", (int)carClass);
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = res.hashtable;
				List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
				foreach (object obj in (hashtable["cars"] as ArrayList))
				{
					list.Add(new CarManager.CarRecord(obj));
				}
				List<User> list2 = new List<User>();
				foreach (object obj2 in (hashtable["users"] as ArrayList))
				{
					Hashtable hashtable2 = obj2 as Hashtable;
					list2.Add(Hub.Instance.UserManager.GetUser(hashtable2));
				}
				callback(carClass, minQMile, maxQMile, list, list2);
			}
			else
			{
				this.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x0005D90C File Offset: 0x0005BB0C
	public Coroutine FindOpponents(RaceWarsManager.ChallengeInfo challengeInfo, int number, Action<RaceWarsManager.ChallengeInfo, List<CarManager.CarRecord>, List<User>> callback)
	{
		Request request = base.Hub.ApiEndPoint.Get("/racewars/getOpponent");
		int num = Convert.ToInt32(Profile.Instance.Recipe.CarClass);
		request.AddData("class", num);
		request.AddData("id", RaceWarsManager.Instance.EventID);
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				ArrayList arrayList = Dot.Array("opponents", res.hashtable, new ArrayList());
				List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
				List<User> list2 = new List<User>();
				challengeInfo.currOpponents = new List<RaceWarsManager.RaceWarsOpponent>();
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = Dot.Object("car", obj, new Hashtable());
						RaceWarsManager.RaceWarsOpponent raceWarsOpponent = new RaceWarsManager.RaceWarsOpponent(hashtable);
						challengeInfo.currOpponents.Add(raceWarsOpponent);
						RaceWarsManager.Instance.CurrentOpponent = raceWarsOpponent;
						list.Add(new CarManager.CarRecord(hashtable));
					}
					foreach (object obj2 in arrayList)
					{
						Hashtable hashtable2 = Dot.Object("user", obj2, new Hashtable());
						list2.Add(Hub.Instance.UserManager.GetUser(hashtable2));
					}
				}
				callback(challengeInfo, list, list2);
			}
			else
			{
				this.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0005D9A8 File Offset: 0x0005BBA8
	public Coroutine RefreshCars()
	{
		Request request = base.Hub.ApiEndPoint.Get("/cars");
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnLoadCars(string.Empty, res.arrayList);
			}
			else
			{
				base.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0005D9E8 File Offset: 0x0005BBE8
	public override void Async(string message, object payload)
	{
		string text = message.ToLower();
		if (text != null)
		{
			if (CarManager.<>f__switch$map6 == null)
			{
				CarManager.<>f__switch$map6 = new Dictionary<string, int>(2)
				{
					{ "refresh", 0 },
					{ "add", 1 }
				};
			}
			int num;
			if (CarManager.<>f__switch$map6.TryGetValue(text, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						this._cars.Add(new CarManager.CarRecord(payload));
					}
				}
				else
				{
					this.RefreshCars();
				}
			}
		}
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x0005DA78 File Offset: 0x0005BC78
	private void AddOrUpdateCarInternal(CarManager.CarRecord record)
	{
		for (int i = 0; i < this._cars.Count; i++)
		{
			CarManager.CarRecord carRecord = this._cars[i];
			if (carRecord.carId == record.carId)
			{
				return;
			}
		}
		this._cars.Add(record);
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0005DAD4 File Offset: 0x0005BCD4
	public CarManager.CarRecord GetCar(string carId, int carHash = 0)
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			if ((carRecord.recipe.hash == carHash || carHash == 0) && carRecord.carId.Equals(carId))
			{
				return carRecord;
			}
		}
		return null;
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x0005DB5C File Offset: 0x0005BD5C
	public List<CarManager.CarRecord> GetCars(int hash)
	{
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			if (carRecord.recipe.hash == hash)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0005DBD0 File Offset: 0x0005BDD0
	public List<CarManager.CarRecord> GetCars(int hash, CarClass.CAR_CLASS carClass)
	{
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		List<CarManager.CarRecord> cars = this.GetCars(hash);
		foreach (CarManager.CarRecord carRecord in cars)
		{
			if (carRecord.recipe.CarClass == carClass)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x0005DC48 File Offset: 0x0005BE48
	public void UpdateTuningData()
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			this.SaveCarData(carRecord);
		}
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x0005DCA4 File Offset: 0x0005BEA4
	public void UpdateEliteTuningData()
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			if (carRecord.recipe.IsCurrentlyElite())
			{
				CarClass.CAR_CLASS carClass = carRecord.recipe.CarClass;
				float num = Tuning.Instance.EliteCarTransmissionUpgradePct[(int)carClass];
				if (carRecord.recipe.EliteTransmissionApplied != num)
				{
					this.SaveCarData(carRecord);
				}
			}
			else if (carRecord.recipe.IsEliteCar() && !carRecord.recipe.IsCurrentlyElite() && carRecord.recipe.EliteTransmissionApplied != 1f)
			{
				this.SaveCarData(carRecord);
			}
		}
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x0005DD7C File Offset: 0x0005BF7C
	private void SaveCarData(CarManager.CarRecord record)
	{
		string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(record.recipe._engineUpgradeList);
		float num = 0f;
		float num2 = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(record.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
		if (Mathf.Abs(num2 - record.recipe.quartermile) > 1E-05f || num != record.eBrakeMultiplier)
		{
			record.eBrakeMultiplier = num;
			record.recipe.quartermile = num2;
			CarManager.Instance.SaveCar(record, null);
		}
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x0005DE04 File Offset: 0x0005C004
	private void DowngradeCarToPlayerClass(CarManager.CarRecord record, int overrideClass = -1)
	{
		int num = (int)((overrideClass <= -1) ? Profile.Instance.GetHighestUnlockedClass() : ((MapManager.Class)overrideClass));
		if (num < (int)record.recipe.CarClass)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(record.recipe.hash);
			if (carMetaData.prestigeUpgradeList.Count >= num && carMetaData.prestigeUpgradeList[num] != null && !carMetaData.prestigeUpgradeList[num].EndsWith("_"))
			{
				if (CarDB.GetPrefabPath(carMetaData.prestigeUpgradeList[num]) == null)
				{
					global::EB.Debug.LogError("Attempt to load prefab " + carMetaData.prestigeUpgradeList[num] + " which does not currently exist", new object[0]);
					return;
				}
				if (Enum.IsDefined(typeof(CarClass.CAR_CLASS), num))
				{
					record.recipe.DemotedCarClass = (CarClass.CAR_CLASS)num;
				}
				else
				{
					record.recipe.DemotedCarClass = CarClass.CAR_CLASS.ONE;
				}
				record.recipe.PrestigeCar = carMetaData.prestigeUpgradeList[num];
				CarClass.CAR_CLASS demotedCarClass = record.recipe.DemotedCarClass;
				GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
				if (gameObject != null)
				{
					CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
					componentInChildren.PrestigeUpgradeCar(carMetaData.prestigeUpgradeList[(int)demotedCarClass], demotedCarClass);
					record.recipe.DemotedCarClass = demotedCarClass;
				}
			}
			else
			{
				global::EB.Debug.LogError("Attempt to downgrade car to class " + (CarClass.CAR_CLASS)num + " which does not have a prefab assigned", new object[0]);
			}
		}
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x0005DF88 File Offset: 0x0005C188
	public void TestDowngradeCar(CarManager.CarRecord record)
	{
		int highestUnlockedClass = (int)Profile.Instance.GetHighestUnlockedClass();
		this.DowngradeCarToPlayerClass(record, record.recipe.CarClass - CarClass.CAR_CLASS.TWO);
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0005DFB4 File Offset: 0x0005C1B4
	public void SanitizeRecipes()
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			carRecord.recipe.SanitizeRecipe();
		}
	}

	// Token: 0x04000E84 RID: 3716
	private List<CarManager.CarRecord> _cars = new List<CarManager.CarRecord>();

	// Token: 0x02000247 RID: 583
	public class CarRecord
	{
		// Token: 0x06000E79 RID: 3705 RVA: 0x0000B5BE File Offset: 0x000097BE
		public CarRecord()
		{
			this.userId = Hub.Instance.LoginManager.LocalUserId;
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0005E014 File Offset: 0x0005C214
		public CarRecord(object obj)
		{
			this.userId = new Id(Dot.Find("uid", obj));
			this.recipe = new CarDB.Recipe(Dot.Object("r", obj, new Hashtable()));
			this.quartermile = Dot.Single("q", obj, 0f);
			this.eBrakeMultiplier = Dot.Single("e", obj, 0f);
			this.carId = Dot.String("_id", obj, string.Empty);
			global::UnityEngine.Debug.LogWarning(string.Concat(new object[]
			{
				"Deserializing CarRecord: userId = ",
				this.userId.ToString(),
				", recipe = ",
				this.recipe.ToJson(),
				", quartermile = ",
				this.quartermile,
				", carId = ",
				this.carId
			}));
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0005E120 File Offset: 0x0005C320
		public object ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.userId.ToString();
			hashtable["r"] = this.recipe.ToHashtable();
			hashtable["q"] = this.quartermile;
			hashtable["e"] = this.eBrakeMultiplier;
			if (!string.IsNullOrEmpty(this.carId))
			{
				hashtable["_id"] = this.carId;
			}
			return hashtable;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0000B5FC File Offset: 0x000097FC
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x04000E88 RID: 3720
		public Id userId = Id.Null;

		// Token: 0x04000E89 RID: 3721
		public CarDB.Recipe recipe = new CarDB.Recipe();

		// Token: 0x04000E8A RID: 3722
		public float quartermile;

		// Token: 0x04000E8B RID: 3723
		public float eBrakeMultiplier;

		// Token: 0x04000E8C RID: 3724
		public string carId = string.Empty;
	}
}
