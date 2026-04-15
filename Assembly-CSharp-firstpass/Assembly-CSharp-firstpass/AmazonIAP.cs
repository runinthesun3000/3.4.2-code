using System;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class AmazonIAP
{
	// Token: 0x06000002 RID: 2 RVA: 0x00012B0C File Offset: 0x00010D0C
	static AmazonIAP()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.amazon.AmazonIAPPlugin"))
		{
			AmazonIAP._plugin = androidJavaClass.CallStatic<AndroidJavaObject>("instance", new object[0]);
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00012B6C File Offset: 0x00010D6C
	public static void initiateItemDataRequest(string[] items)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		IntPtr methodID = AndroidJNI.GetMethodID(AmazonIAP._plugin.GetRawClass(), "initiateItemDataRequest", "([Ljava/lang/String;)V");
		AndroidJNI.CallVoidMethod(AmazonIAP._plugin.GetRawObject(), methodID, AndroidJNIHelper.CreateJNIArgArray(new object[] { items }));
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00004FB0 File Offset: 0x000031B0
	public static void initiatePurchaseRequest(string sku)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		AmazonIAP._plugin.Call("initiatePurchaseRequest", new object[] { sku });
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00004FD8 File Offset: 0x000031D8
	public static void initiateGetUserIdRequest()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		AmazonIAP._plugin.Call("initiateGetUserIdRequest", new object[0]);
	}

	// Token: 0x04000001 RID: 1
	private static AndroidJavaObject _plugin;

	// Token: 0x04000002 RID: 2
	private static AndroidJavaObject _offsetBeginning;

	// Token: 0x04000003 RID: 3
	private static AndroidJavaObject _currOffset;

	// Token: 0x04000004 RID: 4
	private static IntPtr _initiatePurchaseUpdatesRequestPtr;
}
