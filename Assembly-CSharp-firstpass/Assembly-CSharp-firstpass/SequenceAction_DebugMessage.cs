using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000FC RID: 252
[MenuItem(Path = "Actions/Print Debug Message")]
public class SequenceAction_DebugMessage : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000766 RID: 1894 RVA: 0x00009AEE File Offset: 0x00007CEE
	[Entry]
	public void Fire()
	{
		Debug.LogWarning(this.Text, new object[0]);
		this.Finished.Invoke();
	}

	// Token: 0x040004ED RID: 1261
	[Property]
	public string Text = string.Empty;

	// Token: 0x040004EE RID: 1262
	[Trigger]
	public Trigger Finished = new Trigger();
}
