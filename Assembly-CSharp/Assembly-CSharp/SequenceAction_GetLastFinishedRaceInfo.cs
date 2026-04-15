using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AA RID: 170
[MenuItem(Path = "Actions/Get Last Finished Race Info")]
public class SequenceAction_GetLastFinishedRaceInfo : EB.Sequence.Runtime.Action
{
	// Token: 0x06000483 RID: 1155 RVA: 0x00028E70 File Offset: 0x00027070
	[Entry]
	public void Evaluate()
	{
		this._lastRaceId.Value = Profile.Instance.JustFinishedRaceId;
		this._lastRaceClass.Value = RaceDB.GetClass(Profile.Instance.JustFinishedRaceId).ToString();
		this._lastRaceMode.Value = RaceDB.GetRaceMode(Profile.Instance.JustFinishedRaceId).ToString();
		this._nextPinkSlipRaceId.Value = PinkSlipUI.GetNextPinkSlipRaceId();
		this.Evaluated.Invoke();
	}

	// Token: 0x040004A1 RID: 1185
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceId = Variable.Null;

	// Token: 0x040004A2 RID: 1186
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceClass = Variable.Null;

	// Token: 0x040004A3 RID: 1187
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _lastRaceMode = Variable.Null;

	// Token: 0x040004A4 RID: 1188
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable _nextPinkSlipRaceId = Variable.Null;

	// Token: 0x040004A5 RID: 1189
	[Trigger]
	public Trigger Evaluated = new Trigger();
}
