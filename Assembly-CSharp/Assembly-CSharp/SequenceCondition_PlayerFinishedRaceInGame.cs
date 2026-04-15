using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000128 RID: 296
[MenuItem(Path = "Conditions/Player Finished Race In Game")]
public class SequenceCondition_PlayerFinishedRaceInGame : Condition
{
	// Token: 0x0600060F RID: 1551 RVA: 0x0002FA4C File Offset: 0x0002DC4C
	public override bool Update()
	{
		bool flag = false;
		if (Profile.Instance != null && !string.IsNullOrEmpty(Profile.Instance.JustfinishedRaceIdInGame))
		{
			flag = true;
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

	// Token: 0x0400066D RID: 1645
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x0400066E RID: 1646
	[Trigger]
	public Trigger False = new Trigger();
}
