using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000075 RID: 117
public class CarNOS : MonoBehaviour
{
	// Token: 0x06000368 RID: 872 RVA: 0x000045EE File Offset: 0x000027EE
	private void Start()
	{
		this.Initialize(false);
	}

	// Token: 0x06000369 RID: 873 RVA: 0x000045F7 File Offset: 0x000027F7
	public void CopyFrom(CarNOS fromData)
	{
		this._torqueIncrease = fromData._torqueIncrease;
		this._NosDuration = fromData._NosDuration;
		this._superNosAdditionalTorqueIncrease = fromData._superNosAdditionalTorqueIncrease;
		this._superNosAdditionalDuration = fromData._superNosAdditionalDuration;
		this._NosGearRatio = fromData._NosGearRatio;
	}

	// Token: 0x0600036A RID: 874 RVA: 0x00004635 File Offset: 0x00002835
	public void SetAsAi()
	{
		this._isAI = true;
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x0600036B RID: 875 RVA: 0x0000463E File Offset: 0x0000283E
	public float PerfectLaunchBoostIncPercentage
	{
		get
		{
			return this._perfectLaunchBoostIncPercentage;
		}
	}

	// Token: 0x0600036C RID: 876 RVA: 0x00021190 File Offset: 0x0001F390
	public void Initialize(bool doNotUseSuperNos = false)
	{
		this._doNotUseSuperNOS = doNotUseSuperNos;
		this._carTorque = Util.GetObject(base.gameObject.transform.parent.gameObject, "CarTorque", true).GetComponent<CarTorque>();
		this._carGear = Util.GetObject(base.gameObject.transform.parent.gameObject, "CarGear", true).GetComponent<CarGear>();
		this._carEngine = base.gameObject.transform.root.gameObject.GetComponentInChildren<CarEngine>();
		Transform transform = Util.GetObjectExactMatch(base.transform.root.gameObject, "NOS").transform;
		if (transform != null && transform.childCount != 0)
		{
			if (transform.GetChild(0) != null)
			{
				this._fx_nos1 = transform.GetChild(0).particleSystem;
				if (this._fx_nos1.GetComponent<PauseParticleSystem>() == null)
				{
					this._fx_nos1.gameObject.AddComponent<PauseParticleSystem>();
				}
			}
			if (transform.childCount > 1 && transform.GetChild(1) != null)
			{
				this._fx_nos2 = transform.GetChild(1).particleSystem;
				if (this._fx_nos2.GetComponent<PauseParticleSystem>() == null)
				{
					this._fx_nos2.gameObject.AddComponent<PauseParticleSystem>();
				}
			}
		}
		this._isAI = base.gameObject.transform.root.tag == "AI";
	}

	// Token: 0x0600036D RID: 877 RVA: 0x00004646 File Offset: 0x00002846
	public bool HasNOS()
	{
		return this._nosDurationIncrease > 0f || this._torqueUpgradeIncrease > 0f || this.CanUseSuperNOS();
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x0600036E RID: 878 RVA: 0x00004676 File Offset: 0x00002876
	public bool UsingNOS
	{
		get
		{
			return this._usingNOS || this._usingDoubleNOS;
		}
	}

	// Token: 0x0600036F RID: 879 RVA: 0x00021318 File Offset: 0x0001F518
	private void Update()
	{
		if (this._carEngine != null && this._carEngine.EngineOn)
		{
			this.UpdateNOS(global::UnityEngine.Time.deltaTime);
			this.UpdateBoost(global::UnityEngine.Time.deltaTime);
			if (!this._usingNOS && !this._usingBoost && !this._usingDoubleNOS)
			{
				if (this._fx_nos1 != null && this._fx_nos1.isPlaying)
				{
					this._fx_nos1.Stop();
				}
				if (this._fx_nos2 != null && this._fx_nos2.isPlaying)
				{
					this._fx_nos2.Stop();
				}
			}
		}
	}

	// Token: 0x06000370 RID: 880 RVA: 0x000213D8 File Offset: 0x0001F5D8
	public void UpdateNOS(float deltaTime)
	{
		if (!this._usingNOS && !this._usingDoubleNOS)
		{
			return;
		}
		if (this._usingNOS)
		{
			this._currentNosDuration += deltaTime;
		}
		if (this._usingDoubleNOS)
		{
			this._currentDoubleNosDuration += deltaTime;
		}
		if (this._usingNOS && this._currentNosDuration > this.GetTotalDuration())
		{
			this._usingNOS = false;
		}
		if (this._usingDoubleNOS && this._currentDoubleNosDuration > this.GetTotalDuration())
		{
			this._usingDoubleNOS = false;
		}
		if (!this._usingNOS && !this._usingDoubleNOS)
		{
			this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.NOS, 0f);
			this.ToggleEngineBrakingForce(true);
		}
	}

	// Token: 0x06000371 RID: 881 RVA: 0x000214A4 File Offset: 0x0001F6A4
	private void UpdateBoost(float deltaTime)
	{
		if (!this._usingBoost)
		{
			return;
		}
		if (!this._isAI)
		{
		}
		this._currentBoostDuration += deltaTime;
		if (this._currentBoostDuration > this._boostDuration)
		{
			this._usingBoost = false;
			this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.BOOST, 0f);
			this.ToggleEngineBrakingForce(true);
		}
	}

