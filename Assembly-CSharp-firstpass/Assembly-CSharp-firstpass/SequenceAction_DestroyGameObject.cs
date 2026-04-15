using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FD RID: 253
[MenuItem(Path = "Actions/Destroy GameObject")]
public class SequenceAction_DestroyGameObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000768 RID: 1896 RVA: 0x0002EAF4 File Offset: 0x0002CCF4
	[Entry]
	public void Destroy()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogWarning("No Target to destroy. Sequence: " + base.Parent.name, new object[0]);
			this.Out.Invoke();
			return;
		}
		global::UnityEngine.Object.Destroy(gameObject);
		this.Out.Invoke();
	}

	// Token: 0x040004EF RID: 1263
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040004F0 RID: 1264
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
