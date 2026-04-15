using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FD RID: 253
[MenuItem(Path = "Actions/Tutorial Player Hit Warning RPM")]
public class SequenceAction_TutorialPlayerHitWarningRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060005AB RID: 1451 RVA: 0x000065C3 File Offset: 0x000047C3
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x0002E7A0 File Offset: 0x0002C9A0
	public override bool Update()
	{
		if (this.GearToCheckFor != 0 && this._carEngine.Gear != this.GearToCheckFor - 1)
		{
			return true;
		}
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.775f)
		{
			this.WarningRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x0002E804 File Offset: 0x0002CA04
	private void Initialize()
	{
		if (this._carEngine != null)
		{
			return;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._carEngine = gameObject.GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x040005D5 RID: 1493
	[Property]
	public int GearToCheckFor;

	// Token: 0x040005D6 RID: 1494
	[Trigger(EditorName = "Warning RPM Hit")]
	public Trigger WarningRPMHit = new Trigger();

	// Token: 0x040005D7 RID: 1495
	private CarEngine _carEngine;
}
