using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EA RID: 234
[MenuItem(Path = "Actions/Take Results Photos")]
public class SequenceAction_TakeResultsPhotos : EB.Sequence.Runtime.Action
{
	// Token: 0x06000566 RID: 1382 RVA: 0x00006106 File Offset: 0x00004306
	[Entry]
	public void TakePlayerPhoto()
	{
		PhotoManager.Instance.TakePlayerRaceStartPhoto();
		if (Profile.Instance.LastCompletedTutorialId >= 16)
		{
			PhotoManager.Instance.TakeSharingPhoto();
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00006138 File Offset: 0x00004338
	[Entry]
	public void TakeAIPhoto()
	{
		PhotoManager.Instance.TakeAiRaceStartPhoto();
		this.Finished.Invoke();
	}

	// Token: 0x04000581 RID: 1409
	[Trigger]
	public Trigger Finished = new Trigger();
}
