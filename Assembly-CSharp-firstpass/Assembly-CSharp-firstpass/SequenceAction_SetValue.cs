using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010B RID: 267
[MenuItem(Path = "Actions/Set Value")]
public class SequenceAction_SetValue : EB.Sequence.Runtime.Action
{
	// Token: 0x06000790 RID: 1936 RVA: 0x00009E42 File Offset: 0x00008042
	[Entry]
	public void Set()
	{
		this.Target.Value = (float)this.value;
		this.Finished.Invoke();
	}

	// Token: 0x0400052D RID: 1325
	[Property]
	public int value;

	// Token: 0x0400052E RID: 1326
	[Variable(ExpectedType = typeof(float))]
	public Variable Target = Variable.Null;

	// Token: 0x0400052F RID: 1327
	[Trigger]
	public Trigger Finished = new Trigger();
}
