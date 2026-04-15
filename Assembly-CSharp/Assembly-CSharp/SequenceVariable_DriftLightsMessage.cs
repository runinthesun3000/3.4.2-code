using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000145 RID: 325
[MenuItem(Path = "Variables/Drift Lights Message", VariableType = typeof(SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget))]
public class SequenceVariable_DriftLightsMessage : Variable
{
	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x06000657 RID: 1623 RVA: 0x0000720F File Offset: 0x0000540F
	// (set) Token: 0x06000658 RID: 1624 RVA: 0x00007217 File Offset: 0x00005417
	public override object Value
	{
		get
		{
			return this._DriftLightsMessage;
		}
		set
		{
			this._DriftLightsMessage = (SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget)value;
		}
	}

	// Token: 0x040006C6 RID: 1734
	private SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget _DriftLightsMessage;
}
