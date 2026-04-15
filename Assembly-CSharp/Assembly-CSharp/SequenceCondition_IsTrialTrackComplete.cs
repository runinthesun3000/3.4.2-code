using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000120 RID: 288
[MenuItem(Path = "Conditions/Is Trial Track Complete")]
public class SequenceCondition_IsTrialTrackComplete : Condition
{
	// Token: 0x060005FF RID: 1535 RVA: 0x0002F6D4 File Offset: 0x0002D8D4
	public override bool Update()
	{
		if (!(Profile.Instance != null) || !(TournamentCarUseTracker.Instance != null) || TournamentManager.Instance.Latest == null)
		{
			return true;
		}
		if (!TournamentManager.Instance.Latest.IsActive() || !TournamentManager.Instance.Latest.isTestTrackEvent)
		{
			this.NoEvent.Invoke();
			return false;
		}
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId))
		{
			this.Complete.Invoke();
			return false;
		}
		this.NotComplete.Invoke();
		return false;
	}

	// Token: 0x0400064B RID: 1611
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x0400064C RID: 1612
	[Trigger]
	public Trigger NotComplete = new Trigger();

	// Token: 0x0400064D RID: 1613
	[Trigger]
	public Trigger NoEvent = new Trigger();
}
