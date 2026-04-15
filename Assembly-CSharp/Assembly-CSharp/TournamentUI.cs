using System;
using UnityEngine;

// Token: 0x0200037D RID: 893
public class TournamentUI : MonoBehaviour
{
	// Token: 0x060017BD RID: 6077 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x00002A75 File Offset: 0x00000C75
	private void OnOpenPopup()
	{
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x0000C6A3 File Offset: 0x0000A8A3
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
