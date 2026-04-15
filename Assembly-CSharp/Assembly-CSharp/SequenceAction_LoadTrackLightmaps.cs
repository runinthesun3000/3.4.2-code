using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BF RID: 191
[MenuItem(Path = "Actions/Load Track Lightmaps")]
public class SequenceAction_LoadTrackLightmaps : EB.Sequence.Runtime.Action
{
	// Token: 0x060004F6 RID: 1270 RVA: 0x000058DB File Offset: 0x00003ADB
	[Entry]
	public void LoadLightmaps()
	{
		LightmapController.Instance.ResetLightMaps();
		this.Finished.Invoke();
	}

	// Token: 0x040004F4 RID: 1268
	[Trigger]
	public Trigger Finished = new Trigger();
}
