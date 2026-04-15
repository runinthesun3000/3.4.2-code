using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000111 RID: 273
[MenuItem(Path = "Conditions/In Range")]
public class SequenceCondition_InRange : Condition
{
	// Token: 0x060007A3 RID: 1955 RVA: 0x0002F8B8 File Offset: 0x0002DAB8
	public override bool Update()
	{
		GameObject gameObject = (GameObject)this.A.Value;
		GameObject gameObject2 = (GameObject)this.B.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogError("SequenceCondition_Distance: A is null", new object[0]);
			return false;
		}
		if (gameObject2 == null)
		{
			global::EB.Debug.LogError("SequenceCondition_Distance: B is null", new object[0]);
			return false;
		}
		Vector3 vector = gameObject.transform.position - gameObject2.transform.position;
		if (this.OnlyXZ)
		{
			vector.y = 0f;
		}
		float magnitude = vector.magnitude;
		if (magnitude <= this.Distance)
		{
			this.InRange.Invoke();
		}
		else
		{
			this.OutOfRange.Invoke();
		}
		return false;
	}

	// Token: 0x0400054D RID: 1357
	[Property]
	public float Distance;

	// Token: 0x0400054E RID: 1358
	[Property]
	public bool OnlyXZ = true;

	// Token: 0x0400054F RID: 1359
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x04000550 RID: 1360
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x04000551 RID: 1361
	[Trigger]
	public Trigger InRange = new Trigger();

	// Token: 0x04000552 RID: 1362
	[Trigger]
	public Trigger OutOfRange = new Trigger();
}
