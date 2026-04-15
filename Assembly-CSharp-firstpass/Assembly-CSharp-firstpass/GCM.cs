using System;
using UnityEngine;

// Token: 0x0200020B RID: 523
public class GCM
{
	// Token: 0x06000DC4 RID: 3524 RVA: 0x0000D9C4 File Offset: 0x0000BBC4
	public static void Initialize()
	{
		if (Application.platform == RuntimePlatform.Android && GCM._receiver == null)
		{
			GCM._receiver = new GameObject("GCMReceiver");
			GCM._receiver.AddComponent("GCMReceiver");
		}
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x0003EFB0 File Offset: 0x0003D1B0
	public static void ShowToast(string message)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.Util"))
			{
				androidJavaClass.CallStatic("showToast", new object[] { message });
			}
		}
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x0003F00C File Offset: 0x0003D20C
	public static void Register(params string[] senderIds)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				string text = string.Join(",", senderIds);
				androidJavaClass.CallStatic("register", new object[] { text });
			}
		}
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x0003F074 File Offset: 0x0003D274
	public static void Unregister()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("unregister", new object[0]);
			}
		}
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x0003F0CC File Offset: 0x0003D2CC
	public static bool IsRegistered()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<bool>("isRegistered", new object[0]);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x0003F12C File Offset: 0x0003D32C
	public static string GetRegistrationId()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<string>("getRegistrationId", new object[0]);
			}
		}
		return null;
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x0003F18C File Offset: 0x0003D38C
	public static void SetRegisteredOnServer(bool isRegistered)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("setRegisteredOnServer", new object[] { isRegistered });
			}
		}
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x0003F1EC File Offset: 0x0003D3EC
	public static bool IsRegisteredOnServer()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<bool>("isRegisteredOnServer", new object[0]);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x0003F24C File Offset: 0x0003D44C
	public static void SetRegisterOnServerLifespan(long lifespan)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("setRegisterOnServerLifespan", new object[] { lifespan });
			}
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0003F2AC File Offset: 0x0003D4AC
	public static long GetRegisterOnServerLifespan()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<long>("getRegisterOnServerLifespan", new object[0]);
			}
		}
		return 0L;
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x0000DA01 File Offset: 0x0000BC01
	public static void SetErrorCallback(Action<string> onError)
	{
		GCMReceiver._onError = onError;
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x0000DA09 File Offset: 0x0000BC09
	public static void SetMessageCallback(Action<string> onMessage)
	{
		GCMReceiver._onMessage = onMessage;
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x0000DA11 File Offset: 0x0000BC11
	public static void SetRegisteredCallback(Action<string> onRegistered)
	{
		GCMReceiver._onRegistered = onRegistered;
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x0000DA19 File Offset: 0x0000BC19
	public static void SetUnregisteredCallback(Action<string> onUnregistered)
	{
		GCMReceiver._onUnregistered = onUnregistered;
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x0000DA21 File Offset: 0x0000BC21
	public static void SetDeleteMessagesCallback(Action<int> onDeleteMessages)
	{
		GCMReceiver._onDeleteMessages = onDeleteMessages;
	}

	// Token: 0x04000916 RID: 2326
	private const string CLASS_NAME = "com.otherlevels.androidportal.UnityGCMRegister";

	// Token: 0x04000917 RID: 2327
	private static GameObject _receiver;
}
