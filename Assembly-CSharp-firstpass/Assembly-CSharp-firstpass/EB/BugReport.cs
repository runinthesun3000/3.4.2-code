using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x0200005F RID: 95
	public static class BugReport
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000397 RID: 919 RVA: 0x000078A9 File Offset: 0x00005AA9
		// (remove) Token: 0x06000398 RID: 920 RVA: 0x000078C0 File Offset: 0x00005AC0
		public static event Action OnBugReport;

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000399 RID: 921 RVA: 0x000078D7 File Offset: 0x00005AD7
		public static bool DidCrash
		{
			get
			{
				return BugReport._sent;
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001F990 File Offset: 0x0001DB90
		public static void Init(string url)
		{
			BugReport._url = url.Replace("https://", "http://");
			Application.RegisterLogCallback(new Application.LogCallback(BugReport.LogCallback));
			BugReport.AddData("os", SystemInfo.operatingSystem);
			BugReport.AddData("sl", SystemInfo.graphicsShaderLevel);
			BugReport.AddData("graphics", SystemInfo.graphicsDeviceName);
			BugReport.AddData("unity", Application.unityVersion);
			BugReport.AddData("version", Version.GetVersion());
			BugReport.AddData("changelist", Version.GetChangeList());
			BugReport.AddData("locale", Version.GetLocale());
			BugReport.AddData("device", SystemInfo.deviceModel);
			BugReport.AddData("processor", SystemInfo.processorType);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000078DE File Offset: 0x00005ADE
		public static void AddData(string key, object value)
		{
			BugReport._data[key] = value;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001FA54 File Offset: 0x0001DC54
		private static IEnumerator SendBugReport()
		{
			Debug.Dump(BugReport._data);
			yield return new WaitForEndOfFrame();
			BugReport.TakeScreenShot();
			try
			{
				if (BugReport.OnBugReport != null)
				{
					BugReport.OnBugReport();
				}
			}
			catch
			{
			}
			if (Application.isEditor)
			{
				yield break;
			}
			string json = JSON.Stringify(BugReport._data);
			byte[] bytes = Encoding.GetBytes(json);
			Hashtable headers = new Hashtable();
			headers["Content-Type"] = "application/json";
			WWW www = new WWW(BugReport._url, bytes, headers);
			yield return www;
			yield break;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001FA68 File Offset: 0x0001DC68
		private static void TakeScreenShot()
		{
			try
			{
				if (Camera.main != null)
				{
					Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, false);
					texture2D.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0);
					texture2D.Apply();
					float num = 360f / (float)Screen.width;
					JPGEncoder jpgencoder = new JPGEncoder(texture2D, 25f, num);
					byte[] bytes = jpgencoder.GetBytes();
					global::UnityEngine.Object.Destroy(texture2D);
					BugReport.AddData("screen", Encoding.ToBase64String(bytes));
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Failed to create screenshot " + ex);
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001FB24 File Offset: 0x0001DD24
		private static void LogCallback(string condition, string stackTrace, LogType type)
		{
			if (BugReport._sent)
			{
				return;
			}
			if (type == LogType.Exception)
			{
				BugReport._sent = true;
				BugReport.AddData("type", "exception");
				BugReport.AddData("condition", condition);
				BugReport.AddData("stack", stackTrace);
				Coroutines.Run(BugReport.SendBugReport());
			}
		}

		// Token: 0x04000279 RID: 633
		private static string _url;

		// Token: 0x0400027A RID: 634
		private static Hashtable _data = new Hashtable();

		// Token: 0x0400027B RID: 635
		private static bool _sent;
	}
}
