using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011B RID: 283
[MenuItem(Path = "Conditions/Is Race Played")]
public class SequenceCondition_IsRacePlayed : Condition
{
	// Token: 0x060005F3 RID: 1523 RVA: 0x0002F46C File Offset: 0x0002D66C
	public override bool Update()
	{
		if (Profile.Instance != null)
		{
			bool flag = false;
			if (this._raceIDs != null)
			{
				if (this._checkForAny)
				{
					flag = this.CheckForAny();
				}
				else
				{
					flag = this.CheckForAll();
				}
			}
			if (flag)
			{
				this.Played.Invoke();
			}
			else
			{
				this.NotPlayed.Invoke();
			}
			return false;
		}
		return true;
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x0002F4D8 File Offset: 0x0002D6D8
	private bool CheckForAny()
	{
		for (int i = 0; i < this._raceIDs.Length; i++)
		{
			if (Profile.Instance.IsRacePlayed(this._raceIDs[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x0002F518 File Offset: 0x0002D718
	private bool CheckForAll()
	{
		for (int i = 0; i < this._raceIDs.Length; i++)
		{
			if (!Profile.Instance.IsRacePlayed(this._raceIDs[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400063C RID: 1596
	[Property]
	public string[] _raceIDs;

	// Token: 0x0400063D RID: 1597
	[Property]
	public bool _checkForAny;

	// Token: 0x0400063E RID: 1598
	[Trigger]
	public Trigger Played = new Trigger();

	// Token: 0x0400063F RID: 1599
	[Trigger]
	public Trigger NotPlayed = new Trigger();
}
