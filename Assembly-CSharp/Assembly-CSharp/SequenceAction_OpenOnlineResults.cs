using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C4 RID: 196
[MenuItem(Path = "Actions/Open Online Results")]
public class SequenceAction_OpenOnlineResults : EB.Sequence.Runtime.Action
{
	// Token: 0x06000502 RID: 1282 RVA: 0x0002A968 File Offset: 0x00028B68
	[Entry]
	public void Open()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("OnlineResultsUI", false);
		if (gameObject != null)
		{
			OnlineResultsUI component = gameObject.GetComponent<OnlineResultsUI>();
			if (component != null)
			{
				component.Callback = delegate(OnlineResultsUI.ONLINE_RESULT_ACTION resultAction)
				{
					if (resultAction == OnlineResultsUI.ONLINE_RESULT_ACTION.NEXT)
					{
						this.OnNext.Invoke();
					}
					else
					{
						this.RestartOnlineRace();
					}
				};
				return;
			}
			Debug.LogWarning("Cannot find screen script in object!");
		}
		else
		{
			Debug.LogWarning("ScreenManager returned a null object!");
		}
		this.OnNext.Invoke();
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x0002A9DC File Offset: 0x00028BDC
	private void RestartOnlineRace()
	{
		bool flag = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.ONLINE && Tuning.Instance.UseOnlineFuel;
		bool flag2;
		if (flag)
		{
			flag2 = Profile.Instance.UseOnlineFuel(1, Profile.Instance.CurrentRaceId);
		}
		else
		{
			flag2 = Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId);
		}
		if (flag2)
		{
			OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
			Setup.Instance.Restart();
		}
	}

	// Token: 0x040004FB RID: 1275
	[Trigger]
	public Trigger OnNext = new Trigger();
}
