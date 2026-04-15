using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x02000144 RID: 324
[MenuItem(Path = "Variables/Boss PinkSlip Popup Message", VariableType = typeof(string))]
public class SequenceVariable_BossPinkSlipPopupMessage : Variable
{
	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06000654 RID: 1620 RVA: 0x00030704 File Offset: 0x0002E904
	// (set) Token: 0x06000655 RID: 1621 RVA: 0x00007202 File Offset: 0x00005402
	public override object Value
	{
		get
		{
			return Localizer.Format("ID_UI_PINK_SLIP_CLASS_" + ((int)Profile.Instance.GetLastCompletedStoryClass()).ToString(), new object[] { Hub.Instance.LoginManager.LocalUser.Name });
		}
		set
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
