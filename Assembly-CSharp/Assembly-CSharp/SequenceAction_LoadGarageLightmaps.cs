using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BB RID: 187
[MenuItem(Path = "Actions/Load Garage Lightmaps")]
public class SequenceAction_LoadGarageLightmaps : EB.Sequence.Runtime.Action
{
	// Token: 0x060004E9 RID: 1257 RVA: 0x00005844 File Offset: 0x00003A44
	[Entry]
	public void LoadLightmaps()
	{
		LightmapController.Instance.LoadGarageLightMaps();
		this.Finished.Invoke();
	}

	// Token: 0x040004EB RID: 1259
	[Trigger]
	public Trigger Finished = new Trigger();
}
