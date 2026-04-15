using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C3 RID: 195
[MenuItem(Path = "Actions/Mute Engine")]
public class SequenceAction_MuteEngine : EB.Sequence.Runtime.Action
{
	// Token: 0x060004FF RID: 1279 RVA: 0x000059DE File Offset: 0x00003BDE
	[Entry]
	public void DIE()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			Debug.LogWarning("Car Engine is NULL");
			return;
		}
		this._carEngine.ToggleEngineSoundOn(false);
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x00005A0E File Offset: 0x00003C0E
	private void Initialize()
	{
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x040004F9 RID: 1273
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x040004FA RID: 1274
	private CarEngine _carEngine;
}
