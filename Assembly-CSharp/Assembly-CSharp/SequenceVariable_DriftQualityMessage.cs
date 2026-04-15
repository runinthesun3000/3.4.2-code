using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000146 RID: 326
[MenuItem(Path = "Variables/Drift Quality Message", VariableType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget))]
public class SequenceVariable_DriftQualityMessage : Variable
{
	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x0600065A RID: 1626 RVA: 0x00007225 File Offset: 0x00005425
	// (set) Token: 0x0600065B RID: 1627 RVA: 0x0000722D File Offset: 0x0000542D
	public override object Value
	{
		get
		{
			return this._DriftQualityMessage;
		}
		set
		{
			this._DriftQualityMessage = (SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget)value;
		}
	}

	// Token: 0x040006C7 RID: 1735
	private SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget _DriftQualityMessage;
}
