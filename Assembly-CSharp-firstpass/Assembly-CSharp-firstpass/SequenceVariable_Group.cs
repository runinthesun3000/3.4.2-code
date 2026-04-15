using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000119 RID: 281
[MenuItem(Path = "Variables/Group", VariableType = typeof(GameObject))]
public class SequenceVariable_Group : Variable
{
	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0000A18D File Offset: 0x0000838D
	// (set) Token: 0x060007B8 RID: 1976 RVA: 0x0002FAE4 File Offset: 0x0002DCE4
	public override object Value
	{
		get
		{
			return this._items.ToArray();
		}
		set
		{
			if (value != null)
			{
				if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object obj in enumerable)
					{
						this._items.Add(obj);
					}
				}
				else
				{
					this._items.Add(value);
				}
			}
			else
			{
				this._items.Clear();
			}
		}
	}

	// Token: 0x04000564 RID: 1380
	private List<object> _items = new List<object>();
}
