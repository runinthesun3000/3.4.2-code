using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FB RID: 251
[MenuItem(Path = "Actions/Tutorial Player Hit Perfectd RPM")]
public class SequenceAction_TutorialPlayerHitPerfectRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060005A3 RID: 1443 RVA: 0x0000657F File Offset: 0x0000477F
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x0002E634 File Offset: 0x0002C834
	public override bool Update()
	{
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.9f && this._carEngine.RPM < this._carEngine.PerfectShiftRPM * 1.15f)
		{
			this.PerfectRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x0002E694 File Offset: 0x0002C894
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

	// Token: 0x040005D0 RID: 1488
	private CarEngine _carEngine;

	// Token: 0x040005D1 RID: 1489
	[Trigger(EditorName = "Perfect RPM Hit")]
	public Trigger PerfectRPMHit = new Trigger();
}
