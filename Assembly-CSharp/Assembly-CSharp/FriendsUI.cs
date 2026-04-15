using System;
using UnityEngine;

// Token: 0x0200028E RID: 654
public class FriendsUI : MonoBehaviour
{
	// Token: 0x06001071 RID: 4209 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x00002A75 File Offset: 0x00000C75
	private void OnOpenPopup()
	{
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x0000C6A3 File Offset: 0x0000A8A3
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