	// Token: 0x06000372 RID: 882 RVA: 0x00021508 File Offset: 0x0001F708
	private void ToggleEngineBrakingForce(bool enable)
	{
		if (enable)
		{
			if (!this._usingBoost && !this.UsingNOS)
			{
				this._carTorque.ToggleEngineBrakingForce(true);
			}
		}
		else if (this._carGear.Gear == this._carGear._gearRatio.Length - 1)
		{
			this._carTorque.ToggleEngineBrakingForce(false);
		}
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06000373 RID: 883 RVA: 0x0000468C File Offset: 0x0000288C
	public float NosPercentageUsed
	{
		get
		{
			return Mathf.Clamp01(this._currentNosDuration / this.GetTotalDuration());
		}
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06000374 RID: 884 RVA: 0x000046A0 File Offset: 0x000028A0
	public float DoubleNosPercentageUsed
	{
		get
		{
			return Mathf.Clamp01(this._currentDoubleNosDuration / this.GetTotalDuration());
		}
	}

	// Token: 0x06000375 RID: 885 RVA: 0x000046B4 File Offset: 0x000028B4
	public void ApplyNOS()
	{
		if (!this._usingNOS)
		{
			this._usingNOS = true;
			this._currentNosDuration = 0f;
			if (!this._usingDoubleNOS)
			{
				this.ApplyNosInternal();
			}
		}
	}

	// Token: 0x06000376 RID: 886 RVA: 0x000046E4 File Offset: 0x000028E4
	public void ApplyDoubleNOS()
	{
		if (!this._usingDoubleNOS)
		{
			this._usingDoubleNOS = true;
			this._currentDoubleNosDuration = 0f;
			if (!this._usingNOS)
			{
				this.ApplyNosInternal();
			}
		}
	}

	// Token: 0x06000377 RID: 887 RVA: 0x00021570 File Offset: 0x0001F770
	private void ApplyNosInternal()
	{
		bool flag = false;
		this._superNosTorque = 0f;
		this._superNosDuration = 0f;
		if (this.CanUseSuperNOS())
		{
			flag = true;
			this._superNosTorque = this._superNosAdditionalTorqueIncrease;
			this._superNosDuration = this._superNosAdditionalDuration;
			Profile.UseDlcItem(Profile.DLC_TYPE.SUPER_NOS);
		}
		float num = ((!flag && this._carGear.Gear < this._NosGearRatio.Length) ? this._NosGearRatio[this._carGear.Gear] : 1f);
		this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.NOS, (this._torqueIncrease + this._torqueUpgradeIncrease + this._superNosTorque) * num);
		this.ToggleEngineBrakingForce(false);
		if (this._fx_nos1 != null)
		{
			this._fx_nos1.Play();
		}
		if (this._fx_nos2 != null)
		{
			this._fx_nos2.Play();
		}
		if (base.transform.parent.root.name == "LOCATOR_PLAYER")
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnNitrous", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000378 RID: 888 RVA: 0x0002169C File Offset: 0x0001F89C
	public void ApplyBoost(float duration, float torqueIncrease)
	{
		if (!this._usingBoost)
		{
			this._usingBoost = true;
			this._currentBoostDuration = 0f;
			this._boostDuration = duration;
			this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.BOOST, torqueIncrease);
			this.ToggleEngineBrakingForce(false);
			if (this._fx_nos1 != null)
			{
				this._fx_nos1.Play();
			}
			if (this._fx_nos2 != null)
			{
				this._fx_nos2.Play();
			}
		}
	}

	// Token: 0x06000379 RID: 889 RVA: 0x00004714 File Offset: 0x00002914
	public void UpgradeNOS(float torqueUpgradeIncrease, float nosDurationIncrease)
	{
		this._torqueUpgradeIncrease = torqueUpgradeIncrease;
		this._nosDurationIncrease = nosDurationIncrease;
	}

	// Token: 0x0600037A RID: 890 RVA: 0x00004724 File Offset: 0x00002924
	public float GetTotalTorqueIncrease()
	{
		return this._torqueIncrease + this._torqueUpgradeIncrease;
	}

	// Token: 0x0600037B RID: 891 RVA: 0x00004733 File Offset: 0x00002933
	public float GetTotalDurationIncrease()
	{
		return this._NosDuration + this._nosDurationIncrease;
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00004742 File Offset: 0x00002942
	public float GetTotalDuration()
	{
		return this._NosDuration + this._nosDurationIncrease + this._superNosDuration;
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00004758 File Offset: 0x00002958
	public void UpgradePerfectLaunchBoostIncPercentage(float perfectLaunchBoostIncPercentage)
	{
		this._perfectLaunchBoostIncPercentage = perfectLaunchBoostIncPercentage;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x0002171C File Offset: 0x0001F91C
	public bool CanUseSuperNOS()
	{
		return Application.isPlaying && !this._isAI && ((global::EB.Time.Now >= Profile.Instance.GetBossPinkSlipExpiryTime(Profile.Instance.GetLastCompletedStoryClass()) && Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS)) || (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP && Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS) && !this._doNotUseSuperNOS));
	}

	// Token: 0x0600037F RID: 895 RVA: 0x00004761 File Offset: 0x00002961
	public bool CanUseDoubleNOS()
	{
		return Application.isPlaying && RaceManager.Instance.EnableDoubleNOS;
	}

	// Token: 0x04000352 RID: 850
	public float _torqueIncrease = 150f;

	// Token: 0x04000353 RID: 851
	public float _NosDuration = 2f;

	// Token: 0x04000354 RID: 852
	public float _superNosAdditionalTorqueIncrease = 300f;

	// Token: 0x04000355 RID: 853
	public float _superNosAdditionalDuration = 5f;

	// Token: 0x04000356 RID: 854
	public float[] _NosGearRatio = new float[] { 1f, 1f, 1f, 1f, 1f, 1f, 1f };

	// Token: 0x04000357 RID: 855
	private float _torqueUpgradeIncrease;

	// Token: 0x04000358 RID: 856
	private float _nosDurationIncrease;

	// Token: 0x04000359 RID: 857
	private bool _usingNOS;

	// Token: 0x0400035A RID: 858
	private bool _usingDoubleNOS;

	// Token: 0x0400035B RID: 859
	private float _currentNosDuration;

	// Token: 0x0400035C RID: 860
	private float _currentDoubleNosDuration;

	// Token: 0x0400035D RID: 861
	private bool _usingBoost;

	// Token: 0x0400035E RID: 862
	private float _boostDuration;

	// Token: 0x0400035F RID: 863
	private float _currentBoostDuration;

	// Token: 0x04000360 RID: 864
	private float _perfectLaunchBoostIncPercentage;

	// Token: 0x04000361 RID: 865
	private CarTorque _carTorque;

	// Token: 0x04000362 RID: 866
	private CarGear _carGear;

	// Token: 0x04000363 RID: 867
	private CarEngine _carEngine;

	// Token: 0x04000364 RID: 868
	private ParticleSystem _fx_nos1;

	// Token: 0x04000365 RID: 869
	private ParticleSystem _fx_nos2;

	// Token: 0x04000366 RID: 870
	private float _superNosTorque;

	// Token: 0x04000367 RID: 871
	private float _superNosDuration;

	// Token: 0x04000368 RID: 872
	private bool _isAI;

	// Token: 0x04000369 RID: 873
	private bool _doNotUseSuperNOS;
}
