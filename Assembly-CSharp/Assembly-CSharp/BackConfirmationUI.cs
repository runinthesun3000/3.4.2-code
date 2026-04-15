using System;
using System.Diagnostics;
using EB;
using UnityEngine;

// Token: 0x02000270 RID: 624
public class BackConfirmationUI : MonoBehaviour
{
	// Token: 0x06000F89 RID: 3977 RVA: 0x0000BE28 File Offset: 0x0000A028
	private void Start()
	{
		this._quitting = false;
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x00064B58 File Offset: 0x00062D58
	private void OnYes()
	{
		if (!this._quitting)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("DownloadingUI", true);
			DownloadingUI component = gameObject.GetComponent<DownloadingUI>();
			if (component != null)
			{
				component.DisableSetAlphaBackOnDisable = true;
			}
			UIUtils.SetLabelContents(gameObject, "Label", string.Empty);
			Coroutines.SetTimeout(delegate
			{
				Process.GetCurrentProcess().Kill();
			}, 1000);
			this._quitting = true;
		}
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x0000BE31 File Offset: 0x0000A031
	private void OnCancel()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x040010B6 RID: 4278
	private bool _quitting;
}
