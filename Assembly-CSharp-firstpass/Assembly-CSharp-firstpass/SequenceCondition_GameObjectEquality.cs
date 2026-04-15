using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000110 RID: 272
[MenuItem(Path = "Conditions/Game Object Equality")]
public class SequenceCondition_GameObjectEquality : Condition
{
	// Token: 0x060007A1 RID: 1953 RVA: 0x0002F824 File Offset: 0x0002DA24
	public override bool Update()
	{
		object value = this.A.Value;
		object value2 = this.B.Value;
		if (value != null && value2 != null)
		{
			GameObject gameObject = (GameObject)value;
			GameObject gameObject2 = (GameObject)value2;
			if (gameObject == gameObject2)
			{
				this.Check1.Invoke();
			}
			if (gameObject != gameObject2)
			{
				this.Check2.Invoke();
			}
		}
		else
		{
			global::EB.Debug.Log("Equality test failed, game object A or B is null - Parent:" + base.Parent.name, new object[0]);
		}
		return false;
	}

	// Token: 0x04000549 RID: 1353
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x0400054A RID: 1354
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x0400054B RID: 1355
	[Trigger(EditorName = "A == B")]
	public Trigger Check1 = new Trigger();

	// Token: 0x0400054C RID: 1356
	[Trigger(EditorName = "A != B")]
	public Trigger Check2 = new Trigger();
}
