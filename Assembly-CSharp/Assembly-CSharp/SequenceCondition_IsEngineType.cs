using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000110 RID: 272
[MenuItem(Path = "Conditions/Is Engine Type")]
public class SequenceCondition_IsEngineType : Condition
{
	// Token: 0x060005D8 RID: 1496 RVA: 0x0002ED44 File Offset: 0x0002CF44
	public override bool Update()
	{
		if (RaceManager.Instance.PlayerCarRecipe != null)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceManager.Instance.PlayerCarRecipe.hash);
			if (carMetaData != null)
			{
				if (carMetaData.engineType == 0)
				{
					this.Import.Invoke();
				}
				else if (carMetaData.engineType == 1)
				{
					this.Muscle.Invoke();
				}
			}
			else
			{
				Debug.LogError("MetaData is null in SequenceCondition_IsEngineType", new object[0]);
			}
		}
		else
		{
			Debug.LogError("Canot retrieve PlayerCarRecipe from RaceManager for SequenceCondition_IsEngineType", new object[0]);
		}
		return false;
	}

	// Token: 0x0400060E RID: 1550
	[Trigger]
	public Trigger Import = new Trigger();

	// Token: 0x0400060F RID: 1551
	[Trigger]
	public Trigger Muscle = new Trigger();
}
