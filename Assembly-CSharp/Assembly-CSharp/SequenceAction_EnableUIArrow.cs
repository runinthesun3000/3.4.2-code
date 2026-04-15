using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000132 RID: 306
[MenuItem(Path = "Actions/Enable UI Arrow")]
public class SequenceAction_EnableUIArrow : EB.Sequence.Runtime.Action
{
	// Token: 0x06000625 RID: 1573 RVA: 0x00006EEB File Offset: 0x000050EB
	public override void Dispose()
	{
		if (this.show && this.autoHide)
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, false);
		}
		base.Dispose();
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x00006F1A File Offset: 0x0000511A
	[Entry]
	public void Process()
	{
		if (this.show)
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, true);
		}
		else
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, false);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000696 RID: 1686
	[Property]
	public string tutorialId;

	// Token: 0x04000697 RID: 1687
	[Property]
	public bool show = true;

	// Token: 0x04000698 RID: 1688
	[Property]
	public bool autoHide = true;

	// Token: 0x04000699 RID: 1689
	[Trigger]
	public Trigger Finished = new Trigger();
}
