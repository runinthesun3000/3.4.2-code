using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000123 RID: 291
[MenuItem(Path = "Conditions/Language Selected")]
public class SequenceCondition_LanguageSelected : Condition
{
	// Token: 0x06000605 RID: 1541 RVA: 0x0002F810 File Offset: 0x0002DA10
	public override bool Update()
	{
		if (Profile.Instance.Language == Language.Unknown)
		{
			this.LanguageNotSelected.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.LanguageSelected.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000655 RID: 1621
	[Trigger(EditorName = "Language Selected")]
	public Trigger LanguageSelected = new Trigger();

	// Token: 0x04000656 RID: 1622
	[Trigger(EditorName = "Language Not Selected")]
	public Trigger LanguageNotSelected = new Trigger();

	// Token: 0x04000657 RID: 1623
	[Property]
	public bool onlyTriggerOnce;
}
