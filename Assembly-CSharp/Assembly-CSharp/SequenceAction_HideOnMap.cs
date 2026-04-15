using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B3 RID: 179
[MenuItem(Path = "Actions/Hide On Map")]
public class SequenceAction_HideOnMap : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000496 RID: 1174 RVA: 0x000291FC File Offset: 0x000273FC
	[Entry]
	public void HideOnMap()
	{
		if (this.MapID == null)
		{
			Debug.LogError("MapID: " + this.MapID + " not found.", new object[0]);
		}
		else
		{
			Profile.Instance.EnableMapID(this.MapID, false);
			if (MapManager.Instance != null)
			{
				MapManager.Instance.HideOnMap(this.MapID);
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040004BA RID: 1210
	[Property]
	public string MapID = string.Empty;

	// Token: 0x040004BB RID: 1211
	[Trigger]
	public Trigger Finished = new Trigger();
}
