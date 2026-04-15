using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000101 RID: 257
[MenuItem(Path = "Actions/Tutorial Set Last Complete")]
public class SequenceAction_TutorialSetLastComplete : EB.Sequence.Runtime.Action
{
	// Token: 0x060005B7 RID: 1463 RVA: 0x0000666A File Offset: 0x0000486A
	[Entry]
	public void In()
	{
		this._tutorialId = Mathf.Clamp(this._tutorialId, 0, 16);
		Profile.Instance.LastCompletedTutorialId = this._tutorialId;
		this.Out.Invoke();
	}

	// Token: 0x040005E1 RID: 1505
	[Property]
	public int _tutorialId;

	// Token: 0x040005E2 RID: 1506
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
