using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000118 RID: 280
[MenuItem(Path = "Variables/GameObject", VariableType = typeof(GameObject))]
public class SequenceVariable_GameObject : Variable
{
	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0000A15E File Offset: 0x0000835E
	// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0000A166 File Offset: 0x00008366
	public override object Value
	{
		get
		{
			return this.GameObject;
		}
		set
		{
			this.GameObject = value as GameObject;
			base.ValueChanged();
		}
	}

	// Token: 0x04000563 RID: 1379
	private GameObject GameObject;
}
