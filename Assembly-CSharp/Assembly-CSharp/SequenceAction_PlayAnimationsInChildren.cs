using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CB RID: 203
[MenuItem(Path = "Actions/Play Animations In Children")]
public class SequenceAction_PlayAnimationsInChildren : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000514 RID: 1300 RVA: 0x0002B0D4 File Offset: 0x000292D4
	[Entry]
	public void PlayAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			foreach (Animation animation in gameObject.GetComponentsInChildren<Animation>())
			{
				if (animation.GetClipCount() > 0)
				{
					animation.Play();
				}
			}
		}
		else
		{
			global::EB.Debug.LogWarning("ANIMATION CANNOT BE PLAYED ON TARGET. TARGET DOES NOT EXIST.", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400050D RID: 1293
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400050E RID: 1294
	[Trigger]
	public Trigger Finished = new Trigger();
}
