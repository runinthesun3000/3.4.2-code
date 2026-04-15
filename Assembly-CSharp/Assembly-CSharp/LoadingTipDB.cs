using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001A1 RID: 417
public class LoadingTipDB
{
	// Token: 0x0600096C RID: 2412 RVA: 0x00008A9A File Offset: 0x00006C9A
	public static void Initialize()
	{
		if (LoadingTipDB._initialized)
		{
			return;
		}
		LoadingTipDB._tipIdList.Clear();
		LoadingTipDB.LoadTips();
		LoadingTipDB._initialized = true;
	}

	// Token: 0x0600096D RID: 2413 RVA: 0x000473BC File Offset: 0x000455BC
	private static void LoadTips()
	{
		for (int i = 0; i < LoadingTipDB.MAX_TIPS; i++)
		{
			string text = LoadingTipDB.GENERIC_TIP_PREFIX + string.Format("{0:00}", i);
			if (Localizer.HasString(text))
			{
				LoadingTipDB._tipIdList.Add(text);
			}
		}
	}

	// Token: 0x0600096E RID: 2414 RVA: 0x00008ABC File Offset: 0x00006CBC
	public static string GetRandomTipStringID()
	{
		return LoadingTipDB._tipIdList[global::UnityEngine.Random.Range(0, LoadingTipDB._tipIdList.Count)];
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x00008AD8 File Offset: 0x00006CD8
	public static string GetRandomLocalizedTip()
	{
		return (LoadingTipDB._tipIdList.Count <= 0) ? string.Empty : Localizer.GetString(LoadingTipDB._tipIdList[global::UnityEngine.Random.Range(0, LoadingTipDB._tipIdList.Count)]);
	}

	// Token: 0x04000A31 RID: 2609
	private static readonly string GENERIC_TIP_PREFIX = "ID_UI_TIP_";

	// Token: 0x04000A32 RID: 2610
	private static readonly int MAX_TIPS = 25;

	// Token: 0x04000A33 RID: 2611
	private static List<string> _tipIdList = new List<string>();

	// Token: 0x04000A34 RID: 2612
	private static bool _initialized;
}
