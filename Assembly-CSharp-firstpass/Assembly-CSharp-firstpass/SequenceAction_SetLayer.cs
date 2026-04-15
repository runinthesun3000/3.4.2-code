using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000109 RID: 265
[MenuItem(Path = "Actions/Set Layer")]
public class SequenceAction_SetLayer : EB.Sequence.Runtime.Action
{
	// Token: 0x0600078B RID: 1931 RVA: 0x00009DC7 File Offset: 0x00007FC7
	public override void Init()
	{
		base.Init();
		if (!string.IsNullOrEmpty(this.Layer))
		{
			this._layer = LayerMask.NameToLayer(this.Layer);
		}
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x0002F3E0 File Offset: 0x0002D5E0
	[Entry]
	public void SetLayer()
	{
		GameObject[] objectList = Utils.GetObjectList<GameObject>(this.Target.Value);
		foreach (GameObject gameObject in objectList)
		{
			if (gameObject != null)
			{
				gameObject.layer = this._layer;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000523 RID: 1315
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000524 RID: 1316
	[Property]
	public string Layer = string.Empty;

	// Token: 0x04000525 RID: 1317
	private int _layer;

	// Token: 0x04000526 RID: 1318
	[Trigger]
	public Trigger Finished = new Trigger();
}
