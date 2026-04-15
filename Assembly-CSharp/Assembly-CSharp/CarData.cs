using System;
using UnityEngine;

// Token: 0x02000054 RID: 84
public class CarData : MonoBehaviour
{
	// Token: 0x04000254 RID: 596
	public int SoftCost;

	// Token: 0x04000255 RID: 597
	public int SoftCostSale;

	// Token: 0x04000256 RID: 598
	public int HardCost;

	// Token: 0x04000257 RID: 599
	public int HardCostSale;

	// Token: 0x04000258 RID: 600
	public string FriendlyName;

	// Token: 0x04000259 RID: 601
	public CarData.EngineSoundType EngineType;

	// Token: 0x0400025A RID: 602
	public string logoSpriteName;

	// Token: 0x0400025B RID: 603
	public bool IsDefault;

	// Token: 0x0400025C RID: 604
	public bool IsUnlockedByDefault;

	// Token: 0x0400025D RID: 605
	public bool IsHidden;

	// Token: 0x0400025E RID: 606
	public bool ShowHeroFlag;

	// Token: 0x0400025F RID: 607
	public string UnlockPrereq;

	// Token: 0x04000260 RID: 608
	public int SortPriority;

	// Token: 0x04000261 RID: 609
	public CarDB.VISUAL_UPGRADE_CATEGORY[] NonCustomizableVUpgrades;

	// Token: 0x04000262 RID: 610
	public string NonCustomizableVUpgradeHashes = string.Empty;

	// Token: 0x04000263 RID: 611
	public bool IsPrestige;

	// Token: 0x04000264 RID: 612
	public string[] PrestigeUpgradeCarNames = new string[Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length];

	// Token: 0x02000055 RID: 85
	public enum EngineSoundType
	{
		// Token: 0x04000266 RID: 614
		Import,
		// Token: 0x04000267 RID: 615
		Muscle
	}
}
