using System;
using UnityEngine;

// Token: 0x020002E2 RID: 738
public class MyCrewUI : MonoBehaviour
{
	// Token: 0x0600131D RID: 4893 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x0000BF85 File Offset: 0x0000A185
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}
}
