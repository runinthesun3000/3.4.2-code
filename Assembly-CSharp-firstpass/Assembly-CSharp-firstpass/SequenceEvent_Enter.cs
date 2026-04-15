using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000113 RID: 275
[MenuItem(Path = "Events/Enter")]
public class SequenceEvent_Enter : EB.Sequence.Runtime.Event
{
	// Token: 0x060007A8 RID: 1960 RVA: 0x0002FA3C File Offset: 0x0002DC3C
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.CheckFilter(instigator, this.Source) && this.CheckFilter(target as GameObject, this.Target))
		{
			this.SourceOut.Value = instigator;
			this.TargetOut.Value = target;
			return true;
		}
		return false;
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x0000A01C File Offset: 0x0000821C
	private bool CheckFilter(GameObject go, Variable filter)
	{
		return filter.IsNull || Utils.Contains<GameObject>(filter.Value, go);
	}

	// Token: 0x04000557 RID: 1367
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Source = Variable.Null;

	// Token: 0x04000558 RID: 1368
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000559 RID: 1369
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable SourceOut = Variable.Null;

	// Token: 0x0400055A RID: 1370
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable TargetOut = Variable.Null;
}
