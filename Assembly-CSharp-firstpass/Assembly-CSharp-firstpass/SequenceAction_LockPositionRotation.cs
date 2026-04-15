using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000102 RID: 258
[MenuItem(Path = "Actions/Lock Position Rotation")]
public class SequenceAction_LockPositionRotation : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000775 RID: 1909 RVA: 0x0002ED7C File Offset: 0x0002CF7C
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			this._gameObject = (GameObject)this.Target.Value;
			this.Activate();
			this._started.Invoke();
		}
		else
		{
			global::EB.Debug.LogError("GameObject does not exist attached to SequenceAction_LockPositionRotation!", new object[0]);
		}
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x0002EDD8 File Offset: 0x0002CFD8
	public override bool Update()
	{
		if (this._gameObject != null)
		{
			if (this._lockHeight)
			{
				this._gameObject.transform.position = new Vector3(this._gameObject.transform.position.x, this._originalPosition.y, this._gameObject.transform.position.z);
			}
			else if (this._lockLocalHeight)
			{
				this._gameObject.transform.localPosition = new Vector3(this._gameObject.transform.localPosition.x, this._originalLocalPosition.y, this._gameObject.transform.localPosition.z);
			}
			if (this._onlyRotateAroundX)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._gameObject.transform.eulerAngles.x, this._originalEulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundY)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._gameObject.transform.eulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundZ)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._originalEulerAngles.y, this._gameObject.transform.eulerAngles.z);
			}
		}
		return true;
	}

	// Token: 0x04000501 RID: 1281
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000502 RID: 1282
	[Property]
	public bool _lockHeight;

	// Token: 0x04000503 RID: 1283
	[Property]
	public bool _lockLocalHeight;

	// Token: 0x04000504 RID: 1284
	[Property]
	public bool _onlyRotateAroundX;

	// Token: 0x04000505 RID: 1285
	[Property]
	public bool _onlyRotateAroundY;

	// Token: 0x04000506 RID: 1286
	[Property]
	public bool _onlyRotateAroundZ;

	// Token: 0x04000507 RID: 1287
	private Vector3 _originalLocalPosition;

	// Token: 0x04000508 RID: 1288
	private Vector3 _originalPosition;

	// Token: 0x04000509 RID: 1289
	private Vector3 _originalEulerAngles;

	// Token: 0x0400050A RID: 1290
	private GameObject _gameObject;

	// Token: 0x0400050B RID: 1291
	[Trigger]
	public Trigger _started = new Trigger();
}
