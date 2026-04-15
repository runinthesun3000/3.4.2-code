using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000103 RID: 259
[MenuItem(Path = "Actions/Modify Value")]
public class SequenceAction_ModifyValue : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000778 RID: 1912 RVA: 0x00009C63 File Offset: 0x00007E63
	[Entry]
	public void Increment()
	{
		this.Modify(this.IncDecVal);
		this.Activate();
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x00009C63 File Offset: 0x00007E63
	[Entry]
	public void Decrement()
	{
		this.Modify(this.IncDecVal);
		this.Activate();
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x00009C78 File Offset: 0x00007E78
	[Entry]
	public void Zero()
	{
		this.Value.Value = 0f;
		this.Activate();
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x00009C96 File Offset: 0x00007E96
	public override bool Update()
	{
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x0002EFAC File Offset: 0x0002D1AC
	private void Modify(float by)
	{
		float num = (float)this.Value.Value;
		Debug.Log("Original Value:" + num, new object[0]);
		num += by;
		this.Value.Value = num;
		Debug.Log("Modified Value:" + num, new object[0]);
	}

	// Token: 0x0400050C RID: 1292
	[Variable(ExpectedType = typeof(float))]
	public Variable Value = Variable.Null;

	// Token: 0x0400050D RID: 1293
	[Property]
	public float IncDecVal = 1f;

	// Token: 0x0400050E RID: 1294
	[Trigger]
	public Trigger Finished = new Trigger();
}
