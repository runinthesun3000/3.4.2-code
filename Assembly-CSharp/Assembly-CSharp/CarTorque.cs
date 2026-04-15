using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200007A RID: 122
public class CarTorque : MonoBehaviour
{
	// Token: 0x06000390 RID: 912 RVA: 0x00004827 File Offset: 0x00002A27
	private void Awake()
	{
		this.Initialize();
	}

	// Token: 0x06000391 RID: 913 RVA: 0x00021A74 File Offset: 0x0001FC74
	public void Initialize()
	{
		int length = Enum.GetValues(typeof(CarTorque.TORQUE_UPGRADE_TYPE)).Length;
		for (int i = 0; i < length; i++)
		{
			float num = 0f;
			if (this._torqueUpgradeIncreaseList.TryGetValue((CarTorque.TORQUE_UPGRADE_TYPE)i, out num))
			{
				this._torqueUpgradeIncreaseList[(CarTorque.TORQUE_UPGRADE_TYPE)i] = 0f;
			}
			else
			{
				this._torqueUpgradeIncreaseList.Add((CarTorque.TORQUE_UPGRADE_TYPE)i, 0f);
			}
		}
	}

	// Token: 0x06000392 RID: 914 RVA: 0x00021AE8 File Offset: 0x0001FCE8
	public void CopyFrom(CarTorque fromData)
	{
		this._torqueCurve = fromData._torqueCurve;
		this._engineBrakingCurve = fromData._engineBrakingCurve;
		this._minRPM = fromData._minRPM;
		this._redZone = fromData._redZone;
		this._maxRPM = fromData._maxRPM;
		this._maxDisplayedRPM = fromData._maxDisplayedRPM;
		this._minRevRPM = fromData._minRevRPM;
		this._maxRevRPM = fromData._maxRevRPM;
		this._revRPMIncAmount = fromData._revRPMIncAmount;
		this._perfectShiftRPM = fromData._perfectShiftRPM;
		this._aspirationType = fromData._aspirationType;
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0000482F File Offset: 0x00002A2F
	public float GetTorqueInNm(float rpm)
	{
		return (this._torqueUpgradeIncrease + this._torqueCurve.Evaluate(rpm)) * 1.356f;
	}

	// Token: 0x06000394 RID: 916 RVA: 0x0000484A File Offset: 0x00002A4A
	public float GetTorqueInLbFt(float rpm)
	{
		return this._torqueUpgradeIncrease + this._torqueCurve.Evaluate(rpm);
	}

	// Token: 0x06000395 RID: 917 RVA: 0x0000485F File Offset: 0x00002A5F
	public float GetStockTorqueInLbFt(float rpm)
	{
		return this._torqueCurve.Evaluate(rpm);
	}

	// Token: 0x06000396 RID: 918 RVA: 0x0000486D File Offset: 0x00002A6D
	public float GetTorqueUpgradeIncrease()
	{
		return this._torqueUpgradeIncrease;
	}

	// Token: 0x06000397 RID: 919 RVA: 0x00004875 File Offset: 0x00002A75
	public float GetHP(float rpm)
	{
		return this._torqueCurve.Evaluate(rpm) * rpm / 5252f;
	}

	// Token: 0x06000398 RID: 920 RVA: 0x0000488B File Offset: 0x00002A8B
	public float GetHPInKw(float rpm)
	{
		return this._torqueCurve.Evaluate(rpm) * rpm / 5252f * 0.735f;
	}

	// Token: 0x06000399 RID: 921 RVA: 0x000048A7 File Offset: 0x00002AA7
	public float GetHPForTorque(float rpm, float torque)
	{
		return torque * rpm / 5252f;
	}

	// Token: 0x0600039A RID: 922 RVA: 0x000048B2 File Offset: 0x00002AB2
	public float GetHPForTorqueInKw(float rpm, float torque)
	{
		return torque * rpm / 5252f * 0.735f;
	}

	// Token: 0x0600039B RID: 923 RVA: 0x000048C3 File Offset: 0x00002AC3
	public float GetEngineBrakingForceInLbFt(float rpm)
	{
		return (!this._engineBrakingForceOn) ? 0f : this._engineBrakingCurve.Evaluate(rpm);
	}

	// Token: 0x0600039C RID: 924 RVA: 0x000048E6 File Offset: 0x00002AE6
	public float GetEngineBrakingInNm(float rpm)
	{
		return (!this._engineBrakingForceOn) ? 0f : (this._engineBrakingCurve.Evaluate(rpm) * 1.356f);
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x0600039D RID: 925 RVA: 0x0000490F File Offset: 0x00002B0F
	public float MinRevRPM
	{
		get
		{
			return this._minRevRPM;
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x0600039E RID: 926 RVA: 0x00004917 File Offset: 0x00002B17
	public float MaxRevRPM
	{
		get
		{
			return this._maxRevRPM;
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x0600039F RID: 927 RVA: 0x0000491F File Offset: 0x00002B1F
	public float RevRPMIncAmount
	{
		get
		{
			return this._revRPMIncAmount;
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060003A0 RID: 928 RVA: 0x00004927 File Offset: 0x00002B27
	public float MinRPM
	{
		get
		{
			return this._minRPM;
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000492F File Offset: 0x00002B2F
	public float MaxRPM
	{
		get
		{
			return this._maxRPM;
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060003A2 RID: 930 RVA: 0x00004937 File Offset: 0x00002B37
	public float MaxDisplayedRPM
	{
		get
		{
			return this._maxDisplayedRPM;
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000493F File Offset: 0x00002B3F
	public float RedZone
	{
		get
		{
			return this._redZone + this._redZoneIncrease;
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000494E File Offset: 0x00002B4E
	public float ShiftWindowPercentage
	{
		get
		{
			return this._shiftWindowPercentage + this._shiftWindowPercentageIncrease;
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060003A5 RID: 933 RVA: 0x0000495D File Offset: 0x00002B5D
	public float StartShiftWindowPercentage
	{
		get
		{
			return this._startShiftWindowPercentage + this._startShiftWindowPercentageIncrease;
		}
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x0000496C File Offset: 0x00002B6C
	public void ToggleEngineBrakingForce(bool engineBrakingForceOn)
	{
		this._engineBrakingForceOn = engineBrakingForceOn;
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x00021B7C File Offset: 0x0001FD7C
	public bool IsPerfectShift(float rpm, int gear)
	{
		if (gear == 0)
		{
			return rpm > this._perfectShiftRPM[gear] - this.StartShiftWindowPercentage * this._perfectShiftRPM[gear] && rpm < this._perfectShiftRPM[gear] + this.StartShiftWindowPercentage * this._perfectShiftRPM[gear];
		}
		return rpm > this._perfectShiftRPM[gear] - this.ShiftWindowPercentage * this._perfectShiftRPM[gear] && rpm < this._perfectShiftRPM[gear] + this.ShiftWindowPercentage * this._perfectShiftRPM[gear];
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x00021C10 File Offset: 0x0001FE10
	public float GetQuarterMile(float carWeight)
	{
		float num = 0f;
		for (int i = 0; i < this._perfectShiftRPM.Length; i++)
		{
			num += this._perfectShiftRPM[i];
		}
		float num2 = num / (float)this._perfectShiftRPM.Length;
		return Mathf.Pow(carWeight / this.GetHP(num2), 0.333333343f) * 6.269f;
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x00004975 File Offset: 0x00002B75
	public float PerfectShiftRPM(int gear)
	{
		if (gear < this._perfectShiftRPM.Length)
		{
			return this._perfectShiftRPM[gear];
		}
		Debug.LogError("Perfect shift rpm is not initialized");
		return 0f;
	}

	// Token: 0x060003AA RID: 938 RVA: 0x00021C6C File Offset: 0x0001FE6C
	public void CalculatePerfectShiftRPM(CarGear carGear, float rpmIncrement, float gearTimesTorqueDiffIncrement, float gearTimesTorqueMaxDifference)
	{
		this._perfectShiftRPM = new float[carGear.GetTotalGears() + 1];
		this._perfectShiftRPM[0] = this.RedZone / 2f;
		this._perfectShiftRPM[carGear.GetTotalGears()] = this._maxRPM;
		for (int i = 1; i < carGear.GetTotalGears(); i++)
		{
			bool flag = false;
			for (float num = 1f; num < gearTimesTorqueMaxDifference; num += gearTimesTorqueDiffIncrement)
			{
				float gearRatio = carGear.GetGearRatio(i);
				float gearRatio2 = carGear.GetGearRatio(i + 1);
				for (float num2 = 3500f; num2 < this._maxRPM; num2 += rpmIncrement)
				{
					float torqueInLbFt = this.GetTorqueInLbFt(num2);
					for (float num3 = 3500f; num3 < this._maxRPM; num3 += rpmIncrement)
					{
						float torqueInLbFt2 = this.GetTorqueInLbFt(num3);
						if (Mathf.Abs(torqueInLbFt * gearRatio - torqueInLbFt2 * gearRatio2) < num)
						{
							this._perfectShiftRPM[i] = num2;
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				Debug.LogWarning("Perfect shift RPM cannot be calculated for Gear " + i);
			}
		}
	}

	// Token: 0x060003AB RID: 939 RVA: 0x0000499D File Offset: 0x00002B9D
	public void UpgradeRedZone(float redZoneIncrease)
	{
		this._redZoneIncrease = redZoneIncrease;
	}

	// Token: 0x060003AC RID: 940 RVA: 0x00021DA0 File Offset: 0x0001FFA0
	public void UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE torqueUpgradeType, float torque)
	{
		this._torqueUpgradeIncreaseList[torqueUpgradeType] = torque;
		int length = Enum.GetValues(typeof(CarTorque.TORQUE_UPGRADE_TYPE)).Length;
		this._torqueUpgradeIncrease = 0f;
		for (int i = 0; i < length; i++)
		{
			this._torqueUpgradeIncrease += this._torqueUpgradeIncreaseList[(CarTorque.TORQUE_UPGRADE_TYPE)i];
		}
	}

	// Token: 0x060003AD RID: 941 RVA: 0x000049A6 File Offset: 0x00002BA6
	public void UpgradeShiftWindow(float shiftWindowPercentageIncrease, float startShiftWindowPercentageIncrease)
	{
		this._shiftWindowPercentageIncrease = shiftWindowPercentageIncrease;
		this._startShiftWindowPercentageIncrease = startShiftWindowPercentageIncrease;
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x060003AE RID: 942 RVA: 0x000049B6 File Offset: 0x00002BB6
	public CarTorque.ASPIRATION_TYPE Aspiration
	{
		get
		{
			return this._aspirationType;
		}
	}

	// Token: 0x0400037D RID: 893
	public AnimationCurve _torqueCurve;

	// Token: 0x0400037E RID: 894
	public AnimationCurve _engineBrakingCurve;

	// Token: 0x0400037F RID: 895
	public float _minRPM;

	// Token: 0x04000380 RID: 896
	public float _redZone;

	// Token: 0x04000381 RID: 897
	public float _maxRPM;

	// Token: 0x04000382 RID: 898
	public float _maxDisplayedRPM;

	// Token: 0x04000383 RID: 899
	public float _minRevRPM;

	// Token: 0x04000384 RID: 900
	public float _maxRevRPM;

	// Token: 0x04000385 RID: 901
	public float _revRPMIncAmount;

	// Token: 0x04000386 RID: 902
	public float[] _perfectShiftRPM;

	// Token: 0x04000387 RID: 903
	public CarTorque.ASPIRATION_TYPE _aspirationType;

	// Token: 0x04000388 RID: 904
	private float _torqueUpgradeIncrease;

	// Token: 0x04000389 RID: 905
	private float _redZoneIncrease;

	// Token: 0x0400038A RID: 906
	private float _shiftWindowPercentage = 0.05f;

	// Token: 0x0400038B RID: 907
	private float _startShiftWindowPercentage = 0.05f;

	// Token: 0x0400038C RID: 908
	private float _shiftWindowPercentageIncrease;

	// Token: 0x0400038D RID: 909
	private float _startShiftWindowPercentageIncrease;

	// Token: 0x0400038E RID: 910
	private bool _engineBrakingForceOn = true;

	// Token: 0x0400038F RID: 911
	private Dictionary<CarTorque.TORQUE_UPGRADE_TYPE, float> _torqueUpgradeIncreaseList = new Dictionary<CarTorque.TORQUE_UPGRADE_TYPE, float>();

	// Token: 0x0200007B RID: 123
	public enum TORQUE_UPGRADE_TYPE
	{
		// Token: 0x04000391 RID: 913
		ENGINE,
		// Token: 0x04000392 RID: 914
		INTAKE,
		// Token: 0x04000393 RID: 915
		EXHAUST,
		// Token: 0x04000394 RID: 916
		NOS,
		// Token: 0x04000395 RID: 917
		BOOST
	}

	// Token: 0x0200007C RID: 124
	public enum ASPIRATION_TYPE
	{
		// Token: 0x04000397 RID: 919
		NORMAL,
		// Token: 0x04000398 RID: 920
		TURBO_CHARGED,
		// Token: 0x04000399 RID: 921
		SUPER_CHARGED
	}
}
