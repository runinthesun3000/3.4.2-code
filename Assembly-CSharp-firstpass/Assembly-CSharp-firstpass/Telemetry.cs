using System;
using System.Collections;
using EB.Sparx;

// Token: 0x020001D9 RID: 473
public static class Telemetry
{
	// Token: 0x17000172 RID: 370
	// (set) Token: 0x06000C0E RID: 3086 RVA: 0x0000C6F8 File Offset: 0x0000A8F8
	public static int UserLevel
	{
		set
		{
			TelemetryManager.UserLevel = value;
		}
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x0003B818 File Offset: 0x00039A18
	public static void Event(string name, int value = 1, object eventData = null)
	{
		if (eventData != null)
		{
			Hashtable hashtable = eventData as Hashtable;
			if (hashtable != null)
			{
				string memberType = Telemetry.GetMemberType();
				if (!string.IsNullOrEmpty(memberType))
				{
					hashtable["memberType"] = memberType;
				}
			}
		}
		TelemetryManager.Event(name, value, eventData);
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x0000C700 File Offset: 0x0000A900
	public static void Flush()
	{
		if (Hub.Instance != null)
		{
			Hub.Instance.TelemetryManager.Flush();
		}
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x0003B860 File Offset: 0x00039A60
	private static string GetMemberType()
	{
		string text = null;
		if (TelemetryManager.getPremiumAccountType != null)
		{
			text = TelemetryManager.getPremiumAccountType();
		}
		return text;
	}
}
