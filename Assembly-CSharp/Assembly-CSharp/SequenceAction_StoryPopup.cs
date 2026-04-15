using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E8 RID: 232
[MenuItem(Path = "Actions/Story Popup")]
public class SequenceAction_StoryPopup : EB.Sequence.Runtime.Action
{
	// Token: 0x06000564 RID: 1380 RVA: 0x0002D538 File Offset: 0x0002B738
	[Entry]
	public void ShowStoryPopup()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (this._popupType == 0)
		{
			if (raceDB.popupStartRace.Equals(string.Empty))
			{
				Event.Activate(null, "OnStartRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
				return;
			}
		}
		else if (raceDB.popupEndRace.Equals(string.Empty))
		{
			Event.Activate(null, "OnEndRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
			return;
		}
		ScreenManager.Instance.OpenPopup("StoryPopupUI", true);
	}

	// Token: 0x0400057D RID: 1405
	[Property(MapTo = typeof(SequenceAction_StoryPopup.STORY_POPUP_TYPE))]
	public int _popupType;

	// Token: 0x020000E9 RID: 233
	private enum STORY_POPUP_TYPE
	{
		// Token: 0x0400057F RID: 1407
		START_RACE,
		// Token: 0x04000580 RID: 1408
		END_RACE
	}
}
