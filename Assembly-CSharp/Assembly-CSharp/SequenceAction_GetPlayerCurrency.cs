using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AD RID: 173
[MenuItem(Path = "Actions/Get Player Currency")]
public class SequenceAction_GetPlayerCurrency : EB.Sequence.Runtime.Action
{
	// Token: 0x06000489 RID: 1161 RVA: 0x0000526B File Offset: 0x0000346B
	[Entry]
	public void In()
	{
		this.SoftCurrency.Value = (float)Profile.Instance.SoftCurrency;
		this.Out.Invoke();
	}

	// Token: 0x040004AC RID: 1196
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable SoftCurrency = new Variable();

	// Token: 0x040004AD RID: 1197
	[Trigger]
	public Trigger Out = new Trigger();
}
