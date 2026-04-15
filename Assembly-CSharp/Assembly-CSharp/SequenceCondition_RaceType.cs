using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012F RID: 303
[MenuItem(Path = "Conditions/Race Type")]
public class SequenceCondition_RaceType : Condition
{
	// Token: 0x0600061D RID: 1565 RVA: 0x0002FEC8 File Offset: 0x0002E0C8
	public override bool Update()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			this.Check1.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT)
		{
			this.Check2.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this.Check3.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			this.Check4.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.LAP)
		{
			this.Check5.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this.Check6.Invoke();
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.Check7.Invoke();
		}
		return false;
	}

	// Token: 0x04000687 RID: 1671
	[Trigger(EditorName = "Drag")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000688 RID: 1672
	[Trigger(EditorName = "Drift")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04000689 RID: 1673
	[Trigger(EditorName = "Warehouse")]
	public Trigger Check3 = new Trigger();

	// Token: 0x0400068A RID: 1674
	[Trigger(EditorName = "Heist")]
	public Trigger Check4 = new Trigger();

	// Token: 0x0400068B RID: 1675
	[Trigger(EditorName = "Lap")]
	public Trigger Check5 = new Trigger();

	// Token: 0x0400068C RID: 1676
	[Trigger(EditorName = "Speed Trap")]
	public Trigger Check6 = new Trigger();

	// Token: 0x0400068D RID: 1677
	[Trigger(EditorName = "Drift Lap")]
	public Trigger Check7 = new Trigger();
}
