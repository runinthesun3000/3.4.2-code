using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000DB RID: 219
[MenuItem(Path = "Actions/Set Map Race Difficulty")]
public class SequenceAction_SetMapRaceDifficulty : EB.Sequence.Runtime.Action
{
	// Token: 0x06000542 RID: 1346 RVA: 0x00005EAD File Offset: 0x000040AD
	[Entry]
	public void Set()
	{
		if (MapUI.Instance != null)
		{
			MapUI.Instance.SetDifficulty(this._difficulty);
		}
		this.Out.Invoke();
	}

	// Token: 0x0400054D RID: 1357
	[Property]
	public int _difficulty;

	// Token: 0x0400054E RID: 1358
	[Trigger]
	public Trigger Out = new Trigger();
}
