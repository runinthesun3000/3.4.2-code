using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D7 RID: 215
[MenuItem(Path = "Actions/Set Camera Lerp Time")]
public class SequenceAction_SetCameraLerpTime : EB.Sequence.Runtime.Action
{
	// Token: 0x0600053A RID: 1338 RVA: 0x00005E06 File Offset: 0x00004006
	[Entry]
	public void SetLerpTime()
	{
		DirectorInformation.LerpTime = this.LerpTime;
		this.Finish.Invoke();
	}

	// Token: 0x04000541 RID: 1345
	[Property]
	public float LerpTime = 1f;

	// Token: 0x04000542 RID: 1346
	[Trigger]
	public Trigger Finish = new Trigger();
}
