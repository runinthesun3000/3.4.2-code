using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D5 RID: 213
[MenuItem(Path = "Actions/Select Race")]
public class SequenceAction_SelectRace : EB.Sequence.Runtime.Action
{
	// Token: 0x06000536 RID: 1334 RVA: 0x0002BDE0 File Offset: 0x00029FE0
	[Entry]
	public void Select()
	{
		Profile.Instance.CurrentRaceId = this._raceId;
		if (MapUI.Instance != null)
		{
			MapUI.Instance.UpdateRaceInfo(RaceDB.GetRaceDB(this._raceId));
		}
		Profile.Instance.CurrentMapId = this._mapId;
		if (UICameraController.Instance != null)
		{
			UICameraController.Instance.RefreshMap();
		}
		this.Out.Invoke();
	}

	// Token: 0x0400053B RID: 1339
	[Property]
	public string _raceId = "e_story_01";

	// Token: 0x0400053C RID: 1340
	[Property]
	public string _mapId = "e_story_01";

	// Token: 0x0400053D RID: 1341
	[Trigger]
	public Trigger Out = new Trigger();
}
