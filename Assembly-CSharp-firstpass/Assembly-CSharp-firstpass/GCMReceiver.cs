using System;
using UnityEngine;

// Token: 0x0200020C RID: 524
public class GCMReceiver : MonoBehaviour
{
	// Token: 0x06000DD5 RID: 3541 RVA: 0x0000DA29 File Offset: 0x0000BC29
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.transform.gameObject);
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x0000DA3B File Offset: 0x0000BC3B
	private void OnError(string errorId)
	{
		Debug.Log("Error: " + errorId);
		if (GCMReceiver._onError != null)
		{
			GCMReceiver._onError(errorId);
		}
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x0000DA62 File Offset: 0x0000BC62
	private void OnMessage(string message)
	{
		Debug.Log("Message: " + message);
		OtherLevelsSDK.PushPhashForTracking(message);
		OtherLevelsSDK.TrackLastPhashOpen();
		if (GCMReceiver._onMessage != null)
		{
			GCMReceiver._onMessage(message);
		}
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x0000DA94 File Offset: 0x0000BC94
	private void OnRegistered(string registrationId)
	{
		Debug.Log("Registered: " + registrationId);
		OtherLevelsSDK.writeStringToFile(registrationId, "AndroidToken");
		if (GCMReceiver._onRegistered != null)
		{
			GCMReceiver._onRegistered(registrationId);
		}
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x0000DAC6 File Offset: 0x0000BCC6
	private void OnUnregistered(string registrationId)
	{
		Debug.Log("Unregistered: " + registrationId);
		if (GCMReceiver._onUnregistered != null)
		{
			GCMReceiver._onUnregistered(registrationId);
		}
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x0003F310 File Offset: 0x0003D510
	private void OnDeleteMessages(string total)
	{
		Debug.Log("DeleteMessages: " + total);
		if (GCMReceiver._onDeleteMessages != null)
		{
			int num = Convert.ToInt32(total);
			GCMReceiver._onDeleteMessages(num);
		}
	}

	// Token: 0x04000918 RID: 2328
	public static Action<string> _onError;

	// Token: 0x04000919 RID: 2329
	public static Action<string> _onMessage;

	// Token: 0x0400091A RID: 2330
	public static Action<string> _onRegistered;

	// Token: 0x0400091B RID: 2331
	public static Action<string> _onUnregistered;

	// Token: 0x0400091C RID: 2332
	public static Action<int> _onDeleteMessages;
}
