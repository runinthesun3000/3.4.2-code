using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011A RID: 282
[MenuItem(Path = "Conditions/Current Race Is RaceId")]
public class SequenceCondition_IsRaceId : Condition
{
	// Token: 0x060005F1 RID: 1521 RVA: 0x0002F3F8 File Offset: 0x0002D5F8
	public override bool Update()
	{
		if (RaceManager.Instance.RaceData != null && RaceManager.Instance.RaceData.raceID.Equals(this.RaceId))
		{
			this.IsRaceId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotRaceId.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000638 RID: 1592
	[Property]
	public string RaceId = string.Empty;

	// Token: 0x04000639 RID: 1593
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x0400063A RID: 1594
	[Trigger]
	public Trigger IsRaceId = new Trigger();

	// Token: 0x0400063B RID: 1595
	[Trigger]
	public Trigger IsNotRaceId = new Trigger();
}
