using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002F9 RID: 761
public class OutOfFuelUI : PopupScript
{
	// Token: 0x060013B4 RID: 5044 RVA: 0x0000E262 File Offset: 0x0000C462
	public void Init(OutOfFuelUI.FuelType type)
	{
		this._fuelType = type;
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			this.OnInitEnergy();
		}
		else
		{
			this.OnInitOnlineFuel();
		}
		this.RefreshButtons();
		this.RefreshTimer();
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x000811A4 File Offset: 0x0007F3A4
	private void OnInitEnergy()
	{
		this.SetParameters("ID_UI_OUT_OF_FUEL_TITLE", "ID_UI_OUT_OF_FUEL_SUB", "ID_UI_OUT_OF_FUEL_DESC", PopupScript.POPUP_TYPE.OK, "ui_portraits/story_actorpopup_small_Tej");
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		hashtable["next_energy"] = Profile.Instance.TimeToNextEnergy;
		hashtable["source"] = OutOfFuelUI.Source;
		Telemetry.Event("customer/energy_empty", 1, hashtable);
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x0008124C File Offset: 0x0007F44C
	private void OnInitOnlineFuel()
	{
		this.SetParameters("ID_UI_OUT_OF_ONLINE_FUEL_TITLE", "ID_UI_OUT_OF_ONLINE_FUEL_SUB", "ID_UI_OUT_OF_ONLINE_FUEL_DESC", PopupScript.POPUP_TYPE.OK, "ui_portraits/story_actorpopup_small_Tej");
		UIUtils.SetLabelContents(base.gameObject, "LabelNext", "ID_UI_OUT_OF_ONLINE_FUEL_NEXT");
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
		hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
		hashtable["source"] = OutOfFuelUI.Source;
		Telemetry.Event("customer/onlinefuel_empty", 1, hashtable);
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x00081308 File Offset: 0x0007F508
	private void ResizeTextToFit(GameObject container, string labelName)
	{
		UILabel component = Util.GetObjectExactMatch(container, labelName).GetComponent<UILabel>();
		if (this.defaultLabelSize == Vector3.zero)
		{
			this.defaultLabelSize = component.transform.localScale;
		}
		UIUtils.AssignTextAndResize(component, component.text, this.defaultLabelSize);
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x0008135C File Offset: 0x0007F55C
	private void GetFuelCost(out int actualCost, out int baseCost)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			actualCost = ((Tuning.Instance.FuelCostSale <= 0) ? Tuning.Instance.FuelCost : Tuning.Instance.FuelCostSale);
			baseCost = Tuning.Instance.FuelCost;
		}
		else
		{
			actualCost = ((Tuning.Instance.OnlineFuelCostSale <= 0) ? Tuning.Instance.OnlineFuelCost : Tuning.Instance.OnlineFuelCostSale);
			baseCost = Tuning.Instance.OnlineFuelCost;
		}
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x000813E8 File Offset: 0x0007F5E8
	private void GetUpgradeCost(out int actualCost, out int baseCost)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			actualCost = ((Tuning.Instance.FuelUpgradeCostSale <= 0) ? Tuning.Instance.FuelUpgradeCost : Tuning.Instance.FuelUpgradeCostSale);
			baseCost = Tuning.Instance.FuelUpgradeCost;
		}
		else
		{
			actualCost = ((Tuning.Instance.OnlineFuelUpgradeCostSale <= 0) ? Tuning.Instance.OnlineFuelUpgradeCost : Tuning.Instance.OnlineFuelUpgradeCostSale);
			baseCost = Tuning.Instance.OnlineFuelUpgradeCost;
		}
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x00081474 File Offset: 0x0007F674
	private void RefreshButtons()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonRequest");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonPay");
		this.ResizeTextToFit(objectExactMatch, "Label");
		if (objectExactMatch2 != null)
		{
			int num = 0;
			int num2 = 0;
			this.GetFuelCost(out num, out num2);
			UIUtils.SetLabelContents(objectExactMatch2, "LabelCost", num.ToString());
			this._fillXPLbl.text = "ID_UI_HUD_BONUS";
			UILabel fillXPLbl = this._fillXPLbl;
			fillXPLbl.text = fillXPLbl.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(num2, false));
			this.ResizeTextToFit(objectExactMatch2, "Label");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch2, "SaleBannerPay");
			if (objectExactMatch3 != null)
			{
				bool flag = num != num2;
				NGUITools.SetActive(objectExactMatch3, flag);
				if (flag)
				{
					UIUtils.SetLabelContents(objectExactMatch2, "LabelPayCostSale", num2);
					GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch2, "ScratchPanelPay");
					if (objectExactMatch4 != null)
					{
						int length = num2.ToString().Length;
						float num3 = 1.2f * (float)length / 3f;
						objectExactMatch4.transform.localScale = new Vector3(num3, 1f, 1f);
					}
				}
			}
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "ButtonUpgrade");
		if (objectExactMatch5 != null)
		{
			GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "HelpUpgrade");
			bool flag2 = ((this._fuelType != OutOfFuelUI.FuelType.Energy) ? Profile.Instance.IsOnlineFuelUpgraded : Profile.Instance.IsEnergyUpgraded);
			if (flag2)
			{
				NGUITools.SetActive(objectExactMatch5, false);
				if (objectExactMatch6 != null)
				{
					NGUITools.SetActive(objectExactMatch6, false);
				}
				if (objectExactMatch != null)
				{
					objectExactMatch.transform.localPosition = objectExactMatch5.transform.localPosition;
				}
			}
			else
			{
				int num4 = 0;
				int num5 = 0;
				this.GetUpgradeCost(out num4, out num5);
				UIUtils.SetLabelContents(objectExactMatch5, "LabelCost", num4.ToString());
				this._upgradeXPLbl.text = "ID_UI_HUD_BONUS";
				UILabel upgradeXPLbl = this._upgradeXPLbl;
				upgradeXPLbl.text = upgradeXPLbl.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(num5, false));
				if (objectExactMatch6 != null)
				{
					NGUITools.SetActive(objectExactMatch6, true);
					UIUtils.SetLabelContents(objectExactMatch6, (this._fuelType != OutOfFuelUI.FuelType.Energy) ? Localizer.Format("ID_UI_OUT_OF_ONLINE_FUEL_UPGRADE_HELP", new object[] { Tuning.Instance.OnlineFuelUpgrade }) : Localizer.Format("ID_UI_OUT_OF_FUEL_UPGRADE_HELP", new object[] { Tuning.Instance.OnlineFuelUpgrade }));
				}
				GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch5, "SaleBannerUpgrade");
				if (objectExactMatch7 != null)
				{
					bool flag3 = num4 != num5;
					NGUITools.SetActive(objectExactMatch7, flag3);
					if (flag3)
					{
						UIUtils.SetLabelContents(objectExactMatch5, "LabelUpgradeCostSale", num5);
						GameObject objectExactMatch8 = Util.GetObjectExactMatch(objectExactMatch5, "ScratchPanelUpgrade");
						if (objectExactMatch8 != null)
						{
							int length2 = num5.ToString().Length;
							float num6 = 1.2f * (float)length2 / 3f;
							objectExactMatch8.transform.localScale = new Vector3(num6, 1f, 1f);
						}
					}
				}
			}
			this.ResizeTextToFit(objectExactMatch5, "Label");
		}
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x000817E8 File Offset: 0x0007F9E8
	private void RefreshTimer()
	{
		string text = ((this._fuelType != OutOfFuelUI.FuelType.Energy) ? Localizer.Format("ID_UI_OUT_OF_ONLINE_FUEL_TIME", new object[] { Localizer.FormatTime(Profile.Instance.TimeToNextOnlineFuel, true) }) : Localizer.Format("ID_UI_OUT_OF_FUEL_TIME", new object[] { Localizer.FormatTime(Profile.Instance.TimeToNextEnergy, true) }));
		UIUtils.SetLabelContents(base.gameObject, "LabelTime", text);
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x0000E293 File Offset: 0x0000C493
	protected override void OnUpdate()
	{
		this.RefreshTimer();
		base.OnUpdate();
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x0000E2A1 File Offset: 0x0000C4A1
	private void Pay(GameObject caller)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			this.BuyEnergy();
		}
		else
		{
			this.BuyOnlineFuel();
		}
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x00081860 File Offset: 0x0007FA60
	private void BuyEnergy()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		int actualCost;
		int num;
		this.GetFuelCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "fuel", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.RefillEnergy();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_energy"] = Profile.Instance.TimeToNextEnergy;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/energy_refill", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x000818D0 File Offset: 0x0007FAD0
	private void BuyOnlineFuel()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		int actualCost;
		int num;
		this.GetFuelCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "onlinefuel", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextEnergy;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/onlinefuel_refill", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x0000D394 File Offset: 0x0000B594
	private void ComingSoon(GameObject calller)
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x0000E2BF File Offset: 0x0000C4BF
	private void Upgrade(GameObject caller)
	{
		if (this._fuelType == OutOfFuelUI.FuelType.Energy)
		{
			this.UpgradeEnergy();
		}
		else
		{
			this.UpgradeOnlineFuel();
		}
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x00081940 File Offset: 0x0007FB40
	private void UpgradeEnergy()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		int actualCost;
		int num;
		this.GetUpgradeCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "fuelUpgrade", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.UpgradeEnergyCap();
				Profile.Instance.RefillEnergy();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_energy"] = Profile.Instance.TimeToNextEnergy;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/energy_upgrade", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x000819B0 File Offset: 0x0007FBB0
	private void UpgradeOnlineFuel()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		int actualCost;
		int num;
		this.GetUpgradeCost(out actualCost, out num);
		int xpAward = Economy.CalculateXPForHardSpent(num, true);
		WalletListener.Instance.Debit(actualCost, "onlinefuelUpgrade", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				Profile.Instance.UpgradeOnlineFuelCap();
				Profile.Instance.RefillOnlineFuel();
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["elite_status"] = Profile.Instance.Recipe.GetEliteStatusString();
				hashtable["next_onlinefuel"] = Profile.Instance.TimeToNextOnlineFuel;
				hashtable["hard"] = actualCost;
				hashtable["xp"] = xpAward;
				hashtable["source"] = OutOfFuelUI.Source;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("customer/onlinefuel_upgrade", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x04001518 RID: 5400
	public static string Source = string.Empty;

	// Token: 0x04001519 RID: 5401
	public UILabel _upgradeXPLbl;

	// Token: 0x0400151A RID: 5402
	public UILabel _fillXPLbl;

	// Token: 0x0400151B RID: 5403
	private Vector3 defaultLabelSize = Vector3.zero;

	// Token: 0x0400151C RID: 5404
	private OutOfFuelUI.FuelType _fuelType;

	// Token: 0x020002FA RID: 762
	public enum FuelType
	{
		// Token: 0x0400151E RID: 5406
		Energy,
		// Token: 0x0400151F RID: 5407
		OnlineFuel
	}
}
