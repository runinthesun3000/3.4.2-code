using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200009E RID: 158
[MenuItem(Path = "Actions/Destroy Game Objects with Tag")]
public class SequenceAction_DestroyGameObjectsWithTag : EB.Sequence.Runtime.Action
{
	// Token: 0x06000461 RID: 1121 RVA: 0x000289DC File Offset: 0x00026BDC
	[Entry]
	public void Destroy()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.Tag))
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000481 RID: 1153
	[Property]
	public string Tag = string.Empty;

	// Token: 0x04000482 RID: 1154
	[Trigger]
	public Trigger Finished = new Trigger();
}
