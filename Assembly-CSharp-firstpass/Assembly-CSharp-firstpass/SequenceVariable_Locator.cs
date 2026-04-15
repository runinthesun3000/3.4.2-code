using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011A RID: 282
[MenuItem(Path = "Variables/Locator", VariableType = typeof(GameObject))]
public class SequenceVariable_Locator : Variable
{
	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060007BA RID: 1978 RVA: 0x0000A1B8 File Offset: 0x000083B8
	// (set) Token: 0x060007BB RID: 1979 RVA: 0x0000A1C5 File Offset: 0x000083C5
	public override object Value
	{
		get
		{
			return GameObject.Find(this.LocatorName);
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x04000565 RID: 1381
	[Property(Hint = "Scene")]
	public string targetScene = string.Empty;

	// Token: 0x04000566 RID: 1382
	[Property(Description = "Locator Name", Hint = "Locator")]
	public string LocatorName = string.Empty;
}
