using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200014A RID: 330
[MenuItem(Path = "Variables/Player Car", VariableType = typeof(GameObject))]
public class SequenceVariable_PlayerCar : Variable
{
	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06000666 RID: 1638 RVA: 0x00030750 File Offset: 0x0002E950
	// (set) Token: 0x06000667 RID: 1639 RVA: 0x00007202 File Offset: 0x00005402
	public override object Value
	{
		get
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (!(gameObject != null))
			{
				global::EB.Debug.LogError("Cannot find LOCATOR_PLAYER", new object[0]);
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
