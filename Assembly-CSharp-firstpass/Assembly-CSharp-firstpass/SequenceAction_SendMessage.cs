using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000108 RID: 264
[MenuItem(Path = "Actions/Send Message")]
public class SequenceAction_SendMessage : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000789 RID: 1929 RVA: 0x0002F308 File Offset: 0x0002D508
	[Entry]
	public void Fire()
	{
		GameObject gameObject = (GameObject)this.target.Value;
		if (gameObject != null && this.arg.Value != null)
		{
			gameObject.SendMessage(this.functionName, this.arg.Value, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject != null)
		{
			gameObject.SendMessage(this.functionName, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject == null)
		{
			global::EB.Debug.LogWarning("GameObject is null at: " + this.ToString(), new object[0]);
		}
		else if (this.arg.Value == null)
		{
			global::EB.Debug.LogWarning("Argument is null at: " + this.ToString(), new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400051F RID: 1311
	[Property]
	public string functionName = string.Empty;

	// Token: 0x04000520 RID: 1312
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable target = Variable.Null;

	// Token: 0x04000521 RID: 1313
	[Variable]
	public Variable arg = Variable.Null;

	// Token: 0x04000522 RID: 1314
	[Trigger]
	public Trigger Finished = new Trigger();
}
