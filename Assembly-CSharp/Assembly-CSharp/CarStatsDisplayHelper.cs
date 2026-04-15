using System;
using EB;
using UnityEngine;

// Token: 0x020002DA RID: 730
public class CarStatsDisplayHelper : MonoBehaviour
{
	// Token: 0x17000325 RID: 805
	// (get) Token: 0x060012CC RID: 4812 RVA: 0x0000DBAE File Offset: 0x0000BDAE
	// (set) Token: 0x060012CD RID: 4813 RVA: 0x0000DBB5 File Offset: 0x0000BDB5
	public static CarStatsDisplayHelper Instance { get; private set; }

	// Token: 0x060012CE RID: 4814 RVA: 0x0000DBBD File Offset: 0x0000BDBD
	private void Awake()
	{
		CarStatsDisplayHelper.Instance = this;
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x0007A780 File Offset: 0x00078980
	public void Init()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this.carEngine = gameObject.GetComponentInChildren<CarEngine>();
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x0000DBC5 File Offset: 0x0000BDC5
	public void Deinit()
	{
		this.carEngine = null;
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x0007A7A4 File Offset: 0x000789A4
	public int GetPI(string carName, string carId, int carHash)
	{
		CarDB.Recipe recipe = Profile.Instance.GetRecipe(carId, carHash);
		if (recipe != null && recipe.quartermile != 0f)
		{
			return this.GetPIFromRecipe(recipe);
		}
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carName, CarEngineUpgrade.StockEngineUpgradeIndexString);
		if (engineUpgradeMetaData == null)
		{
			global::EB.Debug.LogError("No engine upgrade metadata. Did you build the 1/4 mile db for the " + carName + "???", new object[0]);
			return 0;
		}
		return this.GetPI(engineUpgradeMetaData.quarterMile, (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, engineUpgradeMetaData.engineUpgradeString), (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, engineUpgradeMetaData.engineUpgradeString));
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0007A834 File Offset: 0x00078A34
	public int GetStockPI(string carName)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carName, CarEngineUpgrade.StockEngineUpgradeIndexString);
		if (engineUpgradeMetaData == null)
		{
			global::EB.Debug.LogError("No engine upgrade metadata. Did you build the 1/4 mile db for the " + carName + "???", new object[0]);
			return 0;
		}
		return this.GetPI(engineUpgradeMetaData.quarterMile, (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, engineUpgradeMetaData.engineUpgradeString), (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, engineUpgradeMetaData.engineUpgradeString));
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x0007A898 File Offset: 0x00078A98
	public int GetMaxPI(CarDB.CarMetaData carMd)
	{
		string text = ((carMd.carClass != 5) ? carMd.prestigeUpgradeList[carMd.prestigeUpgradeList.Count - 1] : carMd.name);
		string maxEngineUpgradeIndexString = CarEngineUpgrade.MaxEngineUpgradeIndexString;
		float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(text, maxEngineUpgradeIndexString).quarterMile;
		return CarStatsDisplayHelper.Instance.GetPI(quarterMile, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL);
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x0007A904 File Offset: 0x00078B04
	public float GetAdjustedQuarterMileTime(CarDB.Recipe recipe, RaceDB.RaceData raceData)
	{
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		switch (raceData.LaunchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num = 1.04f;
			break;
		}
		switch (raceData.ShiftDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num2 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num2 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num2 = 1.04f;
			break;
		}
		switch (raceData.DriftDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num3 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num3 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num3 = 1.04f;
			break;
		}
		float num4 = 0.3333f * num + 0.3333f * num2 + 0.3333f * num3;
		if (recipe != null)
		{
			return recipe.quartermile * num4;
		}
		return raceData.aiTargetTime * num4;
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x0000DBCE File Offset: 0x0000BDCE
	public int GetPIFromRecipe(CarDB.Recipe recipe)
	{
		return this.GetPI(recipe.quartermile, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x0000DBEC File Offset: 0x0000BDEC
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, RaceDB.RaceData raceData)
	{
		return this.GetAdjustedPIFromRecipe(recipe, raceData.LaunchDifficulty, raceData.ShiftDifficulty, raceData.DriftDifficulty);
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x0000DC07 File Offset: 0x0000BE07
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, UserSettings.DIFFICULTY difficulty)
	{
		return this.GetAdjustedPIFromRecipe(recipe, difficulty, difficulty, difficulty);
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x0007AA34 File Offset: 0x00078C34
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, UserSettings.DIFFICULTY launchDifficulty, UserSettings.DIFFICULTY shiftDifficulty, UserSettings.DIFFICULTY driftDifficulty)
	{
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num = 1.04f;
			break;
		}
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num2 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num2 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num2 = 1.04f;
			break;
		}
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num3 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num3 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num3 = 1.04f;
			break;
		}
		float num4 = 0.3333f * num + 0.3333f * num2 + 0.3333f * num3;
		return this.GetPI(recipe.quartermile * num4, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x0007AB5C File Offset: 0x00078D5C
	public int GetPI(float quartermile, float suspensionUpgradeIndex, float tireUpgradeIndex)
	{
		int num = 1800 - (int)(quartermile * 100f) + (int)(suspensionUpgradeIndex * Tuning.Instance.PiSuspensionUpgradeMultiplier + tireUpgradeIndex * Tuning.Instance.PiTireUpgradeMultiplier);
		return Mathf.Max(num, 100);
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x0007AB9C File Offset: 0x00078D9C
	public int GetGrip()
	{
		if (this.carEngine == null)
		{
			global::UnityEngine.Debug.LogError("CarStatsDisplayHelper not initialized!");
			return 0;
		}
		float stockWeightInKg = this.carEngine.CarWeight.StockWeightInKg;
		float num = 4000f / stockWeightInKg;
		float launchBrakingForceDecPercentage = this.carEngine.CarBrake.LaunchBrakingForceDecPercentage;
		float driftEBrakeDecPercentage = this.carEngine.CarBrake.DriftEBrakeDecPercentage;
		float perfectLaunchBoostIncPercentage = this.carEngine.CarNOS.PerfectLaunchBoostIncPercentage;
		float num2 = this.carEngine.CarWheels.FrictionCoefficient * 33.3333f * (num + launchBrakingForceDecPercentage + driftEBrakeDecPercentage + perfectLaunchBoostIncPercentage);
		return (int)num2;
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x0007AC38 File Offset: 0x00078E38
	public int GetHP(float quarterMileTime)
	{
		if (this.carEngine == null)
		{
			global::UnityEngine.Debug.LogError("CarStatsDisplayHelper not initialized!");
			return 0;
		}
		CarTorque carTorque = this.carEngine.CarTorque;
		CarNOS carNOS = this.carEngine.CarNOS;
		float totalTorqueIncrease = carNOS.GetTotalTorqueIncrease();
		float totalDurationIncrease = carNOS.GetTotalDurationIncrease();
		float num = totalTorqueIncrease * totalDurationIncrease / quarterMileTime * 0.5f;
		float stockTorqueInLbFt = carTorque.GetStockTorqueInLbFt(5252f);
		float torqueUpgradeIncrease = carTorque.GetTorqueUpgradeIncrease();
		return Mathf.FloorToInt(stockTorqueInLbFt + (torqueUpgradeIncrease + num) * Tuning.Instance.EnginePowerMagicMultiplier);
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x0007ACC4 File Offset: 0x00078EC4
	public int GetWeight()
	{
		if (this.carEngine == null)
		{
			global::UnityEngine.Debug.LogError("CarStatsDisplayHelper not initialized!");
			return 0;
		}
		CarWeight carWeight = this.carEngine.CarWeight;
		float totalWeightInKg = carWeight.TotalWeightInKg;
		return (int)totalWeightInKg;
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x0007AD04 File Offset: 0x00078F04
	public int GetGearBox()
	{
		if (this.carEngine == null)
		{
			global::UnityEngine.Debug.LogError("CarStatsDisplayHelper not initialized!");
			return 0;
		}
		CarGear carGear = this.carEngine.CarGear;
		CarDifferential carDifferential = this.carEngine.CarDifferential;
		float flywheelShiftDelay = carGear.FlywheelShiftDelay;
		float differentialRatioStock = carDifferential.DifferentialRatioStock;
		float num = Mathf.Abs(carDifferential.DifferentialRatioIncrease);
		float num2 = differentialRatioStock + num + Tuning.Instance.MaxFlywheelShiftDelay / flywheelShiftDelay;
		return (int)(num2 * 100f);
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x0007AD80 File Offset: 0x00078F80
	public int GetSuspension(int upgradeLevel)
	{
		if (this.carEngine == null)
		{
			global::UnityEngine.Debug.LogError("CarStatsDisplayHelper not initialized!");
			return 0;
		}
		float stockWeightInKg = this.carEngine.CarWeight.StockWeightInKg;
		float num = Tuning.Instance.MinWeightStatValue * (float)Tuning.Instance.SuspensionUIUpgradeMultiplier / stockWeightInKg;
		float ebrakeMultiplierPercentageDecrease = this.carEngine.CarBrake.EBrakeMultiplierPercentageDecrease;
		return (int)((float)Tuning.Instance.SuspensionUIUpgradeMultiplier * ebrakeMultiplierPercentageDecrease + num);
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x0007ADF8 File Offset: 0x00078FF8
	public int GetPerformanceStat(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE cat, float quarterMileTime, int suspensionUpgradeLevel)
	{
		switch (cat)
		{
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP:
			return this.GetGrip();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER:
			return this.GetHP(quarterMileTime);
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT:
			return this.GetWeight();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX:
			return this.GetGearBox();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION:
			return this.GetSuspension(suspensionUpgradeLevel);
		default:
			global::EB.Debug.LogError("Unknown performance upgrade type", new object[0]);
			return 0;
		}
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x0007AE5C File Offset: 0x0007905C
	public float GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE cat, int val)
	{
		float num = 0f;
		switch (cat)
		{
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP:
			num = (float)val / Tuning.Instance.MaxGripStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER:
			num = (float)val / Tuning.Instance.MaxPowerStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT:
			num = (Tuning.Instance.MaxWeightStatValue - (float)val) / (Tuning.Instance.MaxWeightStatValue - Tuning.Instance.MinWeightStatValue);
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX:
			num = (float)val / Tuning.Instance.MaxGearBoxStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION:
			num = (float)val / Tuning.Instance.MaxSuspensionStatValue;
			break;
		default:
			global::UnityEngine.Debug.LogError("Unknown performance bar type!!!");
			break;
		}
		return Mathf.Clamp01(num);
	}

	// Token: 0x04001430 RID: 5168
	private CarEngine carEngine;
}
