using System;
using UnityEngine;

// Token: 0x020002BB RID: 699
public class LeaderboardUI : MonoBehaviour
{
	// Token: 0x060011B3 RID: 4531 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x00002A75 File Offset: 0x00000C75
	private void OnOpenPopup()
	{
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x0000C6A3 File Offset: 0x0000A8A3
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
