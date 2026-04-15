using System;
using UnityEngine;

// Token: 0x0200039D RID: 925
public class WebViewCallbacks : MonoBehaviour
{
	// Token: 0x060018B5 RID: 6325 RVA: 0x00002A68 File Offset: 0x00000C68
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x000107E4 File Offset: 0x0000E9E4
	private void WebViewDidShow()
	{
		Debug.LogError("WebViewDidShow");
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
			Camera.mainCamera.SendMessage("DisableRender");
		}
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x000A746C File Offset: 0x000A566C
	private void WebViewWillHide()
	{
		Debug.LogError("WebViewWillHide");
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("EnableRender");
			Camera.mainCamera.SendMessage("EnableInput");
		}
		ScreenManager.Instance.BroadcastMessage("OnWebViewClosed");
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x0001081E File Offset: 0x0000EA1E
	private void OnPopupUrl(string url)
	{
		Debug.LogError(url);
	}
}
