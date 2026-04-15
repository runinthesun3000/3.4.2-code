using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011C RID: 284
[MenuItem(Path = "Conditions/Is Race Wars Running")]
public class SequenceCondition_IsRaceWarsRunning : Condition
{
	// Token: 0x060005F7 RID: 1527 RVA: 0x0002F558 File Offset: 0x0002D758
	public override bool Update()
	{
		bool flag = false;
		if (RaceWarsManager.Instance != null)
		{
			flag = RaceWarsManager.Instance.RaceWarsOn;
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x04000640 RID: 1600
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000641 RID: 1601
	[Trigger]
	public Trigger False = new Trigger();
}
