using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010C RID: 268
[MenuItem(Path = "Actions/Set Value to Number")]
public class SequenceAction_SetValueToNumber : EB.Sequence.Runtime.Action
{
	// Token: 0x06000792 RID: 1938 RVA: 0x0002F4C4 File Offset: 0x0002D6C4
	[Entry]
	public void Set()
	{
		float num = (float)this.ToThisNumber.Value;
		if (this.clamp)
		{
			num = Mathf.Clamp(num, this.minValue, this.maxValue);
		}
		this.SetThisNumber.Value = num;
		this.Finished.Invoke();
	}

	// Token: 0x04000530 RID: 1328
	[Variable(ExpectedType = typeof(float))]
	public Variable SetThisNumber = Variable.Null;

	// Token: 0x04000531 RID: 1329
	[Variable(ExpectedType = typeof(float))]
	public Variable ToThisNumber = Variable.Null;

	// Token: 0x04000532 RID: 1330
	[Property]
	public bool clamp;

	// Token: 0x04000533 RID: 1331
	[Property]
	public float minValue;

	// Token: 0x04000534 RID: 1332
	[Property]
	public float maxValue;

	// Token: 0x04000535 RID: 1333
	[Trigger]
	public Trigger Finished = new Trigger();
}
