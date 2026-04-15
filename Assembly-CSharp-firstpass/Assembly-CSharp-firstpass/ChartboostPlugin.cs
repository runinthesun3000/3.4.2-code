using System;
using EB;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class ChartboostPlugin : MonoBehaviour
{
	// Token: 0x17000030 RID: 48
	// (get) Token: 0x0600029E RID: 670 RVA: 0x00006F9A File Offset: 0x0000519A
	// (set) Token: 0x0600029F RID: 671 RVA: 0x00006FA1 File Offset: 0x000051A1
	public static ChartboostPlugin Instance { get; private set; }

	// Token: 0x060002A0 RID: 672 RVA: 0x0001BC48 File Offset: 0x00019E48
	private void Start()
	{
		ChartboostPlugin.Instance = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!string.IsNullOrEmpty(this.appId) && !string.IsNullOrEmpty(this.appSignature))
		{
			ChartBoostAndroid.init(this.appId.Trim(), this.appSignature.Trim());
			ChartBoostAndroid.onStart();
		}
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00006FA9 File Offset: 0x000051A9
	public void CacheInterstitial()
	{
		ChartBoostAndroid.cacheInterstitial(null);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00006FB1 File Offset: 0x000051B1
	public void ShowInterstitial(string location)
	{
		global::EB.Debug.Log("ShowInterstitial: " + location, new object[0]);
		if (!string.IsNullOrEmpty(location))
		{
			ChartBoostAndroid.showInterstitial(location);
		}
		else
		{
			ChartBoostAndroid.showInterstitial(null);
		}
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00006FE5 File Offset: 0x000051E5
	public void ShowMoreApps()
	{
		ChartBoostAndroid.showMoreApps();
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00006FEC File Offset: 0x000051EC
	public void CacheMoreApps()
	{
		ChartBoostAndroid.cacheMoreApps();
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00006FF3 File Offset: 0x000051F3
	private void OnApplicationPause(bool pause)
	{
		if (!pause && this._paused)
		{
			this.Start();
		}
		this._paused = pause;
	}

	// Token: 0x040001CE RID: 462
	private static AndroidJavaClass _chartboost_wrapper;

	// Token: 0x040001CF RID: 463
	public string appId = string.Empty;

	// Token: 0x040001D0 RID: 464
	public string appSignature = string.Empty;

	// Token: 0x040001D1 RID: 465
	public bool showInterstitial;

	// Token: 0x040001D2 RID: 466
	private bool _paused;
}
