using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010D RID: 269
[MenuItem(Path = "Conditions/Is Boss PinkSlip Expired")]
public class SequenceCondition_IsBossPinkSlipExpired : Condition
{
	// Token: 0x060005D2 RID: 1490 RVA: 0x0002EB78 File Offset: 0x0002CD78
	public override bool Update()
	{
		string text = string.Empty;
		List<string> raceIds = RaceDB.GetRaceIds((MapManager.Class)this._tier, RaceDB.RACE_MODE.BOSS_PINK_SLIP);
		if (raceIds != null && raceIds.Count > 0)
		{
			text = raceIds[0];
		}
		int bossPinkSlipExpiryTime = Profile.Instance.GetBossPinkSlipExpiryTime((MapManager.Class)this._tier);
		if (bossPinkSlipExpiryTime == Profile.BOSS_PINK_SLIP_DISABLED || bossPinkSlipExpiryTime == Profile.BOSS_PINK_SLIP_ENABLED || bossPinkSlipExpiryTime > Time.Now)
		{
			this.IsNotExpired.Invoke();
		}
		else
		{
			this.IsExpired.Invoke();
		}
		return !this.OnlyCheckOnce;
	}

	// Token: 0x04000602 RID: 1538
	[Property(MapTo = typeof(MapManager.Class))]
	public int _tier = 1;

	// Token: 0x04000603 RID: 1539
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x04000604 RID: 1540
	[Trigger]
	public Trigger IsExpired = new Trigger();

	// Token: 0x04000605 RID: 1541
	[Trigger]
	public Trigger IsNotExpired = new Trigger();
}
