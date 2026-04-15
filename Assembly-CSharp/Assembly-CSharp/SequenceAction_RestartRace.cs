using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D1 RID: 209
[MenuItem(Path = "Actions/Restart Race")]
public class SequenceAction_RestartRace : EB.Sequence.Runtime.Action
{
	// Token: 0x0600052C RID: 1324 RVA: 0x00005C96 File Offset: 0x00003E96
	[Entry]
	public void Restart()
	{
		ScreenManager.Instance.CloseScreen("HudUI");
		Setup.Instance.Restart();
		this.Out.Invoke();
	}

	// Token: 0x04000530 RID: 1328
	[Trigger]
	public Trigger Out = new Trigger();
}
