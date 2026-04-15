using System;

namespace EB.Sparx
{
	// Token: 0x02000185 RID: 389
	public class AppiraterConfig
	{
		// Token: 0x04000695 RID: 1685
		public string AppId = string.Empty;

		// Token: 0x04000696 RID: 1686
		public double DaysUntilPrompt = 1.0;

		// Token: 0x04000697 RID: 1687
		public int UsesUntilPrompt = 10;

		// Token: 0x04000698 RID: 1688
		public int SignificantEventsUntilPrompt = 3;

		// Token: 0x04000699 RID: 1689
		public double TimeBeforeReminding = 86400.0;

		// Token: 0x0400069A RID: 1690
		public bool CanPromptOnLaunched;

		// Token: 0x0400069B RID: 1691
		public bool CanPromptOnUse;

		// Token: 0x0400069C RID: 1692
		public bool CanPromptOnEvent;

		// Token: 0x0400069D RID: 1693
		public string Title = string.Empty;

		// Token: 0x0400069E RID: 1694
		public string Message = string.Empty;

		// Token: 0x0400069F RID: 1695
		public string RateButton = string.Empty;

		// Token: 0x040006A0 RID: 1696
		public string CancelButton = string.Empty;

		// Token: 0x040006A1 RID: 1697
		public string RemindButton = string.Empty;

		// Token: 0x040006A2 RID: 1698
		public AppiraterListener Listener;
	}
}
