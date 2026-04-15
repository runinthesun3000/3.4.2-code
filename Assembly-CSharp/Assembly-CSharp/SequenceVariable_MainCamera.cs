using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000149 RID: 329
[MenuItem(Path = "Variables/Main Camera", VariableType = typeof(GameObject))]
public class SequenceVariable_MainCamera : Variable
{
	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06000663 RID: 1635 RVA: 0x00007267 File Offset: 0x00005467
	// (set) Token: 0x06000664 RID: 1636 RVA: 0x00007202 File Offset: 0x00005402
	public override object Value
	{
		get
		{
			if (Camera.main != null)
			{
				return Camera.main.gameObject;
			}
			return null;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
