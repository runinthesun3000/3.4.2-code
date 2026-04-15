using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200012C RID: 300
[MenuItem(Path = "Conditions/Player XP")]
public class SequenceCondition_PlayerXP : Condition
{
	// Token: 0x06000617 RID: 1559 RVA: 0x0002FBEC File Offset: 0x0002DDEC
	[Entry]
	public void CheckXP()
	{
		int xp = Profile.Instance.XP;
		global::EB.Debug.Log("XP = " + xp, new object[0]);
		if ((float)xp == this._amount)
		{
			global::UnityEngine.Debug.Log("Invoking Equals");
			this.Equal.Invoke();
		}
		else if ((float)xp < this._amount)
		{
			this.LessThanAmount.Invoke();
		}
		else if ((float)xp > this._amount)
		{
			this.GreaterThanAmount.Invoke();
		}
	}

	// Token: 0x04000677 RID: 1655
	[Property]
	public float _amount;

	// Token: 0x04000678 RID: 1656
	[Trigger]
	public Trigger Equal = new Trigger();

	// Token: 0x04000679 RID: 1657
	[Trigger]
	public Trigger GreaterThanAmount = new Trigger();

	// Token: 0x0400067A RID: 1658
	[Trigger]
	public Trigger LessThanAmount = new Trigger();
}
