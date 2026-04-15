using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000A4 RID: 164
[MenuItem(Path = "Actions/Fill Online Fuel")]
public class SequenceAction_FillOnlineFuel : EB.Sequence.Runtime.Action
{
	// Token: 0x06000472 RID: 1138 RVA: 0x00005053 File Offset: 0x00003253
	[Entry]
	public void Fill()
	{
		if (Profile.Instance != null)
		{
			Profile.Instance.RefillOnlineFuel();
		}
		this.Out.Invoke();
	}

	// Token: 0x04000492 RID: 1170
	[Trigger]
	public Trigger Out = new Trigger();
}
