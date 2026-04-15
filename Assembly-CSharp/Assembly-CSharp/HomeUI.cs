using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B7 RID: 695
public class HomeUI : MonoBehaviour
{
	// Token: 0x060011A7 RID: 4519 RVA: 0x0000D2A0 File Offset: 0x0000B4A0
	private void Start()
	{
		if (Hub.Instance.State == HubState.Idle)
		{
			Setup.Instance.Login(false);
		}
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x0000D2BC File Offset: 0x0000B4BC
	private void OnNextClicked()
	{
		ScreenManager.Instance.OpenScreen("GarageUI", false);
		UICameraController.Instance.SelectionMade("HOME");
	}
}
