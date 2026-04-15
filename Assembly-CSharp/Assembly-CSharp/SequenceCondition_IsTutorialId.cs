using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000121 RID: 289
[MenuItem(Path = "Conditions/Is Tutorial Id")]
public class SequenceCondition_IsTutorialId : Condition
{
	// Token: 0x06000601 RID: 1537 RVA: 0x0002F77C File Offset: 0x0002D97C
	public override bool Update()
	{
		bool flag = false;
		if (Profile.Instance.LastCompletedTutorialId < 16)
		{
			foreach (int num in this.TutorialIDs)
			{
				if (TutorialManager.Instance.CurrentTutorialId == num)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			this.IsTutorialId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotTutorialId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400064E RID: 1614
	[Property]
	public int[] TutorialIDs = new int[1];

	// Token: 0x0400064F RID: 1615
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x04000650 RID: 1616
	[Trigger]
	public Trigger IsTutorialId = new Trigger();

	// Token: 0x04000651 RID: 1617
	[Trigger]
	public Trigger IsNotTutorialId = new Trigger();
}
