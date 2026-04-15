using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000130 RID: 304
[MenuItem(Path = "Conditions/Tutorial Completed")]
public class SequenceCondition_TutorialCompleted : Condition
{
	// Token: 0x0600061F RID: 1567 RVA: 0x0002FFA4 File Offset: 0x0002E1A4
	public override bool Update()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 16)
		{
			this.TutorialCompleted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.TutorialNotCompleted.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400068E RID: 1678
	[Trigger(EditorName = "Tutorial Completed")]
	public Trigger TutorialCompleted = new Trigger();

	// Token: 0x0400068F RID: 1679
	[Trigger(EditorName = "Tutorial Not Completed")]
	public Trigger TutorialNotCompleted = new Trigger();

	// Token: 0x04000690 RID: 1680
	[Property]
	public bool onlyTriggerOnce;
}
