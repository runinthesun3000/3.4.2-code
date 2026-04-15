using System;
using System.Collections;
using System.Runtime.InteropServices;
using EB;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class APKSignature
{
	// Token: 0x1700001D RID: 29
	// (get) Token: 0x06000176 RID: 374 RVA: 0x00005F66 File Offset: 0x00004166
	public static bool IsValid
	{
		get
		{
			if (APKSignature.DetectAndroidJNI == null)
			{
				APKSignature.DetectAndroidJNI = new AndroidJavaClass("android.os.Build");
			}
			return APKSignature.DetectAndroidJNI.GetRawClass() != IntPtr.Zero;
		}
	}

	// Token: 0x06000177 RID: 375
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Start(string jarPath);

	// Token: 0x06000178 RID: 376
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Start_Salt(string jarPath, string salt);

	// Token: 0x06000179 RID: 377
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Step(int maxBytesToRead, int maxFilesToExamine, int stepsBeforeLog);

	// Token: 0x0600017A RID: 378
	[DllImport("apkprotect")]
	private static extern string APK_Check_Complete();

	// Token: 0x0600017B RID: 379 RVA: 0x000189CC File Offset: 0x00016BCC
	public static IEnumerator SyncGenerateSHA1SignatureFromAPK(string jarPath, global::EB.Action<string> callback)
	{
		string signature = string.Empty;
		bool success = APKSignature.APK_Check_Start(jarPath);
		if (success)
		{
			bool complete = false;
			do
			{
				yield return 1;
				complete = APKSignature.APK_Check_Step(51200, 20, 10);
			}
			while (!complete);
			signature = APKSignature.APK_Check_Complete();
		}
		callback(signature);
		yield break;
	}

	// Token: 0x0600017C RID: 380 RVA: 0x000189FC File Offset: 0x00016BFC
	public static IEnumerator SyncGenerateHMACSignatureFromAPK(string jarPath, string salt, global::EB.Action<string> callback)
	{
		string signature = string.Empty;
		bool success = APKSignature.APK_Check_Start_Salt(jarPath, salt);
		if (success)
		{
			bool complete = false;
			do
			{
				yield return 1;
				complete = APKSignature.APK_Check_Step(51200, 20, 10);
			}
			while (!complete);
			signature = APKSignature.APK_Check_Complete();
		}
		callback(signature);
		yield break;
	}

	// Token: 0x04000103 RID: 259
	private static AndroidJavaClass DetectAndroidJNI;
}
