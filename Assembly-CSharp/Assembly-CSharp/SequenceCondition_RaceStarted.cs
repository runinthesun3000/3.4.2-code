using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012E RID: 302
[MenuItem(Path = "Conditions/Race Started")]
public class SequenceCondition_RaceStarted : Condition
{
	// Token: 0x0600061B RID: 1563 RVA: 0x0002FE08 File Offset: 0x0002E008
	public override bool Update()
	{
		if (RaceManager.Instance.RaceStarted)
		{
			this.RaceStarted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.RaceNotStarted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000684 RID: 1668
	[Trigger(EditorName = "Race Started")]
	public Trigger RaceStarted = new Trigger();

	// Token: 0x04000685 RID: 1669
	[Trigger(EditorName = "Race Not Started")]
	public Trigger RaceNotStarted = new Trigger();

	// Token: 0x04000686 RID: 1670
	[Property]
	public bool onlyTriggerOnce;
}
