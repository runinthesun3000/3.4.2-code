using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000148 RID: 328
[MenuItem(Path = "Variables/Hud Message", VariableType = typeof(SequenceEvent_HudMessage.HudMessageSETarget))]
public class SequenceVariable_HudMessage : Variable
{
	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06000660 RID: 1632 RVA: 0x00007251 File Offset: 0x00005451
	// (set) Token: 0x06000661 RID: 1633 RVA: 0x00007259 File Offset: 0x00005459
	public override object Value
	{
		get
		{
			return this._hudMessage;
		}
		set
		{
			this._hudMessage = (SequenceEvent_HudMessage.HudMessageSETarget)value;
		}
	}

	// Token: 0x040006C9 RID: 1737
	private SequenceEvent_HudMessage.HudMessageSETarget _hudMessage;
}
