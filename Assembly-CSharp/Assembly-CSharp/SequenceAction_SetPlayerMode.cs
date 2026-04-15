using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DD RID: 221
[MenuItem(Path = "Actions/Set Player Mode")]
public class SequenceAction_SetPlayerMode : EB.Sequence.Runtime.Action
{
	// Token: 0x06000546 RID: 1350 RVA: 0x0002C050 File Offset: 0x0002A250
	[Entry]
	public void SetShiftMode()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			PlayerController componentInChildren = gameObject.GetComponentInChildren<PlayerController>();
			if (componentInChildren != null)
			{
				componentInChildren.CurrentGameMode = PlayerController.GAME_MODE.SHIFTING;
				this.Check1.Invoke();
			}
		}
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x0002C09C File Offset: 0x0002A29C
	[Entry]
	public void SetDriftMode()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			PlayerController componentInChildren = gameObject.GetComponentInChildren<PlayerController>();
			if (componentInChildren != null)
			{
				componentInChildren.CurrentGameMode = PlayerController.GAME_MODE.DRIFTING;
				this.Check1.Invoke();
			}
		}
	}

	// Token: 0x04000552 RID: 1362
	[Trigger(EditorName = "Out")]
	public Trigger Check1 = new Trigger();
}
