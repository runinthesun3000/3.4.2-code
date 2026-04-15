using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000A8 RID: 168
[MenuItem(Path = "Actions/Force Wheel Blur")]
public class SequenceAction_ForceWheelBlur : EB.Sequence.Runtime.Action
{
	// Token: 0x0600047C RID: 1148 RVA: 0x00005162 File Offset: 0x00003362
	[Entry]
	public void ForceWheelBlurOn()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.FORCE_ON);
		this.Out.Invoke();
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x00005176 File Offset: 0x00003376
	[Entry]
	public void ForceWheelBlurOff()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.FORCE_OFF);
		this.Out.Invoke();
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x0000518A File Offset: 0x0000338A
	[Entry]
	public void ForceWheelBlurNone()
	{
		this.ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE.NONE);
		this.Out.Invoke();
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x00028DCC File Offset: 0x00026FCC
	private void ToggleForceWheelBlur(CarController.WHEEL_BLUR_STATE wheelBlurState)
	{
		if (this._carController == null)
		{
			GameObject gameObject = (GameObject)this.CarGameObject.Value;
			if (gameObject != null)
			{
				this._carController = gameObject.GetComponent<CarController>();
			}
		}
		if (this._carController == null)
		{
			return;
		}
		this._carController.WheelBlurState = wheelBlurState;
	}

	// Token: 0x0400049C RID: 1180
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400049D RID: 1181
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x0400049E RID: 1182
	private CarController _carController;
}
