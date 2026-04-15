using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000A2 RID: 162
[MenuItem(Path = "Actions/Set Engine Volume")]
public class SequenceAction_SetEngineVolume : EB.Sequence.Runtime.Action
{
	// Token: 0x0600046C RID: 1132 RVA: 0x00004FBA File Offset: 0x000031BA
	[Entry]
	public void DIE()
	{
		this.Initialize();
		if (this._carEngine == null)
		{
			Debug.LogWarning("Car Engine is NULL");
			return;
		}
		this._carEngine.GeneralModulateEngineVolume = this._volumeFactor;
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x00004FEF File Offset: 0x000031EF
	private void Initialize()
	{
		if (this._carEngine == null)
		{
			this._carEngine = ((GameObject)this.CarGameObject.Value).GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x0400048D RID: 1165
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.In)]
	public Variable CarGameObject = Variable.Null;

	// Token: 0x0400048E RID: 1166
	[Property]
	public float _volumeFactor = 1f;

	// Token: 0x0400048F RID: 1167
	private CarEngine _carEngine;
}
