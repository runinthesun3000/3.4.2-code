using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013E RID: 318
[MenuItem(Path = "Events/OnButtonPressed")]
public class SequenceEvent_OnButtonPressed : EB.Sequence.Runtime.Event
{
	// Token: 0x06000647 RID: 1607 RVA: 0x00030620 File Offset: 0x0002E820
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this.TutorialId) || this.TutorialId == text;
	}

	// Token: 0x040006C3 RID: 1731
	[Property]
	public string TutorialId = string.Empty;
}
