using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BC RID: 188
[MenuItem(Path = "Actions/Load Main Scene")]
public class SequenceAction_LoadMainScene : EB.Sequence.Runtime.Action
{
	// Token: 0x060004EB RID: 1259 RVA: 0x0000586E File Offset: 0x00003A6E
	[Entry]
	public void LoadMainScene()
	{
		Setup.Instance.LoadMainScene();
		this.Finished.Invoke();
	}

	// Token: 0x040004EC RID: 1260
	[Trigger]
	public Trigger Finished = new Trigger();
}
