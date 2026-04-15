using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000143 RID: 323
[MenuItem(Path = "Variables/AI Car", VariableType = typeof(GameObject))]
public class SequenceVariable_AICar : Variable
{
	// Token: 0x170000EF RID: 239
	// (get) Token: 0x06000651 RID: 1617 RVA: 0x000306B0 File Offset: 0x0002E8B0
	// (set) Token: 0x06000652 RID: 1618 RVA: 0x00007202 File Offset: 0x00005402
	public override object Value
	{
		get
		{
			GameObject gameObject = GameObject.Find("LOCATOR_AI");
			if (!(gameObject != null))
			{
				global::EB.Debug.LogError("Cannot find LOCATOR_AI", new object[0]);
				return null;
			}
			CarEngine componentInChildren = gameObject.GetComponentInChildren<CarEngine>();
			if (componentInChildren == null)
			{
				return null;
			}
			return componentInChildren.gameObject;
		}
		set
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
