using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010A RID: 266
[MenuItem(Path = "Actions/Set Position")]
public class SequenceAction_SetPosition : EB.Sequence.Runtime.Action
{
	// Token: 0x0600078E RID: 1934 RVA: 0x0002F43C File Offset: 0x0002D63C
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			GameObject gameObject = (GameObject)this.Target.Value;
			if (this._local)
			{
				gameObject.transform.localPosition = this._newPosition;
			}
			else
			{
				gameObject.transform.position = this._newPosition;
			}
			if (this._setRotation)
			{
				gameObject.transform.localEulerAngles = this._newRotation;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000527 RID: 1319
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000528 RID: 1320
	[Property]
	public Vector3 _newPosition = Vector3.zero;

	// Token: 0x04000529 RID: 1321
	[Property]
	public Vector3 _newRotation = Vector3.zero;

	// Token: 0x0400052A RID: 1322
	[Property]
	public bool _local;

	// Token: 0x0400052B RID: 1323
	[Property]
	public bool _setRotation;

	// Token: 0x0400052C RID: 1324
	[Trigger]
	public Trigger Finished = new Trigger();
}
