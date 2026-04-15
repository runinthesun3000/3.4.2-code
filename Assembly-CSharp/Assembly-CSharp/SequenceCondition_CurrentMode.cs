using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000107 RID: 263
[MenuItem(Path = "Conditions/Current Mode")]
public class SequenceCondition_CurrentMode : Condition
{
	// Token: 0x060005C3 RID: 1475 RVA: 0x0002E9F4 File Offset: 0x0002CBF4
	public override bool Update()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			PlayerController componentInChildren = gameObject.GetComponentInChildren<PlayerController>();
			if (componentInChildren != null)
			{
				if (componentInChildren.CurrentGameMode == PlayerController.GAME_MODE.SHIFTING)
				{
					this.Check1.Invoke();
				}
				else
				{
					this.Check2.Invoke();
				}
			}
			else
			{
				global::EB.Debug.LogWarning("PlayerController on Player Car is NULL!", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("LOCATOR_PLAYER is NULL!", new object[0]);
		}
		return false;
	}

	// Token: 0x040005F0 RID: 1520
	[Trigger(EditorName = "SHIFTING")]
	public Trigger Check1 = new Trigger();

	// Token: 0x040005F1 RID: 1521
	[Trigger(EditorName = "DRIFTING")]
	public Trigger Check2 = new Trigger();
}
