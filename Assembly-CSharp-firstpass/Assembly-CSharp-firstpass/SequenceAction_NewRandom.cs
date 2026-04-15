using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000104 RID: 260
[MenuItem(Path = "Actions/New Random")]
public class SequenceAction_NewRandom : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600077E RID: 1918 RVA: 0x0002F018 File Offset: 0x0002D218
	[Entry]
	public void PickANewOne()
	{
		if (this.Number != null)
		{
			int num = (int)((float)this.Number.Value);
			int num2;
			for (num2 = num; num2 == num; num2 = global::UnityEngine.Random.Range(0, this.PossibleOutcomes.Length))
			{
			}
			this.Number.Value = (float)num2;
			this.Finished.Invoke();
		}
		else
		{
			global::EB.Debug.LogError("Number is null. Parent: " + this.ToString(), new object[0]);
		}
	}

	// Token: 0x0400050F RID: 1295
	[Property]
	public int[] PossibleOutcomes = new int[0];

	// Token: 0x04000510 RID: 1296
	[Variable(ExpectedType = typeof(float))]
	public Variable Number = Variable.Null;

	// Token: 0x04000511 RID: 1297
	[Trigger]
	public Trigger Finished = new Trigger();
}
