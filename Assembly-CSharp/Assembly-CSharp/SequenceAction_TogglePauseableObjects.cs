using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F0 RID: 240
[MenuItem(Path = "Actions/Toggle Pauseable Objects")]
public class SequenceAction_TogglePauseableObjects : EB.Sequence.Runtime.Action
{
	// Token: 0x0600057B RID: 1403 RVA: 0x000062E6 File Offset: 0x000044E6
	[Entry]
	public void Pause()
	{
		PauseManager.PauseAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
		this.Paused.Invoke();
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x00006303 File Offset: 0x00004503
	[Entry]
	public void Unpause()
	{
		PauseManager.ResumeAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		this.Unpaused.Invoke();
	}

	// Token: 0x04000593 RID: 1427
	[Trigger]
	public Trigger Paused = new Trigger();

	// Token: 0x04000594 RID: 1428
	[Trigger]
	public Trigger Unpaused = new Trigger();
}
