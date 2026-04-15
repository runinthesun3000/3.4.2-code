using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000096 RID: 150
[MenuItem(Path = "Actions/Add Race Expiration Time")]
public class SequenceAction_AddRaceExpirationTime : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600044C RID: 1100 RVA: 0x000284E0 File Offset: 0x000266E0
	[Entry]
	public void AddExpirationTime()
	{
		string text = this._raceId.Value.ToString();
		if (this.AddExpiryTimeIfNotPlayed && Profile.Instance.IsRacePlayed(text))
		{
			this.Done.Invoke();
			return;
		}
		Profile.Instance.AddBossPinkSlipExpiryTime(RaceDB.GetClass(text), Time.Now + Tuning.Instance.BossPinkSlipRaceTimeLimit);
		this.Done.Invoke();
	}

	// Token: 0x04000469 RID: 1129
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _raceId = Variable.Null;

	// Token: 0x0400046A RID: 1130
	[Property(MapTo = typeof(RaceDB.RACE_MODE))]
	public int RaceMode = 4;

	// Token: 0x0400046B RID: 1131
	[Property]
	public bool AddExpiryTimeIfNotPlayed = true;

	// Token: 0x0400046C RID: 1132
	[Trigger]
	public Trigger Done = new Trigger();
}
