using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011D RID: 285
[MenuItem(Path = "Conditions/Is Race Wars Trials Running")]
public class SequenceCondition_IsRaceWarsTrialsRunning : Condition
{
	// Token: 0x060005F9 RID: 1529 RVA: 0x0002F5A4 File Offset: 0x0002D7A4
	public override bool Update()
	{
		bool flag = false;
		if (TournamentManager.Instance != null && TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && TournamentManager.Instance.Latest.isTestTrackEvent)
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

	// Token: 0x04000642 RID: 1602
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000643 RID: 1603
	[Trigger]
	public Trigger False = new Trigger();
}
