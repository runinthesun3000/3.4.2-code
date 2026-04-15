using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D8 RID: 216
[MenuItem(Path = "Actions/Set Intro Done")]
public class SequenceAction_SetIntroDone : EB.Sequence.Runtime.Action
{
	// Token: 0x0600053C RID: 1340 RVA: 0x00005E1E File Offset: 0x0000401E
	[Entry]
	public void Done()
	{
		Setup.Instance.introDone = true;
	}
}
