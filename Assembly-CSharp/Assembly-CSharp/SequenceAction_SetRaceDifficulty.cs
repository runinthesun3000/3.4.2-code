using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000DE RID: 222
[MenuItem(Path = "Actions/Set Race Difficulty")]
public class SequenceAction_SetRaceDifficulty : EB.Sequence.Runtime.Action
{
	// Token: 0x06000549 RID: 1353 RVA: 0x0002C0E8 File Offset: 0x0002A2E8
	[Entry]
	public void Set()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(this._raceId);
		raceDB.SetDifficulty(this._difficulty);
		if (this._time > 0f)
		{
			raceDB.aiTargetTime = this._time;
		}
		this.Out.Invoke();
	}

	// Token: 0x04000553 RID: 1363
	[Property]
	public string _raceId;

	// Token: 0x04000554 RID: 1364
	[Property]
	public string _difficulty;

	// Token: 0x04000555 RID: 1365
	[Property]
	public float _time = -1f;

	// Token: 0x04000556 RID: 1366
	[Trigger]
	public Trigger Out = new Trigger();
}
