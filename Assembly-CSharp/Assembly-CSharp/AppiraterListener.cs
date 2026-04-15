using System;
using EB.Sparx;

// Token: 0x02000245 RID: 581
public class AppiraterListener : EB.Sparx.AppiraterListener
{
	// Token: 0x06000E5A RID: 3674 RVA: 0x0000B4D8 File Offset: 0x000096D8
	public void OnDisplay()
	{
		Telemetry.Event("rate_display", 1, null);
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x0000B4E6 File Offset: 0x000096E6
	public void OnRated()
	{
		Telemetry.Event("rate_rated", 1, null);
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x0000B4F4 File Offset: 0x000096F4
	public void OnDeclined()
	{
		Telemetry.Event("rate_declined", 1, null);
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x0000B502 File Offset: 0x00009702
	public void OnRemind()
	{
		Telemetry.Event("rate_remind", 1, null);
	}
}
