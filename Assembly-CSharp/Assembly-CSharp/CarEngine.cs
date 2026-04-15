using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200006F RID: 111
public class CarEngine : MonoBehaviour
{
	// Token: 0x060002DE RID: 734 RVA: 0x00003EAF File Offset: 0x000020AF
	private void Awake()
	{
		this.GeneralModulateEngineVolume = 1f;
		this.DistanceModulateEngineVolume = 1f;
		this.Initialize();
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0001EEBC File Offset: 0x0001D0BC
	private void Start()
	{
		this._soundEngine.ToggleMute(!this._engineON);
		this._initialForwardDirection = base.transform.forward;
		this._normalizedInitialForwardDirection = this._initialForwardDirection.normalized;
		this._currentForwardDirection = base.transform.forward;
		if (base.transform.parent != null)
		{
			this._isAI = base.transform.parent.tag == "AI";
		}
		if (!this._isAI || !RenderQualitySettings.IsSlowDevice())
		{
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(Assets.Load("Bundles/cars/VehicleEngine/CarAudio"));
			gameObject.transform.parent = base.transform;
			this._carAudio = gameObject.GetComponent<CarAudio>();
		}
		if (this._carAudio != null)
		{
			this._carAudio.AI = this._isAI;
		}
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0001EFB0 File Offset: 0x0001D1B0
	public void Initialize()
	{
		this._carDifferential = Util.GetObject(base.gameObject, "CarDifferential", true).GetComponent<CarDifferential>();
		this._carGear = Util.GetObject(base.gameObject, "CarGear", true).GetComponent<CarGear>();
		this._carTorque = Util.GetObject(base.gameObject, "CarTorque", true).GetComponent<CarTorque>();
		this._carWeight = Util.GetObject(base.gameObject, "CarWeight", true).GetComponent<CarWeight>();
		this._carWheels = Util.GetObject(base.gameObject, "CarWheels", true).GetComponent<CarWheels>();
		this._carBrake = Util.GetObject(base.gameObject, "CarBrake", true).GetComponent<CarBrake>();
		this._carSuspension = Util.GetObject(base.gameObject, "CarSuspension", true).GetComponent<CarSuspension>();
		this._carNOS = Util.GetObject(base.gameObject, "CarNOS", true).GetComponent<CarNOS>();
		this._carBody = Util.GetObject(base.gameObject, "Body", true);
		this._wheels[CarEngine.PART_SPOT.FRONT_LEFT] = Util.GetObject(base.gameObject, "Wheel_FL", true);
		this._wheels[CarEngine.PART_SPOT.FRONT_RIGHT] = Util.GetObject(base.gameObject, "Wheel_FR", true);
		this._wheels[CarEngine.PART_SPOT.REAR_LEFT] = Util.GetObject(base.gameObject, "Wheel_RL", true);
		this._wheels[CarEngine.PART_SPOT.REAR_RIGHT] = Util.GetObject(base.gameObject, "Wheel_RR", true);
		this._wheels_a[CarEngine.PART_SPOT.FRONT_LEFT] = Util.GetObject(base.gameObject, "Wheel_FL_a", true);
		this._wheels_a[CarEngine.PART_SPOT.FRONT_RIGHT] = Util.GetObject(base.gameObject, "Wheel_FR_a", true);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_LEFT] = Util.GetObject(base.gameObject, "Brake_FL", true);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_RIGHT] = Util.GetObject(base.gameObject, "Brake_FR", true);
		this._modelObject = Util.GetObjectExactMatch(base.gameObject, "Model");
		this.DRAG_CONSTANT = 0.425700039f;
		this.ROLLING_RESISTANCE_CONSTANT = 30f * this.DRAG_CONSTANT;
		this._carSuspension.Initialize();
		this._carGear.PutInNeutral();
		this._turnCircleCenter = base.gameObject.transform.localPosition;
		this._soundEngine = base.GetComponent<RevEngineModel>();
		this.ToggleEngineOn(false);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0001F210 File Offset: 0x0001D410
	public void SetupEngineUpgrades(CarDB.Recipe recipe, bool ignoreAudio)
	{
		CarEngineUpgrade component = base.gameObject.GetComponent<CarEngineUpgrade>();
		if (component == null)
		{
			return;
		}
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			component.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, recipe.GetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i), this, (!ignoreAudio) ? this._soundEngine : null);
		}
		if (!ignoreAudio)
		{
			if (recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE) == -1)
			{
				this._soundEngine.Initialize(this._soundEngine._defaultEngineSoundModFileName, this._soundEngine._defaultMaxVolume);
			}
			this._soundEngine.ToggleMute(true);
		}
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
	public void SetEliteModifiers(CarDB.Recipe recipe)
	{
		if (recipe.IsCurrentlyElite())
		{
			float num = Tuning.Instance.EliteCarTransmissionUpgradePct[(int)recipe.CarClass];
			this._carGear.UpgradeTransmissionEfficiency(num);
		}
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x0001F2F8 File Offset: 0x0001D4F8
	private void Update()
	{
		if (this._engineON && global::UnityEngine.Time.deltaTime != 0f)
		{
			this.UpdateEngine(global::UnityEngine.Time.deltaTime);
			this._soundEngine.Volume = this._soundEngine.MaxVolume * this.GeneralModulateEngineVolume * this.DistanceModulateEngineVolume;
		}
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x0001F350 File Offset: 0x0001D550
	public void UpdateEngine(float deltaTime)
	{
		this.UpdateDragForce();
		this.UpdateRollingResistance();
		this.UpdateTractionForce();
		this.UpdateBrakingForce();
		this.UpdateAcceleration();
		this.UpdateGear();
		this.UpdateFlywheel(deltaTime);
		this.UpdateDrift(deltaTime);
		this._velocity += deltaTime * this._acceleration;
		if (this.GetForwardMagnitude(this._velocity) < 0f)
		{
			this._braking = false;
			this._superBraking = false;
			this._eBraking = false;
			this._velocity = Vector3.zero;
			if (this._revving)
			{
				this.ToggleAdditionalBrakingForce(false);
				this._skidding = false;
			}
		}
		this.UpdateWheels(deltaTime);
		this.UpdateCarPosition(deltaTime);
		this.UpdateCarOrientation();
		this.UpdateSuspension(deltaTime);
		this.UpdateCorneringForces(deltaTime);
		this.UpdateRPM();
		float num = (this._rpm - this._carTorque.MinRPM) / (this._carTorque.MaxRPM - this._carTorque.MinRPM);
		if (this._soundEngine)
		{
			this._soundEngine.RPM = num;
			this._soundEngine.Gear = this._carGear.Gear;
			this._soundEngine.Velocity = this.GetForwardMagnitude(this._velocity);
			this._soundEngine.Throttle = (float)((!this._braking) ? 1 : 0);
		}
		if (!this._isAI && this._carAudio != null)
		{
			this._carAudio.RPM = num;
			this._carAudio.LoopingAudio(CarAudio.LoopingAudioType.kRevLimiter, this.RPM > this.RPMRedZone);
		}
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00003ECD File Offset: 0x000020CD
	public void SetDriftPivot()
	{
		this._modelObject = Util.GetObjectExactMatch(base.gameObject, "DriftPivot");
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x060002E7 RID: 743 RVA: 0x00003EEE File Offset: 0x000020EE
	// (set) Token: 0x060002E6 RID: 742 RVA: 0x00003EE5 File Offset: 0x000020E5
	public bool AutoShift
	{
		get
		{
			return this._autoShift;
		}
		set
		{
			this._autoShift = value;
		}
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x060002E9 RID: 745 RVA: 0x00003EFF File Offset: 0x000020FF
	// (set) Token: 0x060002E8 RID: 744 RVA: 0x00003EF6 File Offset: 0x000020F6
	public Vector3 TurnExitPosition
	{
		get
		{
			return this._turnExitPosition;
		}
		set
		{
			this._turnExitPosition = value;
		}
	}

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x060002EB RID: 747 RVA: 0x00003F10 File Offset: 0x00002110
	// (set) Token: 0x060002EA RID: 746 RVA: 0x00003F07 File Offset: 0x00002107
	public float WheelTurnAngle
	{
		get
		{
			return this._wheelTurnAngle;
		}
		set
		{
			this._wheelTurnAngle = value;
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060002ED RID: 749 RVA: 0x00003F21 File Offset: 0x00002121
	// (set) Token: 0x060002EC RID: 748 RVA: 0x00003F18 File Offset: 0x00002118
	public Vector3 StartingDriftPosition
	{
		get
		{
			return this._startingDriftPosition;
		}
		set
		{
			this._startingDriftPosition = value;
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060002EF RID: 751 RVA: 0x00003F32 File Offset: 0x00002132
	// (set) Token: 0x060002EE RID: 750 RVA: 0x00003F29 File Offset: 0x00002129
	public float TurnRadius
	{
		get
		{
			return this._turnRadius;
		}
		set
		{
			this._turnRadius = value;
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060002F1 RID: 753 RVA: 0x00003F43 File Offset: 0x00002143
	// (set) Token: 0x060002F0 RID: 752 RVA: 0x00003F3A File Offset: 0x0000213A
	public float YawExaggerationAmount
	{
		get
		{
			return this._yawExaggerationAmount;
		}
		set
		{
			this._yawExaggerationAmount = value;
		}
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x060002F3 RID: 755 RVA: 0x00003F54 File Offset: 0x00002154
	// (set) Token: 0x060002F2 RID: 754 RVA: 0x00003F4B File Offset: 0x0000214B
	public float RollExaggerationAmount
	{
		get
		{
			return this._rollExaggerationAmount;
		}
		set
		{
			this._rollExaggerationAmount = value;
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x060002F5 RID: 757 RVA: 0x00003F65 File Offset: 0x00002165
	// (set) Token: 0x060002F4 RID: 756 RVA: 0x00003F5C File Offset: 0x0000215C
	public float FrontWheelExaggerationAmount
	{
		get
		{
			return this._frontWheelExaggerationAmount;
		}
		set
		{
			this._frontWheelExaggerationAmount = value;
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x060002F6 RID: 758 RVA: 0x00003F6D File Offset: 0x0000216D
	public float DefaultYawExaggerationAmount
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x060002F7 RID: 759 RVA: 0x00003F74 File Offset: 0x00002174
	public float Acceleration
	{
		get
		{
			return this.GetForwardMagnitude(this._acceleration);
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x060002F8 RID: 760 RVA: 0x00003F82 File Offset: 0x00002182
	public float Speed
	{
		get
		{
			return (!this._revving) ? this.GetForwardMagnitude(this._velocity) : 0f;
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x060002F9 RID: 761 RVA: 0x00003FA5 File Offset: 0x000021A5
	public float RPM
	{
		get
		{
			return this._rpm;
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x060002FA RID: 762 RVA: 0x00003FAD File Offset: 0x000021AD
	public float RPMRedZone
	{
		get
		{
			return this._carTorque.RedZone;
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060002FB RID: 763 RVA: 0x00003FBA File Offset: 0x000021BA
	public float Torque
	{
		get
		{
			return this._carTorque.GetTorqueInNm(this._rpm);
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060002FC RID: 764 RVA: 0x00003FCD File Offset: 0x000021CD
	public CarTorque CarTorque
	{
		get
		{
			return this._carTorque;
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060002FD RID: 765 RVA: 0x00003FD5 File Offset: 0x000021D5
	public CarGear CarGear
	{
		get
		{
			return this._carGear;
		}
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060002FE RID: 766 RVA: 0x00003FDD File Offset: 0x000021DD
	public CarWeight CarWeight
	{
		get
		{
			return this._carWeight;
		}
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060002FF RID: 767 RVA: 0x00003FE5 File Offset: 0x000021E5
	public CarBrake CarBrake
	{
		get
		{
			return this._carBrake;
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06000300 RID: 768 RVA: 0x00003FED File Offset: 0x000021ED
	public CarWheels CarWheels
	{
		get
		{
			return this._carWheels;
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000301 RID: 769 RVA: 0x00003FF5 File Offset: 0x000021F5
	public CarSuspension CarSuspension
	{
		get
		{
			return this._carSuspension;
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06000302 RID: 770 RVA: 0x00003FFD File Offset: 0x000021FD
	public CarDifferential CarDifferential
	{
		get
		{
			return this._carDifferential;
		}
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x06000303 RID: 771 RVA: 0x00004005 File Offset: 0x00002205
	public int Gear
	{
		get
		{
			return this._carGear.Gear;
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06000304 RID: 772 RVA: 0x00004012 File Offset: 0x00002212
	public CarNOS CarNOS
	{
		get
		{
			return this._carNOS;
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06000305 RID: 773 RVA: 0x0000401A File Offset: 0x0000221A
	public bool EngineOn
	{
		get
		{
			return this._engineON;
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000306 RID: 774 RVA: 0x00004022 File Offset: 0x00002222
	public float CarAngle
	{
		get
		{
			return this._curCarAngle;
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000307 RID: 775 RVA: 0x0000402A File Offset: 0x0000222A
	public float PrevCarAngle
	{
		get
		{
			return this._prevCarAngle;
		}
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000308 RID: 776 RVA: 0x00004032 File Offset: 0x00002232
	public float StartingTurnAngle
	{
		get
		{
			return this._startingTurnAngle;
		}
	}

	// Token: 0x06000309 RID: 777 RVA: 0x0000403A File Offset: 0x0000223A
	public void ResetStartingTurnAngle()
	{
		this._startingTurnAngle = this._angleToReach;
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x0600030A RID: 778 RVA: 0x00004048 File Offset: 0x00002248
	public float AngleToReach
	{
		get
		{
			return this._angleToReach;
		}
	}

	// Token: 0x0600030B RID: 779 RVA: 0x0001F4F8 File Offset: 0x0001D6F8
	public void EnableCarSounds(bool enable)
	{
		this._soundEngine.ToggleMute(!enable || DebugSettings.NoEngines);
		if (this._carAudio != null)
		{
			this._carAudio.EnableSounds(enable, this._carTorque.Aspiration);
		}
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00004050 File Offset: 0x00002250
	public void ToggleEngineOn(bool engineOn)
	{
		if (this._isAI && RenderQualitySettings.IsSlowDevice())
		{
			this._engineON = engineOn;
			this.EnableCarSounds(false);
		}
		else
		{
			this._engineON = engineOn;
			this.EnableCarSounds(engineOn);
		}
	}

	// Token: 0x0600030D RID: 781 RVA: 0x00004088 File Offset: 0x00002288
	public void ToggleEngineSoundOn(bool engineSoundOn)
	{
		if (this._isAI && RenderQualitySettings.IsSlowDevice())
		{
			this._soundEngine.ToggleMute(true);
		}
		else
		{
			this._soundEngine.ToggleMute(!engineSoundOn);
		}
	}

	// Token: 0x0600030E RID: 782 RVA: 0x000040BF File Offset: 0x000022BF
	public void ResetYawExaggeration()
	{
		this.YawExaggerationAmount = 0f;
	}

	// Token: 0x170000A2 RID: 162
	// (set) Token: 0x0600030F RID: 783 RVA: 0x000040CC File Offset: 0x000022CC
	public bool RotateWheels
	{
		set
		{
			this._rotateWheels = value;
		}
	}

	// Token: 0x06000310 RID: 784 RVA: 0x000040D5 File Offset: 0x000022D5
	public void ToggleFrontWheelRotation(bool enable)
	{
		this._rotateFrontWheels = enable;
	}

	// Token: 0x06000311 RID: 785 RVA: 0x000040DE File Offset: 0x000022DE
	public void RevEngine(float rpmValueToAdd, float minRpm, float maxRpm)
	{
		if (!this._revving && !this._skidding)
		{
			return;
		}
		if (this._rpm > maxRpm)
		{
			this._rpm = minRpm;
		}
		else
		{
			this._rpm += rpmValueToAdd;
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x06000312 RID: 786 RVA: 0x0000411D File Offset: 0x0000231D
	public float EngineVolume
	{
		get
		{
			return this._soundEngine.Volume;
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000313 RID: 787 RVA: 0x0000412A File Offset: 0x0000232A
	// (set) Token: 0x06000314 RID: 788 RVA: 0x00004132 File Offset: 0x00002332
	public float DistanceModulateEngineVolume { get; set; }

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x06000315 RID: 789 RVA: 0x0000413B File Offset: 0x0000233B
	// (set) Token: 0x06000316 RID: 790 RVA: 0x00004143 File Offset: 0x00002343
	public float DistanceModulateSFXVolume { get; set; }

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000317 RID: 791 RVA: 0x0000414C File Offset: 0x0000234C
	// (set) Token: 0x06000318 RID: 792 RVA: 0x00004154 File Offset: 0x00002354
	public float GeneralModulateEngineVolume { get; set; }

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000319 RID: 793 RVA: 0x0000415D File Offset: 0x0000235D
	public bool Braking
	{
		get
		{
			return this._braking;
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x0600031A RID: 794 RVA: 0x00004165 File Offset: 0x00002365
	public bool EBraking
	{
		get
		{
			return this._eBraking;
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x0600031B RID: 795 RVA: 0x0001F548 File Offset: 0x0001D748
	public bool TiresSkidding
	{
		get
		{
			if (this._revving)
			{
				return this.GetForwardMagnitude(this._velocity) > 1f && this._skidding;
			}
			return this._backWheelSlipRatio > 6f || this._frontWheelSlipRatio > 6f;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x0600031C RID: 796 RVA: 0x0000416D File Offset: 0x0000236D
	public float PerfectShiftRPM
	{
		get
		{
			return this._carTorque.PerfectShiftRPM(this._carGear.Gear);
		}
	}

	// Token: 0x0600031D RID: 797 RVA: 0x0001F5AC File Offset: 0x0001D7AC
	public void StartRace(float startSpeed, float startRpm)
	{
		this._revving = false;
		this._rotateWheels = true;
		this._velocity = this.MultiplyVectors(new Vector3(startSpeed, startSpeed, startSpeed), this._initialForwardDirection);
		this._rpm = startRpm;
		this._carGear.PutInNeutral();
		this._carGear.ShiftUp();
		if (this._carAudio)
		{
			this._carAudio.StartRace();
		}
	}

	// Token: 0x0600031E RID: 798 RVA: 0x0001F61C File Offset: 0x0001D81C
	public void StartRace(float startSpeed)
	{
		this._revving = false;
		this._rotateWheels = true;
		if (this.Gear > 0)
		{
			this._velocity = this.MultiplyVectors(new Vector3(startSpeed, startSpeed, startSpeed), this._initialForwardDirection);
			if (this._carAudio)
			{
				this._carAudio.StartRace();
			}
		}
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00004185 File Offset: 0x00002385
	public void Brake(bool applySuperBrake)
	{
		this._braking = true;
		this._superBraking = applySuperBrake;
		this._carGear.PutInNeutral();
	}

	// Token: 0x06000320 RID: 800 RVA: 0x0001F678 File Offset: 0x0001D878
	public void ApplyEBrake(bool applyEBrake, float brakeMultiplier = 1f)
	{
		if (applyEBrake && this._eBraking)
		{
			return;
		}
		if (!applyEBrake && !this._eBraking)
		{
			return;
		}
		this._eBrakeMultiplier = brakeMultiplier - this._carBrake.EBrakeMultiplierPercentageDecrease * brakeMultiplier;
		this._eBraking = applyEBrake;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x000041A0 File Offset: 0x000023A0
	public void ToggleEBrake(float brakeMultiplier = 1f)
	{
		this._eBrakeMultiplier = brakeMultiplier - this._carBrake.EBrakeMultiplierPercentageDecrease * brakeMultiplier;
		this._eBraking = !this._eBraking;
	}

	// Token: 0x06000322 RID: 802 RVA: 0x000041C6 File Offset: 0x000023C6
	public void ToggleAdditionalBrakingForce(bool enable)
	{
		this._useAdditionalBrakingForce = enable;
		this.AdditionalBrakingForceMultiplier = 1f;
	}

	// Token: 0x06000323 RID: 803 RVA: 0x000041DA File Offset: 0x000023DA
	public void SetupCatchupTranslationMultiplier(float catchupTranslationMultiplier)
	{
		if (catchupTranslationMultiplier == 0f)
		{
			global::UnityEngine.Debug.LogError("catchupTranslationMultiplier cannot be 0. The value might not be set for the current TJunction block");
		}
		this._catchupTranslationMultiplier = catchupTranslationMultiplier;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x000041F8 File Offset: 0x000023F8
	public void ApplyNOS()
	{
		if (this._carAudio != null)
		{
			this._carAudio.Nitrous(0, this.DistanceModulateSFXVolume);
		}
		this._carNOS.ApplyNOS();
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00004228 File Offset: 0x00002428
	public void ApplyDoubleNOS()
	{
		if (this._carAudio != null)
		{
			this._carAudio.Nitrous(0, this.DistanceModulateSFXVolume);
		}
		this._carNOS.ApplyDoubleNOS();
	}

	// Token: 0x06000326 RID: 806 RVA: 0x0001F6C8 File Offset: 0x0001D8C8
	public void ShiftUp()
	{
		int gear = this._carGear.Gear;
		if (gear == this._carGear.ShiftUp())
		{
			return;
		}
		if (this._carTorque.IsPerfectShift(this.RPM, this.Gear))
		{
		}
		this._inNeutral = true;
		this._timeSinceShiftUp = 0f;
		if (this._carAudio != null)
		{
			this._carAudio.Shift();
		}
	}

	// Token: 0x06000327 RID: 807 RVA: 0x00004258 File Offset: 0x00002458
	public void ForceToggleNeutral(bool inNeutral)
	{
		this._inNeutral = inNeutral;
		this._forceNeutral = inNeutral;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x00004268 File Offset: 0x00002468
	public void ForceToggleSkidding(bool skidding)
	{
		this._skidding = skidding;
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00004271 File Offset: 0x00002471
	public int ShiftDown()
	{
		return this._carGear.ShiftDown(1);
	}

	// Token: 0x0600032A RID: 810 RVA: 0x0000427F File Offset: 0x0000247F
	public void ApplyPitchForceClicked()
	{
		this._carSuspension.ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE.PITCH, 10.5f);
	}

	// Token: 0x0600032B RID: 811 RVA: 0x00004292 File Offset: 0x00002492
	public void ApplyRollForceClicked()
	{
		this._carSuspension.ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE.ROLL, 5.5f);
	}

	// Token: 0x0600032C RID: 812 RVA: 0x000042A5 File Offset: 0x000024A5
	private void UpdateTractionForce()
	{
		if (this._inNeutral)
		{
			this._tractionForce = Vector3.zero;
			return;
		}
		this._tractionForce = this._initialForwardDirection * this.EngineForce;
	}

	// Token: 0x0600032D RID: 813 RVA: 0x0001F740 File Offset: 0x0001D940
	private void UpdateDragForce()
	{
		float forwardMagnitude = this.GetForwardMagnitude(this._velocity);
		this._dragForce = -this.DRAG_CONSTANT * forwardMagnitude * this._velocity;
	}

	// Token: 0x0600032E RID: 814 RVA: 0x000042D5 File Offset: 0x000024D5
	private void UpdateRollingResistance()
	{
		this._rollingResistance = -this.ROLLING_RESISTANCE_CONSTANT * this._velocity;
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x0600032F RID: 815 RVA: 0x000042EF File Offset: 0x000024EF
	public float LongtitudinalForce
	{
		get
		{
			return this.GetForwardMagnitude(this.GetLongtitudinalForce());
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000330 RID: 816 RVA: 0x000042FD File Offset: 0x000024FD
	// (set) Token: 0x06000331 RID: 817 RVA: 0x00004305 File Offset: 0x00002505
	public float AdditionalBrakingForceMultiplier
	{
		get
		{
			return this._additionalBrakingForceMultiplier;
		}
		set
		{
			this._additionalBrakingForceMultiplier = value;
		}
	}

	// Token: 0x06000332 RID: 818 RVA: 0x0001F774 File Offset: 0x0001D974
	private Vector3 GetLongtitudinalForce()
	{
		if (this._braking)
		{
			return this._brakingForce + this._additionalBrakingForce + this._dragForce + this._rollingResistance;
		}
		if (this._eBraking)
		{
			return this._eBrakingForce + this._additionalBrakingForce + this._dragForce + this._rollingResistance;
		}
		return this._tractionForce + this._additionalBrakingForce + this._dragForce + this._rollingResistance;
	}

	// Token: 0x06000333 RID: 819 RVA: 0x0000430E File Offset: 0x0000250E
	private void UpdateAcceleration()
	{
		this._prevAcceleration = this._acceleration;
		this._acceleration = this.GetLongtitudinalForce() / this._carWeight.TotalWeightInKg;
	}

	// Token: 0x06000334 RID: 820 RVA: 0x00004338 File Offset: 0x00002538
	private void UpdateGear()
	{
		if (!this._autoShift)
		{
			return;
		}
		this._carGear.UpdateGearAutoShift(this._rpm, this.PerfectShiftRPM, this.Acceleration, this._eBraking);
	}

	// Token: 0x06000335 RID: 821 RVA: 0x0001F810 File Offset: 0x0001DA10
	private void UpdateFlywheel(float deltaTime)
	{
		if (!this._inNeutral)
		{
			return;
		}
		if (this._forceNeutral)
		{
			return;
		}
		this._timeSinceShiftUp += deltaTime;
		if (this._timeSinceShiftUp > this._carGear.FlywheelShiftDelay)
		{
			this._inNeutral = false;
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000336 RID: 822 RVA: 0x0001F860 File Offset: 0x0001DA60
	private float DriveTorque
	{
		get
		{
			float num = this._carTorque.GetEngineBrakingInNm(this._rpm);
			if (this._eBraking)
			{
				num = 0f;
			}
			return (this._carTorque.GetTorqueInNm(this._rpm) - num) * this._carGear.GetGearRatio() * this._carDifferential.DifferentialRatio * this._carGear.TransmissionEfficiency;
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000337 RID: 823 RVA: 0x0001F8C8 File Offset: 0x0001DAC8
	private float MaxTraction
	{
		get
		{
			return (this._carTorque.GetTorqueInNm(this._rpm) - this._carTorque.GetEngineBrakingInNm(this._rpm)) * this._carGear.GetGearRatio() * this._carDifferential.DifferentialRatio * this._carGear.TransmissionEfficiency;
		}
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000338 RID: 824 RVA: 0x0001F91C File Offset: 0x0001DB1C
	private float EngineForce
	{
		get
		{
			float num = this.DriveTorque / this._carWheels.DifferentialWheelRadius;
			float differentialMaxTraction = this.DifferentialMaxTraction;
			return (num <= differentialMaxTraction || this._braking || differentialMaxTraction == 0f) ? num : differentialMaxTraction;
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x06000339 RID: 825 RVA: 0x00004369 File Offset: 0x00002569
	private float DifferentialMaxTraction
	{
		get
		{
			return this._carWheels.FrictionCoefficient * this.DifferentialWheelWeight * 9.80665f;
		}
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x0600033A RID: 826 RVA: 0x0001F968 File Offset: 0x0001DB68
	public float DifferentialWheelWeight
	{
		get
		{
			float num = 0f;
			float num2 = 0f;
			this._carWeight.GetPitchWeightInKg(this.Acceleration, ref num2, ref num, true);
			return (this._carWheels.Differential != CarWheels.CAR_DIFFERENTIAL.BWD) ? num2 : num;
		}
	}

	// Token: 0x0600033B RID: 827 RVA: 0x0001F9B0 File Offset: 0x0001DBB0
	private void UpdateBrakingForce()
	{
		if (this._braking)
		{
			this._brakingForce = -this._carBrake.BrakeTorqueInNm * this._initialForwardDirection;
		}
		else
		{
			this._brakingForce = Vector3.zero;
		}
		if (this._eBraking)
		{
			this._eBrakingForce = -this._carBrake.EBrakeTorqueInNm * this._eBrakeMultiplier * this._initialForwardDirection;
		}
		else
		{
			this._eBrakingForce = Vector3.zero;
		}
		if (this._useAdditionalBrakingForce && this.GetForwardMagnitude(this._velocity) > 0f)
		{
			if (this._skidding || this._revving)
			{
				this._additionalBrakingForce = -this._tractionForce - this.SKIDDING_BRAKING_FORCE_IN_NM;
			}
			this._additionalBrakingForce *= this.AdditionalBrakingForceMultiplier;
		}
		else if (this._superBraking)
		{
			this._additionalBrakingForce = this._brakingForce * this._additionalBrakingForceMultiplier;
		}
		else
		{
			this._additionalBrakingForce = Vector3.zero;
		}
	}

	// Token: 0x0600033C RID: 828 RVA: 0x0001FAD8 File Offset: 0x0001DCD8
	private void UpdateRPM()
	{
		if (this.Speed <= 0f)
		{
			return;
		}
		if (this._revving || this._skidding)
		{
			return;
		}
		float num = this.GetForwardMagnitude(this._velocity) / this._carWheels.BackWheelRadius;
		this._rpm = num * this._carGear.GetGearRatio() * this._carDifferential.DifferentialRatio * 60f / 6.28318548f;
		if (this._rpm < 0f)
		{
			this._rpm = 0f;
		}
	}

	// Token: 0x0600033D RID: 829 RVA: 0x0001FB6C File Offset: 0x0001DD6C
	private void UpdateWheels(float deltaTime)
	{
		float num = this.EngineForce * this._carWheels.DifferentialWheelRadius;
		this._bwVelInfo.AngAcceleration = num / this._carWheels.DifferentialWheelInertia;
		this._bwVelInfo.AngVelocity = this._bwVelInfo.AngVelocity + deltaTime * this._bwVelInfo.AngAcceleration;
		this._backWheelSlipRatio = 1f;
		this._frontWheelSlipRatio = 1f;
		if (this._carWheels.Differential == CarWheels.CAR_DIFFERENTIAL.BWD)
		{
			this._backWheelSlipRatio = this._carWheels.GetSlipRatio(this.LongtitudinalForce);
		}
		else
		{
			this._frontWheelSlipRatio = this._carWheels.GetSlipRatio(this.LongtitudinalForce);
		}
		float num2 = 0f;
		float num3 = 0f;
		if (this._rotateWheels)
		{
			num2 = deltaTime * 57.29578f * this.GetForwardMagnitude(this._velocity) / this._carWheels._backWheelRadius;
			num3 = deltaTime * 57.29578f * this.GetForwardMagnitude(this._velocity) / this._carWheels._frontWheelRadius;
		}
		if (!this._revving || this.CarWheels.Differential == CarWheels.CAR_DIFFERENTIAL.BWD)
		{
			if (this._revving || this._skidding)
			{
				num2 *= 3f;
			}
			this._wheels[CarEngine.PART_SPOT.REAR_LEFT].transform.Rotate(new Vector3(-num2, 0f, 0f));
			this._wheels[CarEngine.PART_SPOT.REAR_RIGHT].transform.Rotate(new Vector3(num2, 0f, 0f));
		}
		if (this._rotateFrontWheels)
		{
			this.TurnFrontWheels(this._frontWheelAngle + this._frontWheelExaggerationAmount);
		}
		if (!this._revving || this.CarWheels.Differential == CarWheels.CAR_DIFFERENTIAL.FWD)
		{
			if (this._revving || this._skidding)
			{
				num3 *= 3f;
			}
			this._wheels_a[CarEngine.PART_SPOT.FRONT_LEFT].transform.Rotate(new Vector3(-num3, 0f, 0f));
			this._wheels_a[CarEngine.PART_SPOT.FRONT_RIGHT].transform.Rotate(new Vector3(num3, 0f, 0f));
		}
	}

	// Token: 0x0600033E RID: 830 RVA: 0x0001FDA4 File Offset: 0x0001DFA4
	public void TurnFrontWheels(float angle)
	{
		this._wheels[CarEngine.PART_SPOT.FRONT_LEFT].transform.localEulerAngles = new Vector3(0f, 180f + angle, 0f);
		this._wheels[CarEngine.PART_SPOT.FRONT_RIGHT].transform.localEulerAngles = new Vector3(0f, angle, 0f);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_LEFT].transform.localEulerAngles = new Vector3(0f, 180f + angle, 0f);
		this._brakeDisks[CarEngine.PART_SPOT.FRONT_RIGHT].transform.localEulerAngles = new Vector3(0f, angle, 0f);
	}

	// Token: 0x0600033F RID: 831 RVA: 0x0001FE58 File Offset: 0x0001E058
	private void UpdateSuspension(float deltaTime)
	{
		if (this._carBody == null)
		{
			return;
		}
		if (deltaTime == 0f)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (this.Acceleration != 0f && (!this._revving || this.TiresSkidding))
		{
			float carPitchAngle = this._carWeight.GetCarPitchAngle(this.Acceleration);
			this._pitchForceApplied = false;
			float num = this.SmoothApproach(this._oldPitchFollowerAngle, this._oldPitchTargetAngle, carPitchAngle, 1f, deltaTime);
			this._oldPitchFollowerAngle = num;
			this._oldPitchTargetAngle = carPitchAngle;
			this._carBody.transform.localEulerAngles = new Vector3(num, 0f, this._carBody.transform.localEulerAngles.z);
		}
		else if (!this._braking)
		{
			flag = true;
			if (!this._pitchForceApplied)
			{
				float num2 = 0f;
				float num3 = 0f;
				if (this._revving)
				{
					this._carWeight.GetPitchWeightRatio(0f, ref num2, ref num3);
				}
				else
				{
					this._carWeight.GetPitchWeightRatio(this.GetForwardMagnitude(this._prevAcceleration), ref num2, ref num3);
				}
				this._carSuspension.ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE.PITCH, num3);
				this._pitchForceApplied = true;
			}
		}
		float num4 = Mathf.Lerp(this.clampAngleBtwn0And180(this._carBody.transform.localEulerAngles.z), this._carWeight.GetCarRollAngleFromWeightRatio(this._rollExaggerationAmount), global::UnityEngine.Time.deltaTime * 2f);
		this._carBody.transform.localEulerAngles = new Vector3(this.clampAngleBtwn0And180(this._carBody.transform.localEulerAngles.x), 0f, num4);
		if (flag || flag2)
		{
			this._carSuspension.UpdateSuspension();
			if (flag)
			{
				this._oldPitchFollowerAngle = this._carWeight.GetCarPitchAngleFromWeightRatio(this._carSuspension.CurrentPitchValue);
				this._carBody.transform.localEulerAngles = new Vector3(this._oldPitchFollowerAngle, 0f, this._carBody.transform.localEulerAngles.z);
				this._oldPitchTargetAngle = this._oldPitchFollowerAngle;
			}
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x0002009C File Offset: 0x0001E29C
	private float SmoothApproach(float pastPosition, float pastTargetPosition, float targetPosition, float speed, float deltaTime)
	{
		float num = deltaTime * speed;
		float num2 = (targetPosition - pastTargetPosition) / num;
		float num3 = pastPosition - pastTargetPosition + num2;
		return targetPosition - num2 + num3 * Mathf.Exp(-num);
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00004383 File Offset: 0x00002583
	private float clampAngleBtwn0And180(float angle)
	{
		angle %= 360f;
		if (angle > 180f)
		{
			return angle - 360f;
		}
		if (angle < -180f)
		{
			return angle + 360f;
		}
		return angle;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x000200C8 File Offset: 0x0001E2C8
	private void UpdateCarPosition(float deltaTime)
	{
		if (this._turning)
		{
			return;
		}
		if (this._revving)
		{
			return;
		}
		base.gameObject.transform.Translate(deltaTime * this.GetForwardMagnitude(this._velocity) * base.transform.forward * this.SIMULATION_SPEED_FACTOR, Space.World);
		this._turnCircleCenter = base.gameObject.transform.localPosition;
		if (this._adjustPosition)
		{
			float x = base.transform.InverseTransformPoint(this._turnExitPosition).x;
			if (Mathf.Abs(x) < 5f)
			{
				if (x > -0.1f && x < 0.1f)
				{
					base.gameObject.transform.localEulerAngles = new Vector3(0f, this._angleToReach, 0f);
					this._adjustPosition = false;
				}
				base.transform.Translate(new Vector3(x * global::UnityEngine.Time.deltaTime * 3f, 0f, 0f), Space.Self);
			}
			else
			{
				this._adjustPosition = false;
			}
		}
	}

	// Token: 0x06000343 RID: 835 RVA: 0x000201E8 File Offset: 0x0001E3E8
	private void UpdateCarOrientation()
	{
		base.gameObject.transform.localEulerAngles = new Vector3(0f, this._curCarAngle, 0f);
		this._modelObject.transform.localRotation = Quaternion.Lerp(this._modelObject.transform.localRotation, Quaternion.Euler(new Vector3(0f, this._yawExaggerationAmount, 0f)), global::UnityEngine.Time.deltaTime * 1.5f);
	}

	// Token: 0x06000344 RID: 836 RVA: 0x00020264 File Offset: 0x0001E464
	public void InitializeAngles()
	{
		this._curCarAngle = base.transform.localEulerAngles.y;
		this._startingTurnAngle = this._curCarAngle;
		this._angleToReach = this._startingTurnAngle;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x000202A4 File Offset: 0x0001E4A4
	public void TurnRight(CarEngine.TURN_ANGLE angleToTurn)
	{
		if (this._turning)
		{
			return;
		}
		this._turning = true;
		this._adjustPosition = false;
		this._angleToTurn = (float)angleToTurn;
		this._startingTurnAngle = this._curCarAngle;
		this._angleToReach = this._curCarAngle + this._angleToTurn;
		this._directionMultiplier = 1f;
		this.UpdateDirection(this._angleToTurn);
		this._frontWheelAngle = this._wheelTurnAngle * this._directionMultiplier;
	}

	// Token: 0x06000346 RID: 838 RVA: 0x0002031C File Offset: 0x0001E51C
	public void TurnLeft(CarEngine.TURN_ANGLE angleToTurn)
	{
		if (this._turning)
		{
			return;
		}
		this._turning = true;
		this._adjustPosition = false;
		this._angleToTurn = (float)angleToTurn;
		this._startingTurnAngle = this._curCarAngle;
		this._angleToReach = this._curCarAngle - this._angleToTurn;
		this._directionMultiplier = -1f;
		this.UpdateDirection(-this._angleToTurn);
		this._frontWheelAngle = this._wheelTurnAngle * this._directionMultiplier;
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000347 RID: 839 RVA: 0x000043B5 File Offset: 0x000025B5
	// (set) Token: 0x06000348 RID: 840 RVA: 0x000043BD File Offset: 0x000025BD
	public CarEngine.TRAVEL_DIRECTION PreviousDirection
	{
		get
		{
			return this._previousDirection;
		}
		set
		{
			this._previousDirection = value;
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000349 RID: 841 RVA: 0x000043C6 File Offset: 0x000025C6
	// (set) Token: 0x0600034A RID: 842 RVA: 0x000043CE File Offset: 0x000025CE
	public CarEngine.TRAVEL_DIRECTION CurrentDirection
	{
		get
		{
			return this._currentDirection;
		}
		set
		{
			this._currentDirection = value;
		}
	}

	// Token: 0x0600034B RID: 843 RVA: 0x00020398 File Offset: 0x0001E598
	private void UpdateDirection(float angleToTurn)
	{
		this._previousDirection = this._currentDirection;
		this._currentAngle += angleToTurn;
		this._currentAngle = this.clampAngleBtwn0And180(this._currentAngle);
		if (this._currentAngle == 90f)
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.RIGHT;
		}
		else if (this._currentAngle == -90f)
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.LEFT;
		}
		else if (Mathf.Abs(this._currentAngle) == 180f)
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.BACKWARD;
		}
		else
		{
			this._currentDirection = CarEngine.TRAVEL_DIRECTION.FORWARD;
		}
	}

	// Token: 0x0600034C RID: 844 RVA: 0x00020434 File Offset: 0x0001E634
	private void UpdateSteering(float deltaTime)
	{
		if (deltaTime == 0f)
		{
			return;
		}
		if (this.GetForwardMagnitude(this._velocity) <= 0f)
		{
			return;
		}
		if ((this._directionMultiplier > 0f && this._angleToReach - this._curCarAngle <= 0f) || (this._directionMultiplier < 0f && this._angleToReach - this._curCarAngle >= 0f))
		{
			if (this._turning)
			{
				this._adjustPosition = true;
			}
			this._curCarAngle = this._angleToReach;
			this._frontWheelAngle = this.SmoothApproach(this._frontWheelAngle, 0f, this._frontWheelAngle, 20f, deltaTime * 8f);
			this._turning = false;
			return;
		}
		if (this._frontWheelAngle == 0f)
		{
			return;
		}
		float num = 2.647188f / Mathf.Sin(0.0174532924f * this._frontWheelAngle);
		this._newCarAngularVelocity = this._velocity * this._catchupTranslationMultiplier * this.SIMULATION_SPEED_FACTOR / num;
		this._carAngularVelocity = this.GetForwardMagnitude(this._velocity) * this._catchupTranslationMultiplier * this.SIMULATION_SPEED_FACTOR / num;
		float num2 = 57.29578f * this._carAngularVelocity;
		Vector3 vector = new Vector3(num, 0f, 0f);
		Quaternion quaternion = Quaternion.AngleAxis(this._angleToReach - this._angleToTurn * this._directionMultiplier, new Vector3(0f, 1f, 0f));
		vector = quaternion * vector;
		this._prevCarAngle = this._curCarAngle;
		this._curCarAngle += deltaTime * num2;
		if (this._startingTurnAngle > this._angleToReach)
		{
			if (this._curCarAngle < this._angleToReach)
			{
				this._curCarAngle = this._angleToReach;
				base.gameObject.transform.localEulerAngles = new Vector3(0f, this._curCarAngle, 0f);
			}
		}
		else if (this._startingTurnAngle < this._angleToReach && this._curCarAngle > this._angleToReach)
		{
			this._curCarAngle = this._angleToReach;
			base.gameObject.transform.localEulerAngles = new Vector3(0f, this._curCarAngle, 0f);
		}
		float num3 = -90f;
		Vector3 vector2 = new Vector3(this._turnCircleCenter.x + vector.x + num * Mathf.Sin(0.0174532924f * (this._curCarAngle + num3)), base.gameObject.transform.localPosition.y, this._turnCircleCenter.z + vector.z + num * Mathf.Cos(0.0174532924f * (this._curCarAngle + num3)));
		this._turnVelocity = (vector2 - base.gameObject.transform.localPosition) / deltaTime;
		base.gameObject.transform.localPosition = vector2;
	}

	// Token: 0x0600034D RID: 845 RVA: 0x00020740 File Offset: 0x0001E940
	private void UpdateDrift(float deltaTime)
	{
		if (deltaTime == 0f)
		{
			return;
		}
		if (this.GetForwardMagnitude(this._velocity) <= 0f)
		{
			return;
		}
		if ((this._directionMultiplier > 0f && this._angleToReach - this._curCarAngle <= 0f) || (this._directionMultiplier < 0f && this._angleToReach - this._curCarAngle >= 0f))
		{
			if (this._turning)
			{
				this._adjustPosition = true;
			}
			this._curCarAngle = this._angleToReach;
			this._frontWheelAngle = this.SmoothApproach(this._frontWheelAngle, 0f, this._frontWheelAngle, 20f, deltaTime);
			this._turning = false;
			return;
		}
		float num;
		if (Mathf.Abs(this._startingTurnAngle - this._angleToReach) > 92f)
		{
			num = this.Speed * deltaTime / (3.14159274f * this._turnRadius);
		}
		else
		{
			num = this.Speed * deltaTime / (1.57079637f * this._turnRadius);
		}
		this._prevCarAngle = this._curCarAngle;
		this._curCarAngle += num * (this._angleToReach - this._startingTurnAngle);
		float num2 = (this._curCarAngle - this._startingTurnAngle) / (this._angleToReach - this._startingTurnAngle);
		float num3 = 0f;
		float num4 = 0f;
		switch (this._previousDirection)
		{
		case CarEngine.TRAVEL_DIRECTION.FORWARD:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.BACKWARD:
				num3 = this._turnRadius * Mathf.Cos(3.14159274f - 3.14159274f * num2);
				num4 = this._turnRadius * Mathf.Sin(3.14159274f - 3.14159274f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.LEFT:
				num3 = this._turnRadius * Mathf.Cos(0f + 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(0f + 1.57079637f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.RIGHT:
				num3 = this._turnRadius * Mathf.Cos(3.14159274f - 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(3.14159274f - 1.57079637f * num2);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.BACKWARD:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.FORWARD:
				num3 = this._turnRadius * Mathf.Cos(3.14159274f + 3.14159274f * num2);
				num4 = this._turnRadius * Mathf.Sin(3.14159274f + 3.14159274f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.LEFT:
				num3 = this._turnRadius * Mathf.Cos(0f - 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(0f - 1.57079637f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.RIGHT:
				num3 = this._turnRadius * Mathf.Cos(3.14159274f + 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(3.14159274f + 1.57079637f * num2);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.LEFT:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.FORWARD:
				num3 = this._turnRadius * Mathf.Cos(4.712389f - 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(4.712389f - 1.57079637f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.BACKWARD:
				num3 = this._turnRadius * Mathf.Cos(1.57079637f + 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(1.57079637f + 1.57079637f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.RIGHT:
				num3 = this._turnRadius * Mathf.Cos(4.712389f - 3.14159274f * num2);
				num4 = this._turnRadius * Mathf.Sin(4.712389f - 3.14159274f * num2);
				break;
			}
			break;
		case CarEngine.TRAVEL_DIRECTION.RIGHT:
			switch (this._currentDirection)
			{
			case CarEngine.TRAVEL_DIRECTION.FORWARD:
				num3 = this._turnRadius * Mathf.Cos(4.712389f + 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(4.712389f + 1.57079637f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.BACKWARD:
				num3 = this._turnRadius * Mathf.Cos(1.57079637f - 1.57079637f * num2);
				num4 = this._turnRadius * Mathf.Sin(1.57079637f - 1.57079637f * num2);
				break;
			case CarEngine.TRAVEL_DIRECTION.LEFT:
				num3 = this._turnRadius * Mathf.Cos(1.57079637f - 3.14159274f * num2);
				num4 = this._turnRadius * Mathf.Sin(1.57079637f - 3.14159274f * num2);
				break;
			}
			break;
		}
		base.gameObject.transform.localPosition = this._startingDriftPosition + new Vector3(num3, 0f, num4);
	}

	// Token: 0x0600034E RID: 846 RVA: 0x00020C40 File Offset: 0x0001EE40
	private void UpdateCorneringForces(float deltaTime)
	{
		if (this.Speed <= 0f)
		{
			return;
		}
		if (this._angleToTurn == 180f)
		{
			float num = Math.Abs(this.clampAngleBtwn0And180(this._angleToReach));
			if (num == 0f || num == 180f)
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.z);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.x);
			}
			else
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.x);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.z);
			}
		}
		else
		{
			float num2 = this.clampAngleBtwn0And180(this._curCarAngle);
			if ((num2 >= 45f && num2 <= 135f) || (num2 >= -135f && num2 <= -45f))
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.x);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.z);
			}
			else
			{
				this._longtitudinalVelocity = Mathf.Abs(this._turnVelocity.z);
				this._lateralVelocity = Mathf.Abs(this._turnVelocity.x);
			}
		}
		this._sideSlipAngle = 57.29578f * Mathf.Atan(this._lateralVelocity / this._longtitudinalVelocity);
		this._steeringAngle = this.clampAngleBtwn0And180(this._wheels[CarEngine.PART_SPOT.FRONT_LEFT].transform.eulerAngles.y - base.gameObject.transform.eulerAngles.y);
		float num3 = this._lateralVelocity - this._longtitudinalVelocity * this._tanSlipAngle;
		this._tanSlipAngle += num3 * deltaTime;
		float num4 = 57.29578f * Mathf.Atan(this._tanSlipAngle);
		if (num4 < 2f)
		{
			this._slipAngle = this.SmoothApproach(this._slipAngle, 0f, 0f, 1f, deltaTime * 3f);
		}
		else
		{
			this._slipAngle = num4;
		}
		float num5 = 0f;
		float num6 = 0f;
		this._carWeight.GetPitchWeightInKg(this.Acceleration, ref num6, ref num5, true);
		float num7 = this._slipAngle / this._carWeight.TotalWeightInKg * num5;
		float num8 = this._slipAngle / this._carWeight.TotalWeightInKg * num6;
		float num9 = num7 * this._carWeight._cgToRearAxleDistance;
		float num10 = Mathf.Cos(0.0174532924f * this._steeringAngle) * num8 * this._carWeight.CGToFrontWheelDistance;
		this._carLateralTorque = num9 + num10;
	}

	// Token: 0x0600034F RID: 847 RVA: 0x000043D7 File Offset: 0x000025D7
	public float GetForwardMagnitude(Vector3 vector)
	{
		if (Vector3.Dot(vector.normalized, this._normalizedInitialForwardDirection) < -0.9f)
		{
			return -vector.magnitude;
		}
		return vector.magnitude;
	}

	// Token: 0x06000350 RID: 848 RVA: 0x00004405 File Offset: 0x00002605
	private Vector3 MultiplyVectors(Vector3 vec1, Vector3 vec2)
	{
		return new Vector3(vec1.x * vec2.x, vec1.y * vec2.y, vec1.z * vec2.z);
	}

	// Token: 0x06000351 RID: 849 RVA: 0x00020EF8 File Offset: 0x0001F0F8
	private void InitializeDebugGraph(bool showTwoGraph = false)
	{
		if (this._graphA == null)
		{
			this._graphA = (global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Debug/DebugGraph")) as GameObject).GetComponent<DebugGraph>();
		}
		this._graphA._location = new Vector2(50f, 150f);
		this._graphA._widthScale = 1;
		if (!showTwoGraph)
		{
			return;
		}
		if (this._graphB == null)
		{
			this._graphB = (global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Debug/DebugGraph")) as GameObject).GetComponent<DebugGraph>();
		}
		this._graphB._location = new Vector2(this._graphA._bgSize.x + 100f, 150f);
		this._graphB._graphColor = Color.green;
		this._graphB._widthScale = 1;
	}

	// Token: 0x06000352 RID: 850 RVA: 0x00020FDC File Offset: 0x0001F1DC
	private void UpdateDebugGraph(string label_A, int min_A, int max_A, float point_A, string label_B = null, int min_B = 0, int max_B = 0, float point_B = 0f)
	{
		if (this._graphA != null && this._graphA != null)
		{
			this._graphA._label = label_A;
			this._graphA._min = min_A;
			this._graphA._max = max_A;
			this.AddPlayerDebugGraphPoint(ref this._graphA, point_A);
		}
		if (label_B != null && this._graphB != null)
		{
			this._graphB._label = label_B;
			this._graphB._min = min_B;
			this._graphB._max = max_B;
			this.AddPlayerDebugGraphPoint(ref this._graphB, point_B);
		}
	}

	// Token: 0x06000353 RID: 851 RVA: 0x00004439 File Offset: 0x00002639
	private void AddPlayerDebugGraphPoint(ref DebugGraph debugGraph, float point)
	{
		if (debugGraph == null)
		{
			return;
		}
		debugGraph.AddPoint(point);
	}

	// Token: 0x06000354 RID: 852 RVA: 0x00002A75 File Offset: 0x00000C75
	public void DebugRelocateCar(Vector3 localPosition)
	{
	}

	// Token: 0x06000355 RID: 853 RVA: 0x0002108C File Offset: 0x0001F28C
	private void OnDestroy()
	{
		if (this._graphA != null)
		{
			global::UnityEngine.Object.Destroy(this._graphA.gameObject);
		}
		if (this._graphB != null)
		{
			global::UnityEngine.Object.Destroy(this._graphB.gameObject);
		}
	}

	// Token: 0x06000356 RID: 854 RVA: 0x00002A75 File Offset: 0x00000C75
	public void DebugResetCarPosition()
	{
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06000357 RID: 855 RVA: 0x00004451 File Offset: 0x00002651
	public CarAudio CarAudio
	{
		get
		{
			return this._carAudio;
		}
	}

	// Token: 0x06000358 RID: 856 RVA: 0x00004459 File Offset: 0x00002659
	public void AllowRevLimiter(bool allow)
	{
		if (this._carAudio != null)
		{
			this._carAudio.AllowRevLimiter = allow;
		}
	}

	// Token: 0x040002D7 RID: 727
	private const float SUSPENSION_ENABLE_SPEED_THRESHOLD = 10f;

	// Token: 0x040002D8 RID: 728
	private const float MAXIMUM_LATERAL_TORQUE = 30f;

	// Token: 0x040002D9 RID: 729
	private const float SKID_THRESHOLD = 6f;

	// Token: 0x040002DA RID: 730
	private const float WHEEL_TURN_SPEED = 20f;

	// Token: 0x040002DB RID: 731
	private const float COMMON_WHEEL_BASE = 2.647188f;

	// Token: 0x040002DC RID: 732
	private const float QUARTER_MILE_IN_METERS = 402.336f;

	// Token: 0x040002DD RID: 733
	private const float DEFAULT_YAW_EXAGGERATION_AMOUNT = 0f;

	// Token: 0x040002DE RID: 734
	private float SIMULATION_SPEED_FACTOR = 1f;

	// Token: 0x040002DF RID: 735
	private readonly Vector3 SKIDDING_BRAKING_FORCE_IN_NM = new Vector3(0f, 0f, 30f);

	// Token: 0x040002E0 RID: 736
	private CarDifferential _carDifferential;

	// Token: 0x040002E1 RID: 737
	private CarGear _carGear;

	// Token: 0x040002E2 RID: 738
	private CarTorque _carTorque;

	// Token: 0x040002E3 RID: 739
	private CarWeight _carWeight;

	// Token: 0x040002E4 RID: 740
	private CarWheels _carWheels;

	// Token: 0x040002E5 RID: 741
	private CarBrake _carBrake;

	// Token: 0x040002E6 RID: 742
	private CarSuspension _carSuspension;

	// Token: 0x040002E7 RID: 743
	private CarNOS _carNOS;

	// Token: 0x040002E8 RID: 744
	private GameObject _carBody;

	// Token: 0x040002E9 RID: 745
	private GameObject _modelObject;

	// Token: 0x040002EA RID: 746
	private Dictionary<CarEngine.PART_SPOT, GameObject> _wheels = new Dictionary<CarEngine.PART_SPOT, GameObject>();

	// Token: 0x040002EB RID: 747
	private Dictionary<CarEngine.PART_SPOT, GameObject> _wheels_a = new Dictionary<CarEngine.PART_SPOT, GameObject>();

	// Token: 0x040002EC RID: 748
	private Dictionary<CarEngine.PART_SPOT, GameObject> _brakeDisks = new Dictionary<CarEngine.PART_SPOT, GameObject>();

	// Token: 0x040002ED RID: 749
	private RevEngineModel _soundEngine;

	// Token: 0x040002EE RID: 750
	private float DRAG_CONSTANT;

	// Token: 0x040002EF RID: 751
	private float ROLLING_RESISTANCE_CONSTANT;

	// Token: 0x040002F0 RID: 752
	private Vector3 _tractionForce = new Vector3(0f, 0f, 0f);

	// Token: 0x040002F1 RID: 753
	private Vector3 _dragForce = new Vector3(0f, 0f, 0f);

	// Token: 0x040002F2 RID: 754
	private Vector3 _rollingResistance = new Vector3(0f, 0f, 0f);

	// Token: 0x040002F3 RID: 755
	private Vector3 _brakingForce = new Vector3(0f, 0f, 0f);

	// Token: 0x040002F4 RID: 756
	private Vector3 _additionalBrakingForce = new Vector3(0f, 0f, 0f);

	// Token: 0x040002F5 RID: 757
	private Vector3 _eBrakingForce = new Vector3(0f, 0f, 0f);

	// Token: 0x040002F6 RID: 758
	private CarEngine.VELOCITY_INFO _bwVelInfo;

	// Token: 0x040002F7 RID: 759
	private CarEngine.VELOCITY_INFO _fwVelInfo;

	// Token: 0x040002F8 RID: 760
	private Vector3 _velocity = new Vector3(0f, 0f, 0f);

	// Token: 0x040002F9 RID: 761
	private Vector3 _acceleration = new Vector3(0f, 0f, 0f);

	// Token: 0x040002FA RID: 762
	private Vector3 _prevAcceleration = new Vector3(0f, 0f, 0f);

	// Token: 0x040002FB RID: 763
	private float _backWheelSlipRatio = 1f;

	// Token: 0x040002FC RID: 764
	private float _frontWheelSlipRatio = 1f;

	// Token: 0x040002FD RID: 765
	private bool _braking;

	// Token: 0x040002FE RID: 766
	private bool _superBraking;

	// Token: 0x040002FF RID: 767
	private bool _eBraking;

	// Token: 0x04000300 RID: 768
	private float _eBrakeMultiplier = 1f;

	// Token: 0x04000301 RID: 769
	private bool _useAdditionalBrakingForce;

	// Token: 0x04000302 RID: 770
	private float _additionalBrakingForceMultiplier = 1f;

	// Token: 0x04000303 RID: 771
	private float _catchupTranslationMultiplier = 1f;

	// Token: 0x04000304 RID: 772
	private bool _rotateFrontWheels = true;

	// Token: 0x04000305 RID: 773
	private bool _revving = true;

	// Token: 0x04000306 RID: 774
	private bool _skidding;

	// Token: 0x04000307 RID: 775
	private float _rpm;

	// Token: 0x04000308 RID: 776
	private Vector3 _initialForwardDirection = new Vector3(0f, 0f, 1f);

	// Token: 0x04000309 RID: 777
	private Vector3 _normalizedInitialForwardDirection = new Vector3(0f, 0f, 1f);

	// Token: 0x0400030A RID: 778
	private Vector3 _currentForwardDirection = new Vector3(0f, 0f, 1f);

	// Token: 0x0400030B RID: 779
	private CarEngine.TRAVEL_DIRECTION _currentDirection;

	// Token: 0x0400030C RID: 780
	private CarEngine.TRAVEL_DIRECTION _previousDirection;

	// Token: 0x0400030D RID: 781
	private float _currentAngle;

	// Token: 0x0400030E RID: 782
	private bool _pitchForceApplied;

	// Token: 0x0400030F RID: 783
	private bool _rollForceApplied;

	// Token: 0x04000310 RID: 784
	private float _oldPitchFollowerAngle;

	// Token: 0x04000311 RID: 785
	private float _oldPitchTargetAngle;

	// Token: 0x04000312 RID: 786
	private float _oldRollFollowerAngle;

	// Token: 0x04000313 RID: 787
	private float _oldRollTargetAngle;

	// Token: 0x04000314 RID: 788
	private Vector3 _turnExitPosition = Vector3.zero;

	// Token: 0x04000315 RID: 789
	private bool _adjustPosition;

	// Token: 0x04000316 RID: 790
	private bool _rotateWheels = true;

	// Token: 0x04000317 RID: 791
	private float _wheelTurnAngle;

	// Token: 0x04000318 RID: 792
	private float _turnRadius;

	// Token: 0x04000319 RID: 793
	private Vector3 _startingDriftPosition = Vector3.zero;

	// Token: 0x0400031A RID: 794
	private float _curCarAngle;

	// Token: 0x0400031B RID: 795
	private float _prevCarAngle;

	// Token: 0x0400031C RID: 796
	private float _startingTurnAngle;

	// Token: 0x0400031D RID: 797
	private Vector3 _turnCircleCenter = Vector3.zero;

	// Token: 0x0400031E RID: 798
	private float _angleToTurn;

	// Token: 0x0400031F RID: 799
	private float _angleToReach;

	// Token: 0x04000320 RID: 800
	private float _directionMultiplier = 1f;

	// Token: 0x04000321 RID: 801
	private bool _turning;

	// Token: 0x04000322 RID: 802
	private Vector3 _newCarAngularVelocity = Vector3.zero;

	// Token: 0x04000323 RID: 803
	private float _carAngularVelocity;

	// Token: 0x04000324 RID: 804
	private float _frontWheelAngle;

	// Token: 0x04000325 RID: 805
	private Vector3 _turnVelocity = Vector3.zero;

	// Token: 0x04000326 RID: 806
	private bool _inNeutral;

	// Token: 0x04000327 RID: 807
	private bool _forceNeutral;

	// Token: 0x04000328 RID: 808
	private float _timeSinceShiftUp;

	// Token: 0x04000329 RID: 809
	private bool _engineON;

	// Token: 0x0400032A RID: 810
	private float _carLateralTorque;

	// Token: 0x0400032B RID: 811
	private float _slipAngle;

	// Token: 0x0400032C RID: 812
	private float _tanSlipAngle;

	// Token: 0x0400032D RID: 813
	private float _steeringAngle;

	// Token: 0x0400032E RID: 814
	private float _sideSlipAngle;

	// Token: 0x0400032F RID: 815
	private float _longtitudinalVelocity;

	// Token: 0x04000330 RID: 816
	private float _lateralVelocity;

	// Token: 0x04000331 RID: 817
	private bool _maxRPMRevving;

	// Token: 0x04000332 RID: 818
	private float _yawExaggerationAmount;

	// Token: 0x04000333 RID: 819
	private float _rollExaggerationAmount = 0.5f;

	// Token: 0x04000334 RID: 820
	private float _frontWheelExaggerationAmount;

	// Token: 0x04000335 RID: 821
	private bool _autoShift;

	// Token: 0x04000336 RID: 822
	private bool _isAI;

	// Token: 0x04000337 RID: 823
	private CarAudio _carAudio;

	// Token: 0x04000338 RID: 824
	private DebugGraph _graphA;

	// Token: 0x04000339 RID: 825
	private DebugGraph _graphB;

	// Token: 0x02000070 RID: 112
	public enum TURN_ANGLE
	{
		// Token: 0x0400033E RID: 830
		TURN_90 = 90,
		// Token: 0x0400033F RID: 831
		TURN_180 = 180
	}

	// Token: 0x02000071 RID: 113
	private struct VELOCITY_INFO
	{
		// Token: 0x04000340 RID: 832
		public float AngVelocity;

		// Token: 0x04000341 RID: 833
		public float AngAcceleration;
	}

	// Token: 0x02000072 RID: 114
	public enum TRAVEL_DIRECTION
	{
		// Token: 0x04000343 RID: 835
		FORWARD,
		// Token: 0x04000344 RID: 836
		BACKWARD,
		// Token: 0x04000345 RID: 837
		LEFT,
		// Token: 0x04000346 RID: 838
		RIGHT
	}

	// Token: 0x02000073 RID: 115
	private enum PART_SPOT
	{
		// Token: 0x04000348 RID: 840
		FRONT_LEFT,
		// Token: 0x04000349 RID: 841
		FRONT_RIGHT,
		// Token: 0x0400034A RID: 842
		REAR_LEFT,
		// Token: 0x0400034B RID: 843
		REAR_RIGHT
	}
}
