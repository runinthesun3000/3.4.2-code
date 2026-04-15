using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AB RID: 171
[MenuItem(Path = "Actions/Get Next Tutorial Sequence")]
public class SequenceAction_GetNextTutorialSequence : EB.Sequence.Runtime.Action
{
	// Token: 0x06000485 RID: 1157 RVA: 0x00028EF8 File Offset: 0x000270F8
	[Entry]
	public void Run()
	{
		this.LastCompletedTutorialId.Value = Profile.Instance.LastCompletedTutorialId;
		int num = Profile.Instance.LastCompletedTutorialId + 1;
		this.SequenceName.Value = "sequence_tutorial_" + num.ToString();
		this.TutorialCompleted.Value = (float)Convert.ToInt16(num > 16);
		TutorialManager.Instance.ActivateNextAvailableTutorial(num);
		this.Finished.Invoke();
	}

	// Token: 0x040004A6 RID: 1190
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable SequenceName = Variable.Null;

	// Token: 0x040004A7 RID: 1191
	[Variable(ExpectedType = typeof(int), Direction = Direction.Out)]
	public Variable LastCompletedTutorialId = Variable.Null;

	// Token: 0x040004A8 RID: 1192
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable TutorialCompleted = Variable.Null;

	// Token: 0x040004A9 RID: 1193
	[Trigger]
	public Trigger Finished = new Trigger();
}
