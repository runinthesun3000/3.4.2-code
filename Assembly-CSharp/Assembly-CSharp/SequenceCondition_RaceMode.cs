using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012D RID: 301
[MenuItem(Path = "Conditions/Race Mode")]
public class SequenceCondition_RaceMode : Condition
{
	// Token: 0x06000619 RID: 1561 RVA: 0x0002FCF4 File Offset: 0x0002DEF4
	public override bool Update()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB.raceMode == RaceDB.RACE_MODE.LADDER)
		{
			this.Check1.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.DAILY)
		{
			this.Check2.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE)
		{
			this.Check3.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.STORY)
		{
			this.Check4.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
		{
			this.Check5.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.MISC)
		{
			this.Check6.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			this.Check7.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.TEST_TRACK)
		{
			this.Check8.Invoke();
		}
		else if (raceDB.raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			this.Check9.Invoke();
		}
		return false;
	}

	// Token: 0x0400067B RID: 1659
	[Trigger(EditorName = "Ladder")]
	public Trigger Check1 = new Trigger();

	// Token: 0x0400067C RID: 1660
	[Trigger(EditorName = "Daily")]
	public Trigger Check2 = new Trigger();

	// Token: 0x0400067D RID: 1661
	[Trigger(EditorName = "Challenge")]
	public Trigger Check3 = new Trigger();

	// Token: 0x0400067E RID: 1662
	[Trigger(EditorName = "Story")]
	public Trigger Check4 = new Trigger();

	// Token: 0x0400067F RID: 1663
	[Trigger(EditorName = "Boss Pink Slip")]
	public Trigger Check5 = new Trigger();

	// Token: 0x04000680 RID: 1664
	[Trigger(EditorName = "Misc")]
	public Trigger Check6 = new Trigger();

	// Token: 0x04000681 RID: 1665
	[Trigger(EditorName = "Online")]
	public Trigger Check7 = new Trigger();

	// Token: 0x04000682 RID: 1666
	[Trigger(EditorName = "Test Track")]
	public Trigger Check8 = new Trigger();

	// Token: 0x04000683 RID: 1667
	[Trigger(EditorName = "Race Wars")]
	public Trigger Check9 = new Trigger();
}
