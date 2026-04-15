using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C6 RID: 198
[MenuItem(Path = "Actions/Open Results Immediate")]
public class SequenceAction_OpenResultsImmediate : EB.Sequence.Runtime.Action
{
	// Token: 0x06000509 RID: 1289 RVA: 0x0002AAD4 File Offset: 0x00028CD4
	[Entry]
	public void Open()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("PreResultsUI");
		if (screen != null)
		{
			screen.SendMessage("OpenResultsUIImmediate");
		}
		this.Out.Invoke();
	}

	// Token: 0x040004FD RID: 1277
	[Trigger]
	public Trigger Out = new Trigger();
}
