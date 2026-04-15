using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CF RID: 207
[MenuItem(Path = "Actions/Race Manager")]
public class SequenceAction_RaceManager : EB.Sequence.Runtime.Action
{
	// Token: 0x0600051D RID: 1309 RVA: 0x00005C10 File Offset: 0x00003E10
	[Entry]
	public void StartRace()
	{
		RaceManager.Instance.StartRace();
		this.Activate();
		this.OnRaceStarted.Invoke();
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x00005C2E File Offset: 0x00003E2E
	[Entry]
	public void PlayerEndRace()
	{
		RaceManager.Instance.EndRace((GameObject)this._PlayerCar.Value);
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x00005C4A File Offset: 0x00003E4A
	[Entry]
	public void AiEndRace()
	{
		RaceManager.Instance.EndRace((GameObject)this._AiCar.Value);
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x00005C66 File Offset: 0x00003E66
	[Entry]
	public void IncrementTotalGatesPassed()
	{
		RaceManager.Instance.IncrementTotalGatesPassed();
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x0002B5D4 File Offset: 0x000297D4
	[Entry]
	public void ResetRace()
	{
		RaceManager.Instance.ResetRace();
		if (Setup.Instance.RestartRace)
		{
			this.OnRaceRestarted.Invoke();
		}
		else
		{
			RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId);
			if (raceMode != RaceDB.RACE_MODE.RACE_WARS)
			{
				RaceManager.Instance.AiCarRecipe = null;
			}
			RaceManager.Instance.PlayerCarRecipe = null;
			RaceManager.Instance.AiName = string.Empty;
			this.OnRaceReset.Invoke();
		}
		Setup.Instance.Restarted();
	}

	// Token: 0x04000516 RID: 1302
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;

	// Token: 0x04000517 RID: 1303
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x04000518 RID: 1304
	[Trigger]
	public Trigger OnRaceStarted = new Trigger();

	// Token: 0x04000519 RID: 1305
	[Trigger]
	public Trigger OnRaceReset = new Trigger();

	// Token: 0x0400051A RID: 1306
	[Trigger]
	public Trigger OnRaceRestarted = new Trigger();
}
