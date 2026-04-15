using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DC RID: 220
[MenuItem(Path = "Actions/Set Parent")]
public class SequenceAction_SetParent : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000544 RID: 1348 RVA: 0x0002BFC0 File Offset: 0x0002A1C0
	[Entry]
	public void SetParent()
	{
		GameObject gameObject = (GameObject)this.Child.Value;
		GameObject gameObject2 = (GameObject)this.NewParent.Value;
		if (gameObject == null || gameObject2 == null)
		{
			global::EB.Debug.LogError("Missing child or parent", new object[0]);
			return;
		}
		if (gameObject.transform.parent != gameObject2.transform)
		{
			gameObject.transform.parent = gameObject2.transform;
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400054F RID: 1359
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Child = Variable.Null;

	// Token: 0x04000550 RID: 1360
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable NewParent = Variable.Null;

	// Token: 0x04000551 RID: 1361
	[Trigger]
	public Trigger Finished = new Trigger();
}
