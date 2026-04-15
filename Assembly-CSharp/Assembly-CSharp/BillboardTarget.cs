using System;
using UnityEngine;

// Token: 0x02000034 RID: 52
public class BillboardTarget : MonoBehaviour
{
	// Token: 0x06000171 RID: 369 RVA: 0x0000327D File Offset: 0x0000147D
	private void Awake()
	{
		BillboardTarget.Target = base.transform;
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000172 RID: 370 RVA: 0x0000328A File Offset: 0x0000148A
	// (set) Token: 0x06000173 RID: 371 RVA: 0x00003291 File Offset: 0x00001491
	public static Transform Target { get; private set; }
}
