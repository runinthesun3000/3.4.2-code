using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FE RID: 254
[MenuItem(Path = "Actions/Tutorial Player Shifts")]
public class SequenceAction_TutorialPlayerShifts : EB.Sequence.Runtime.Action
{
	// Token: 0x060005AF RID: 1455 RVA: 0x000065E5 File Offset: 0x000047E5
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x0002E848 File Offset: 0x0002CA48
	public override bool Update()
	{
		if (this.GearToCheckFor == 0)
		{
			if (this._prevGear != this._carEngine.Gear)
			{
				this._prevGear = this._carEngine.Gear;
				this.GearChanged.Invoke();
			}
		}
		else if (this._carEngine.Gear == this.GearToCheckFor)
		{
			this.GearChanged.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060005B1 RID: 1457 RVA: 0x0002E8BC File Offset: 0x0002CABC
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
			this._prevGear = this._carEngine.Gear;
		}
	}

	// Token: 0x040005D8 RID: 1496
	[Property]
	public int GearToCheckFor;

	// Token: 0x040005D9 RID: 1497
	[Trigger(EditorName = "Gear Changed")]
	public Trigger GearChanged = new Trigger();

	// Token: 0x040005DA RID: 1498
	private CarEngine _carEngine;

	// Token: 0x040005DB RID: 1499
	private int _prevGear;
}
