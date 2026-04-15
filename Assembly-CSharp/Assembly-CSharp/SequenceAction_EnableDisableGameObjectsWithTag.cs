using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000A0 RID: 160
[MenuItem(Path = "Actions/Enable or Disable Game Objects with Tag")]
public class SequenceAction_EnableDisableGameObjectsWithTag : EB.Sequence.Runtime.Action
{
	// Token: 0x06000466 RID: 1126 RVA: 0x00028B58 File Offset: 0x00026D58
	[Entry]
	public void Enable()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			gameObject.SetActiveRecursively(true);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x00028B9C File Offset: 0x00026D9C
	[Entry]
	public void Disable()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			gameObject.SetActiveRecursively(false);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000486 RID: 1158
	[Property]
	public string Tag = string.Empty;

	// Token: 0x04000487 RID: 1159
	[Trigger]
	public Trigger Finished = new Trigger();
}
