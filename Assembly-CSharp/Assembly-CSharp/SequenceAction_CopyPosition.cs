using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200009B RID: 155
[MenuItem(Path = "Actions/Copy Position")]
public class SequenceAction_CopyPosition : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000459 RID: 1113 RVA: 0x00028698 File Offset: 0x00026898
	[Entry]
	public void Copy()
	{
		GameObject gameObject = (GameObject)this.From.Value;
		GameObject gameObject2 = (GameObject)this.To.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogWarning("'From' Value is null on CopyPosition node in Sequence: " + base.Parent.name, new object[0]);
		}
		if (gameObject2 == null)
		{
			global::EB.Debug.LogWarning("'To' Value is null on CopyPosition node in Sequence: " + base.Parent.name, new object[0]);
		}
		if (gameObject == null || gameObject2 == null)
		{
			this.Out.Invoke();
			return;
		}
		if (this._copyPosition)
		{
			gameObject2.transform.localPosition = gameObject.transform.localPosition + this._localPositionOffset;
			gameObject2.transform.position += this._positionOffset;
		}
		if (this._copyRotation)
		{
			gameObject2.transform.localRotation = Quaternion.Euler(gameObject.transform.localEulerAngles + this._localRotationOffset);
			gameObject2.transform.Rotate(this._rotationOffset);
		}
		this.Out.Invoke();
	}

	// Token: 0x04000473 RID: 1139
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable From = Variable.Null;

	// Token: 0x04000474 RID: 1140
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable To = Variable.Null;

	// Token: 0x04000475 RID: 1141
	[Property]
	public bool _copyPosition = true;

	// Token: 0x04000476 RID: 1142
	[Property]
	public Vector3 _positionOffset = Vector3.zero;

	// Token: 0x04000477 RID: 1143
	[Property]
	public Vector3 _localPositionOffset = Vector3.zero;

	// Token: 0x04000478 RID: 1144
	[Property]
	public bool _copyRotation = true;

	// Token: 0x04000479 RID: 1145
	[Property]
	public Vector3 _rotationOffset = Vector3.zero;

	// Token: 0x0400047A RID: 1146
	[Property]
	public Vector3 _localRotationOffset = Vector3.zero;

	// Token: 0x0400047B RID: 1147
	[Trigger]
	public Trigger Out = new Trigger();
}
