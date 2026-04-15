using System;
using UnityEngine;

// Token: 0x0200008C RID: 140
public class DebugStatInfo : MonoBehaviour
{
	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000428 RID: 1064 RVA: 0x00004CE2 File Offset: 0x00002EE2
	// (set) Token: 0x06000427 RID: 1063 RVA: 0x00004CDA File Offset: 0x00002EDA
	public static bool Show { get; set; }

	// Token: 0x06000429 RID: 1065 RVA: 0x00004CE9 File Offset: 0x00002EE9
	private void Start()
	{
		base.useGUILayout = false;
	}
}
