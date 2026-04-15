using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sequence;
using EB.Sparx;
using Gpg;
using UnityEngine;

// Token: 0x020001ED RID: 493
public class Profile : MonoBehaviour, ISaveLoadInterface, WalletConfig.ReceiptPersistanceInterface
{
	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00009EDE File Offset: 0x000080DE
	// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x00009EE5 File Offset: 0x000080E5
	public static Profile Instance { get; private set; }

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00009EED File Offset: 0x000080ED
	public int SoftCurrency
	{
		get
		{
			return this._soft;
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00009EFA File Offset: 0x000080FA
	public int HardCurrency
	{
		get
		{
			return Hub.Instance.WalletManager.Balance;
		}
	}

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00009F0B File Offset: 0x0000810B
	public int NumOfLevelUpPopups
	{
		get
		{
			return this._numOfLevelUpPopups;
		}
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x00009F18 File Offset: 0x00008118
	private void Awake()
	{
		Profile.Instance = this;
		this._level = -1;
		this._cachedRewards = new RewardCache(this);
		global::Gpg.Game.Connect();
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x00009F3D File Offset: 0x0000813D
	public void UpdateTuningData()
	{
		this._lastLevel = -1;
		this.UpdateLevel();
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x00009F51 File Offset: 0x00008151
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
		if (!global::Gpg.Game.IsConnected && !global::Gpg.Game.IsConnecting)
		{
			global::Gpg.Game.SignIn();
		}
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x00009798 File Offset: 0x00007998
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00050178 File Offset: 0x0004E378
	// (set) Token: 0x06000BAE RID: 2990 RVA: 0x000501B0 File Offset: 0x0004E3B0
	public CarDB.Recipe Recipe
	{
		get
		{
			CarManager.CarRecord car = CarManager.Instance.GetCar(this._activeCarId, this._activeRecipeHash);
			if (car != null)
			{
				return car.recipe;
			}
			return CarDB.GetDefaultRecipe();
		}
		set
		{
			string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(value._engineUpgradeList);
			float num = 0f;
			value.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(value, engineUpgradeStringFromUpgradeList, 0.01f, out num);
			CarManager.CarRecord car = CarManager.Instance.GetCar(this._activeCarId, this._activeRecipeHash);
			if (car == null)
			{
				global::UnityEngine.Debug.LogError("No car record! Did you buy this car?!?");
				return;
			}
			car.recipe = value;
			car.quartermile = value.quartermile;
			car.eBrakeMultiplier = num;
			CarManager.Instance.SaveCar(car, null);
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06000BAF RID: 2991 RVA: 0x00009F7C File Offset: 0x0000817C
	public int ActiveRecipeHash
	{
		get
		{
			return this._activeRecipeHash;
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00009F84 File Offset: 0x00008184
	public string ActiveCarId
	{
		get
		{
			return this._activeCarId;
		}
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x00009F8C File Offset: 0x0000818C
	public void SetActiveRecipe(int recipeHash, string carId)
	{
		this._activeRecipeHash = recipeHash;
		this._activeCarId = carId;
		ScreenManager.Instance.BroadcastMessage("OnRecipeChange", this.Recipe, SendMessageOptions.DontRequireReceiver);
		this.Save();
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x00050234 File Offset: 0x0004E434
	public List<CarDB.Recipe> GetRecipes(int hash)
	{
		List<CarManager.CarRecord> cars = CarManager.Instance.GetCars(hash);
		List<CarDB.Recipe> list = new List<CarDB.Recipe>();
		foreach (CarManager.CarRecord carRecord in cars)
		{
			list.Add(carRecord.recipe);
		}
		return list;
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x000502A4 File Offset: 0x0004E4A4
	public CarDB.Recipe GetRecipe(string carId, int carHash)
	{
		CarManager.CarRecord car = CarManager.Instance.GetCar(carId, carHash);
		if (car != null)
		{
			return car.recipe;
		}
		return null;
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x000502CC File Offset: 0x0004E4CC
	public bool IsMinOneRecipeOwned(int carHash)
	{
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(carHash);
		return this.GetRecipes(carHash).Count > 0 || (carMetaData != null && carMetaData.isDefault);
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x00050304 File Offset: 0x0004E504
	public bool IsRecipeOwned(string carId, int carHash)
	{
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(carHash);
		return this.GetRecipe(carId, carHash) != null || (carMetaData != null && carMetaData.isDefault);
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x00009FB9 File Offset: 0x000081B9
	// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x00009FC1 File Offset: 0x000081C1
	public string CurrentRaceId
	{
		get
		{
			return this._currentRaceId;
		}
		set
		{
			this._currentRaceId = RaceDB.SanitizeRaceId(value);
			this.Save();
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x00009FD6 File Offset: 0x000081D6
	// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x00050338 File Offset: 0x0004E538
	public int LastCompletedTutorialId
	{
		get
		{
			return this._lastCompletedTutorialId;
		}
		set
		{
			if (value > 16)
			{
			}
			this._lastCompletedTutorialId = value;
			this.Save();
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00009FE3 File Offset: 0x000081E3
	public int LastLogoutTime
	{
		get
		{
			return this._lastLogoutTime;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00009FEB File Offset: 0x000081EB
	public int TotalAwayTimeSinceLastLogout
	{
		get
		{
			return global::EB.Time.Now - this._lastLogoutTime;
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00009FF9 File Offset: 0x000081F9
	// (set) Token: 0x06000BBD RID: 3005 RVA: 0x0000A001 File Offset: 0x00008201
	public Language Language
	{
		get
		{
			return this._language;
		}
		set
		{
			this._language = value;
			Setup.Locale = value;
			this.Save();
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0000A017 File Offset: 0x00008217
	// (set) Token: 0x06000BBF RID: 3007 RVA: 0x0000A024 File Offset: 0x00008224
	public bool SamsungRewarded
	{
		get
		{
			return this._samsungRewarded;
		}
		set
		{
			this._samsungRewarded = value;
			this.Save();
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x0000A039 File Offset: 0x00008239
	// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x0000A046 File Offset: 0x00008246
	public bool ShowedControlsUI
	{
		get
		{
			return this._showedControlsUI;
		}
		set
		{
			this._showedControlsUI = value;
			this.Save();
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x0000A05B File Offset: 0x0000825B
	// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x0000A068 File Offset: 0x00008268
	public bool ShowedGachaInfoUI
	{
		get
		{
			return this._showedGachaInfoUI;
		}
		set
		{
			this._showedGachaInfoUI = value;
			this.Save();
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00050368 File Offset: 0x0004E568
	public float QuarterMileTime
	{
		get
		{
			EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(CarDB.GetCarMetaData(this._activeRecipeHash).name, CarEngineUpgrade.StockEngineUpgradeIndexString);
			CarDB.Recipe recipe = this.GetRecipe(this._activeCarId, this._activeRecipeHash);
			if (recipe != null)
			{
				return recipe.quartermile;
			}
			return engineUpgradeMetaData.quarterMile;
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x000503B8 File Offset: 0x0004E5B8
	public int Energy
	{
		get
		{
			int num = Mathf.Max(0, global::EB.Time.Now - this._energyTime);
			int num2 = num / this.EnergyRegenTime;
			return Mathf.Clamp(this._energy + num2, 0, this.EnergyMax);
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00050414 File Offset: 0x0004E614
	public int TimeToFullEnergy
	{
		get
		{
			int num = this.EnergyMax - this.Energy;
			int num2 = this.TimeToNextEnergy + (num - 1) * this.EnergyRegenTime;
			return Mathf.Max(0, num2);
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x0000A07D File Offset: 0x0000827D
	public int EnergyTime
	{
		get
		{
			return this._energyTime;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00050448 File Offset: 0x0004E648
	public int EnergyMax
	{
		get
		{
			int energyMax = Tuning.Instance.EnergyMax;
			return (!this._energyUpgrade) ? energyMax : (energyMax + Tuning.Instance.EnergyUpgrade);
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x0000A08A File Offset: 0x0000828A
	public bool IsEnergyUpgraded
	{
		get
		{
			return this._energyUpgrade;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x06000BCA RID: 3018 RVA: 0x0000A097 File Offset: 0x00008297
	public bool IsEnergyFull
	{
		get
		{
			return this.Energy == this.EnergyMax;
		}
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000BCB RID: 3019 RVA: 0x0000A0A7 File Offset: 0x000082A7
	public int EnergyRegenTime
	{
		get
		{
			return Tuning.Instance.EnergyRegenTime;
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000BCC RID: 3020 RVA: 0x00050484 File Offset: 0x0004E684
	public int TimeToNextEnergy
	{
		get
		{
			int energyRegenTime = this.EnergyRegenTime;
			int num = Mathf.Max(0, global::EB.Time.Now - this._energyTime);
			return energyRegenTime - num % energyRegenTime;
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000BCD RID: 3021 RVA: 0x000504C0 File Offset: 0x0004E6C0
	public int OnlineFuel
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int num = Mathf.Max(0, global::EB.Time.Now - this._onlineFuelTime);
				int num2 = num / this.OnlineFuelRegenTime;
				return Mathf.Clamp(this._onlineFuel + num2, 0, this.OnlineFuelMax);
			}
			return this.Energy;
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00050530 File Offset: 0x0004E730
	public int TimeToFullOnlineFuel
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int num = this.OnlineFuelMax - this.OnlineFuel;
				int num2 = this.TimeToNextOnlineFuel + (num - 1) * this.OnlineFuelRegenTime;
				return Mathf.Max(0, num2);
			}
			return this.TimeToFullEnergy;
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0000A0B3 File Offset: 0x000082B3
	public int OnlineFuelTime
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return this._onlineFuelTime;
			}
			return this.EnergyTime;
		}
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0005057C File Offset: 0x0004E77C
	public int OnlineFuelMax
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int onlineFuelMax = Tuning.Instance.OnlineFuelMax;
				return (!this._onlineFuelUpgrade) ? onlineFuelMax : (onlineFuelMax + Tuning.Instance.OnlineFuelUpgrade);
			}
			return this.EnergyMax;
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0000A0D6 File Offset: 0x000082D6
	public bool IsOnlineFuelUpgraded
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return this._onlineFuelUpgrade;
			}
			return this.IsEnergyUpgraded;
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0000A0F9 File Offset: 0x000082F9
	public bool IsOnlineFuelFull
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return this.OnlineFuel == this.OnlineFuelMax;
			}
			return this.IsEnergyFull;
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x0000A11F File Offset: 0x0000831F
	public int OnlineFuelRegenTime
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return Tuning.Instance.OnlineFuelRegenTime;
			}
			return this.EnergyRegenTime;
		}
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x000505CC File Offset: 0x0004E7CC
	public int TimeToNextOnlineFuel
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int onlineFuelRegenTime = this.OnlineFuelRegenTime;
				int num = Mathf.Max(0, global::EB.Time.Now - this._onlineFuelTime);
				return onlineFuelRegenTime - num % onlineFuelRegenTime;
			}
			return this.TimeToNextEnergy;
		}
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x0005061C File Offset: 0x0004E81C
	public int TimeToDelivery(int DeliverTime)
	{
		return DeliverTime - global::EB.Time.Now;
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x0000A141 File Offset: 0x00008341
	public void UpgradeEnergyCap()
	{
		this._energyUpgrade = true;
		ScreenManager.Instance.BroadcastMessage("UpdateEnergy", SendMessageOptions.DontRequireReceiver);
		this.Save();
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x0000A166 File Offset: 0x00008366
	public void DowngradeEnergyCap()
	{
		this._energyUpgrade = false;
		ScreenManager.Instance.BroadcastMessage("UpdateEnergy");
		this.Save();
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x00050634 File Offset: 0x0004E834
	public void AddEnergy(int value)
	{
		AudioControl.PlayEnergyUp();
		this._energy = Mathf.Min(this._energy + value, this.EnergyMax);
		this._postLoadSaveRequired = true;
		this.Save();
		this.UpdateFullEnergyLocalNotification();
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x0000A18A File Offset: 0x0000838A
	public void RefillEnergy()
	{
		this._energy = this.EnergyMax;
		this._energyTime = global::EB.Time.Now;
		this.Save();
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x00050688 File Offset: 0x0004E888
	public bool UseEnergy(int value, string source)
	{
		if (value <= 0)
		{
			return true;
		}
		if (!UnlocksManager.Instance.IsUnlocked("fuel"))
		{
			return true;
		}
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			return true;
		}
		if (this.Energy >= value)
		{
			this._energy = this.Energy - value;
			this._energyTime = global::EB.Time.Now - (this.EnergyRegenTime - this.TimeToNextEnergy);
			this.Save();
			this.UpdateFullEnergyLocalNotification();
			return true;
		}
		AudioControl.PlayOutOfFuel();
		OutOfFuelUI.Source = source;
		GameObject gameObject = ScreenManager.Instance.OpenPopup("OutOfFuelUI", true);
		if (gameObject != null)
		{
			OutOfFuelUI component = gameObject.GetComponent<OutOfFuelUI>();
			if (component != null)
			{
				component.Init(OutOfFuelUI.FuelType.Energy);
			}
		}
		return false;
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x0000A1B4 File Offset: 0x000083B4
	public void RemoveEnergyDebug(int value)
	{
		this._energy = Mathf.Max(0, this.Energy - value);
		this._energyTime = global::EB.Time.Now;
		this.Save();
		this.UpdateFullEnergyLocalNotification();
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x0000A1EC File Offset: 0x000083EC
	public void UpgradeOnlineFuelCap()
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuelUpgrade = true;
			ScreenManager.Instance.BroadcastMessage("UpdateOnlineFuel", SendMessageOptions.DontRequireReceiver);
			this.Save();
		}
		else
		{
			this.UpgradeEnergyCap();
		}
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x0000A22B File Offset: 0x0000842B
	public void DowngradeOnlineFuelCap()
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuelUpgrade = false;
			ScreenManager.Instance.BroadcastMessage("UpdateOnlineFuel");
			this.Save();
		}
		else
		{
			this.DowngradeEnergyCap();
		}
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x00050764 File Offset: 0x0004E964
	public void AddOnlineFuel(int value)
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			AudioControl.PlayEnergyUp();
			this._onlineFuel = Mathf.Min(this._onlineFuel + value, this.OnlineFuelMax);
			this._postLoadSaveRequired = true;
			this.Save();
		}
		else
		{
			this.AddEnergy(value);
		}
	}

	// Token: 0x06000BDF RID: 3039 RVA: 0x000507CC File Offset: 0x0004E9CC
	public void RefillOnlineFuel()
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuel = this.OnlineFuelMax;
			this._onlineFuelTime = global::EB.Time.Now;
			this.Save();
		}
		else
		{
			this.RefillEnergy();
		}
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x0005081C File Offset: 0x0004EA1C
	public bool UseOnlineFuel(int value, string source)
	{
		if (!Tuning.Instance.UseOnlineFuel)
		{
			return this.UseEnergy(value, source);
		}
		if (value <= 0)
		{
			return true;
		}
		if (this.OnlineFuel >= value)
		{
			this._onlineFuel = this.OnlineFuel - value;
			this._onlineFuelTime = global::EB.Time.Now - (this.OnlineFuelRegenTime - this.TimeToNextOnlineFuel);
			this.Save();
			return true;
		}
		AudioControl.PlayOutOfFuel();
		OutOfFuelUI.Source = source;
		GameObject gameObject = ScreenManager.Instance.OpenPopup("OutOfFuelUI", true);
		if (gameObject != null)
		{
			OutOfFuelUI component = gameObject.GetComponent<OutOfFuelUI>();
			if (component != null)
			{
				component.Init(OutOfFuelUI.FuelType.OnlineFuel);
			}
		}
		return false;
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x000508D4 File Offset: 0x0004EAD4
	public void RemoveOnlineFuelDebug(int value)
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuel = Mathf.Max(0, this.OnlineFuel - value);
			this._onlineFuelTime = global::EB.Time.Now;
			this.Save();
			this.UpdateFullEnergyLocalNotification();
		}
		else
		{
			this.RemoveEnergyDebug(value);
		}
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x0000A269 File Offset: 0x00008469
	public float GetCurrency(Profile.CURRENCY_TYPE currencyType)
	{
		if (currencyType == Profile.CURRENCY_TYPE.SOFT)
		{
			return (float)this.SoftCurrency;
		}
		return (float)this.HardCurrency;
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x00050934 File Offset: 0x0004EB34
	public void HardCurrencySpent(int amount, string item, int xpAward)
	{
		int num = ((xpAward < 0) ? Economy.CalculateXPForHardSpent(amount, true) : xpAward);
		this.AddXP(num);
		TournamentManager.Instance.ReportXPFromSpend(num, amount, true, item);
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x0000A280 File Offset: 0x00008480
	public void CacheXp(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.Xp, value);
		this.Save();
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x0000A297 File Offset: 0x00008497
	public void CacheSoftCurrency(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.SoftCurrency, value);
		this.Save();
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x0000A2AE File Offset: 0x000084AE
	public void CacheHardCurrency(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.HardCurrency, value);
		this.Save();
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x0000A2C5 File Offset: 0x000084C5
	public void CacheRespect(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.Respect, value);
		this.Save();
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x0000A2DC File Offset: 0x000084DC
	public void GrantCachedRewards(string key)
	{
		this._cachedRewards.GrantRewards(key);
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x0000A2EA File Offset: 0x000084EA
	public void GrantAllCachedRewards()
	{
		this._cachedRewards.GrantAllRewards();
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x0000A2F7 File Offset: 0x000084F7
	public void AddFailsafeRespect(int value)
	{
		this._cachedRewards.AddRewardItem(this.failsafeString, RewardCache.RewardType.Respect, value);
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x0000A30C File Offset: 0x0000850C
	public void RemoveFailsafe()
	{
		this._cachedRewards.RemoveRewards(this.failsafeString);
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x0000A31F File Offset: 0x0000851F
	public void AdjustSoftCurrency(int value)
	{
		this._soft += value;
		this.Save();
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x0000A33F File Offset: 0x0000853F
	public void AddSoftCurrency(int value)
	{
		if (value > 0)
		{
			AudioControl.PlaySoftCurrencyUp();
			this._soft += value;
			this.Save();
		}
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x0005096C File Offset: 0x0004EB6C
	public IEnumerator DebitSoftCurrency(int value, string item, int xpAward, global::EB.Action<bool> cb)
	{
		if (value < 0)
		{
			cb(false);
			yield break;
		}
		if (this.SoftCurrency >= value)
		{
			this._soft -= value;
			if (xpAward >= 0)
			{
				this.AddXP(xpAward);
				TournamentManager.Instance.ReportXPFromSpend(xpAward, value, false, item);
			}
			else
			{
				int XPBoost = Economy.CalculateXPForSoftSpent(value, true);
				this.AddXP(XPBoost);
				TournamentManager.Instance.ReportXPFromSpend(XPBoost, value, false, item);
			}
			this.UpdateAchievementSpentSoft();
			yield return this.Save();
			cb(true);
			yield break;
		}
		cb(false);
		yield break;
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x000509C4 File Offset: 0x0004EBC4
	public bool RemoveSoftCurrency(int value, string item, int xpAward)
	{
		if (value >= 0 && this.SoftCurrency >= value)
		{
			this._soft -= value;
			if (xpAward >= 0)
			{
				this.AddXP(xpAward);
				TournamentManager.Instance.ReportXPFromSpend(xpAward, value, false, item);
			}
			else
			{
				int num = Economy.CalculateXPForSoftSpent(value, true);
				this.AddXP(num);
				TournamentManager.Instance.ReportXPFromSpend(num, value, false, item);
			}
			this.UpdateAchievementSpentSoft();
			this.Save();
			return true;
		}
		return false;
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x00002A75 File Offset: 0x00000C75
	private void UpdateAchievementSpentSoft()
	{
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x0000A36B File Offset: 0x0000856B
	// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x0000A373 File Offset: 0x00008573
	public string CurrentMapId
	{
		get
		{
			return this._currentMapId;
		}
		set
		{
			this._currentMapId = value;
			this.Save();
		}
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0000A383 File Offset: 0x00008583
	// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x0000A38B File Offset: 0x0000858B
	public string JustFinishedRaceId
	{
		get
		{
			return this._justfinishedRaceId;
		}
		set
		{
			this._justfinishedRaceId = value;
			this._justfinishedRaceIdInGame = value;
			this.Save();
		}
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x0000A3A2 File Offset: 0x000085A2
	public string JustfinishedRaceIdInGame
	{
		get
		{
			return this._justfinishedRaceIdInGame;
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0000A3AA File Offset: 0x000085AA
	// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x0000A3B2 File Offset: 0x000085B2
	public UserSettings UserSettings
	{
		get
		{
			return this._userSettings;
		}
		set
		{
			this._userSettings = value;
			this.Save();
		}
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x0000A3C2 File Offset: 0x000085C2
	public void AddBossPinkSlipExpiryTime(MapManager.Class raceClass, int expirationTime)
	{
		this._bossPinkSlipExpiryTime[raceClass.ToString()] = expirationTime;
		this.Save();
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x0000A3E7 File Offset: 0x000085E7
	public int GetBossPinkSlipExpiryTime(MapManager.Class raceClass)
	{
		if (this._bossPinkSlipExpiryTime.Contains(raceClass.ToString()))
		{
			return (int)this._bossPinkSlipExpiryTime[raceClass.ToString()];
		}
		return Profile.BOSS_PINK_SLIP_DISABLED;
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x00050A4C File Offset: 0x0004EC4C
	public bool IsBossPinkSlipRaceExpired(MapManager.Class raceClass)
	{
		int bossPinkSlipExpiryTime = this.GetBossPinkSlipExpiryTime(raceClass);
		return bossPinkSlipExpiryTime != Profile.BOSS_PINK_SLIP_DISABLED && bossPinkSlipExpiryTime != Profile.BOSS_PINK_SLIP_ENABLED && bossPinkSlipExpiryTime <= global::EB.Time.Now;
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x00050A88 File Offset: 0x0004EC88
	public void AddRaceWon(string raceID)
	{
		global::UnityEngine.Debug.Log("AddRaceWon: " + raceID);
		raceID = RaceDB.SanitizeRaceId(raceID);
		if (!this._wonRaces.Contains(raceID))
		{
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.UNIQUE_WINS);
			this._wonRaces[raceID] = 1;
		}
		else
		{
			this._wonRaces[raceID] = 1 + (int)this._wonRaces[raceID];
		}
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.WINS);
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.WIN_STREAK);
		StatManager.Instance.SetStat(StatManager.STAT_TYPE.LOSS_STREAK, 0f);
		this.Save();
		AchievementManager.AddRaceWon(raceID);
		global::EB.Sequence.Component.Activate(base.gameObject, raceID, typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x00050B50 File Offset: 0x0004ED50
	public void AddRaceLost(string raceID)
	{
		global::UnityEngine.Debug.Log("AddRaceLost: " + raceID);
		raceID = RaceDB.SanitizeRaceId(raceID);
		if (!this._lostRaces.Contains(raceID))
		{
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.UNIQUE_LOSSES);
			this._lostRaces[raceID] = 1;
		}
		else
		{
			this._lostRaces[raceID] = 1 + (int)this._lostRaces[raceID];
		}
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.LOSSES);
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.LOSS_STREAK);
		StatManager.Instance.SetStat(StatManager.STAT_TYPE.WIN_STREAK, 0f);
		this.Save();
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x00050BFC File Offset: 0x0004EDFC
	public bool IsRaceWon(string raceID)
	{
		if (!string.IsNullOrEmpty(raceID))
		{
			raceID = RaceDB.SanitizeRaceId(raceID);
		}
		return this._wonRaces.Contains(raceID) && (int)this._wonRaces[raceID] >= 1;
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x0000A425 File Offset: 0x00008625
	public int TotalWon(string raceID)
	{
		if (!string.IsNullOrEmpty(raceID))
		{
			raceID = RaceDB.SanitizeRaceId(raceID);
		}
		if (this._wonRaces.Contains(raceID))
		{
			return (int)this._wonRaces[raceID];
		}
		return 0;
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x00050C4C File Offset: 0x0004EE4C
	public bool IsRaceLost(string raceID)
	{
		if (!string.IsNullOrEmpty(raceID))
		{
			raceID = RaceDB.SanitizeRaceId(raceID);
		}
		return this._lostRaces.Contains(raceID) && (int)this._lostRaces[raceID] >= 1;
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x0000A45E File Offset: 0x0000865E
	public bool IsRacePlayed(string raceID)
	{
		return this.TotalWon(raceID) > 0 || this.TotalLost(raceID) > 0;
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x00050C9C File Offset: 0x0004EE9C
	public float GetRacesPlayedByClass(MapManager.Class mapClass)
	{
		switch (mapClass)
		{
		case MapManager.Class.ONE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_ONE);
		case MapManager.Class.TWO:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_TWO);
		case MapManager.Class.THREE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_THREE);
		case MapManager.Class.FOUR:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FOUR);
		case MapManager.Class.FIVE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FIVE);
		case MapManager.Class.SIX:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_SIX);
		default:
			return 0f;
		}
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x00050D24 File Offset: 0x0004EF24
	public bool IsRaceClassCompleted(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode)
	{
		List<string> raceIds = RaceDB.GetRaceIds(raceClass, raceMode);
		if (raceIds == null)
		{
			return false;
		}
		foreach (string text in raceIds)
		{
			if (!this.IsRaceWon(text))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x00050D98 File Offset: 0x0004EF98
	public MapManager.Class GetLastCompletedStoryClass()
	{
		MapManager.Class @class = MapManager.Class.ZERO;
		int num = Enum.GetValues(typeof(MapManager.Class)).Length - 1;
		for (int i = 1; i < num; i++)
		{
			if (!this.IsRaceClassCompleted((MapManager.Class)i, RaceDB.RACE_MODE.STORY))
			{
				break;
			}
			@class = (MapManager.Class)i;
		}
		return @class;
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x00050DEC File Offset: 0x0004EFEC
	public MapManager.Class GetHighestUnlockedClass()
	{
		MapManager.Class lastCompletedStoryClass = this.GetLastCompletedStoryClass();
		return (MapManager.Class)Mathf.Min((int)(lastCompletedStoryClass + 1), (int)Tuning.Instance.MaxClass);
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0000A47A File Offset: 0x0000867A
	public int TotalLost(string raceID)
	{
		if (this._lostRaces.Contains(raceID))
		{
			return (int)this._lostRaces[raceID];
		}
		return 0;
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x0000A4A0 File Offset: 0x000086A0
	public void AiCarRewarded(string raceID)
	{
		if (!this.IsAiCarRewarded(raceID))
		{
			this._aiCarRewardedRaces.Add(raceID);
			this.Save();
		}
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x0000A4C1 File Offset: 0x000086C1
	public bool IsAiCarRewarded(string raceID)
	{
		return this._aiCarRewardedRaces.Contains(raceID);
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x0000A4CF File Offset: 0x000086CF
	public void EnableMapID(string mapID, bool isEnabled)
	{
		this._mapIds[mapID] = isEnabled;
		this.Save();
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x00050E14 File Offset: 0x0004F014
	public bool IsMapIDEnabled(string mapID)
	{
		if (mapID.Contains("daily_race"))
		{
			return DailyRaceManager.Instance.ShowDailyRaceIcon(mapID) && this._mapIds.Contains(mapID) && this._mapIds.Contains(mapID);
		}
		if (mapID.Contains("_trial_"))
		{
			return TournamentManager.Instance.ShowTestTrack() && this._mapIds.Contains(mapID) && this._mapIds.Contains(mapID);
		}
		if (mapID.ToLower().Contains("online"))
		{
			return (!(RaceWarsManager.Instance != null) || !RaceWarsManager.Instance.RaceWarsOn) && this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
		}
		return this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000C0A RID: 3082 RVA: 0x0000A4EA File Offset: 0x000086EA
	public int XP
	{
		get
		{
			return this._xp;
		}
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x00050F24 File Offset: 0x0004F124
	public void AddXP(int val)
	{
		int level = this.Level;
		this._xp += Mathf.Max(0, val);
		this.UpdateLevel();
		int level2 = this.Level;
		this.Save();
		List<string> list = new List<string>();
		if (global::UnityEngine.Time.timeScale == 0f)
		{
			list.Add("ResultsUI");
			list.Add("GarageUI");
		}
		if (level2 == level + 1)
		{
			ScreenManager.Instance.QueuePopup("LevelUpUI", true, list);
			this._numOfLevelUpPopups = 1;
		}
		else if (level2 > level + 1)
		{
			this._numOfLevelUpPopups = level2 - level;
			global::UnityEngine.Debug.Log("leveled up more than once num of levels leveled up = " + this._numOfLevelUpPopups);
			ScreenManager.Instance.QueuePopup("LevelUpUI", true, list);
		}
		Hub.Instance.LeaderboardManager.ReportScore(2, string.Empty, LeaderboardManager.UpdateType.Set, this.XP, new string[0]);
		global::Gpg.Game.SubmitScore(Leaderboards.xp, (long)this._xp);
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x0005103C File Offset: 0x0004F23C
	public IEnumerator TimesLeveledUp()
	{
		if (this._numOfLevelUpPopups > 1)
		{
			ScreenManager.Instance.ClosePopup();
			this._numOfLevelUpPopups = SafeInt.op_Decrement(this._numOfLevelUpPopups);
			yield return new WaitForEndOfFrame();
			ScreenManager.Instance.OpenPopup("LevelUpUI", true);
		}
		else
		{
			this._numOfLevelUpPopups = 0;
			ScreenManager.Instance.ClosePopup();
		}
		this.Save();
		yield return null;
		yield break;
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x0000A4F7 File Offset: 0x000086F7
	public void ClearXP()
	{
		this._xp = 0;
		this.UpdateLevel();
		this.Save();
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x0000A512 File Offset: 0x00008712
	public void AddRespectPoints(int val)
	{
		this._respectPoints += val;
		this.Save();
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x0000A532 File Offset: 0x00008732
	public void ClearRespectPoints()
	{
		this._respectPoints = 0;
		this.Save();
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0000A547 File Offset: 0x00008747
	public int RespectPoints
	{
		get
		{
			return this._respectPoints;
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0000A554 File Offset: 0x00008754
	public int Level
	{
		get
		{
			return this._level;
		}
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x00051058 File Offset: 0x0004F258
	private void UpdateLevel()
	{
		int num = this._lastLevel;
		this._level = 0;
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		foreach (Tuning.LevelInfo levelInfo in levels)
		{
			if (levelInfo.XP > this.XP)
			{
				break;
			}
			this._level = levelInfo.Level;
			if (this._level > num && num >= 0 && Tuning.Instance.GrantFuelOnLevelup)
			{
				this.RefillEnergy();
			}
		}
		this._lastLevel = this.Level;
		Telemetry.UserLevel = this.Level;
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x0005111C File Offset: 0x0004F31C
	public bool GetXPRangeForLevel(int level, out int startXP, out int endXP)
	{
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		int num = level + 1;
		int num2 = 0;
		startXP = 0;
		endXP = 0;
		foreach (Tuning.LevelInfo levelInfo in levels)
		{
			if (levelInfo.Level == level)
			{
				startXP = levelInfo.XP;
				num2++;
				if (num2 == 2)
				{
					return true;
				}
			}
			if (levelInfo.Level == level + 1)
			{
				endXP = levelInfo.XP;
				num2++;
				if (num2 == 2)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x000511A8 File Offset: 0x0004F3A8
	public static void AddItemToInventory(string carPrefabName, CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		Hub.Instance.InventoryManager.AddItem(CarDB.TrimCarNamePrefix(carPrefabName) + "_" + visualUpgradeMetadata.Hash.ToString(), 1);
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x000511E4 File Offset: 0x0004F3E4
	public static void AddRimToInventory(string carPrefabName, CarDB.VisualUpgradeMetaData rimVUMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetadata)
	{
		Hub.Instance.InventoryManager.AddItem(string.Concat(new string[]
		{
			CarDB.TrimCarNamePrefix(carPrefabName),
			"_",
			rimVUMetadata.Hash.ToString(),
			"_",
			rimPaintVUMetadata.Hash.ToString()
		}), 1);
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x00051248 File Offset: 0x0004F448
	public static bool RimOwned(string carPrefabName, CarDB.VisualUpgradeMetaData rimVUMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetadata)
	{
		return Hub.Instance.InventoryManager.GetCount(string.Concat(new string[]
		{
			CarDB.TrimCarNamePrefix(carPrefabName),
			"_",
			rimVUMetadata.Hash.ToString(),
			"_",
			rimPaintVUMetadata.Hash.ToString()
		})) > 0;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x000512B4 File Offset: 0x0004F4B4
	public static bool ItemOwned(string carPrefabName, CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return Hub.Instance.InventoryManager.GetCount(CarDB.TrimCarNamePrefix(carPrefabName) + "_" + visualUpgradeMetadata.Hash.ToString()) > 0 || Hub.Instance.InventoryManager.GetCount("all_" + visualUpgradeMetadata.Hash.ToString()) > 0;
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x00051328 File Offset: 0x0004F528
	private void ResetProfileData(Id userId)
	{
		global::EB.Debug.Log("DEFAULT DATA!!!!!!!!", new object[0]);
		this._currentRaceId = string.Empty;
		this._currentMapId = "e_story_01";
		this._justfinishedRaceId = string.Empty;
		this._justfinishedRaceIdInGame = string.Empty;
		this._userSettings = new UserSettings();
		this._soft = Tuning.Instance.DefaultSoftCurrency;
		this._energy = 0;
		this._energyTime = 0;
		this._onlineFuel = 0;
		this._onlineFuelTime = 0;
		this._activeRecipeHash = CarDB.GetDefaultCarRecipeHash();
		this._activeCarId = string.Empty;
		this._lastCompletedTutorialId = 0;
		this._xp = 0;
		this._respectPoints = 0;
		this._lastLogoutTime = 0;
		this._energyUpgrade = false;
		this._onlineFuelUpgrade = false;
		this._samsungRewarded = false;
		this._showedControlsUI = false;
		this._showedGachaInfoUI = false;
		this._wonRaces.Clear();
		this._lostRaces.Clear();
		this._bossPinkSlipExpiryTime.Clear();
		this._aiCarRewardedRaces.Clear();
		this._mapIds.Clear();
		this._promotedStoryCar = string.Empty;
		this._numOfLevelUpPopups = 0;
		this._pendingConsumableTransactions.Clear();
		this._cachedRewards = new RewardCache(this);
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x000514A4 File Offset: 0x0004F6A4
	public IEnumerator Save(Id userId, Hashtable data)
	{
		Serialization.Serialize("crid", this._currentRaceId, data);
		Serialization.Serialize("cmid", this._currentMapId, data);
		Serialization.Serialize("jfrid", this._justfinishedRaceId, data);
		Serialization.Serialize("settings", this._userSettings.ToJson(), data);
		Serialization.Serialize("active_carid", this._activeCarId, data);
		Serialization.Serialize("promo_story_car", CarDB.TrimCarNamePrefix(this._promotedStoryCar), data);
		Serialization.Serialize("coins", this._soft, data);
		Serialization.Serialize("energy", this._energy, data);
		Serialization.Serialize("time", this._energyTime, data);
		Serialization.Serialize("battery", this._onlineFuel, data);
		Serialization.Serialize("bat_time", this._onlineFuelTime, data);
		Serialization.Serialize("active_recipe", this._activeRecipeHash, data);
		Serialization.Serialize("tut_id", this._lastCompletedTutorialId, data);
		Serialization.Serialize("xp", this._xp, data);
		Serialization.Serialize("rp", this._respectPoints, data);
		Serialization.Serialize("lan", (int)this._language, data);
		Serialization.Serialize("ll_time", global::EB.Time.Now, data);
		Serialization.Serialize("numLevelups", this._numOfLevelUpPopups, data);
		Serialization.Serialize("nrg_up", this._energyUpgrade, data);
		Serialization.Serialize("bat_up", this._onlineFuelUpgrade, data);
		Serialization.Serialize("sa", this._samsungRewarded, data);
		Serialization.Serialize("controlsui", this._showedControlsUI, data);
		Serialization.Serialize("gchanfoui", this._showedGachaInfoUI, data);
		global::UnityEngine.Debug.Log("++++++ saving pending purchases " + JSON.Stringify(this._pendingConsumableTransactions));
		Serialization.Serialize("pending_consumable_transactions", JSON.Stringify(this._pendingConsumableTransactions), data);
		data["won_races"] = this._wonRaces;
		data["lost_races"] = this._lostRaces;
		data["ai_car_rewarded_races"] = this._aiCarRewardedRaces.ToArray();
		data["bps_expiry_time"] = this._bossPinkSlipExpiryTime;
		global::UnityEngine.Debug.Log("Cached Rewards save");
		this._cachedRewards.Save(ref data);
		yield break;
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x000514D0 File Offset: 0x0004F6D0
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.ResetProfileData(userId);
		string stringVal = string.Empty;
		if (Serialization.Deserialize<string>("crid", data, ref stringVal))
		{
			this._currentRaceId = RaceDB.SanitizeRaceId(stringVal);
		}
		if (Serialization.Deserialize<string>("cmid", data, ref stringVal))
		{
			this._currentMapId = RaceDB.SanitizeRaceId(stringVal);
		}
		if (Serialization.Deserialize<string>("jfrid", data, ref stringVal))
		{
			this._justfinishedRaceId = RaceDB.SanitizeRaceId(stringVal);
		}
		if (Serialization.Deserialize<string>("settings", data, ref stringVal))
		{
			this._userSettings = new UserSettings(stringVal);
		}
		if (Serialization.Deserialize<string>("active_carid", data, ref stringVal))
		{
			this._activeCarId = stringVal;
		}
		if (Serialization.Deserialize<string>("promo_story_car", data, ref stringVal))
		{
			this._promotedStoryCar = CarDB.AddCarNamePrefix(stringVal);
		}
		int value = 0;
		if (Serialization.Deserialize<int>("coins", data, ref value))
		{
			this._soft = value;
		}
		if (Serialization.Deserialize<int>("energy", data, ref value))
		{
			this._energy = value;
		}
		if (Serialization.Deserialize<int>("time", data, ref value))
		{
			this._energyTime = value;
		}
		if (Serialization.Deserialize<int>("battery", data, ref value))
		{
			this._onlineFuel = value;
		}
		if (Serialization.Deserialize<int>("bat_time", data, ref value))
		{
			this._onlineFuelTime = value;
		}
		if (Serialization.Deserialize<int>("active_recipe", data, ref value))
		{
			this._activeRecipeHash = value;
		}
		if (Serialization.Deserialize<int>("tut_id", data, ref value))
		{
			this._lastCompletedTutorialId = value;
		}
		if (Serialization.Deserialize<int>("ll_time", data, ref value))
		{
			this._lastLogoutTime = value;
		}
		if (Serialization.Deserialize<int>("numLevelups", data, ref value))
		{
			this._numOfLevelUpPopups = value;
		}
		global::UnityEngine.Debug.Log("LAST COMPLETED TUTORIAL ID: " + this._lastCompletedTutorialId);
		this._lastCompletedTutorialId = TutorialManager.GetCorrectedLastCompletedTutorialID(this._lastCompletedTutorialId);
		if (DebugSettings.SkipTutorials)
		{
			this._lastCompletedTutorialId = 16;
			this._postLoadSaveRequired = true;
		}
		if (Serialization.Deserialize<int>("xp", data, ref value))
		{
			this._xp = value;
		}
		if (Serialization.Deserialize<int>("rp", data, ref value))
		{
			this._respectPoints = value;
		}
		if (Serialization.Deserialize<int>("lan", data, ref value))
		{
			this._language = (Language)value;
		}
		bool boolVal = false;
		if (Serialization.Deserialize<bool>("nrg_up", data, ref boolVal))
		{
			this._energyUpgrade = boolVal;
		}
		if (Serialization.Deserialize<bool>("bat_up", data, ref boolVal))
		{
			this._onlineFuelUpgrade = boolVal;
		}
		if (Serialization.Deserialize<bool>("sa", data, ref boolVal))
		{
			this._samsungRewarded = boolVal;
		}
		if (Serialization.Deserialize<bool>("controlsui", data, ref boolVal))
		{
			this._showedControlsUI = boolVal;
		}
		if (Serialization.Deserialize<bool>("gchanfoui", data, ref boolVal))
		{
			this._showedControlsUI = boolVal;
		}
		string stringHashtableVal = string.Empty;
		try
		{
			if (Serialization.Deserialize<string>("pending_consumable_transactions", data, ref stringHashtableVal))
			{
				global::UnityEngine.Debug.Log("+++++++ saved consumables: " + stringHashtableVal);
				this._pendingConsumableTransactions = (Hashtable)JSON.Parse(stringHashtableVal);
			}
		}
		catch (Exception ex)
		{
			Exception e = ex;
			global::UnityEngine.Debug.Log("Failed to deserialize _pendingConsumableTransactions hashtable! parsing:" + stringHashtableVal);
			global::UnityEngine.Debug.Log(e.ToString());
			this._pendingConsumableTransactions = new Hashtable();
		}
		Hashtable tmp = Dot.Object("won_races", data, new Hashtable());
		foreach (object obj in tmp)
		{
			DictionaryEntry pair = (DictionaryEntry)obj;
			string key = (string)pair.Key;
			this._wonRaces[RaceDB.SanitizeRaceId(key)] = Convert.ToInt32(pair.Value);
		}
		tmp = Dot.Object("lost_races", data, new Hashtable());
		foreach (object obj2 in tmp)
		{
			DictionaryEntry pair2 = (DictionaryEntry)obj2;
			string key2 = (string)pair2.Key;
			this._lostRaces[RaceDB.SanitizeRaceId(key2)] = Convert.ToInt32(pair2.Value);
		}
		ArrayList tmpArray = Dot.Array("ai_car_rewarded_races", data, new ArrayList());
		foreach (object item in tmpArray)
		{
			this._aiCarRewardedRaces.Add(item.ToString());
		}
		tmp = Dot.Object("bps_expiry_time", data, new Hashtable());
		foreach (object obj3 in tmp)
		{
			DictionaryEntry pair3 = (DictionaryEntry)obj3;
			this._bossPinkSlipExpiryTime[pair3.Key] = Convert.ToInt32(pair3.Value);
		}
		this._cachedRewards.Load(ref data);
		this.UpdateLevel();
		this.FixupDefaultCar();
		yield break;
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x00051508 File Offset: 0x0004F708
	public void FixupDefaultCar()
	{
		if (this._activeRecipeHash == CarDB.GetDefaultCarRecipeHash() && CarManager.Instance.OwnedCars.Count > 0)
		{
			this._activeRecipeHash = CarManager.Instance.OwnedCars[0].recipe.hash;
			this._activeCarId = CarManager.Instance.OwnedCars[0].carId;
		}
		if (CarManager.Instance.OwnedCars.Count > 0 && string.IsNullOrEmpty(this._activeCarId))
		{
			List<CarManager.CarRecord> cars = CarManager.Instance.GetCars(this._activeRecipeHash);
			if (cars.Count > 0)
			{
				this._activeCarId = CarManager.Instance.GetCars(this._activeRecipeHash)[0].carId;
			}
		}
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x000515D8 File Offset: 0x0004F7D8
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0000A561 File Offset: 0x00008761
	public string Key
	{
		get
		{
			return "profile";
		}
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x0000A568 File Offset: 0x00008768
	public bool IsBeginnerSaleAvailable()
	{
		return BeginnerSaleManager.Instance.IsBeginnerSale;
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0000A574 File Offset: 0x00008774
	public int BeginnerSaleEndTime
	{
		get
		{
			return BeginnerSaleManager.Instance.BeginnerSaleEndTime;
		}
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x0000A580 File Offset: 0x00008780
	public int GetBeginnerSaleTimeRemaining()
	{
		return BeginnerSaleManager.Instance.GetBeginnerSaleTimeRemaining();
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0000A58C File Offset: 0x0000878C
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._postLoadSaveRequired;
		}
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x000515EC File Offset: 0x0004F7EC
	public static bool DlcItemOwned(Profile.DLC_TYPE dlcType)
	{
		if (dlcType != Profile.DLC_TYPE.SUPER_NOS)
		{
			return dlcType == Profile.DLC_TYPE.VIP && Hub.Instance.InventoryManager.GetCount("vipclub") > 0;
		}
		return Hub.Instance.InventoryManager.GetCount("supernos") > 0;
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x00051640 File Offset: 0x0004F840
	public static void AddDlcItem(Profile.DLC_TYPE dlcType)
	{
		if (dlcType == Profile.DLC_TYPE.SUPER_NOS)
		{
			Hub.Instance.InventoryManager.AddItem("supernos", 1);
			return;
		}
		if (dlcType != Profile.DLC_TYPE.VIP)
		{
			return;
		}
		Hub.Instance.InventoryManager.AddItem("vipclub", 1);
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x00051690 File Offset: 0x0004F890
	public static void UseDlcItem(Profile.DLC_TYPE dlcType)
	{
		if (dlcType != Profile.DLC_TYPE.SUPER_NOS)
		{
			return;
		}
		Hub.Instance.InventoryManager.UseItem("supernos", 1);
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x0000A594 File Offset: 0x00008794
	public void AddPendingPurchaseReceipt(string receipt, string sku)
	{
		this._pendingConsumableTransactions[receipt] = sku;
		this.Save();
	}

	// Token: 0x06000C26 RID: 3110 RVA: 0x0000A5AA File Offset: 0x000087AA
	public bool RemovePendingPurchaseReceipt(string receipt)
	{
		this._pendingConsumableTransactions.Remove(receipt);
		return true;
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x0000A5B9 File Offset: 0x000087B9
	public Hashtable GetPendingPurchaseReceipts()
	{
		return this._pendingConsumableTransactions;
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x000516C4 File Offset: 0x0004F8C4
	private void UpdateFullEnergyLocalNotification()
	{
		string @string = Localizer.GetString("ID_UI_NOTIFICATION_FULL_FUEL");
		DateTime dateTime = DateTime.Now.AddSeconds((double)this.TimeToFullEnergy);
		LocalNotificationManager.Instance.AddUniqueNotification(@string, dateTime, LocalNotificationManager.NotificationType.FullEnergy);
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x00051700 File Offset: 0x0004F900
	public void UpdateRaceLeaderboard(string raceID, float finishTime)
	{
		global::UnityEngine.Debug.Log(string.Concat(new object[] { "UpdateRaceLeaderboard: ", raceID, " with finishTime ", finishTime }));
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(raceID);
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)finishTime);
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG && global::Gpg.Game.IsConnected)
		{
			if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE)
			{
				switch (raceDB.raceClass)
				{
				case MapManager.Class.ONE:
					global::Gpg.Game.SubmitScore(Leaderboards.drag1, timeSpan);
					break;
				case MapManager.Class.TWO:
					global::Gpg.Game.SubmitScore(Leaderboards.drag2, timeSpan);
					break;
				case MapManager.Class.THREE:
					global::Gpg.Game.SubmitScore(Leaderboards.drag3, timeSpan);
					break;
				case MapManager.Class.FOUR:
					global::Gpg.Game.SubmitScore(Leaderboards.drag4, timeSpan);
					break;
				case MapManager.Class.FIVE:
					global::Gpg.Game.SubmitScore(Leaderboards.drag5, timeSpan);
					break;
				case MapManager.Class.SIX:
					global::Gpg.Game.SubmitScore(Leaderboards.drag6, timeSpan);
					break;
				}
			}
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT && global::Gpg.Game.IsConnected && raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE)
		{
			if (raceID.Trim().Equals("e_drift_challenge_05"))
			{
				global::Gpg.Game.SubmitScore(Leaderboards.drift1, timeSpan);
			}
			else if (raceID.Trim().Equals("d_drift_challenge_05"))
			{
				global::Gpg.Game.SubmitScore(Leaderboards.drift2, timeSpan);
			}
			else if (raceID.Trim().Equals("c_drift_challenge_05"))
			{
				global::Gpg.Game.SubmitScore(Leaderboards.drift3, timeSpan);
			}
			else if (raceID.Trim().Equals("b_drift_challenge_05"))
			{
				global::Gpg.Game.SubmitScore(Leaderboards.drift4, timeSpan);
			}
			else if (raceID.Trim().Equals("a_drift_challenge_05"))
			{
				global::Gpg.Game.SubmitScore(Leaderboards.drift5, timeSpan);
			}
		}
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x000518D8 File Offset: 0x0004FAD8
	private void UpdateRaceLeaderboard(StatManager.STAT_TYPE stat, int leaderboardId, float finishTime)
	{
		global::UnityEngine.Debug.Log("UpdateRaceLeaderboard for " + stat.ToString());
		if (finishTime <= StatManager.Instance.GetStat(stat) || StatManager.Instance.GetStat(stat) == 0f)
		{
			global::UnityEngine.Debug.Log("better finish time for " + stat.ToString());
			int num = Mathf.RoundToInt(finishTime * 100f);
			StatManager.Instance.SetStat(stat, finishTime);
			Hub.Instance.LeaderboardManager.ReportScore(leaderboardId, string.Empty, LeaderboardManager.UpdateType.Set, num, new string[0]);
			GameCenterChallengeManager.Instance.OnScoreReported(leaderboardId, num);
		}
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x00051984 File Offset: 0x0004FB84
	public List<string> GetRacesWon()
	{
		List<string> list = new List<string>();
		foreach (object obj in this._wonRaces.Keys)
		{
			string text = (string)obj;
			list.Add(RaceDB.SanitizeRaceId(text));
		}
		return list;
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x0000A5C1 File Offset: 0x000087C1
	public void DebugClearStoryCar()
	{
		this._promotedStoryCar = string.Empty;
		this.Save();
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x000519F8 File Offset: 0x0004FBF8
	public CarDB.CarMetaData GetStoryCar(string raceId)
	{
		string[] array = Tuning.Instance.StoryRacesWithCarReq.Split(new char[] { '&' });
		CarDB.CarMetaData carMetaData = null;
		bool flag = false;
		foreach (string text in array)
		{
			if (text.Equals(raceId))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			carMetaData = this.GetSavedPromoCar();
			if (carMetaData == null)
			{
				carMetaData = this.GetUnownedCarForPromo();
				if (carMetaData == null)
				{
					carMetaData = this.GetUnpromotedCarForPromo();
					if (carMetaData == null)
					{
						carMetaData = this.GetLowestPromotedCarForPromo();
					}
				}
			}
		}
		if (carMetaData != null)
		{
			this._promotedStoryCar = carMetaData.name;
		}
		return carMetaData;
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x00051AA0 File Offset: 0x0004FCA0
	private CarDB.CarMetaData GetSavedPromoCar()
	{
		CarDB.CarMetaData carMetaData = null;
		if (!string.IsNullOrEmpty(this._promotedStoryCar))
		{
			carMetaData = CarDB.GetCarMetaData(this._promotedStoryCar);
		}
		return carMetaData;
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x00051ACC File Offset: 0x0004FCCC
	private CarDB.CarMetaData GetUnownedCarForPromo()
	{
		CarDB.CarMetaData carMetaData = null;
		string[] array = Tuning.Instance.StoryRacesCarReq.Split(new char[] { '&' });
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (string text in array)
		{
			string text2 = CarDB.AddCarNamePrefix(text);
			bool flag = false;
			foreach (CarManager.CarRecord carRecord in ownedCars)
			{
				if (carRecord.recipe.Name.Equals(text2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				carMetaData = CarDB.GetCarMetaData(text2);
				break;
			}
		}
		return carMetaData;
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x00051BA8 File Offset: 0x0004FDA8
	private CarDB.CarMetaData GetUnpromotedCarForPromo()
	{
		CarDB.CarMetaData carMetaData = null;
		string[] array = Tuning.Instance.StoryRacesCarReq.Split(new char[] { '&' });
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (string text in array)
		{
			string text2 = CarDB.AddCarNamePrefix(text);
			foreach (CarManager.CarRecord carRecord in ownedCars)
			{
				if (carRecord.recipe.Name.Equals(text2) && string.IsNullOrEmpty(carRecord.recipe.PrestigeCar))
				{
					carMetaData = CarDB.GetCarMetaData(carRecord.recipe.hash);
					break;
				}
			}
			if (carMetaData != null)
			{
				break;
			}
		}
		return carMetaData;
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x00051C9C File Offset: 0x0004FE9C
	private CarDB.CarMetaData GetLowestPromotedCarForPromo()
	{
		CarDB.CarMetaData carMetaData = null;
		string[] array = Tuning.Instance.StoryRacesCarReq.Split(new char[] { '&' });
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		CarClass.CAR_CLASS car_CLASS = CarClass.CAR_CLASS.SIX;
		foreach (string text in array)
		{
			string text2 = CarDB.AddCarNamePrefix(text);
			foreach (CarManager.CarRecord carRecord in ownedCars)
			{
				if (carRecord.recipe.Name.Equals(text2))
				{
					if (carMetaData != null)
					{
						if (carRecord.recipe.CarClass < car_CLASS)
						{
							carMetaData = CarDB.GetCarMetaData(carRecord.recipe.hash);
							car_CLASS = carRecord.recipe.CarClass;
						}
					}
					else
					{
						carMetaData = CarDB.GetCarMetaData(carRecord.recipe.hash);
						car_CLASS = carRecord.recipe.CarClass;
					}
				}
			}
		}
		return carMetaData;
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x00051DBC File Offset: 0x0004FFBC
	public IEnumerator UpdateOwnedCarScreenShots()
	{
		ScreenManager.Instance.DisplayLoadingScreen(true, "Loading_Cars");
		GameObject playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		GameObject playerCar = playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator carCreator = playerCar.GetComponent<CarCreator>();
		string fileName = string.Empty;
		CarManager.Instance.SanitizeRecipes();
		yield return new WaitForEndOfFrame();
		CarManager.CarRecord activeCar = CarManager.Instance.GetCar(this._activeCarId, this._activeRecipeHash);
		List<CarManager.CarRecord> playerOwnedCars = CarManager.Instance.OwnedCars;
		for (int i = 0; i < playerOwnedCars.Count; i++)
		{
			if (playerOwnedCars[i].carId != this._activeCarId && !this.ScreenShotFileExists(playerOwnedCars[i]))
			{
				playerCar.SetActive(false);
				GameObject tempCar = new GameObject();
				global::UnityEngine.Object car = Assets.Load(CarDB.GetPrefabPath(playerOwnedCars[i].recipe.Name));
				tempCar = global::UnityEngine.Object.Instantiate(car, playerCarLocator.transform.position, playerCarLocator.transform.rotation) as GameObject;
				tempCar.transform.parent = playerCarLocator.transform;
				carCreator.BuildVisualUpgrade(playerOwnedCars[i].recipe, tempCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
				yield return new WaitForEndOfFrame();
				this.PrepareCarForScreenShot(tempCar);
				fileName = string.Concat(new string[]
				{
					"CarThumb_",
					Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
					"_",
					playerOwnedCars[i].carId,
					"_",
					playerOwnedCars[i].recipe.GetVisualUpgradeString(),
					".jpg"
				});
				yield return base.StartCoroutine(this.TakeScreenShot(fileName));
				global::UnityEngine.Object.Destroy(tempCar);
			}
			if (i == playerOwnedCars.Count - 1)
			{
				playerCar.SetActive(true);
				if (!this.ScreenShotFileExists(activeCar))
				{
					carCreator.BuildVisualUpgrade(activeCar.recipe, playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false);
					yield return new WaitForEndOfFrame();
					fileName = string.Concat(new string[]
					{
						"CarThumb_",
						Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
						"_",
						activeCar.carId,
						"_",
						activeCar.recipe.GetVisualUpgradeString(),
						".jpg"
					});
					yield return base.StartCoroutine(this.TakeScreenShot(fileName));
				}
			}
			yield return null;
		}
		ScreenManager.Instance.DisplayLoadingScreen(false, "Loading_Cars");
		yield return null;
		yield break;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x00051DD8 File Offset: 0x0004FFD8
	public IEnumerator TakeScreenShot(string fileName)
	{
		yield return new WaitForFixedUpdate();
		this.DoTakeScreenShot(fileName);
		yield break;
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x00051E04 File Offset: 0x00050004
	private void DoTakeScreenShot(string fileName)
	{
		Camera camera = GameObject.Find("UICarScreenShotCam").camera;
		if (!global::TextureUtils.SavePictureToFile(camera, 300, 152, fileName, null))
		{
			global::EB.Debug.LogWarning("Screenshot failed!", new object[0]);
		}
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x00051E48 File Offset: 0x00050048
	public void PrepareCarForScreenShot(GameObject car)
	{
		foreach (MonoBehaviour monoBehaviour in car.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in car.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in car.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		car.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x00051F04 File Offset: 0x00050104
	private bool ScreenShotFileExists(CarManager.CarRecord record)
	{
		string text = string.Concat(new string[]
		{
			Application.persistentDataPath,
			"/CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			record.carId,
			"_",
			record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		return File.Exists(text);
	}

	// Token: 0x04000BB3 RID: 2995
	public static readonly int BOSS_PINK_SLIP_DISABLED = -2;

	// Token: 0x04000BB4 RID: 2996
	public static readonly int BOSS_PINK_SLIP_ENABLED = -1;

	// Token: 0x04000BB5 RID: 2997
	private SafeInt _soft = 0;

	// Token: 0x04000BB6 RID: 2998
	private string _justfinishedRaceId;

	// Token: 0x04000BB7 RID: 2999
	private string _justfinishedRaceIdInGame;

	// Token: 0x04000BB8 RID: 3000
	private string _currentRaceId;

	// Token: 0x04000BB9 RID: 3001
	private SafeInt _lastCompletedTutorialId = -1;

	// Token: 0x04000BBA RID: 3002
	private string _currentMapId;

	// Token: 0x04000BBB RID: 3003
	private bool _postLoadSaveRequired;

	// Token: 0x04000BBC RID: 3004
	private SafeInt _xp;

	// Token: 0x04000BBD RID: 3005
	private SafeInt _level;

	// Token: 0x04000BBE RID: 3006
	private SafeInt _lastLevel = -1;

	// Token: 0x04000BBF RID: 3007
	private SafeInt _respectPoints;

	// Token: 0x04000BC0 RID: 3008
	private Language _language;

	// Token: 0x04000BC1 RID: 3009
	private SafeInt _energy = 0;

	// Token: 0x04000BC2 RID: 3010
	private SafeInt _energyTime = 0;

	// Token: 0x04000BC3 RID: 3011
	private SafeBool _energyUpgrade = false;

	// Token: 0x04000BC4 RID: 3012
	private SafeInt _onlineFuel = 0;

	// Token: 0x04000BC5 RID: 3013
	private SafeInt _onlineFuelTime = 0;

	// Token: 0x04000BC6 RID: 3014
	private SafeBool _onlineFuelUpgrade = false;

	// Token: 0x04000BC7 RID: 3015
	private SafeBool _samsungRewarded = false;

	// Token: 0x04000BC8 RID: 3016
	private SafeBool _showedControlsUI = false;

	// Token: 0x04000BC9 RID: 3017
	private SafeBool _showedGachaInfoUI = false;

	// Token: 0x04000BCA RID: 3018
	private SafeInt _numOfLevelUpPopups = 0;

	// Token: 0x04000BCB RID: 3019
	private UserSettings _userSettings;

	// Token: 0x04000BCC RID: 3020
	private int _activeRecipeHash;

	// Token: 0x04000BCD RID: 3021
	private string _activeCarId;

	// Token: 0x04000BCE RID: 3022
	private List<string> _aiCarRewardedRaces = new List<string>();

	// Token: 0x04000BCF RID: 3023
	private Hashtable _mapIds = new Hashtable();

	// Token: 0x04000BD0 RID: 3024
	private Hashtable _wonRaces = new Hashtable();

	// Token: 0x04000BD1 RID: 3025
	private Hashtable _lostRaces = new Hashtable();

	// Token: 0x04000BD2 RID: 3026
	private Hashtable _bossPinkSlipExpiryTime = new Hashtable();

	// Token: 0x04000BD3 RID: 3027
	private int _lastLogoutTime;

	// Token: 0x04000BD4 RID: 3028
	private RewardCache _cachedRewards;

	// Token: 0x04000BD5 RID: 3029
	private string _promotedStoryCar;

	// Token: 0x04000BD6 RID: 3030
	private Hashtable _pendingConsumableTransactions = new Hashtable();

	// Token: 0x04000BD7 RID: 3031
	private string failsafeString = "failsafe";

	// Token: 0x020001EE RID: 494
	public enum CURRENCY_TYPE
	{
		// Token: 0x04000BDA RID: 3034
		SOFT,
		// Token: 0x04000BDB RID: 3035
		HARD
	}

	// Token: 0x020001EF RID: 495
	public enum DLC_TYPE
	{
		// Token: 0x04000BDD RID: 3037
		SUPER_NOS,
		// Token: 0x04000BDE RID: 3038
		VIP
	}
}
