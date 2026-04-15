using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FA RID: 250
[MenuItem(Path = "Actions/Tutorial Pause Engine")]
public class SequenceAction_TutorialPauseEngine : EB.Sequence.Runtime.Action
{
	// Token: 0x0600059F RID: 1439 RVA: 0x000064B7 File Offset: 0x000046B7
	[Entry]
	public void EngineOn()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			Debug.LogWarning("Car Engine is NULL");
			return;
		}
		this._carEngine.ToggleEngineOn(true);
		this.EngineIsOn.Invoke();
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x000064F2 File Offset: 0x000046F2
	[Entry]
	public void EngineOff()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			Debug.LogWarning("Car Engine is NULL");
			return;
		}
		this._carEngine.ToggleEngineOn(false);
		this.EngineIsOff.Invoke();
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0000652D File Offset: 0x0000472D
	private void Initialize()
	{
		if (this.CarGameObject.Value == null)
		{
			return;
		}
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x040005CC RID: 1484
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x040005CD RID: 1485
	private CarEngine _carEngine;

	// Token: 0x040005CE RID: 1486
	[Trigger(EditorName = "Engine Off")]
	public Trigger EngineIsOff = new Trigger();

	// Token: 0x040005CF RID: 1487
	[Trigger(EditorName = "Engine On")]
	public Trigger EngineIsOn = new Trigger();
}
