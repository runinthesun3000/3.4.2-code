using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001B3 RID: 435
public class NameDB
{
	// Token: 0x06000A16 RID: 2582 RVA: 0x000091C2 File Offset: 0x000073C2
	public static void Initialize()
	{
		if (NameDB._initialized)
		{
			return;
		}
		NameDB._nameIdList.Clear();
		NameDB.LoadNames();
		NameDB._initialized = true;
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x00049FCC File Offset: 0x000481CC
	private static void LoadNames()
	{
		for (int i = 0; i < NameDB.MAX_TOTAL_NAMES; i++)
		{
			string text = NameDB.GENERIC_NAME_PREFIX + string.Format("{0:000}", i);
			if (Localizer.HasString(text))
			{
				NameDB._nameIdList.Add(text);
			}
		}
	}

	// Token: 0x06000A18 RID: 2584 RVA: 0x000091E4 File Offset: 0x000073E4
	public static string GetRandomNameStringID()
	{
		return NameDB._nameIdList[global::UnityEngine.Random.Range(0, NameDB._nameIdList.Count)];
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x00009200 File Offset: 0x00007400
	public static string GetRandomLocalizedName()
	{
		return Localizer.GetString(NameDB._nameIdList[global::UnityEngine.Random.Range(0, NameDB._nameIdList.Count)]);
	}

	// Token: 0x04000A98 RID: 2712
	private static readonly string GENERIC_NAME_PREFIX = "ID_UI_NAME_GENERIC_";

	// Token: 0x04000A99 RID: 2713
	private static readonly int MAX_TOTAL_NAMES = 1000;

	// Token: 0x04000A9A RID: 2714
	private static List<string> _nameIdList = new List<string>();

	// Token: 0x04000A9B RID: 2715
	private static bool _initialized;
}
