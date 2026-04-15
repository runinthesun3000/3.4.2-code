using System;
using UnityEngine;

// Token: 0x0200007D RID: 125
public class CarWeight : MonoBehaviour
{
	// Token: 0x060003B0 RID: 944 RVA: 0x00021E60 File Offset: 0x00020060
	private void Start()
	{
		this._wheelBase = this._cgToFrontAxleDistance + this._cgToRearAxleDistance;
		this._frontEquilibriumWeightRatio = this._cgToFrontAxleDistance / (this._cgToFrontAxleDistance + this._cgToRearAxleDistance);
		this._rearEquilibriumWeightRatio = 1f - this._frontEquilibriumWeightRatio;
		this.VerifyWheelSpecs();
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x00021EB4 File Offset: 0x000200B4
	public void CopyFrom(CarWeight fromData)
	{
		this._mass = fromData._mass;
		this._cgToFrontAxleDistance = fromData._cgToFrontAxleDistance;
		this._cgToRearAxleDistance = fromData._cgToRearAxleDistance;
		this._cgHeight = fromData._cgHeight;
		this._maxPitchWeightShiftAngle = fromData._maxPitchWeightShiftAngle;
		this._maxRollWeightShiftAngle = fromData._maxRollWeightShiftAngle;
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x060003B2 RID: 946 RVA: 0x000049BE File Offset: 0x00002BBE
	public float CGToFrontWheelDistance
	{
		get
		{
			return this._cgToFrontAxleDistance;
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x060003B3 RID: 947 RVA: 0x000049C6 File Offset: 0x00002BC6
	public float CGToRearWheelDistance
	{
		get
		{
			return this._cgToRearAxleDistance;
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x060003B4 RID: 948 RVA: 0x000049CE File Offset: 0x00002BCE
	public float WheelBase
	{
		get
		{
			return this._wheelBase;
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x060003B5 RID: 949 RVA: 0x000049D6 File Offset: 0x00002BD6
	public float TotalWeightInKg
	{
		get
		{
			return this._mass - this._massDecrease;
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x060003B6 RID: 950 RVA: 0x000049E5 File Offset: 0x00002BE5
	public float TotalWeightInPlb
	{
		get
		{
			return this.TotalWeightInKg * 2.20462251f;
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x060003B7 RID: 951 RVA: 0x000049F3 File Offset: 0x00002BF3
	public float StockWeightInKg
	{
		get
		{
			return this._mass;
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x060003B8 RID: 952 RVA: 0x000049FB File Offset: 0x00002BFB
	public float WeightDecreaseInKg
	{
		get
		{
			return this._massDecrease;
		}
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x00004A03 File Offset: 0x00002C03
	public void GetPitchWeightInKg(float acceleration, ref float frontWeight, ref float rearWeight)
	{
		this.GetPitchWeightInKg(acceleration, ref frontWeight, ref rearWeight, false);
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00021F0C File Offset: 0x0002010C
	public void GetPitchWeightInKg(float acceleration, ref float frontWeight, ref float rearWeight, bool clampNegWeightToZero)
	{
		float num = 1f / (this._cgToRearAxleDistance + this._cgToFrontAxleDistance);
		frontWeight = this._cgToFrontAxleDistance * num * this.TotalWeightInKg - this._cgHeight * num * this.TotalWeightInKg * acceleration;
		rearWeight = this._cgToRearAxleDistance * num * this.TotalWeightInKg + this._cgHeight * num * this.TotalWeightInKg * acceleration;
		if (clampNegWeightToZero && frontWeight < 0f)
		{
			frontWeight = 0f;
		}
		if (clampNegWeightToZero && rearWeight < 0f)
		{
			rearWeight = 0f;
		}
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00021FA8 File Offset: 0x000201A8
	public float GetCarPitchAngle(float acceleration)
	{
		float num = 0f;
		float num2 = 0f;
		this.GetPitchWeightRatio(acceleration, ref num, ref num2);
		return -(num2 - this._rearEquilibriumWeightRatio) * Mathf.Clamp(this._maxPitchWeightShiftAngle - this._maxPitchWeightShiftAngleDecrease, 0f, this.MAX_PITCH_WEIGHT_SHIFT_ANGLE) / this._maxPitchWeightShiftRatio;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00004A0F File Offset: 0x00002C0F
	public float GetCarPitchAngleFromWeightRatio(float ratio)
	{
		return -(ratio - this._rearEquilibriumWeightRatio) * Mathf.Clamp(this._maxPitchWeightShiftAngle - this._maxPitchWeightShiftAngleDecrease, 0f, this.MAX_PITCH_WEIGHT_SHIFT_ANGLE) / this._maxPitchWeightShiftRatio;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00021FFC File Offset: 0x000201FC
	public void GetPitchWeightRatio(float acceleration, ref float frontWeightRatio, ref float rearWeightRatio)
	{
		this.GetPitchWeightInKg(acceleration, ref frontWeightRatio, ref rearWeightRatio);
		float num = 1f / this.TotalWeightInKg;
		frontWeightRatio *= num;
		rearWeightRatio *= num;
	}

	// Token: 0x060003BE RID: 958 RVA: 0x00004A3F File Offset: 0x00002C3F
	public float GetCarRollAngle(float normalizedLateralTorque)
	{
		return Mathf.Lerp(0f, this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease, normalizedLateralTorque);
	}

	// Token: 0x060003BF RID: 959 RVA: 0x00004A59 File Offset: 0x00002C59
	public float GetCarRollWeightRatioFromAngle(float angle)
	{
		return this._sideEquilibriumWeightRatio + angle * this._maxRollWeightShiftRatio / (this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease);
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00004A78 File Offset: 0x00002C78
	public float GetCarRollAngleFromWeightRatio(float ratio)
	{
		return (ratio - this._sideEquilibriumWeightRatio) * (this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease) / this._maxRollWeightShiftRatio;
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0002202C File Offset: 0x0002022C
	private void VerifyWheelSpecs()
	{
		if (this._wheelBase == 0f)
		{
			Debug.LogError("_cgToFrontAxleDistance or _cgToRearAxleDistance isn't set for the wheels");
		}
		if (this._maxPitchWeightShiftRatio == 0f)
		{
			Debug.LogError("_maxPitchWeightShiftRatio isn't set for the wheels");
		}
		if (this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease == 0f || this._maxRollWeightShiftRatio == 0f)
		{
			Debug.LogError("_maxRollWeightShiftAngle or _maxRollWeightShiftRatio isn't set for the wheels");
		}
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00004A97 File Offset: 0x00002C97
	public void UpgradeWeight(float massDecrease)
	{
		this._massDecrease = massDecrease;
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x00004AA0 File Offset: 0x00002CA0
	public void UpgradeMaxWeightShiftAngle(float maxPitchWeightShiftAngleDecrease, float maxRollWeightShiftAngleDecrease)
	{
		this._maxPitchWeightShiftAngleDecrease = maxPitchWeightShiftAngleDecrease;
		this._maxRollWeightShiftAngleDecrease = maxRollWeightShiftAngleDecrease;
	}

	// Token: 0x0400039A RID: 922
	public float _mass;

	// Token: 0x0400039B RID: 923
	public float _cgToFrontAxleDistance;

	// Token: 0x0400039C RID: 924
	public float _cgToRearAxleDistance;

	// Token: 0x0400039D RID: 925
	public float _cgHeight;

	// Token: 0x0400039E RID: 926
	public float _maxPitchWeightShiftAngle;

	// Token: 0x0400039F RID: 927
	public float _maxRollWeightShiftAngle;

	// Token: 0x040003A0 RID: 928
	private float MAX_PITCH_WEIGHT_SHIFT_ANGLE = 10f;

	// Token: 0x040003A1 RID: 929
	private float _maxPitchWeightShiftRatio = 3.5f;

	// Token: 0x040003A2 RID: 930
	private float _maxRollWeightShiftRatio = 4f;

	// Token: 0x040003A3 RID: 931
	private float _frontEquilibriumWeightRatio = 0.5f;

	// Token: 0x040003A4 RID: 932
	private float _rearEquilibriumWeightRatio = 0.5f;

	// Token: 0x040003A5 RID: 933
	private float _sideEquilibriumWeightRatio = 0.5f;

	// Token: 0x040003A6 RID: 934
	private float _wheelBase;

	// Token: 0x040003A7 RID: 935
	private float _massDecrease;

	// Token: 0x040003A8 RID: 936
	private float _maxPitchWeightShiftAngleDecrease;

	// Token: 0x040003A9 RID: 937
	private float _maxRollWeightShiftAngleDecrease;
}
