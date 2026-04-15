using System;
using EB;
using UnityEngine;

// Token: 0x02000074 RID: 116
public class CarGear : MonoBehaviour
{
	// Token: 0x0600035A RID: 858 RVA: 0x000044A2 File Offset: 0x000026A2
	public void CopyFrom(CarGear fromData)
	{
		this._transmissionEfficiency = fromData._transmissionEfficiency;
		this._flywheelShiftDelay = fromData._flywheelShiftDelay;
		this._gearRatio = fromData._gearRatio;
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x0600035B RID: 859 RVA: 0x000044C8 File Offset: 0x000026C8
	public int Gear
	{
		get
		{
			return this._gear;
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x0600035C RID: 860 RVA: 0x000044D0 File Offset: 0x000026D0
	public float TransmissionEfficiency
	{
		get
		{
			return this._transmissionEfficiency;
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x0600035D RID: 861 RVA: 0x000044D8 File Offset: 0x000026D8
	public float FlywheelShiftDelay
	{
		get
		{
			return this._flywheelShiftDelay - this._flywheelShiftDelayDecrease;
		}
	}

	// Token: 0x0600035E RID: 862 RVA: 0x000044E7 File Offset: 0x000026E7
	public int GetTotalGears()
	{
		return this._gearRatio.Length - 1;
	}

	// Token: 0x0600035F RID: 863 RVA: 0x000044F3 File Offset: 0x000026F3
	public void UpdateGearAutoShift(float rpm, float perfectShiftRPM, float acceleration, bool eBraking)
	{
		if (acceleration <= 0f && eBraking)
		{
			if (rpm < perfectShiftRPM - 100f)
			{
				this.ShiftDown(2);
			}
		}
		else if (rpm >= perfectShiftRPM)
		{
			this.ShiftUp();
		}
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0000452F File Offset: 0x0000272F
	public void UpgradeTransmissionEfficiency(float efficiencyMultiplier)
	{
		if (!this._transmissionUpgradeApplied)
		{
			this._transmissionUpgradeApplied = true;
			efficiencyMultiplier = Mathf.Max(1f, efficiencyMultiplier);
			this._transmissionEfficiency *= efficiencyMultiplier;
		}
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0000455E File Offset: 0x0000275E
	public int ShiftUp()
	{
		this._gear = Mathf.Clamp(this._gear + 1, 0, this.GetTotalGears());
		return this._gear;
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00004580 File Offset: 0x00002780
	public int ShiftDown(int minShift = 1)
	{
		this._gear = Mathf.Clamp(this._gear - 1, minShift, this.GetTotalGears());
		return this._gear;
	}

	// Token: 0x06000363 RID: 867 RVA: 0x000045A2 File Offset: 0x000027A2
	public void PutInNeutral()
	{
		this._gear = 0;
	}

	// Token: 0x06000364 RID: 868 RVA: 0x000045AB File Offset: 0x000027AB
	public float GetGearRatio(int gear)
	{
		if (gear < 0 || gear >= this._gearRatio.Length)
		{
			global::EB.Debug.LogError("The vehicle does not have gear " + gear, new object[0]);
		}
		return this._gearRatio[gear];
	}

	// Token: 0x06000365 RID: 869 RVA: 0x000210DC File Offset: 0x0001F2DC
	public float GetGearRatio()
	{
		if (this._gear < 0 || this._gear >= this._gearRatio.Length)
		{
			global::EB.Debug.LogError("The vehicle does not have gear " + this._gear, new object[0]);
		}
		return this._gearRatio[this._gear];
	}

	// Token: 0x06000366 RID: 870 RVA: 0x000045E5 File Offset: 0x000027E5
	public void UpgradeFlywheelShiftDelay(float flywheelShiftDelayDecrease)
	{
		this._flywheelShiftDelayDecrease = flywheelShiftDelayDecrease;
	}

	// Token: 0x0400034C RID: 844
	public float _transmissionEfficiency = 0.7f;

	// Token: 0x0400034D RID: 845
	public float _flywheelShiftDelay = 0.5f;

	// Token: 0x0400034E RID: 846
	public float[] _gearRatio = new float[7];

	// Token: 0x0400034F RID: 847
	private int _gear;

	// Token: 0x04000350 RID: 848
	private float _flywheelShiftDelayDecrease;

	// Token: 0x04000351 RID: 849
	private bool _transmissionUpgradeApplied;
}
