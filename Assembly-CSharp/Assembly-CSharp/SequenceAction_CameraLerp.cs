using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000098 RID: 152
[MenuItem(Path = "Actions/Camera Lerp")]
public class SequenceAction_CameraLerp : EB.Sequence.Runtime.Action
{
	// Token: 0x06000450 RID: 1104 RVA: 0x00004E42 File Offset: 0x00003042
	[Entry]
	public void Enable()
	{
		DirectorInformation.LerpToNextCamera = true;
		Component.Activate(null, "OnCameraLerp", typeof(SequenceEvent_GameEvent));
		this.Finished.Invoke();
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x00004E6A File Offset: 0x0000306A
	[Entry]
	public void Disable()
	{
		DirectorInformation.LerpToNextCamera = false;
		this.Finished.Invoke();
	}

	// Token: 0x0400046E RID: 1134
	[Trigger]
	public Trigger Finished = new Trigger();
}
