using System;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class UnlockFrameRate : MonoBehaviour
{
	// Token: 0x060000A9 RID: 169 RVA: 0x00002A9A File Offset: 0x00000C9A
	private void Awake()
	{
		Application.targetFrameRate = -1;
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Update()
	{
	}
}
