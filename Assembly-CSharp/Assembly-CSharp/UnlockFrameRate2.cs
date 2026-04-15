using System;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class UnlockFrameRate2 : MonoBehaviour
{
	// Token: 0x060000AC RID: 172 RVA: 0x00002A9A File Offset: 0x00000C9A
	private void Awake()
	{
		Application.targetFrameRate = -1;
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Update()
	{
	}
}
