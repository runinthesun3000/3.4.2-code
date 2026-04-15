using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000122 RID: 290
[MenuItem(Path = "Conditions/Is Unlocked")]
public class SequenceCondition_IsUnlocked : Condition
{
	// Token: 0x06000603 RID: 1539 RVA: 0x00006CE9 File Offset: 0x00004EE9
	public override bool Update()
	{
		if (UnlocksManager.Instance.IsUnlocked(this.unlock))
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x04000652 RID: 1618
	[Trigger(EditorName = "True")]
	public Trigger True = new Trigger();

	// Token: 0x04000653 RID: 1619
	[Trigger(EditorName = "False")]
	public Trigger False = new Trigger();

	// Token: 0x04000654 RID: 1620
	[Property]
	public string unlock = string.Empty;
}
