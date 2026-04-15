using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DF RID: 223
[MenuItem(Path = "Actions/Set Time Scale")]
public class SequenceAction_SetTimeScale : EB.Sequence.Runtime.Action
{
	// Token: 0x0600054B RID: 1355 RVA: 0x00005F52 File Offset: 0x00004152
	[Entry]
	public void Set()
	{
		Time.timeScale = this._timeScale;
		this.Out.Invoke();
	}

	// Token: 0x04000557 RID: 1367
	[Property]
	public float _timeScale = 1f;

	// Token: 0x04000558 RID: 1368
	[Trigger]
	public Trigger Out = new Trigger();
}
