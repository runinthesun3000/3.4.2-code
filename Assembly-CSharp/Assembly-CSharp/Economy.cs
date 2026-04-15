using System;
using UnityEngine;

// Token: 0x020001AD RID: 429
public class Economy : MonoBehaviour
{
	// Token: 0x060009D5 RID: 2517 RVA: 0x00008F93 File Offset: 0x00007193
	public static int GetStartBonusCashPerfect()
	{
		return (int)((float)Tuning.Instance.StartBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x00008FBC File Offset: 0x000071BC
	public static int GetStartBonusCashGreat()
	{
		return (int)((float)Tuning.Instance.StartBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x00008FE5 File Offset: 0x000071E5
	public static int GetShiftBonusCashPerfect()
	{
		return (int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x0000900E File Offset: 0x0000720E
	public static int GetShiftBonusCashGreat()
	{
		return (int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]);
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x00009037 File Offset: 0x00007237
	public static int GetDriftBonusCashPerfect()
	{
		return Tuning.Instance.DriftBonusPerfect;
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x00009043 File Offset: 0x00007243
	public static int GetDriftBonusCashGreat()
	{
		return Tuning.Instance.DriftBonusGreat;
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x0000904F File Offset: 0x0000724F
	public static float GetXPForSoftCurrencySpentMultiplier()
	{
		return Tuning.Instance.XpForSoftCurrencyMultiplier;
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x0000905B File Offset: 0x0000725B
	public static float GetXPForHardCurrencySpentMultiplier()
	{
		return Tuning.Instance.XpForHardCurrencyMultiplier;
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x000490C4 File Offset: 0x000472C4
	public static int ConvertHardToSoft(int hardAmount)
	{
		float num = Mathf.Pow((float)hardAmount, 2f);
		num /= Tuning.Instance.SoftToHardCurrencyConversion;
		return Mathf.RoundToInt(num);
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x000490F4 File Offset: 0x000472F4
	public static int ConvertSoftToHard(int softAmount)
	{
		float num = (float)softAmount * Tuning.Instance.SoftToHardCurrencyConversion;
		num = Mathf.Sqrt(num);
		return Mathf.RoundToInt(num);
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x0004911C File Offset: 0x0004731C
	public static int CalculateXPForSoftSpent(int value, bool applyMemberDiscount = true)
	{
		if (value > 0)
		{
			float num = (float)value * Economy.GetXPForSoftCurrencySpentMultiplier();
			if (applyMemberDiscount && PremiumAccountManager.Instance.IsMember())
			{
				float num2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				num *= num2;
			}
			return Mathf.RoundToInt(num);
		}
		return 0;
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x0004916C File Offset: 0x0004736C
	public static int CalculateXPForHardSpent(int value, bool applyMemberDiscount = true)
	{
		if (value > 0)
		{
			int num = Economy.ConvertHardToSoft(value);
			float num2 = (float)num * Economy.GetXPForHardCurrencySpentMultiplier();
			if (applyMemberDiscount && PremiumAccountManager.Instance.IsMember())
			{
				float num3 = 1f + Tuning.Instance.PremiumAccountXpBonus;
				num2 *= num3;
			}
			return Mathf.RoundToInt(num2);
		}
		return 0;
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x000491C4 File Offset: 0x000473C4
	public static int CalculateXPForVisualUpgradeHardSpent(CarClass.CAR_CLASS carClass, CarDB.VisualUpgradeMetaData vumd, bool applyMemberDiscount = true)
	{
		if (vumd != null)
		{
			float num = Tuning.Instance.SoftCurrencyCarClassMultiplier[(int)carClass];
			float num2 = Tuning.Instance.HardCurrencyCarClassMultiplier[(int)carClass];
			int num3 = Economy.CalculateXPForSoftSpent(Mathf.RoundToInt(vumd.visualUpgradeSoftCurrency * num), applyMemberDiscount);
			int num4 = Economy.CalculateXPForHardSpent(Mathf.RoundToInt(vumd.visualUpgradeHardCurrency * num2), applyMemberDiscount);
			return Mathf.Max(num3, num4);
		}
		return 0;
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x00049224 File Offset: 0x00047424
	public static int CalculateXPForEngineUpgradeHardSpent(CarEngineUpgrade.UpgradeAttributes upgradeData, int upgradeIndex, bool applyMemberDiscount = true)
	{
		if (upgradeData != null)
		{
			int num = Economy.CalculateXPForSoftSpent(upgradeData.GetSoftCurrency(Profile.Instance.Recipe.CarClass, upgradeIndex, 0f), applyMemberDiscount);
			int num2 = Economy.CalculateXPForHardSpent(upgradeData.GetHardCurrency(Profile.Instance.Recipe.CarClass, upgradeIndex, 0f), applyMemberDiscount);
			return Mathf.Max(num, num2);
		}
		return 0;
	}

	// Token: 0x04000A78 RID: 2680
	private static int _baseStartBonusCash_Perfect = 25;

	// Token: 0x04000A79 RID: 2681
	private static int _baseStartBonusCash_Great = 10;

	// Token: 0x04000A7A RID: 2682
	private static int _baseShiftBonusCash_Perfect = 10;

	// Token: 0x04000A7B RID: 2683
	private static int _baseShiftBonusCash_Great = 5;

	// Token: 0x04000A7C RID: 2684
	private static int _baseDriftBonusCash_Perfect = 10;

	// Token: 0x04000A7D RID: 2685
	private static int _baseDriftBonusCash_Great = 5;

	// Token: 0x04000A7E RID: 2686
	private static float _xpForSoftCurrencySpentMultiplier = 0.02f;

	// Token: 0x04000A7F RID: 2687
	private static float _xpForHardCurrencySpentMultiplier = 0.02f;

	// Token: 0x04000A80 RID: 2688
	private static float _softToHardConversionMultiplier = 0.02f;
}
