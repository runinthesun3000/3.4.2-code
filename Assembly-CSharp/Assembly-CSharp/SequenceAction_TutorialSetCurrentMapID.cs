using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000100 RID: 256
[MenuItem(Path = "Actions/Tutorial Set Current Map ID")]
public class SequenceAction_TutorialSetCurrentMapID : EB.Sequence.Runtime.Action
{
	// Token: 0x060005B5 RID: 1461 RVA: 0x00006625 File Offset: 0x00004825
	[Entry]
	public void SetMapID()
	{
		if (this._mapID != string.Empty)
		{
			Profile.Instance.CurrentMapId = this._mapID;
		}
		this.Done.Invoke();
	}

	// Token: 0x040005DF RID: 1503
	[Trigger(EditorName = "Done")]
	public Trigger Done = new Trigger();

	// Token: 0x040005E0 RID: 1504
	[Property]
	public string _mapID = string.Empty;
}
