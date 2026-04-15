using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002D1 RID: 721
public class OtherLevelsAndroidProxy : MonoBehaviour
{
	// Token: 0x060012AB RID: 4779 RVA: 0x0005A2C8 File Offset: 0x000584C8
	private void Awake()
	{
		if (Device.MobilePlatform == "amazonapp")
		{
			Debug.Log("Amazon device - disabling otherlevels");
			global::UnityEngine.Object.DestroyImmediate(this);
			return;
		}
		if (Array.Exists<global::UnityEngine.Object>(global::UnityEngine.Object.FindObjectsOfType(typeof(OtherLevelsAndroidProxy)), (global::UnityEngine.Object obj) => obj != this))
		{
			global::UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		OtherLevelsSDK.appKey = this.appKey;
		Debug.Log("Proxy:Create");
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerCreate", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x0005A39C File Offset: 0x0005859C
	private void OnApplicationFocus(bool focus)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (!focus)
		{
			Debug.Log("Proxy:Stop");
			androidJavaObject.Call("registerStop", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
			this.lostFocus = true;
		}
		else
		{
			if (this.lostFocus)
			{
				Debug.Log("Proxy:Restart");
				androidJavaObject.Call("registerRestart", new object[]
				{
					OtherLevelsSDK.appKey,
					@static
				});
				this.lostFocus = false;
			}
			Debug.Log("Proxy:Start");
			androidJavaObject.Call("registerStart", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
			if (this.firstStart)
			{
				Debug.Log("Proxy:Resume");
				androidJavaObject.Call("registerResume", new object[]
				{
					OtherLevelsSDK.appKey,
					@static
				});
				this.firstStart = false;
				if (this.push_enabled)
				{
					GCM.Initialize();
					GCM.Register(OtherLevelsAndroidProxy.SENDER_IDS);
				}
			}
		}
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x0005A4CC File Offset: 0x000586CC
	private void OnApplicationPause(bool paused)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (paused)
		{
			Debug.Log("Proxy:Pause");
			androidJavaObject.Call("registerPause", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		else
		{
			Debug.Log("Proxy:Resume");
			androidJavaObject.Call("registerResume", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		this.isPaused = paused;
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x0005A570 File Offset: 0x00058770
	private void OnApplicationQuit()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (!this.isPaused)
		{
			Debug.Log("Proxy:Pause");
			androidJavaObject.Call("registerPause", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		Debug.Log("Proxy:Stop");
		androidJavaObject.Call("registerStop", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
		Debug.Log("Proxy:Destroy");
		androidJavaObject.Call("registerDestroy", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
	}

	// Token: 0x04000D75 RID: 3445
	public string appKey = "APP_KEY";

	// Token: 0x04000D76 RID: 3446
	public bool push_enabled;

	// Token: 0x04000D77 RID: 3447
	private bool lostFocus;

	// Token: 0x04000D78 RID: 3448
	private bool isPaused;

	// Token: 0x04000D79 RID: 3449
	private bool firstStart = true;

	// Token: 0x04000D7A RID: 3450
	public static string[] SENDER_IDS = new string[] { "657280365397" };

	// Token: 0x04000D7B RID: 3451
	private string _text = "(null)";
}
