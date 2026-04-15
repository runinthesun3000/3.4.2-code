using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B5 RID: 181
[MenuItem(Path = "Actions/Jump To Race")]
public class SequenceAction_JumpToRace : EB.Sequence.Runtime.Action
{
	// Token: 0x060004D6 RID: 1238 RVA: 0x0002A410 File Offset: 0x00028610
	[Entry]
	public void Run()
	{
		if (DebugSettings.DemoRaceType != DebugSettings.DEBUG_SETTING_NONE)
		{
			this.StartDemoRace();
			return;
		}
		if (Setup.Instance.RestartRace)
		{
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				this.StartBossPinkSlip.Invoke();
			}
			else
			{
				this.StartRace();
				this.RaceStarted.Invoke();
			}
			return;
		}
		if (Profile.Instance.LastCompletedTutorialId >= 16 && !Setup.Instance.RestartRace)
		{
			this.CannotStartRace.Invoke();
			return;
		}
		string tutorialRaceId = TutorialManager.GetTutorialRaceId(Profile.Instance.LastCompletedTutorialId + 1);
		if (tutorialRaceId.Equals(string.Empty) && !Setup.Instance.RestartRace)
		{
			this.CannotStartRace.Invoke();
			return;
		}
		Profile.Instance.CurrentRaceId = tutorialRaceId;
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0002A500 File Offset: 0x00028700
	private void StartRace()
	{
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		Camera.mainCamera.transform.position = new Vector3(Camera.mainCamera.transform.position.x, 400f, Camera.mainCamera.transform.position.z);
		Camera.mainCamera.transform.eulerAngles = new Vector3(90f, -90f, 0f);
		EB.Sequence.Runtime.Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0002A5A0 File Offset: 0x000287A0
	private void StartDemoRace()
	{
		switch (DebugSettings.DemoRaceType)
		{
		case 0:
			if (this.DemoJumpToDragRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			Profile.Instance.CurrentRaceId = this.DemoJumpToDragRaceID;
			break;
		case 1:
			if (this.DemoJumpToDriftRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			Profile.Instance.CurrentRaceId = this.DemoJumpToDriftRaceID;
			break;
		case 2:
			if (this.DemoJumpToHeistRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			if (DebugSettings.DemoHeistId == 1)
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID;
			}
			else if (DebugSettings.DemoHeistId == 2)
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID_02;
			}
			else
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID_03;
			}
			break;
		default:
			this.CannotStartRace.Invoke();
			return;
		}
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x040004D8 RID: 1240
	[Property]
	public string DemoJumpToDragRaceID = string.Empty;

	// Token: 0x040004D9 RID: 1241
	[Property]
	public string DemoJumpToDriftRaceID = string.Empty;

	// Token: 0x040004DA RID: 1242
	[Property]
	public string DemoJumpToHeistRaceID = string.Empty;

	// Token: 0x040004DB RID: 1243
	[Property]
	public string DemoJumpToHeistRaceID_02 = string.Empty;

	// Token: 0x040004DC RID: 1244
	[Property]
	public string DemoJumpToHeistRaceID_03 = string.Empty;

	// Token: 0x040004DD RID: 1245
	[Trigger]
	public Trigger RaceStarted = new Trigger();

	// Token: 0x040004DE RID: 1246
	[Trigger]
	public Trigger CannotStartRace = new Trigger();

	// Token: 0x040004DF RID: 1247
	[Trigger]
	public Trigger StartBossPinkSlip = new Trigger();
}
