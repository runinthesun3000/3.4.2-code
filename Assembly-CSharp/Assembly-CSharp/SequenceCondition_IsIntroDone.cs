using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000113 RID: 275
[MenuItem(Path = "Conditions/Is Intro Done")]
public class SequenceCondition_IsIntroDone : Condition
{
	// Token: 0x060005DE RID: 1502 RVA: 0x00006A6C File Offset: 0x00004C6C
	[Entry]
	public void CheckIntro()
	{
		if (Setup.Instance.introDone)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
	}

	// Token: 0x04000616 RID: 1558
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000617 RID: 1559
	[Trigger]
	public Trigger False = new Trigger();
}
