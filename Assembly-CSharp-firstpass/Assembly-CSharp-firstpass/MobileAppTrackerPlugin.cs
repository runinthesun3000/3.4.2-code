using System;
using UnityEngine;

// Token: 0x02000214 RID: 532
public class MobileAppTrackerPlugin : MonoBehaviour
{
	// Token: 0x06000E1D RID: 3613 RVA: 0x0004103C File Offset: 0x0003F23C
	private void Start()
	{
		if (!MobileAppTrackerPlugin._initialized && !string.IsNullOrEmpty(this.AdvertiserId) && !string.IsNullOrEmpty(this.AppKey))
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				Debug.LogError("No com.unity3d.player.UnityPlayer");
				return;
			}
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static == null)
			{
				Debug.LogError("No playerActivityContext");
				return;
			}
			MobileAppTrackerPlugin._mobileAppTracker = new AndroidJavaObject("com.mobileapptracker.MobileAppTracker", new object[]
			{
				@static,
				this.AdvertiserId.Trim(),
				this.AppKey.Trim()
			});
			if (MobileAppTrackerPlugin._mobileAppTracker == null)
			{
				Debug.LogError("Couldn't create MobileAppTrackerPlugin");
				return;
			}
			MobileAppTrackerPlugin._mobileAppTracker.Call("setDebugMode", new object[] { true });
			MobileAppTrackerPlugin._mobileAppTracker.Call<int>("trackInstall", new object[0]);
			MobileAppTrackerPlugin._initialized = true;
			Debug.LogError("MobileAppTrackerPlugin initialized");
		}
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x000068A1 File Offset: 0x00004AA1
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0000DC61 File Offset: 0x0000BE61
	public static void Track(string action)
	{
		if (MobileAppTrackerPlugin._initialized)
		{
			MobileAppTrackerPlugin._mobileAppTracker.Call("trackAction", new object[] { action });
		}
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x0000DC86 File Offset: 0x0000BE86
	public static void SetUserId(string uid)
	{
		if (MobileAppTrackerPlugin._initialized)
		{
			MobileAppTrackerPlugin._mobileAppTracker.Call("setUserId", new object[] { uid });
		}
	}

	// Token: 0x04000944 RID: 2372
	public string AdvertiserId = string.Empty;

	// Token: 0x04000945 RID: 2373
	public string AppKey = string.Empty;

	// Token: 0x04000946 RID: 2374
	public string BundleId = string.Empty;

	// Token: 0x04000947 RID: 2375
	private static bool _initialized;

	// Token: 0x04000948 RID: 2376
	private static AndroidJavaObject _mobileAppTracker;
}
