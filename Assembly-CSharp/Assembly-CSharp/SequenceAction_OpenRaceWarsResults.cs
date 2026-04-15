using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C5 RID: 197
[MenuItem(Path = "Actions/Open Race Wars Results")]
public class SequenceAction_OpenRaceWarsResults : EB.Sequence.Runtime.Action
{
	// Token: 0x06000506 RID: 1286 RVA: 0x0002AA60 File Offset: 0x00028C60
	[Entry]
	public void Open()
	{
		Debug.Log("About to open the race wars results screen!!!!!!");
		GameObject gameObject = ScreenManager.Instance.OpenScreen("RaceWarsResultsUI", false);
		if (gameObject != null)
		{
			RaceWarsResultsUI component = gameObject.GetComponent<RaceWarsResultsUI>();
			if (component != null)
			{
				component.Callback = delegate(RaceWarsResultsUI.RACEWARS_RESULT_ACTION resultAction)
				{
					if (resultAction == RaceWarsResultsUI.RACEWARS_RESULT_ACTION.NEXT)
					{
						this.OnNext.Invoke();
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
	}

	// Token: 0x040004FC RID: 1276
	[Trigger]
	public Trigger OnNext = new Trigger();
}
