using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000106 RID: 262
[MenuItem(Path = "Actions/Rotate")]
public class SequenceAction_Rotate : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000784 RID: 1924 RVA: 0x0002F1B4 File Offset: 0x0002D3B4
	[Entry]
	public void Rotate()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogError("No Target to rotate", new object[0]);
			return;
		}
		gameObject.transform.rotation = Quaternion.Euler(this.X, this.Y, this.Z);
	}

	// Token: 0x04000515 RID: 1301
	[Property]
	public float X;

	// Token: 0x04000516 RID: 1302
	[Property]
	public float Y;

	// Token: 0x04000517 RID: 1303
	[Property]
	public float Z;

	// Token: 0x04000518 RID: 1304
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;
}
