using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000116 RID: 278
[MenuItem(Path = "Conditions/Is Player Redlining")]
public class SequenceCondition_IsPlayerRedlining : Condition
{
	// Token: 0x060005E5 RID: 1509 RVA: 0x00006ADF File Offset: 0x00004CDF
	[Entry]
	public void Start()
	{
		this._doCheck = true;
		this.Activate();
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x00006AEF File Offset: 0x00004CEF
	[Entry]
	public void End()
	{
		this._doCheck = false;
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x0002F170 File Offset: 0x0002D370
	public override bool Update()
	{
		if (this._playerEngine == null)
		{
			return false;
		}
		if (this.PlayerStartedRace() && this._playerEngine.RPM > this._playerEngine.PerfectShiftRPM && this._playerEngine.Gear < this._playerEngine.CarGear.GetTotalGears())
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return this._doCheck;
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0002F1F8 File Offset: 0x0002D3F8
	public override bool Activate()
	{
		this._playerEngine = null;
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerEngine = gameObject.GetComponentInChildren<CarEngine>();
		}
		if (this._playerEngine == null)
		{
			global::EB.Debug.LogError("IsPlayerRedlining: Cannot find Player Car Engine!", new object[0]);
			return false;
		}
		return base.Activate();
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x00006AF8 File Offset: 0x00004CF8
	private bool PlayerStartedRace()
	{
		return RaceManager.Instance != null && RaceManager.Instance.LocalPlayerController != null && RaceManager.Instance.LocalPlayerController.RaceState == PlayerController.RACE_STATE.STARTED;
	}

	// Token: 0x04000627 RID: 1575
	[Trigger(EditorName = "True")]
	public Trigger True = new Trigger();

	// Token: 0x04000628 RID: 1576
	[Trigger(EditorName = "False")]
	public Trigger False = new Trigger();

	// Token: 0x04000629 RID: 1577
	private bool _doCheck;

	// Token: 0x0400062A RID: 1578
	private CarEngine _playerEngine;
}
