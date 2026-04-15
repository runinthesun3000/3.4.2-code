using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200014E RID: 334
[MenuItem(Path = "Variables/Scene Object", VariableType = typeof(GameObject))]
public class SequenceVariable_SceneObject : Variable
{
	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x0600066F RID: 1647 RVA: 0x000072F9 File Offset: 0x000054F9
	// (set) Token: 0x06000670 RID: 1648 RVA: 0x00007202 File Offset: 0x00005402
	public override object Value
	{
		get
		{
			if (GameObject.Find(this.Name) != null)
			{
				return GameObject.Find(this.Name);
			}
			return null;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x040006CF RID: 1743
	[Property]
	public string Name = string.Empty;
}
