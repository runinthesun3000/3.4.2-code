using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DA RID: 218
[MenuItem(Path = "Actions/Set Local Position")]
public class SequenceAction_SetLocalPosition : EB.Sequence.Runtime.Action
{
	// Token: 0x06000540 RID: 1344 RVA: 0x0002BF4C File Offset: 0x0002A14C
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			GameObject gameObject = (GameObject)this.Target.Value;
			if (this._setPosition)
			{
				gameObject.transform.localPosition = this._localPosition;
			}
			if (this._setRotation)
			{
				gameObject.transform.localEulerAngles = this._localRotation;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000547 RID: 1351
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000548 RID: 1352
	[Property]
	public bool _setPosition = true;

	// Token: 0x04000549 RID: 1353
	[Property]
	public Vector3 _localPosition = Vector3.zero;

	// Token: 0x0400054A RID: 1354
	[Property]
	public bool _setRotation;

	// Token: 0x0400054B RID: 1355
	[Property]
	public Vector3 _localRotation = Vector3.zero;

	// Token: 0x0400054C RID: 1356
	[Trigger]
	public Trigger Finished = new Trigger();
}
