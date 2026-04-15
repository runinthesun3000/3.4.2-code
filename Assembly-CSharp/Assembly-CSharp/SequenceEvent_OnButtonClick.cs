using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013D RID: 317
[MenuItem(Path = "Events/OnButtonClick")]
public class SequenceEvent_OnButtonClick : EB.Sequence.Runtime.Event
{
	// Token: 0x06000645 RID: 1605 RVA: 0x000305EC File Offset: 0x0002E7EC
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this.TutorialId) || this.TutorialId == text;
	}

	// Token: 0x040006C2 RID: 1730
	[Property]
	public string TutorialId = string.Empty;
}
