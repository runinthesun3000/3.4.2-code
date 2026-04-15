using System;
using UnityEngine;

// Token: 0x02000286 RID: 646
public class CustomizeUI : MonoBehaviour
{
	// Token: 0x0600103A RID: 4154 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x0000BF85 File Offset: 0x0000A185
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}
}
