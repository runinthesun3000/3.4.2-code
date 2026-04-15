using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000131 RID: 305
[MenuItem(Path = "Conditions/Tutorial Throttle In Green Zone")]
public class SequenceCondition_TutorialThrottleInGreenZone : Condition
{
	// Token: 0x06000621 RID: 1569 RVA: 0x00006E9D File Offset: 0x0000509D
	public override bool Update()
	{
		if (this.ThrottleInGreenZone())
		{
			this.InGreenZone.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x00030008 File Offset: 0x0002E208
	private bool ThrottleInGreenZone()
	{
		if (this._playerController == null)
		{
			this.Initialize();
			return false;
		}
		if (this._playerController.DriftThrottleInGreenZone)
		{
			this._totalTimeInGreenZone += Time.deltaTime;
			if (this._totalTimeInGreenZone >= this.TimeToStayInGreenZone)
			{
				this._totalTimeInGreenZone = 0f;
				return true;
			}
		}
		else
		{
			this._totalTimeInGreenZone = 0f;
		}
		return false;
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x00030080 File Offset: 0x0002E280
	private void Initialize()
	{
		if (this._playerController != null)
		{
			return;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerController = gameObject.GetComponentInChildren<PlayerController>();
		}
	}

	// Token: 0x04000691 RID: 1681
	[Trigger(EditorName = "In Green Zone")]
	public Trigger InGreenZone = new Trigger();

	// Token: 0x04000692 RID: 1682
	[Property]
	public float TimeToStayInGreenZone;

	// Token: 0x04000693 RID: 1683
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x04000694 RID: 1684
	private PlayerController _playerController;

	// Token: 0x04000695 RID: 1685
	private float _totalTimeInGreenZone;
}
