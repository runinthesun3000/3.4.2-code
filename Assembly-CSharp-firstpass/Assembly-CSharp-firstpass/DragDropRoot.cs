using System;
using UnityEngine;

// Token: 0x0200022D RID: 557
[AddComponentMenu("NGUI/Examples/Drag & Drop Root")]
public class DragDropRoot : MonoBehaviour
{
	// Token: 0x06000E7B RID: 3707 RVA: 0x0000E055 File Offset: 0x0000C255
	private void Awake()
	{
		DragDropRoot.root = base.transform;
	}

	// Token: 0x040009B8 RID: 2488
	public static Transform root;
}
