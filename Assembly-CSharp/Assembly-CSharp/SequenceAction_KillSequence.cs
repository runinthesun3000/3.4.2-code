using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B6 RID: 182
[MenuItem(Path = "Actions/Kill Sequence")]
public class SequenceAction_KillSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x060004DA RID: 1242 RVA: 0x00005792 File Offset: 0x00003992
	[Entry]
	public void Destroy()
	{
		if (base.Parent != null)
		{
			base.Parent.KillSequence();
		}
	}
}
