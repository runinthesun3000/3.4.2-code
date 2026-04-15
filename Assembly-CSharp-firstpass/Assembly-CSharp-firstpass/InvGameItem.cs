using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000222 RID: 546
[Serializable]
public class InvGameItem
{
	// Token: 0x06000E59 RID: 3673 RVA: 0x0000DEFF File Offset: 0x0000C0FF
	public InvGameItem(int id)
	{
		this.mBaseItemID = id;
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0000DF1C File Offset: 0x0000C11C
	public InvGameItem(int id, InvBaseItem bi)
	{
		this.mBaseItemID = id;
		this.mBaseItem = bi;
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0000DF40 File Offset: 0x0000C140
	public int baseItemID
	{
		get
		{
			return this.mBaseItemID;
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0000DF48 File Offset: 0x0000C148
	public InvBaseItem baseItem
	{
		get
		{
			if (this.mBaseItem == null)
			{
				this.mBaseItem = InvDatabase.FindByID(this.baseItemID);
			}
			return this.mBaseItem;
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0000DF6C File Offset: 0x0000C16C
	public string name
	{
		get
		{
			if (this.baseItem == null)
			{
				return null;
			}
			return this.quality.ToString() + " " + this.baseItem.name;
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00041EF8 File Offset: 0x000400F8
	public float statMultiplier
	{
		get
		{
			float num = 0f;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				num = 0f;
				break;
			case InvGameItem.Quality.Cursed:
				num = -1f;
				break;
			case InvGameItem.Quality.Damaged:
				num = 0.25f;
				break;
			case InvGameItem.Quality.Worn:
				num = 0.9f;
				break;
			case InvGameItem.Quality.Sturdy:
				num = 1f;
				break;
			case InvGameItem.Quality.Polished:
				num = 1.1f;
				break;
			case InvGameItem.Quality.Improved:
				num = 1.25f;
				break;
			case InvGameItem.Quality.Crafted:
				num = 1.5f;
				break;
			case InvGameItem.Quality.Superior:
				num = 1.75f;
				break;
			case InvGameItem.Quality.Enchanted:
				num = 2f;
				break;
			case InvGameItem.Quality.Epic:
				num = 2.5f;
				break;
			case InvGameItem.Quality.Legendary:
				num = 3f;
				break;
			}
			float num2 = (float)this.itemLevel / 50f;
			return num * Mathf.Lerp(num2, num2 * num2, 0.5f);
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00041FF4 File Offset: 0x000401F4
	public Color color
	{
		get
		{
			Color color = Color.white;
			switch (this.quality)
			{
			case InvGameItem.Quality.Broken:
				color = new Color(0.4f, 0.2f, 0.2f);
				break;
			case InvGameItem.Quality.Cursed:
				color = Color.red;
				break;
			case InvGameItem.Quality.Damaged:
				color = new Color(0.4f, 0.4f, 0.4f);
				break;
			case InvGameItem.Quality.Worn:
				color = new Color(0.7f, 0.7f, 0.7f);
				break;
			case InvGameItem.Quality.Sturdy:
				color = new Color(1f, 1f, 1f);
				break;
			case InvGameItem.Quality.Polished:
				color = NGUIMath.HexToColor(3774856959U);
				break;
			case InvGameItem.Quality.Improved:
				color = NGUIMath.HexToColor(2480359935U);
				break;
			case InvGameItem.Quality.Crafted:
				color = NGUIMath.HexToColor(1325334783U);
				break;
			case InvGameItem.Quality.Superior:
				color = NGUIMath.HexToColor(12255231U);
				break;
			case InvGameItem.Quality.Enchanted:
				color = NGUIMath.HexToColor(1937178111U);
				break;
			case InvGameItem.Quality.Epic:
				color = NGUIMath.HexToColor(2516647935U);
				break;
			case InvGameItem.Quality.Legendary:
				color = NGUIMath.HexToColor(4287627519U);
				break;
			}
			return color;
		}
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x00042134 File Offset: 0x00040334
	public List<InvStat> CalculateStats()
	{
		List<InvStat> list = new List<InvStat>();
		if (this.baseItem != null)
		{
			float statMultiplier = this.statMultiplier;
			List<InvStat> stats = this.baseItem.stats;
			int i = 0;
			int count = stats.Count;
			while (i < count)
			{
				InvStat invStat = stats[i];
				int num = Mathf.RoundToInt(statMultiplier * (float)invStat.amount);
				if (num != 0)
				{
					bool flag = false;
					int j = 0;
					int count2 = list.Count;
					while (j < count2)
					{
						InvStat invStat2 = list[j];
						if (invStat2.id == invStat.id && invStat2.modifier == invStat.modifier)
						{
							invStat2.amount += num;
							flag = true;
							break;
						}
						j++;
					}
					if (!flag)
					{
						list.Add(new InvStat
						{
							id = invStat.id,
							amount = num,
							modifier = invStat.modifier
						});
					}
				}
				i++;
			}
			list.Sort(new Comparison<InvStat>(InvStat.CompareArmor));
		}
		return list;
	}

	// Token: 0x04000985 RID: 2437
	[SerializeField]
	private int mBaseItemID;

	// Token: 0x04000986 RID: 2438
	public InvGameItem.Quality quality = InvGameItem.Quality.Sturdy;

	// Token: 0x04000987 RID: 2439
	public int itemLevel = 1;

	// Token: 0x04000988 RID: 2440
	private InvBaseItem mBaseItem;

	// Token: 0x02000223 RID: 547
	public enum Quality
	{
		// Token: 0x0400098A RID: 2442
		Broken,
		// Token: 0x0400098B RID: 2443
		Cursed,
		// Token: 0x0400098C RID: 2444
		Damaged,
		// Token: 0x0400098D RID: 2445
		Worn,
		// Token: 0x0400098E RID: 2446
		Sturdy,
		// Token: 0x0400098F RID: 2447
		Polished,
		// Token: 0x04000990 RID: 2448
		Improved,
		// Token: 0x04000991 RID: 2449
		Crafted,
		// Token: 0x04000992 RID: 2450
		Superior,
		// Token: 0x04000993 RID: 2451
		Enchanted,
		// Token: 0x04000994 RID: 2452
		Epic,
		// Token: 0x04000995 RID: 2453
		Legendary,
		// Token: 0x04000996 RID: 2454
		_LastDoNotUse
	}
}
