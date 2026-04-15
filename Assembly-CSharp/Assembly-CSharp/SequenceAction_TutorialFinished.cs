using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F9 RID: 249
[MenuItem(Path = "Actions/Tutorial Finished")]
public class SequenceAction_TutorialFinished : EB.Sequence.Runtime.Action
{
	// Token: 0x0600059D RID: 1437 RVA: 0x0000646B File Offset: 0x0000466B
	[Entry]
	public void In()
	{
		Profile.Instance.LastCompletedTutorialId = Profile.Instance.LastCompletedTutorialId + 1;
		this.Out.Invoke();
	}

	// Token: 0x040005CB RID: 1483
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
