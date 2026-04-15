using System;
using UnityEngine;

// Token: 0x020002E6 RID: 742
public static class OnlineRaceUIHelper
{
	// Token: 0x06001321 RID: 4897 RVA: 0x0000DEDC File Offset: 0x0000C0DC
	public static int GetCurrentDisplayBonus()
	{
		return OnlineRaceUIHelper.GetDisplayBonusForStreak(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak());
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x0007D34C File Offset: 0x0007B54C
	public static int GetPreviousDisplayBonus()
	{
		int num = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() - 1;
		if (num < 0)
		{
			num = 0;
		}
		return OnlineRaceUIHelper.GetDisplayBonusForStreak(num);
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x0007D378 File Offset: 0x0007B578
	public static int GetDisplayBonusForStreak(int streak)
	{
		float multiplierForStreak = OnlineRaceManager.Instance.GetMultiplierForStreak(streak);
		return Mathf.RoundToInt(multiplierForStreak * 100f);
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x0007D3A0 File Offset: 0x0007B5A0
	public static float GetCurrentMultiplier()
	{
		float multiplier = OnlineRaceManager.Instance.Multiplier;
		return 1f + multiplier;
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x0007D3C4 File Offset: 0x0007B5C4
	public static float GetMultiplierForStreak(int streak)
	{
		float multiplierForStreak = OnlineRaceManager.Instance.GetMultiplierForStreak(streak);
		return 1f + multiplierForStreak;
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x0000DEED File Offset: 0x0000C0ED
	public static int GetDisplayBonusPerStreakIncrease()
	{
		return Mathf.RoundToInt(Tuning.Instance.OnlineRaceMultiplierIncPerWin * 100f);
	}
}
