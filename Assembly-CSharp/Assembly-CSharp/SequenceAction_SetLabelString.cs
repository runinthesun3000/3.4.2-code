using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D9 RID: 217
[MenuItem(Path = "Actions/Set Label String")]
public class SequenceAction_SetLabelString : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600053E RID: 1342 RVA: 0x0002BF08 File Offset: 0x0002A108
	[Entry]
	public void Set()
	{
		GameObject gameObject = GameObject.Find(this.ParentName);
		if (gameObject != null)
		{
			UIUtils.SetLabelContents(gameObject, this.LabelName, this.StringId);
		}
		this.Out.Invoke();
	}

	// Token: 0x04000543 RID: 1347
	[Property]
	public string StringId = string.Empty;

	// Token: 0x04000544 RID: 1348
	[Property]
	public string ParentName = string.Empty;

	// Token: 0x04000545 RID: 1349
	[Property]
	public string LabelName = string.Empty;

	// Token: 0x04000546 RID: 1350
	[Trigger]
	public Trigger Out = new Trigger();
}
