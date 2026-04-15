using System;
using UnityEngine;

// Token: 0x0200006D RID: 109
public class CarBrake : MonoBehaviour
{
	// Token: 0x060002CA RID: 714 RVA: 0x00003DDC File Offset: 0x00001FDC
	public void CopyFrom(CarBrake fromData)
	{
		this._breakTorque = fromData._breakTorque;
		this._eBreakTorque = fromData._eBreakTorque;
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x060002CB RID: 715 RVA: 0x00003DF6 File Offset: 0x00001FF6
	public float BrakeTorqueInNm
	{
		get
		{
			return this._breakTorque * 1.356f;
		}
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060002CC RID: 716 RVA: 0x00003E04 File Offset: 0x00002004
	public float BrakeTorqueInLbFt
	{
		get
		{
			return this._breakTorque;
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060002CD RID: 717 RVA: 0x00003E0C File Offset: 0x0000200C
	public float EBrakeTorqueInNm
	{
		get
		{
			return this._eBreakTorque * 1.356f;
		}
	}

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x060002CE RID: 718 RVA: 0x00003E1A File Offset: 0x0000201A
	public float EBrakeTorqueInLbFt
	{
		get
		{
			return this._eBreakTorque;
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060002CF RID: 719 RVA: 0x00003E22 File Offset: 0x00002022
	public float EBrakeMultiplierPercentageDecrease
	{
		get
		{
			return this._eBrakeMultiplierPercentageDecrease;
		}
	}

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x060002D0 RID: 720 RVA: 0x00003E2A File Offset: 0x0000202A
	public float DriftGreenWindowPercentageIncrease
	{
		get
		{
			return this._driftGreenWindowPercentageIncrease;
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x060002D1 RID: 721 RVA: 0x00003E32 File Offset: 0x00002032
	public float DriftEBrakeDecPercentage
	{
		get
		{
			return this._driftEBrakeDecPercentage;
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x060002D2 RID: 722 RVA: 0x00003E3A File Offset: 0x0000203A
	public float LaunchBrakingForceDecPercentage
	{
		get
		{
			return this._launchBrakingForceDecPercentage;
		}
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00003E42 File Offset: 0x00002042
	public void UpgradeEBrakeMultiplier(float eBrakeMultiplierPercentageDecrease)
	{
		this._eBrakeMultiplierPercentageDecrease = eBrakeMultiplierPercentageDecrease;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00003E4B File Offset: 0x0000204B
	public void UpgradeDriftGreenWindow(float driftGreenWindowPercentageIncrease)
	{
		this._driftGreenWindowPercentageIncrease = driftGreenWindowPercentageIncrease;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00003E54 File Offset: 0x00002054
	public void UpgradeDriftEBrakeDecPercentage(float driftEBrakeDecPercentage)
	{
		this._driftEBrakeDecPercentage = driftEBrakeDecPercentage;
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00003E5D File Offset: 0x0000205D
	public void UpgradeLaunchBrakingForceDecPercentage(float launchBrakingForceDecPercentage)
	{
		this._launchBrakingForceDecPercentage = launchBrakingForceDecPercentage;
	}

	// Token: 0x040002CF RID: 719
	public float _breakTorque;

	// Token: 0x040002D0 RID: 720
	public float _eBreakTorque;

	// Token: 0x040002D1 RID: 721
	private float _eBrakeMultiplierPercentageDecrease;

	// Token: 0x040002D2 RID: 722
	private float _driftGreenWindowPercentageIncrease;

	// Token: 0x040002D3 RID: 723
	private float _driftEBrakeDecPercentage;

	// Token: 0x040002D4 RID: 724
	private float _launchBrakingForceDecPercentage;
}
