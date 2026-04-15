using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000A7 RID: 167
[MenuItem(Path = "Actions/Force Car Smoke")]
public class SequenceAction_ForceCarSmoke : EB.Sequence.Runtime.Action
{
	// Token: 0x06000478 RID: 1144 RVA: 0x0000511C File Offset: 0x0000331C
	[Entry]
	public void SmokeOn()
	{
		this.ToggleSmoke(true);
		this.Out.Invoke();
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x00005130 File Offset: 0x00003330
	[Entry]
	public void SmokeOff()
	{
		this.ToggleSmoke(false);
		this.Out.Invoke();
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x00028D64 File Offset: 0x00026F64
	private void ToggleSmoke(bool enable)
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
		this._carController.ForceSmokeOn = enable;
	}

	// Token: 0x04000499 RID: 1177
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400049A RID: 1178
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x0400049B RID: 1179
	private CarController _carController;
}
