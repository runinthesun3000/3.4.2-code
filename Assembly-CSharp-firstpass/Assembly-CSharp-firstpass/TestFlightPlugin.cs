using System;
using EB;
using EB.TestFlight;
using UnityEngine;

// Token: 0x0200020A RID: 522
public class TestFlightPlugin : MonoBehaviour
{
	// Token: 0x06000DC0 RID: 3520 RVA: 0x0003EE98 File Offset: 0x0003D098
	private void Start()
	{
		if (!string.IsNullOrEmpty(this.ApiToken) && global::EB.Version.GetVersion() != "1.0.0")
		{
			Plugin.SetUDID();
			Plugin.TakeOff(this.ApiToken);
			Application.RegisterLogCallbackThreaded(new Application.LogCallback(this.Logger));
		}
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x0003EEF8 File Offset: 0x0003D0F8
	private void Logger(string stack, string message, LogType type)
	{
		switch (type)
		{
		case LogType.Error:
			Plugin.Log("E: " + message + "\n" + stack);
			break;
		case LogType.Assert:
			Plugin.Log("A: " + message + "\n" + stack);
			break;
		case LogType.Warning:
			Plugin.Log("W: " + message + "\n" + stack);
			break;
		case LogType.Log:
			Plugin.Log("I: " + message + "\n" + stack);
			break;
		case LogType.Exception:
			Plugin.Log("EX: " + message + "\n" + stack);
			break;
		}
	}

	// Token: 0x04000915 RID: 2325
	public string ApiToken = string.Empty;
}
