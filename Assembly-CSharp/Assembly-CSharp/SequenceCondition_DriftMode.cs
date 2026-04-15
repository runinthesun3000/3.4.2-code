using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000108 RID: 264
[MenuItem(Path = "Conditions/Drift Mode")]
public class SequenceCondition_DriftMode : Condition
{
	// Token: 0x060005C5 RID: 1477 RVA: 0x0002EA7C File Offset: 0x0002CC7C
	public override bool Update()
	{
		if (this._playerController == null)
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (gameObject != null)
			{
				this._playerController = gameObject.GetComponentInChildren<PlayerController>();
			}
		}
		if (this._playerController != null)
		{
			PlayerController.DRIFT_STATE driftState = this._playerController.DriftState;
			if (driftState != PlayerController.DRIFT_STATE.NONE)
			{
				if (driftState == PlayerController.DRIFT_STATE.DRIFTING)
				{
					this.Drifting.Invoke();
				}
			}
			else
			{
				this.None.Invoke();
			}
		}
		return false;
	}

	// Token: 0x040005F2 RID: 1522
	[Trigger]
	public Trigger None = new Trigger();

	// Token: 0x040005F3 RID: 1523
	[Trigger]
	public Trigger Drifting = new Trigger();

	// Token: 0x040005F4 RID: 1524
	private PlayerController _playerController;
}
