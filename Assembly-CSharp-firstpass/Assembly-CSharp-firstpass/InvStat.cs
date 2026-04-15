using System;

// Token: 0x02000224 RID: 548
[Serializable]
public class InvStat
{
	// Token: 0x06000E62 RID: 3682 RVA: 0x0000DFA0 File Offset: 0x0000C1A0
	public static string GetName(InvStat.Identifier i)
	{
		return i.ToString();
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x00042260 File Offset: 0x00040460
	public static string GetDescription(InvStat.Identifier i)
	{
		switch (i)
		{
		case InvStat.Identifier.Strength:
			return "Strength increases melee damage";
		case InvStat.Identifier.Constitution:
			return "Constitution increases health";
		case InvStat.Identifier.Agility:
			return "Agility increases armor";
		case InvStat.Identifier.Intelligence:
			return "Intelligence increases mana";
		case InvStat.Identifier.Damage:
			return "Damage adds to the amount of damage done in combat";
		case InvStat.Identifier.Crit:
			return "Crit increases the chance of landing a critical strike";
		case InvStat.Identifier.Armor:
			return "Armor protects from damage";
		case InvStat.Identifier.Health:
			return "Health prolongs life";
		case InvStat.Identifier.Mana:
			return "Mana increases the number of spells that can be cast";
		default:
			return null;
		}
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x000422D8 File Offset: 0x000404D8
	public static int CompareArmor(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Armor)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Damage)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x000423AC File Offset: 0x000405AC
	public static int CompareWeapon(InvStat a, InvStat b)
	{
		int num = (int)a.id;
		int num2 = (int)b.id;
		if (a.id == InvStat.Identifier.Damage)
		{
			num -= 10000;
		}
		else if (a.id == InvStat.Identifier.Armor)
		{
			num -= 5000;
		}
		if (b.id == InvStat.Identifier.Damage)
		{
			num2 -= 10000;
		}
		else if (b.id == InvStat.Identifier.Armor)
		{
			num2 -= 5000;
		}
		if (a.amount < 0)
		{
			num += 1000;
		}
		if (b.amount < 0)
		{
			num2 += 1000;
		}
		if (a.modifier == InvStat.Modifier.Percent)
		{
			num += 100;
		}
		if (b.modifier == InvStat.Modifier.Percent)
		{
			num2 += 100;
		}
		if (num < num2)
		{
			return -1;
		}
		if (num > num2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x04000997 RID: 2455
	public InvStat.Identifier id;

	// Token: 0x04000998 RID: 2456
	public InvStat.Modifier modifier;

	// Token: 0x04000999 RID: 2457
	public int amount;

	// Token: 0x02000225 RID: 549
	public enum Identifier
	{
		// Token: 0x0400099B RID: 2459
		Strength,
		// Token: 0x0400099C RID: 2460
		Constitution,
		// Token: 0x0400099D RID: 2461
		Agility,
		// Token: 0x0400099E RID: 2462
		Intelligence,
		// Token: 0x0400099F RID: 2463
		Damage,
		// Token: 0x040009A0 RID: 2464
		Crit,
		// Token: 0x040009A1 RID: 2465
		Armor,
		// Token: 0x040009A2 RID: 2466
		Health,
		// Token: 0x040009A3 RID: 2467
		Mana,
		// Token: 0x040009A4 RID: 2468
		Other
	}

	// Token: 0x02000226 RID: 550
	public enum Modifier
	{
		// Token: 0x040009A6 RID: 2470
		Added,
		// Token: 0x040009A7 RID: 2471
		Percent
	}
}
