using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EE RID: 238
[MenuItem(Path = "Actions/Toggle Car Engine")]
public class SequenceAction_ToggleEngine : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000575 RID: 1397 RVA: 0x00006245 File Offset: 0x00004445
	[Entry]
	public void TurnEngineOn()
	{
		this.ToggleEngine((GameObject)this._AiCar.Value, true);
		this.ToggleEngine((GameObject)this._PlayerCar.Value, true);
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x00006275 File Offset: 0x00004475
	[Entry]
	public void TurnEngineOff()
	{
		global::EB.Debug.Log("TURNING ENGINE OFF", new object[0]);
		this.ToggleEngine((GameObject)this._AiCar.Value, false);
		this.ToggleEngine((GameObject)this._PlayerCar.Value, false);
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x0002D710 File Offset: 0x0002B910
	private void ToggleEngine(GameObject carObj, bool turnEngineOn)
	{
		if (carObj == null)
		{
			return;
		}
		CarEngine component = carObj.GetComponent<CarEngine>();
		if (component != null)
		{
			component.ToggleEngineOn(turnEngineOn);
		}
	}

	// Token: 0x0400058F RID: 1423
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x04000590 RID: 1424
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;
}
