using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011C RID: 284
[MenuItem(Path = "Variables/Prefab", VariableType = typeof(GameObject))]
public class SequenceVariable_Prefab : Variable
{
	// Token: 0x170000CD RID: 205
	// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0000A28F File Offset: 0x0000848F
	// (set) Token: 0x060007C6 RID: 1990 RVA: 0x0000A1C5 File Offset: 0x000083C5
	public override object Value
	{
		get
		{
			return this.Prefab;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x0400056A RID: 1386
	[Property]
	public GameObject Prefab;
}
