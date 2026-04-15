using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200020D RID: 525
public class UserGuideManager : MonoBehaviour
{
	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0000A9E3 File Offset: 0x00008BE3
	// (set) Token: 0x06000D05 RID: 3333 RVA: 0x0000A9EA File Offset: 0x00008BEA
	public static UserGuideManager Instance { get; private set; }

	// Token: 0x06000D06 RID: 3334 RVA: 0x0000A9F2 File Offset: 0x00008BF2
	public void Awake()
	{
		UserGuideManager.Instance = this;
	}

	// Token: 0x06000D07 RID: 3335 RVA: 0x0000A9FA File Offset: 0x00008BFA
	private void Start()
	{
		this.UpdateRacesPlayedAtLastSuggestion();
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0000AA02 File Offset: 0x00008C02
	// (set) Token: 0x06000D09 RID: 3337 RVA: 0x0000AA0A File Offset: 0x00008C0A
	public bool CanDisplay
	{
		get
		{
			return this._canDisplay;
		}
		set
		{
			this._canDisplay = value;
		}
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x00056238 File Offset: 0x00054438
	public bool StartGuideOnLossRestart(global::EB.Action del)
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		if (Profile.Instance.Energy <= 0)
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		bool flag;
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			if (!flag)
			{
				flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			}
		}
		else
		{
			flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			if (!flag)
			{
				flag = this.GetRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, ref engine_UPGRADE_CATEGORY, ref num);
			}
		}
		if (flag)
		{
			this._onLossRestartCancel = del;
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000D0B RID: 3339 RVA: 0x00056374 File Offset: 0x00054574
	private bool GetRecommendedUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY[] userGuideUpgradeParts, ref CarDB.ENGINE_UPGRADE_CATEGORY recommendedUpgrade, ref int nextUpgradeLevel)
	{
		recommendedUpgrade = userGuideUpgradeParts[0];
		bool flag = false;
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY in userGuideUpgradeParts)
		{
			int upgrade = Profile.Instance.Recipe.GetUpgrade(engine_UPGRADE_CATEGORY);
			if (upgrade < CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
			{
				if (!this.AlreadyDisplayedGuide(engine_UPGRADE_CATEGORY, upgrade + 1))
				{
					if (this.IsUnlocked(engine_UPGRADE_CATEGORY, upgrade + 1))
					{
						if (!this.IsWaitingForDelivery(engine_UPGRADE_CATEGORY))
						{
							if (engine_UPGRADE_CATEGORY == recommendedUpgrade)
							{
								flag = true;
								nextUpgradeLevel = Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1;
							}
							if (upgrade < Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) || this.AlreadyDisplayedGuide(recommendedUpgrade, Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1) || !this.IsUnlocked(recommendedUpgrade, Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1))
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = Profile.Instance.Recipe.GetUpgrade(recommendedUpgrade) + 1;
								flag = true;
							}
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06000D0C RID: 3340 RVA: 0x00056494 File Offset: 0x00054694
	private bool GetAffordedRecommendedUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY[] userGuideUpgradeParts, CarEngineUpgrade carEngineUpgrade, int minUpgradeLevel, ref CarDB.ENGINE_UPGRADE_CATEGORY recommendedUpgrade, ref int nextUpgradeLevel)
	{
		recommendedUpgrade = userGuideUpgradeParts[0];
		foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY in userGuideUpgradeParts)
		{
			int upgrade = Profile.Instance.Recipe.GetUpgrade(engine_UPGRADE_CATEGORY);
			if (upgrade < CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL && upgrade >= minUpgradeLevel)
			{
				if (!this.AlreadyDisplayedGuide(engine_UPGRADE_CATEGORY, upgrade + 1))
				{
					if (this.IsUnlocked(engine_UPGRADE_CATEGORY, upgrade + 1))
					{
						if (!this.IsWaitingForDelivery(engine_UPGRADE_CATEGORY))
						{
							CarEngineUpgrade.UpgradeAttributes upgradeAttributes = carEngineUpgrade.GetUpgradeDetails(engine_UPGRADE_CATEGORY, upgrade + 1) as CarEngineUpgrade.UpgradeAttributes;
							int softCurrency = upgradeAttributes.GetSoftCurrency(Profile.Instance.Recipe.CarClass, upgrade + 1, 0f);
							int hardCurrency = upgradeAttributes.GetHardCurrency(Profile.Instance.Recipe.CarClass, upgrade + 1, 0f);
							if (upgradeAttributes.BaseSoftCurrency != -1f && Profile.Instance.SoftCurrency >= softCurrency)
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = upgrade + 1;
								return true;
							}
							if (upgradeAttributes.BaseHardCurrency != -1f && Profile.Instance.HardCurrency >= hardCurrency)
							{
								recommendedUpgrade = engine_UPGRADE_CATEGORY;
								nextUpgradeLevel = upgrade + 1;
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x0000AA13 File Offset: 0x00008C13
	public bool StartGuideInGarage()
	{
		if (RaceManager.Instance == null)
		{
			return false;
		}
		this._onLossRestartCancel = null;
		if (RaceManager.Instance.HasPlayerWon())
		{
			return this.StartGuideOnWon();
		}
		return this.StartGuideOnLoss();
	}

	// Token: 0x06000D0E RID: 3342 RVA: 0x000565D0 File Offset: 0x000547D0
	private bool StartGuideOnLoss()
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return false;
		}
		CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (componentInChildren == null)
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		bool flag = false;
		if (raceDB != null)
		{
			if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				if (!flag)
				{
					flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				}
			}
			else
			{
				flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDriftUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				if (!flag)
				{
					flag = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideDragUpgradeParts, componentInChildren, -1, ref engine_UPGRADE_CATEGORY, ref num);
				}
			}
		}
		if (flag)
		{
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000D0F RID: 3343 RVA: 0x00056734 File Offset: 0x00054934
	private bool StartGuideOnWon()
	{
		if (!Tuning.Instance.UserGuideEnabled)
		{
			return false;
		}
		if (!this._canDisplay || !TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (!RaceManager.Instance.HasPlayerWon())
		{
			return false;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			return false;
		}
		if (this.BossPinkSlipRaceAvailable())
		{
			return false;
		}
		UserGuideManager.PromptType promptType;
		if (!this.CurrentPhaseConditionsAreMet(out promptType))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return false;
		}
		CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
		if (componentInChildren == null)
		{
			return false;
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.JustFinishedRaceId);
		CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;
		int num = -1;
		int num2 = ((!Profile.Instance.IsRaceWon(Tuning.Instance.UserGuideAlwaysPromptUntilRaceId)) ? (-1) : 0);
		bool affordedRecommendedUpgrade = this.GetAffordedRecommendedUpgrade(Tuning.Instance.UserGuideOveralPartPriorityOrder, componentInChildren, num2, ref engine_UPGRADE_CATEGORY, ref num);
		if (affordedRecommendedUpgrade)
		{
			this.AddDisplayedGuideText(engine_UPGRADE_CATEGORY, num);
			this._canDisplay = false;
			this.DisplayPopup(engine_UPGRADE_CATEGORY, num + 1, promptType);
			return true;
		}
		return false;
	}

	// Token: 0x06000D10 RID: 3344 RVA: 0x0005685C File Offset: 0x00054A5C
	private bool BossPinkSlipRaceAvailable()
	{
		foreach (object obj in Enum.GetValues(typeof(MapManager.Class)))
		{
			MapManager.Class @class = (MapManager.Class)((int)obj);
			if ((float)(Profile.Instance.GetBossPinkSlipExpiryTime(@class) - global::EB.Time.Now) > 0f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D11 RID: 3345 RVA: 0x0000AA4A File Offset: 0x00008C4A
	public void ResetDisplayedGuideList()
	{
		this._displayedGuide.Clear();
	}

	// Token: 0x06000D12 RID: 3346 RVA: 0x0000AA57 File Offset: 0x00008C57
	private bool AlreadyDisplayedGuide(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return this._displayedGuide.Contains(this.GetDisplayedGuideText(category, upgradeLevel));
	}

	// Token: 0x06000D13 RID: 3347 RVA: 0x000568E8 File Offset: 0x00054AE8
	private string GetDisplayedGuideText(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return string.Concat(new object[]
		{
			CarDB.GetCarMetaData(Profile.Instance.ActiveRecipeHash).name,
			"_",
			category,
			"_",
			upgradeLevel
		});
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x0005693C File Offset: 0x00054B3C
	private bool IsUnlocked(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		return upgradeLevel < Tuning.Instance.LockedUpgradeIndex || UnlocksManager.Instance.IsUnlocked("ID_UI_REWARD_" + category.ToString() + "_UPGRADE_" + (upgradeLevel + 1).ToString());
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x0000AA6C File Offset: 0x00008C6C
	private void AddDisplayedGuideText(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel)
	{
		if (this.AlreadyDisplayedGuide(category, upgradeLevel))
		{
			return;
		}
		this._displayedGuide.Add(this.GetDisplayedGuideText(category, upgradeLevel));
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x0005698C File Offset: 0x00054B8C
	private void DisplayPopup(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeLevel, UserGuideManager.PromptType promptType)
	{
		UserGuideUpgradeUI component = ScreenManager.Instance.OpenPopup("UserGuideUpgradeUI", true).GetComponent<UserGuideUpgradeUI>();
		if (component != null)
		{
			string @string = Localizer.GetString("ID_UI_PERF_UPGRADE_" + category.ToString());
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			if (promptType == UserGuideManager.PromptType.HavingTrouble)
			{
				text = "ID_UI_GUIDE_SHOULD_UPGRADE";
				text3 = "ID_UI_PURCHASE_CONFIRM_DELIVER_DELIVERED_SHOW";
				string text4 = string.Empty;
				RaceDB.RACE_TYPE raceType = RaceManager.Instance.RaceData.RaceType;
				if (raceType != RaceDB.RACE_TYPE.DRAG)
				{
					if (raceType != RaceDB.RACE_TYPE.DRIFT)
					{
						text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE");
					}
					else
					{
						text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE_DRIFT");
					}
				}
				else
				{
					text4 = Localizer.GetString("ID_UI_GUIDE_HAVING_TROUBLE_DRAG");
				}
				text2 = Localizer.Format(text, new object[]
				{
					text4,
					@string,
					this.GetPartDescription(category)
				});
			}
			else if (promptType == UserGuideManager.PromptType.YouCanAfford)
			{
				text = "ID_UI_GUIDE_SHOULD_AFFORD";
				text3 = "ID_UI_GARAGE_PARTS";
				text2 = Localizer.Format(text, new object[]
				{
					@string,
					this.GetPartDescription(category)
				});
			}
			component.SetUpgradeLevel(true, upgradeLevel);
			component.SetParameters("ID_UI_UPGRADE", @string, text2, this.GetThumbnailPath(category), 0, PopupScript.POPUP_TYPE.OK_CANCEL, text3, "ID_UI_BEGINNERSALE_NO_THANKS", delegate(PopupScript.CALLBACK_BUTTON pressedButton)
			{
				if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this._mustLoadPerformanceUpgradeScreen = true;
					this._recommendedEngineUpgrade = category;
					if (ScreenManager.Instance.IsScreenOpen("GarageUI"))
					{
						ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
						UICameraController.Instance.SelectionMade("PERFORMANCE");
					}
					else
					{
						Setup.Instance.LoadMainScene();
					}
				}
				else if (this._onLossRestartCancel != null)
				{
					this._onLossRestartCancel();
				}
			});
		}
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x0000AA8F File Offset: 0x00008C8F
	public void SetPerformanceUpgradeScreenLoaded()
	{
		this._mustLoadPerformanceUpgradeScreen = false;
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x0000AA98 File Offset: 0x00008C98
	public bool MustLoadPerformanceUpgrade()
	{
		return this._mustLoadPerformanceUpgradeScreen;
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x0000AAA0 File Offset: 0x00008CA0
	public CarDB.ENGINE_UPGRADE_CATEGORY GetRecommendedEngineUpgrade()
	{
		return this._recommendedEngineUpgrade;
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x00056B14 File Offset: 0x00054D14
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x00056B50 File Offset: 0x00054D50
	private bool IsWaitingForDelivery(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = Profile.Instance.Recipe._upgradeTimesList[(int)engineUpgradeCategory];
		return num != 0 && global::EB.Time.Now < num;
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x00056B80 File Offset: 0x00054D80
	private string GetPartDescription(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return Localizer.GetString("ID_UI_GUIDE_ENGINE");
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return Localizer.GetString("ID_UI_GUIDE_INTAKE");
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return Localizer.GetString("ID_UI_GUIDE_EXHAUST");
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return Localizer.GetString("ID_UI_GUIDE_GEARBOX");
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return Localizer.GetString("ID_UI_GUIDE_FLYWHEEL");
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return Localizer.GetString("ID_UI_GUIDE_TIRES");
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return Localizer.GetString("ID_UI_GUIDE_BODY");
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return Localizer.GetString("ID_UI_GUIDE_NITROUS");
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return Localizer.GetString("ID_UI_GUIDE_SUSPENSION");
		default:
			global::EB.Debug.LogError("Could not find string ID for category {0}!", new object[] { category.ToString() });
			return string.Empty;
		}
	}

	// Token: 0x06000D1D RID: 3357 RVA: 0x00056C44 File Offset: 0x00054E44
	private bool CurrentPhaseConditionsAreMet(out UserGuideManager.PromptType promptType)
	{
		promptType = UserGuideManager.PromptType.Null;
		if (this.DoFirstDragLossPrompt() || this.DoFirstDriftLossPrompt())
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		switch (this.GetCurrentPhase())
		{
		case 0:
			return this.PhaseZeroConditions(ref promptType);
		case 1:
			return this.PhaseOneConditions(ref promptType);
		case 2:
			return this.PhaseTwoConditions(ref promptType);
		case 3:
			return this.PhaseThreeConditions(ref promptType);
		default:
			return false;
		}
	}

	// Token: 0x06000D1E RID: 3358 RVA: 0x0000AAA8 File Offset: 0x00008CA8
	private bool PhaseZeroConditions(ref UserGuideManager.PromptType promptType)
	{
		if (this.GetRacesSinceLastSuggestion() == 2)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x00056CB4 File Offset: 0x00054EB4
	private bool PhaseOneConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.STORY && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSSES) % 2f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 3)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x00056D18 File Offset: 0x00054F18
	private bool PhaseTwoConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 3f == 0f)
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 2f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 4)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x00056D98 File Offset: 0x00054F98
	private bool PhaseThreeConditions(ref UserGuideManager.PromptType promptType)
	{
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 5f == 0f)
		{
			promptType = UserGuideManager.PromptType.HavingTrouble;
			return true;
		}
		if (!RaceManager.Instance.HasPlayerWon() && StatManager.Instance.GetStat(StatManager.STAT_TYPE.LOSS_STREAK) % 3f == 0f)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		if (this.GetRacesSinceLastSuggestion() == 6)
		{
			promptType = UserGuideManager.PromptType.YouCanAfford;
			return true;
		}
		return false;
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x00056E18 File Offset: 0x00055018
	private bool DoFirstDragLossPrompt()
	{
		if (!UnlocksManager.Instance.IsUnlocked("tutorial_drag_upgrade"))
		{
			RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
			if (raceData != null && !RaceManager.Instance.HasPlayerWon() && raceData.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				UnlocksManager.Instance.Unlock("tutorial_drag_upgrade");
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x00056E78 File Offset: 0x00055078
	private bool DoFirstDriftLossPrompt()
	{
		if (!UnlocksManager.Instance.IsUnlocked("tutorial_drift_upgrade"))
		{
			RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
			if (raceData != null && !RaceManager.Instance.HasPlayerWon() && raceData.RaceType == RaceDB.RACE_TYPE.DRIFT)
			{
				UnlocksManager.Instance.Unlock("tutorial_drift_upgrade");
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x00056ED8 File Offset: 0x000550D8
	private int GetCurrentPhase()
	{
		if (StatManager.Instance.GetStat(StatManager.STAT_TYPE.WINS) < 7f)
		{
			return 0;
		}
		if (!Profile.Instance.IsRaceWon("e_story_06"))
		{
			return 1;
		}
		if (!Profile.Instance.IsRaceWon("d_story_01"))
		{
			return 2;
		}
		return 3;
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x0000AABC File Offset: 0x00008CBC
	private void UpdateRacesPlayedAtLastSuggestion()
	{
		this._racesPlayedAtLastSuggestion = (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED);
	}

	// Token: 0x06000D26 RID: 3366 RVA: 0x0000AAD0 File Offset: 0x00008CD0
	private int GetRacesSinceLastSuggestion()
	{
		return (int)StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED) - this._racesPlayedAtLastSuggestion;
	}

	// Token: 0x04000CC0 RID: 3264
	private List<string> _displayedGuide = new List<string>();

	// Token: 0x04000CC1 RID: 3265
	private bool _canDisplay;

	// Token: 0x04000CC2 RID: 3266
	private bool _mustLoadPerformanceUpgradeScreen;

	// Token: 0x04000CC3 RID: 3267
	private CarDB.ENGINE_UPGRADE_CATEGORY _recommendedEngineUpgrade;

	// Token: 0x04000CC4 RID: 3268
	private global::EB.Action _onLossRestartCancel;

	// Token: 0x04000CC5 RID: 3269
	private int _racesPlayedAtLastSuggestion;

	// Token: 0x0200020E RID: 526
	private enum PromptType
	{
		// Token: 0x04000CC8 RID: 3272
		Null,
		// Token: 0x04000CC9 RID: 3273
		HavingTrouble,
		// Token: 0x04000CCA RID: 3274
		YouCanAfford
	}
}
