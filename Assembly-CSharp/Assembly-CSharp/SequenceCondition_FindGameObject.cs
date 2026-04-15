using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000109 RID: 265
[MenuItem(Path = "Conditions/Find Game Object")]
public class SequenceCondition_FindGameObject : Condition
{
	// Token: 0x060005C7 RID: 1479 RVA: 0x0002EB10 File Offset: 0x0002CD10
	public override bool Update()
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(this._name))
		{
			GameObject gameObject = GameObject.Find(this._name);
			if (gameObject != null)
			{
				flag = true;
				this._gameObject.Value = gameObject;
			}
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040005F5 RID: 1525
	[Property]
	public string _name = string.Empty;

	// Token: 0x040005F6 RID: 1526
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _gameObject = new Variable();

	// Token: 0x040005F7 RID: 1527
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040005F8 RID: 1528
	[Trigger]
	public Trigger False = new Trigger();
}
