using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000118 RID: 280
[MenuItem(Path = "Conditions/Current Race Is Category")]
public class SequenceCondition_IsRaceCategory : Condition
{
	// Token: 0x060005ED RID: 1517 RVA: 0x0002F2B0 File Offset: 0x0002D4B0
	public override bool Update()
	{
		RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
		RaceDB.RACE_TYPE race_TYPE = RaceDB.RACE_TYPE.DRAG;
		if (this.CheckType)
		{
			race_TYPE = (RaceDB.RACE_TYPE)((int)Enum.Parse(typeof(RaceDB.RACE_TYPE), this.RaceType));
		}
		RaceDB.RACE_MODE race_MODE = RaceDB.RACE_MODE.STORY;
		if (this.CheckMode)
		{
			race_MODE = (RaceDB.RACE_MODE)((int)Enum.Parse(typeof(RaceDB.RACE_MODE), this.RaceMode));
		}
		bool flag = false;
		if (raceData != null)
		{
			if (this.CheckType && this.CheckMode)
			{
				flag = raceData.RaceType == race_TYPE && raceData.raceMode == race_MODE;
			}
			else if (this.CheckType)
			{
				flag = raceData.RaceType == race_TYPE;
			}
			else if (this.CheckMode)
			{
				flag = raceData.raceMode == race_MODE;
			}
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x0400062F RID: 1583
	[Property]
	public bool CheckType;

	// Token: 0x04000630 RID: 1584
	[Property]
	public string RaceType;

	// Token: 0x04000631 RID: 1585
	[Property]
	public bool CheckMode;

	// Token: 0x04000632 RID: 1586
	[Property]
	public string RaceMode = string.Empty;

	// Token: 0x04000633 RID: 1587
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x04000634 RID: 1588
	[Trigger]
	public Trigger False = new Trigger();
}
