using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FC RID: 252
[MenuItem(Path = "Actions/Tutorial Player Hit Perfectd Shift RPM")]
public class SequenceAction_TutorialPlayerHitPerfectShiftRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060005A7 RID: 1447 RVA: 0x000065A1 File Offset: 0x000047A1
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x0002E6D8 File Offset: 0x0002C8D8
	public override bool Update()
	{
		if (this.GearToCheckFor != 0 && this._carEngine.Gear != this.GearToCheckFor - 1)
		{
			return true;
		}
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.975f && this._carEngine.RPM < this._carEngine.PerfectShiftRPM * 1.025f)
		{
			this.PerfectShiftRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x0002E75C File Offset: 0x0002C95C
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

	// Token: 0x040005D2 RID: 1490
	[Property]
	public int GearToCheckFor;

	// Token: 0x040005D3 RID: 1491
	[Trigger(EditorName = "Perfect RPM Hit")]
	public Trigger PerfectShiftRPMHit = new Trigger();

	// Token: 0x040005D4 RID: 1492
	private CarEngine _carEngine;
}
