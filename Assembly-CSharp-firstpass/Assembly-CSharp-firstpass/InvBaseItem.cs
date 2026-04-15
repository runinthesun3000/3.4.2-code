using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021E RID: 542
[Serializable]
public class InvBaseItem
{
	// Token: 0x04000969 RID: 2409
	public int id16;

	// Token: 0x0400096A RID: 2410
	public string name;

	// Token: 0x0400096B RID: 2411
	public string description;

	// Token: 0x0400096C RID: 2412
	public InvBaseItem.Slot slot;

	// Token: 0x0400096D RID: 2413
	public int minItemLevel = 1;

	// Token: 0x0400096E RID: 2414
	public int maxItemLevel = 50;

	// Token: 0x0400096F RID: 2415
	public List<InvStat> stats = new List<InvStat>();

	// Token: 0x04000970 RID: 2416
	public GameObject attachment;

	// Token: 0x04000971 RID: 2417
	public Color color = Color.white;

	// Token: 0x04000972 RID: 2418
	public UIAtlas iconAtlas;

	// Token: 0x04000973 RID: 2419
	public string iconName = string.Empty;

	// Token: 0x0200021F RID: 543
	public enum Slot
	{
		// Token: 0x04000975 RID: 2421
		None,
		// Token: 0x04000976 RID: 2422
		Weapon,
		// Token: 0x04000977 RID: 2423
		Shield,
		// Token: 0x04000978 RID: 2424
		Body,
		// Token: 0x04000979 RID: 2425
		Shoulders,
		// Token: 0x0400097A RID: 2426
		Bracers,
		// Token: 0x0400097B RID: 2427
		Boots,
		// Token: 0x0400097C RID: 2428
		Trinket,
		// Token: 0x0400097D RID: 2429
		_LastDoNotUse
	}
}
