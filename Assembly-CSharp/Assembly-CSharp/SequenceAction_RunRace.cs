using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D2 RID: 210
[MenuItem(Path = "Actions/Run Race")]
public class SequenceAction_RunRace : EB.Sequence.Runtime.Action
{
	// Token: 0x0600052E RID: 1326 RVA: 0x0002BC90 File Offset: 0x00029E90
	[Entry]
	public void Run()
	{
		string text = this._raceId.Value.ToString();
		Profile.Instance.CurrentRaceId = text;
		Profile.Instance.CurrentMapId = MapManager.GetMapId(MapManager.GetClass(text), RaceDB.GetRaceMode(text), RaceDB.RACE_TYPE.DRAG);
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x00005CDA File Offset: 0x00003EDA
	private void StartRace()
	{
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x04000531 RID: 1329
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _raceId = Variable.Null;

	// Token: 0x04000532 RID: 1330
	[Trigger]
	public Trigger RaceStarted = new Trigger();
}
