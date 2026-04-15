using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E7 RID: 231
[MenuItem(Path = "Actions/Stop Animation")]
public class SequenceAction_StopAnimation : EB.Sequence.Runtime.Action
{
	// Token: 0x06000562 RID: 1378 RVA: 0x0002D4B0 File Offset: 0x0002B6B0
	[Entry]
	public void StopAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			if (this.animName != string.Empty)
			{
				if (gameObject.animation.GetClip(this.animName) != null)
				{
					gameObject.animation.Stop(this.animName);
				}
			}
			else
			{
				gameObject.animation.Stop();
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400057A RID: 1402
	[Property]
	public string animName = string.Empty;

	// Token: 0x0400057B RID: 1403
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400057C RID: 1404
	[Trigger]
	public Trigger Finished = new Trigger();
}
