using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014B RID: 331
[MenuItem(Path = "Variables/Player Stat", VariableType = typeof(float))]
public class SequenceVariable_PlayerStat : Variable
{
	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000669 RID: 1641 RVA: 0x00007294 File Offset: 0x00005494
	public override object Value
	{
		get
		{
			if (StatManager.Instance != null)
			{
				return StatManager.Instance.GetStat((StatManager.STAT_TYPE)this._statType);
			}
			return null;
		}
	}

	// Token: 0x040006CA RID: 1738
	[Property(MapTo = typeof(StatManager.STAT_TYPE))]
	public int _statType = 2;
}
