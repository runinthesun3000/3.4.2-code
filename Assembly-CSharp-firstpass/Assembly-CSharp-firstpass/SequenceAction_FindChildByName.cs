using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FE RID: 254
[MenuItem(Path = "Actions/Find Child By Name")]
public class SequenceAction_FindChildByName : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600076A RID: 1898 RVA: 0x0002EB5C File Offset: 0x0002CD5C
	[Entry]
	public void In()
	{
		GameObject value = this.Parent.GetValue<GameObject>();
		if (value != null)
		{
			this.Child.Value = Util.GetObjectExactMatch(this.Parent.GetValue<GameObject>(), this.Name);
		}
		this.Out.Invoke();
	}

	// Token: 0x040004F1 RID: 1265
	[Variable(ExpectedType = typeof(GameObject))]
	public new Variable Parent = new Variable();

	// Token: 0x040004F2 RID: 1266
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Child = new Variable();

	// Token: 0x040004F3 RID: 1267
	[Property]
	public string Name = string.Empty;

	// Token: 0x040004F4 RID: 1268
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
