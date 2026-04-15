using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000A3 RID: 163
[MenuItem(Path = "Actions/Fail Race")]
public class SequenceAction_FailRace : EB.Sequence.Runtime.Action
{
	// Token: 0x0600046F RID: 1135 RVA: 0x0000501D File Offset: 0x0000321D
	[Entry]
	public void FailRace()
	{
		RaceManager.Instance.ForceEndRace();
		if (this.TimeScaleOverride > 0f)
		{
			this.setTimeScaleOverride = true;
		}
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x00028CD0 File Offset: 0x00026ED0
	public override bool Update()
	{
		if (!this.setTimeScaleOverride)
		{
			return false;
		}
		GameObject screen = ScreenManager.Instance.GetScreen("PreResultsUI");
		if (screen == null)
		{
			return false;
		}
		screen.SendMessage("SetTimeScaleOverride", this.TimeScaleOverride);
		this.setTimeScaleOverride = false;
		return true;
	}

	// Token: 0x04000490 RID: 1168
	[Property]
	public float TimeScaleOverride;

	// Token: 0x04000491 RID: 1169
	private bool setTimeScaleOverride;
}
