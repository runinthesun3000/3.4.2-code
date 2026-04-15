using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[MenuItem(Path = "Actions/Toggle Wheel Rotation")]
public class SequenceAction_ToggleWheelRotation : EB.Sequence.Runtime.Action
{
	// Token: 0x06000591 RID: 1425 RVA: 0x00006430 File Offset: 0x00004630
	[Entry]
	public void DisableFrontWheelRotation()
	{
		this.ToggleWheelRotation(false);
		this.Out.Invoke();
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x00006444 File Offset: 0x00004644
	[Entry]
	public void EnableFrontWheelRotation()
	{
		this.ToggleWheelRotation(true);
		this.Out.Invoke();
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x0002DC00 File Offset: 0x0002BE00
	private void ToggleWheelRotation(bool enable)
	{
		if (this._carEngine == null)
		{
			GameObject gameObject = (GameObject)this.CarGameObject.Value;
			if (gameObject != null)
			{
				this._carEngine = gameObject.GetComponent<CarEngine>();
			}
		}
		if (this._carEngine == null)
		{
			return;
		}
		this._carEngine.ToggleFrontWheelRotation(enable);
	}

	// Token: 0x040005AE RID: 1454
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x040005AF RID: 1455
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x040005B0 RID: 1456
	private CarEngine _carEngine;
}
