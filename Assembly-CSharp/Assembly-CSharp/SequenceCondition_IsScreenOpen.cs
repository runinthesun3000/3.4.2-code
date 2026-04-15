using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011F RID: 287
[MenuItem(Path = "Conditions/Is Screen Open")]
public class SequenceCondition_IsScreenOpen : Condition
{
	// Token: 0x060005FD RID: 1533 RVA: 0x0002F67C File Offset: 0x0002D87C
	public override bool Update()
	{
		if (ScreenManager.Instance.IsScreenOpen(this.ScreenName))
		{
			this.IsOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000647 RID: 1607
	[Property]
	public string ScreenName = string.Empty;

	// Token: 0x04000648 RID: 1608
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x04000649 RID: 1609
	[Trigger]
	public Trigger IsOpen = new Trigger();

	// Token: 0x0400064A RID: 1610
	[Trigger]
	public Trigger IsNotOpen = new Trigger();
}
