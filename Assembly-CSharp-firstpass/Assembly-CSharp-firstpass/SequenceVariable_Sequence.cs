using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011D RID: 285
[MenuItem(Path = "Variables/Sequence", VariableType = typeof(GameObject))]
public class SequenceVariable_Sequence : Variable
{
	// Token: 0x170000CE RID: 206
	// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0002FC2C File Offset: 0x0002DE2C
	// (set) Token: 0x060007C9 RID: 1993 RVA: 0x0000A2AA File Offset: 0x000084AA
	public override object Value
	{
		get
		{
			if (this.sequenceObject == null)
			{
				this.sequenceObject = GameObject.Find(this.SequenceId);
				if (this.sequenceObject == null)
				{
					global::EB.Debug.Log("SEQUENCEVARIABLE_SEQUENCE ERROR - CANNOT FIND SEQUENCE " + this.SequenceId, new object[0]);
					return null;
				}
			}
			return this.sequenceObject;
		}
		set
		{
			this.sequenceObject = (GameObject)value;
			this.SequenceId = this.sequenceObject.name;
		}
	}

	// Token: 0x0400056B RID: 1387
	[Property(Hint = "Sequence", NonEditable = true)]
	public string SequenceId = string.Empty;

	// Token: 0x0400056C RID: 1388
	private GameObject sequenceObject;
}
