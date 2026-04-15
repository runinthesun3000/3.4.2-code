using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010E RID: 270
[MenuItem(Path = "Conditions/Is Class Complete")]
public class SequenceCondition_IsClassComplete : Condition
{
	// Token: 0x060005D4 RID: 1492 RVA: 0x0002EC10 File Offset: 0x0002CE10
	public override bool Update()
	{
		if (Profile.Instance != null)
		{
			if (Profile.Instance.IsRaceClassCompleted((MapManager.Class)this._mapClass, (RaceDB.RACE_MODE)this._raceMode))
			{
				this.Complete.Invoke();
			}
			else
			{
				this.NotComplete.Invoke();
			}
		}
		return false;
	}

	// Token: 0x04000606 RID: 1542
	[Property(MapTo = typeof(MapManager.Class))]
	public int _mapClass = 1;

	// Token: 0x04000607 RID: 1543
	[Property(MapTo = typeof(RaceDB.RACE_MODE))]
	public int _raceMode = 3;

	// Token: 0x04000608 RID: 1544
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x04000609 RID: 1545
	[Trigger]
	public Trigger NotComplete = new Trigger();
}
