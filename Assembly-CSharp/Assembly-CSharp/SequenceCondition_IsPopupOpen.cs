using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000117 RID: 279
[MenuItem(Path = "Conditions/Is Popup Open")]
public class SequenceCondition_IsPopupOpen : Condition
{
	// Token: 0x060005EB RID: 1515 RVA: 0x0002F258 File Offset: 0x0002D458
	public override bool Update()
	{
		if (ScreenManager.Instance.IsPopupOpen(this.PopupName))
		{
			this.IsOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400062B RID: 1579
	[Property]
	public string PopupName = string.Empty;

	// Token: 0x0400062C RID: 1580
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x0400062D RID: 1581
	[Trigger]
	public Trigger IsOpen = new Trigger();

	// Token: 0x0400062E RID: 1582
	[Trigger]
	public Trigger IsNotOpen = new Trigger();
}
