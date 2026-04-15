using System;
using System.IO;
using UnityEngine;

// Token: 0x020002D2 RID: 722
public static class OtherLevelsSDK
{
	// Token: 0x060012B1 RID: 4785 RVA: 0x0005A634 File Offset: 0x00058834
	public static void LinkDeviceWithTrackingId(string trackingId)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("linkTrackingId", new object[]
		{
			OtherLevelsSDK.appKey,
			trackingId,
			@static
		});
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x0005A698 File Offset: 0x00058898
	public static void UnlinkDeviceWithTrackingId(string trackingId)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("unLinkTrackingId", new object[]
		{
			OtherLevelsSDK.appKey,
			trackingId,
			@static
		});
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x0005A6FC File Offset: 0x000588FC
	public static void PushPhashForTracking(string phash)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("pushPhashForTracking", new object[] { phash });
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x0005A73C File Offset: 0x0005893C
	public static void TrackLastPhashOpen()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("trackLastPhashOpen", new object[0]);
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x0005A778 File Offset: 0x00058978
	public static void RegisterEvent(string eventType, string eventLabel)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerAppEvent", new object[]
		{
			OtherLevelsSDK.appKey,
			eventType,
			eventLabel,
			@static
		});
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x0005A7E0 File Offset: 0x000589E0
	public static void ClearLocalNotificationsPending()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("clearAllPendingNotification", new object[] { @static });
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x0005A838 File Offset: 0x00058A38
	public static void ScheduleLocalNotification(string notification, string campaign, double secondsFromNow)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
		int num = androidJavaObject.Call<int>("getIdentifier", new object[]
		{
			"app_icon",
			"drawable",
			@static.Call<string>("getPackageName", new object[0])
		});
		AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.content.Intent", new object[]
		{
			@static,
			@static.Call<AndroidJavaObject>("getClass", new object[0])
		});
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		long num2 = (long)((int)(secondsFromNow * 1000.0));
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject3 = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject3.Call("scheduleLocalNotification", new object[] { notification, campaign, num2, androidJavaObject2, @static, num });
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x0005A948 File Offset: 0x00058B48
	public static void RegisterDevice(string deviceToken, string puid, string channel, string auth)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerUserAndDeviceToken", new object[] { puid, auth, channel, deviceToken });
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0005A994 File Offset: 0x00058B94
	public static void RegisterDeviceEx(string deviceToken, string puid, string channel, string auth, string tags)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerUserAndDeviceToken", new object[] { puid, auth, channel, deviceToken, tags });
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x0005A9E4 File Offset: 0x00058BE4
	public static void UnregisterDevice(string deviceToken, string puid, string channel, string auth)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("unregisterUser", new object[] { puid, auth, channel, deviceToken });
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x0005AA30 File Offset: 0x00058C30
	public static void writeStringToFile(string str, string filename)
	{
		string text = OtherLevelsSDK.pathForDocumentsFile(filename);
		FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.WriteLine(str);
		streamWriter.Close();
		fileStream.Close();
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x0005AA68 File Offset: 0x00058C68
	public static string readStringFromFile(string filename)
	{
		string text = OtherLevelsSDK.pathForDocumentsFile(filename);
		if (File.Exists(text))
		{
			FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream);
			string text2 = streamReader.ReadLine();
			streamReader.Close();
			fileStream.Close();
			return text2;
		}
		return null;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x0005AAB0 File Offset: 0x00058CB0
	public static string pathForDocumentsFile(string filename)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			string text = Application.dataPath.Substring(0, Application.dataPath.Length - 5);
			text = text.Substring(0, text.LastIndexOf('/'));
			return Path.Combine(Path.Combine(text, "Documents"), filename);
		}
		if (Application.platform == RuntimePlatform.Android)
		{
			string text2 = Application.persistentDataPath;
			text2 = text2.Substring(0, text2.LastIndexOf('/'));
			return Path.Combine(text2, filename);
		}
		string text3 = Application.dataPath;
		text3 = text3.Substring(0, text3.LastIndexOf('/'));
		return Path.Combine(text3, filename);
	}

	// Token: 0x04000D7C RID: 3452
	public static string appKey = "DefaultAppKey";
}
