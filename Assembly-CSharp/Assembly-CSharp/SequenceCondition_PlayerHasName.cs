using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x02000129 RID: 297
[MenuItem(Path = "Conditions/Player Has Name")]
public class SequenceCondition_PlayerHasName : Condition
{
	// Token: 0x06000611 RID: 1553 RVA: 0x0002FAA4 File Offset: 0x0002DCA4
	public override bool Update()
	{
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Named.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.Unnamed.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400066F RID: 1647
	[Trigger(EditorName = "Named")]
	public Trigger Named = new Trigger();

	// Token: 0x04000670 RID: 1648
	[Trigger(EditorName = "Unnamed")]
	public Trigger Unnamed = new Trigger();

	// Token: 0x04000671 RID: 1649
	[Property]
	public bool onlyTriggerOnce;
}
