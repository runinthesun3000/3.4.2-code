using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000115 RID: 277
[MenuItem(Path = "Conditions/Is Player Ahead?")]
public class SequenceCondition_IsPlayerAhead : Condition
{
	// Token: 0x060005E3 RID: 1507 RVA: 0x0002EFE0 File Offset: 0x0002D1E0
	public override bool Update()
	{
		this.distanceThreshold = Tuning.Instance.CameraDistanceThreshold;
		this.reallyWinningThreshold = this.distanceThreshold * Tuning.Instance.ThresholdsForReallyWinning;
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		GameObject gameObject2 = GameObject.Find("LOCATOR_AI");
		float num = 0f;
		float num2 = 0f;
		DirectorInformation.RaceState currentRaceState = DirectorInformation.CurrentRaceState;
		Trigger trigger = this.Check3;
		if (gameObject != null)
		{
			CarController componentInChildren = gameObject.GetComponentInChildren<CarController>();
			if (componentInChildren != null && componentInChildren.enabled)
			{
				num = componentInChildren.DistanceTravelled;
				if (gameObject2 != null)
				{
					CarController componentInChildren2 = gameObject2.GetComponentInChildren<CarController>();
					if (!(componentInChildren2 != null))
					{
						this.Check3.Invoke();
						return false;
					}
					num2 = componentInChildren2.DistanceTravelled;
				}
			}
		}
		if (num >= num2)
		{
			if (num - num2 > this.reallyWinningThreshold)
			{
				DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.REALLY_WINNING;
				trigger = this.Check1;
			}
			else if (num - num2 > this.distanceThreshold)
			{
				DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.WINNING;
				trigger = this.Check2;
			}
			else
			{
				DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.NECK_WINNING;
				trigger = this.Check3;
			}
		}
		else if (num2 - num > this.reallyWinningThreshold)
		{
			DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.REALLY_LOSING;
			trigger = this.Check6;
		}
		else if (num2 - num > this.distanceThreshold)
		{
			DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.LOSING;
			trigger = this.Check5;
		}
		else
		{
			DirectorInformation.CurrentRaceState = DirectorInformation.RaceState.NECK_LOSING;
			trigger = this.Check4;
		}
		trigger.Invoke();
		return false;
	}

	// Token: 0x0400061F RID: 1567
	private float distanceThreshold;

	// Token: 0x04000620 RID: 1568
	private float reallyWinningThreshold;

	// Token: 0x04000621 RID: 1569
	[Trigger(EditorName = "Really Winning")]
	public Trigger Check1 = new Trigger();

	// Token: 0x04000622 RID: 1570
	[Trigger(EditorName = "Winning")]
	public Trigger Check2 = new Trigger();

	// Token: 0x04000623 RID: 1571
	[Trigger(EditorName = "Neck & Neck Winning")]
	public Trigger Check3 = new Trigger();

	// Token: 0x04000624 RID: 1572
	[Trigger(EditorName = "Neck & Neck Losing")]
	public Trigger Check4 = new Trigger();

	// Token: 0x04000625 RID: 1573
	[Trigger(EditorName = "Losing")]
	public Trigger Check5 = new Trigger();

	// Token: 0x04000626 RID: 1574
	[Trigger(EditorName = "Really Losing")]
	public Trigger Check6 = new Trigger();
}
