using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B8 RID: 184
[MenuItem(Path = "Actions/Link")]
public class SequenceAction_Link : EB.Sequence.Runtime.Action
{
	// Token: 0x060004DE RID: 1246 RVA: 0x000057EC File Offset: 0x000039EC
	[Entry]
	public void In()
	{
		this.Out.Invoke();
	}

	// Token: 0x040004E3 RID: 1251
	[Trigger]
	public Trigger Out = new Trigger();
}
