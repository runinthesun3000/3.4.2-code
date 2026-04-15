using System;
using UnityEngine;

// Token: 0x02000049 RID: 73
public class ChartBoostAndroidManager : MonoBehaviour
{
	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000281 RID: 641 RVA: 0x00006CF6 File Offset: 0x00004EF6
	// (remove) Token: 0x06000282 RID: 642 RVA: 0x00006D0D File Offset: 0x00004F0D
	public static event Action didFailToLoadMoreAppsEvent;

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x06000283 RID: 643 RVA: 0x00006D24 File Offset: 0x00004F24
	// (remove) Token: 0x06000284 RID: 644 RVA: 0x00006D3B File Offset: 0x00004F3B
	public static event Action<string> didCacheInterstitialEvent;

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x06000285 RID: 645 RVA: 0x00006D52 File Offset: 0x00004F52
	// (remove) Token: 0x06000286 RID: 646 RVA: 0x00006D69 File Offset: 0x00004F69
	public static event Action didCacheMoreAppsEvent;

	// Token: 0x1400000C RID: 12
	// (add) Token: 0x06000287 RID: 647 RVA: 0x00006D80 File Offset: 0x00004F80
	// (remove) Token: 0x06000288 RID: 648 RVA: 0x00006D97 File Offset: 0x00004F97
	public static event Action<string> didFinishInterstitialEvent;

	// Token: 0x1400000D RID: 13
	// (add) Token: 0x06000289 RID: 649 RVA: 0x00006DAE File Offset: 0x00004FAE
	// (remove) Token: 0x0600028A RID: 650 RVA: 0x00006DC5 File Offset: 0x00004FC5
	public static event Action<string> didFinishMoreAppsEvent;

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x0600028B RID: 651 RVA: 0x00006DDC File Offset: 0x00004FDC
	// (remove) Token: 0x0600028C RID: 652 RVA: 0x00006DF3 File Offset: 0x00004FF3
	public static event Action didCloseMoreAppsEvent;

	// Token: 0x1400000F RID: 15
	// (add) Token: 0x0600028D RID: 653 RVA: 0x00006E0A File Offset: 0x0000500A
	// (remove) Token: 0x0600028E RID: 654 RVA: 0x00006E21 File Offset: 0x00005021
	public static event Action<string> didFailToLoadInterstitialEvent;

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x0600028F RID: 655 RVA: 0x00006E38 File Offset: 0x00005038
	// (remove) Token: 0x06000290 RID: 656 RVA: 0x00006E4F File Offset: 0x0000504F
	public static event Action<string> didShowInterstitialEvent;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000291 RID: 657 RVA: 0x00006E66 File Offset: 0x00005066
	// (remove) Token: 0x06000292 RID: 658 RVA: 0x00006E7D File Offset: 0x0000507D
	public static event Action didShowMoreAppsEvent;

	// Token: 0x06000293 RID: 659 RVA: 0x00006E94 File Offset: 0x00005094
	private void Awake()
	{
		base.gameObject.name = "ChartBoostAndroidManager";
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00006EB1 File Offset: 0x000050B1
	public void didFailToLoadMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didFailToLoadMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didFailToLoadMoreAppsEvent();
		}
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00006EC7 File Offset: 0x000050C7
	public void didCacheInterstitial(string location)
	{
		if (ChartBoostAndroidManager.didCacheInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didCacheInterstitialEvent(location);
		}
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00006EDE File Offset: 0x000050DE
	public void didCacheMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didCacheMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didCacheMoreAppsEvent();
		}
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00006EF4 File Offset: 0x000050F4
	public void didFinishInterstitial(string param)
	{
		if (ChartBoostAndroidManager.didFinishInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didFinishInterstitialEvent(param);
		}
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00006F0B File Offset: 0x0000510B
	public void didFinishMoreApps(string param)
	{
		if (ChartBoostAndroidManager.didFinishMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didFinishMoreAppsEvent(param);
		}
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00006F22 File Offset: 0x00005122
	public void didCloseMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didCloseMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didCloseMoreAppsEvent();
		}
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00006F38 File Offset: 0x00005138
	public void didFailToLoadInterstitial(string location)
	{
		if (ChartBoostAndroidManager.didFailToLoadInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didFailToLoadInterstitialEvent(location);
		}
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00006F4F File Offset: 0x0000514F
	public void didShowInterstitial(string location)
	{
		if (ChartBoostAndroidManager.didShowInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didShowInterstitialEvent(location);
		}
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00006F66 File Offset: 0x00005166
	public void didShowMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didShowMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didShowMoreAppsEvent();
		}
	}
}
