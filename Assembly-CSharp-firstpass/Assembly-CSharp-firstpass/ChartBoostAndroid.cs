using System;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class ChartBoostAndroid
{
	// Token: 0x06000274 RID: 628 RVA: 0x0001BBE8 File Offset: 0x00019DE8
	static ChartBoostAndroid()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.chartboost.ChartBoostPlugin"))
		{
			ChartBoostAndroid._plugin = androidJavaClass.CallStatic<AndroidJavaObject>("instance", new object[0]);
		}
	}

	// Token: 0x06000275 RID: 629 RVA: 0x00006B2D File Offset: 0x00004D2D
	public static void onStart()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onStart", new object[0]);
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00006B51 File Offset: 0x00004D51
	public static void onDestroy()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onDestroy", new object[0]);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00006B75 File Offset: 0x00004D75
	public static void onStop()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onStop", new object[0]);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00006B99 File Offset: 0x00004D99
	public static void onBackPressed()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onBackPressed", new object[0]);
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00006BBD File Offset: 0x00004DBD
	public static void init(string appId, string appSignature)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("init", new object[] { appId, appSignature });
	}

	// Token: 0x0600027A RID: 634 RVA: 0x00006BE9 File Offset: 0x00004DE9
	public static void cacheInterstitial(string location)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		if (location == null)
		{
			location = string.Empty;
		}
		ChartBoostAndroid._plugin.Call("cacheInterstitial", new object[] { location });
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00006C1E File Offset: 0x00004E1E
	public static bool hasCachedInterstitial(string location)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		if (location == null)
		{
			location = string.Empty;
		}
		return ChartBoostAndroid._plugin.Call<bool>("hasCachedInterstitial", new object[] { location });
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00006C54 File Offset: 0x00004E54
	public static void showInterstitial(string location)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		if (location == null)
		{
			location = string.Empty;
		}
		ChartBoostAndroid._plugin.Call("showInterstitial", new object[] { location });
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00006C89 File Offset: 0x00004E89
	public static void cacheMoreApps()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("cacheMoreApps", new object[0]);
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00006CAD File Offset: 0x00004EAD
	public static bool hasCachedMoreApps()
	{
		return Application.platform == RuntimePlatform.Android && ChartBoostAndroid._plugin.Call<bool>("hasCachedMoreApps", new object[0]);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00006CD2 File Offset: 0x00004ED2
	public static void showMoreApps()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("showMoreApps", new object[0]);
	}

	// Token: 0x040001C4 RID: 452
	private static AndroidJavaObject _plugin;
}
