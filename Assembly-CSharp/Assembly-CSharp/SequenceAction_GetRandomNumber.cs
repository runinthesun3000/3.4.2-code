using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000AF RID: 175
[MenuItem(Path = "Actions/Get Random Number")]
public class SequenceAction_GetRandomNumber : EB.Sequence.Runtime.Action
{
	// Token: 0x0600048D RID: 1165 RVA: 0x000052E1 File Offset: 0x000034E1
	[Entry]
	public void In()
	{
		this.Number.Value = Mathf.RoundToInt(global::UnityEngine.Random.Range(this.Min, this.Max));
		this.Out.Invoke();
	}

	// Token: 0x040004B1 RID: 1201
	[Property]
	public float Min;

	// Token: 0x040004B2 RID: 1202
	[Property]
	public float Max = 1f;

	// Token: 0x040004B3 RID: 1203
	[Variable(ExpectedType = typeof(float))]
	public Variable Number = new Variable();

	// Token: 0x040004B4 RID: 1204
	[Trigger]
	public Trigger Out = new Trigger();
}
