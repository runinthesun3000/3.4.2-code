using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000105 RID: 261
[MenuItem(Path = "Actions/Random")]
public class SequenceAction_Random : EB.Sequence.Runtime.Action
{
	// Token: 0x06000780 RID: 1920 RVA: 0x0002F09C File Offset: 0x0002D29C
	public override void Init()
	{
		base.Init();
		float num = 0f;
		for (int i = 0; i < this.Probabilities.Length; i++)
		{
			num += (float)this.Probabilities[i];
		}
		float num2 = 0f;
		this._ranges = new float[this.Probabilities.Length];
		for (int j = 0; j < this.Probabilities.Length; j++)
		{
			num2 += (float)this.Probabilities[j] / num;
			this._ranges[j] = num2;
		}
		this.Triggers = new Trigger[this.Probabilities.Length];
		for (int k = 0; k < this.Triggers.Length; k++)
		{
			this.Triggers[k] = new Trigger();
		}
	}

	// Token: 0x06000781 RID: 1921 RVA: 0x00009CEE File Offset: 0x00007EEE
	[Entry]
	public void RollTheDice()
	{
		this.Activate();
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x0002F164 File Offset: 0x0002D364
	public override bool Update()
	{
		float value = global::UnityEngine.Random.value;
		for (int i = 0; i < this._ranges.Length; i++)
		{
			if (value <= this._ranges[i])
			{
				this.Triggers[i].Invoke();
				break;
			}
		}
		return false;
	}

	// Token: 0x04000512 RID: 1298
	[Property]
	public int[] Probabilities = new int[0];

	// Token: 0x04000513 RID: 1299
	private float[] _ranges;

	// Token: 0x04000514 RID: 1300
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
