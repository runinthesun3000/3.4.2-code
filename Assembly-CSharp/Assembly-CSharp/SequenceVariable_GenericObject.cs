using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000147 RID: 327
[MenuItem(Path = "Variables/Generic Object", VariableType = typeof(SequenceEvent_GenericGameEvent.GenericGameEventTarget))]
public class SequenceVariable_GenericObject : Variable
{
	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000723B File Offset: 0x0000543B
	// (set) Token: 0x0600065E RID: 1630 RVA: 0x00007243 File Offset: 0x00005443
	public override object Value
	{
		get
		{
			return this._genericObject;
		}
		set
		{
			this._genericObject = (SequenceEvent_GenericGameEvent.GenericGameEventTarget)value;
		}
	}

	// Token: 0x040006C8 RID: 1736
	private SequenceEvent_GenericGameEvent.GenericGameEventTarget _genericObject;
}
