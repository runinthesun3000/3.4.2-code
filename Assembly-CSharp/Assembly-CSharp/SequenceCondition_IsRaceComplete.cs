using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000119 RID: 281
[MenuItem(Path = "Conditions/Is Race Complete")]
public class SequenceCondition_IsRaceComplete : Condition
{
	// Token: 0x060005EF RID: 1519 RVA: 0x0002F3A8 File Offset: 0x0002D5A8
	public override bool Update()
	{
		if (!(Profile.Instance != null))
		{
			return true;
		}
		if (Profile.Instance.IsRaceWon(this._raceID))
		{
			this.Complete.Invoke();
			return false;
		}
		this.NotComplete.Invoke();
		return false;
	}

	// Token: 0x04000635 RID: 1589
	[Property]
	public string _raceID;

	// Token: 0x04000636 RID: 1590
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x04000637 RID: 1591
	[Trigger]
	public Trigger NotComplete = new Trigger();
}
