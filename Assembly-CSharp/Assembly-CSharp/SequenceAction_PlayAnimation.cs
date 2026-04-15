using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C9 RID: 201
[MenuItem(Path = "Actions/Play Animation")]
public class SequenceAction_PlayAnimation : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000510 RID: 1296 RVA: 0x0002AC6C File Offset: 0x00028E6C
	[Entry]
	public void PlayAnimation()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject != null)
		{
			if (this.animName != string.Empty)
			{
				if (gameObject.animation.GetClip(this.animName) != null)
				{
					gameObject.animation[this.animName].speed = this.speed;
					gameObject.animation.Play(this.animName);
				}
				else
				{
					global::EB.Debug.LogWarning("NO ANIMATION FOUND WITH NAME: " + this.animName, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("NO ANIMATION SPECIFIED", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("ANIMATION CANNOT BE PLAYED ON TARGET. TARGET DOES NOT EXIST.", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000503 RID: 1283
	[Property]
	public string animName = string.Empty;

	// Token: 0x04000504 RID: 1284
	[Property]
	public float speed = 1f;

	// Token: 0x04000505 RID: 1285
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000506 RID: 1286
	[Trigger]
	public Trigger Finished = new Trigger();
}
