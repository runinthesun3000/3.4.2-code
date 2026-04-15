using System;
using UnityEngine;

// Token: 0x0200007E RID: 126
public class CarWheels : MonoBehaviour
{
	// Token: 0x060003C5 RID: 965 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Update()
	{
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x000220A0 File Offset: 0x000202A0
	public void CopyFrom(CarWheels fromData)
	{
		this._WheelSlipRatioCurve = fromData._WheelSlipRatioCurve;
		this._frontWheelRadius = fromData._frontWheelRadius;
		this._backWheelRadius = fromData._backWheelRadius;
		this._frictionCoefficient = fromData._frictionCoefficient;
		this._wheelMass = fromData._wheelMass;
		this._carDifferential = fromData._carDifferential;
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x060003C8 RID: 968 RVA: 0x00004ABF File Offset: 0x00002CBF
	public float FrontWheelRadius
	{
		get
		{
			return this._frontWheelRadius;
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x060003C9 RID: 969 RVA: 0x00004AC7 File Offset: 0x00002CC7
	public float BackWheelRadius
	{
		get
		{
			return this._backWheelRadius;
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x060003CA RID: 970 RVA: 0x00004ACF File Offset: 0x00002CCF
	public float FrictionCoefficient
	{
		get
		{
			return this._frictionCoefficient + this._frictionCoefficientIncrease;
		}
	}

	// Token: 0x060003CB RID: 971 RVA: 0x00004ADE File Offset: 0x00002CDE
	public float GetSlipRatio(float longtitudinalForce)
	{
		return this._WheelSlipRatioCurve.Evaluate(longtitudinalForce);
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x060003CC RID: 972 RVA: 0x00004AEC File Offset: 0x00002CEC
	public CarWheels.CAR_DIFFERENTIAL Differential
	{
		get
		{
			return this._carDifferential;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x060003CD RID: 973 RVA: 0x00004AF4 File Offset: 0x00002CF4
	public float FrontWheelInertia
	{
		get
		{
			return this._frontWheelRadius * this._frontWheelRadius * this._wheelMass;
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x060003CE RID: 974 RVA: 0x00004B0A File Offset: 0x00002D0A
	public float BackWheelInertia
	{
		get
		{
			return this._backWheelRadius * this._backWheelRadius * this._wheelMass;
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x060003CF RID: 975 RVA: 0x00004B20 File Offset: 0x00002D20
	public float DifferentialWheelInertia
	{
		get
		{
			return (this._carDifferential != CarWheels.CAR_DIFFERENTIAL.BWD) ? this.FrontWheelInertia : this.BackWheelInertia;
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x060003D0 RID: 976 RVA: 0x00004B3F File Offset: 0x00002D3F
	public float DifferentialWheelRadius
	{
		get
		{
			return (this._carDifferential != CarWheels.CAR_DIFFERENTIAL.BWD) ? this._frontWheelRadius : this._backWheelRadius;
		}
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x00004B5E File Offset: 0x00002D5E
	public void UpgradeFrictionCoefficient(float frictionCoefficientIncrease)
	{
		if (this._frictionCoefficient + this._frictionCoefficientIncrease <= 0f)
		{
			return;
		}
		this._frictionCoefficientIncrease = frictionCoefficientIncrease;
	}

	// Token: 0x040003AA RID: 938
	public AnimationCurve _WheelSlipRatioCurve;

	// Token: 0x040003AB RID: 939
	public float _frontWheelRadius;

	// Token: 0x040003AC RID: 940
	public float _backWheelRadius;

	// Token: 0x040003AD RID: 941
	public float _frictionCoefficient;

	// Token: 0x040003AE RID: 942
	public float _wheelMass;

	// Token: 0x040003AF RID: 943
	public CarWheels.CAR_DIFFERENTIAL _carDifferential = CarWheels.CAR_DIFFERENTIAL.BWD;

	// Token: 0x040003B0 RID: 944
	private float _frictionCoefficientIncrease;

	// Token: 0x0200007F RID: 127
	public enum WHEELS
	{
		// Token: 0x040003B2 RID: 946
		FL,
		// Token: 0x040003B3 RID: 947
		FR,
		// Token: 0x040003B4 RID: 948
		RL,
		// Token: 0x040003B5 RID: 949
		RR,
		// Token: 0x040003B6 RID: 950
		COUNT
	}

	// Token: 0x02000080 RID: 128
	public enum CAR_DIFFERENTIAL
	{
		// Token: 0x040003B8 RID: 952
		FWD,
		// Token: 0x040003B9 RID: 953
		BWD,
		// Token: 0x040003BA RID: 954
		AWD,
		// Token: 0x040003BB RID: 955
		COUNT
	}
}
