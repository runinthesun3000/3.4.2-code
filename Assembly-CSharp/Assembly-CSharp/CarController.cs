using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class CarController : MonoBehaviour
{
	// Token: 0x060006AF RID: 1711 RVA: 0x00032220 File Offset: 0x00030420
	private void Start()
	{
		if (base.gameObject.transform.parent.gameObject.tag == "AI")
		{
			this._isAI = true;
		}
		this._soundRadiusRange = Tuning.Instance.SoundMaxRadius - Tuning.Instance.SoundMinRadius;
		this._engineSoundVolRange = ((!this._isAI) ? (Tuning.Instance.MaxPlayerEngineSoundModulation - Tuning.Instance.MinPlayerEngineSoundModulation) : (Tuning.Instance.MaxAiEngineSoundModulation - Tuning.Instance.MinAiEngineSoundModulation));
		this._sfxVolRange = Tuning.Instance.MaxCarSFXVolume - Tuning.Instance.MinCarSFXVolume;
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this.InitializeCarReflection();
		this.InitializeWheels();
		this.InitializeSmoke();
		this._directorCameraGameObj = GameObject.FindWithTag("DirectorCamera");
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x00032308 File Offset: 0x00030508
	private void InitializeSmoke()
	{
		if (RenderQualitySettings.IsSlowDevice())
		{
			return;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Model");
		if (objectExactMatch == null)
		{
			return;
		}
		Transform transform = objectExactMatch.transform;
		GameObject gameObject = new GameObject("Smoke_RR");
		gameObject.transform.position = Util.GetObjectExactMatch(base.gameObject, "Wheel_RR").transform.position;
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0f, gameObject.transform.position.z);
		gameObject.transform.parent = transform;
		GameObject gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/Smoke"), Vector3.zero, Quaternion.identity);
		gameObject2.transform.parent = gameObject.transform;
		gameObject2.transform.localPosition = Vector3.zero;
		GameObject gameObject3 = new GameObject("Start_Smoke_RR");
		gameObject3.transform.position = gameObject.transform.position;
		gameObject3.transform.parent = transform;
		GameObject gameObject4 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/start_smoke"), Vector3.zero, Quaternion.identity);
		gameObject4.transform.parent = gameObject3.transform;
		gameObject4.transform.localPosition = Vector3.zero;
		gameObject4.transform.rotation = base.gameObject.transform.root.rotation;
		GameObject gameObject5 = new GameObject("Smoke_RL");
		gameObject5.transform.position = Util.GetObjectExactMatch(base.gameObject, "Wheel_RL").transform.position;
		gameObject5.transform.position = new Vector3(gameObject5.transform.position.x, 0f, gameObject5.transform.position.z);
		gameObject5.transform.parent = transform;
		GameObject gameObject6 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/Smoke"), Vector3.zero, Quaternion.identity);
		gameObject6.transform.parent = gameObject5.transform;
		gameObject6.transform.localPosition = Vector3.zero;
		GameObject gameObject7 = new GameObject("Start_Smoke_RL");
		gameObject7.transform.position = gameObject5.transform.position;
		gameObject7.transform.parent = transform;
		GameObject gameObject8 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/start_smoke"), Vector3.zero, Quaternion.identity);
		gameObject8.transform.parent = gameObject7.transform;
		gameObject8.transform.localPosition = Vector3.zero;
		gameObject8.transform.rotation = base.gameObject.transform.root.rotation;
		foreach (ParticleSystem particleSystem in gameObject5.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelSmokeParticles.Add(particleSystem);
		}
		foreach (ParticleSystem particleSystem2 in gameObject.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelSmokeParticles.Add(particleSystem2);
		}
		foreach (ParticleSystem particleSystem3 in gameObject7.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelStartSmokeParticles.Add(particleSystem3);
		}
		foreach (ParticleSystem particleSystem4 in gameObject3.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelStartSmokeParticles.Add(particleSystem4);
		}
		foreach (ParticleSystem particleSystem5 in this._rearWheelStartSmokeParticles)
		{
			particleSystem5.enableEmission = false;
		}
		foreach (ParticleSystem particleSystem6 in this._rearWheelSmokeParticles)
		{
			particleSystem6.enableEmission = false;
		}
	}

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00007494 File Offset: 0x00005694
	// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0000749C File Offset: 0x0000569C
	public CarController.WHEEL_BLUR_STATE WheelBlurState
	{
		get
		{
			return this._wheelBlurState;
		}
		set
		{
			this._wheelBlurState = value;
			this.UpdateWheels();
		}
	}

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00032764 File Offset: 0x00030964
	public float TurnCompletionPercentage
	{
		get
		{
			return Mathf.Clamp(Mathf.Abs(this._carEngine.CarAngle - this._carEngine.StartingTurnAngle) / Mathf.Abs(this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle), 0.01f, 1f);
		}
	}

	// Token: 0x17000101 RID: 257
	// (set) Token: 0x060006B4 RID: 1716 RVA: 0x000074AB File Offset: 0x000056AB
	public bool ForceSmokeOn
	{
		set
		{
			this._forceSmokeOn = value;
		}
	}

	// Token: 0x17000102 RID: 258
	// (set) Token: 0x060006B5 RID: 1717 RVA: 0x000074B4 File Offset: 0x000056B4
	public bool ForceStartSmokeOn
	{
		set
		{
			this._forceStartSmokeOn = value;
		}
	}

	// Token: 0x17000103 RID: 259
	// (set) Token: 0x060006B6 RID: 1718 RVA: 0x000074BD File Offset: 0x000056BD
	public bool ForceTireSkidOn
	{
		set
		{
			this._forceTireSkidOn = value;
		}
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x000327BC File Offset: 0x000309BC
	private void InitializeCarReflection()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			foreach (Material material in renderer.materials)
			{
				if (material.HasProperty("_SpeedZ"))
				{
					this._reflectionsToUpdate.Add(material);
				}
			}
		}
		this._updateReflections = true;
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0003283C File Offset: 0x00030A3C
	private void InitializeWheels()
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects, CarDB.PART_CATEGORY.RIM_REAR, base.gameObject);
		foreach (GameObject gameObject in bodyPartObjects)
		{
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				this._wheelRenderers.Add(meshRenderer);
			}
		}
		List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_BLUR_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects2, CarDB.PART_CATEGORY.RIM_BLUR_REAR, base.gameObject);
		foreach (GameObject gameObject2 in bodyPartObjects2)
		{
			MeshRenderer[] componentsInChildren2 = gameObject2.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer2 in componentsInChildren2)
			{
				this._wheelBlurRenderers.Add(meshRenderer2);
				meshRenderer2.enabled = false;
			}
		}
		List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.TIRE_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects3, CarDB.PART_CATEGORY.TIRE_REAR, base.gameObject);
		foreach (GameObject gameObject3 in bodyPartObjects3)
		{
			Animation[] componentsInChildren3 = gameObject3.GetComponentsInChildren<Animation>();
			foreach (Animation animation in componentsInChildren3)
			{
				this._tireAnimations.Add(animation);
			}
		}
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x000074C6 File Offset: 0x000056C6
	private void FixedUpdate()
	{
		if (!this._carEngine.EngineOn)
		{
			this.UpdateWheels();
			return;
		}
		this.UpdateAudio();
		this.UpdateSmoke();
		this.UpdateStartSmoke();
		this.UpdateDistanceTravelled();
		this.UpdateWheels();
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x000074FD File Offset: 0x000056FD
	private void Update()
	{
		if (this._updateReflections)
		{
			this.UpdateReflections();
		}
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x00007510 File Offset: 0x00005710
	private void UpdateDistanceTravelled()
	{
		if (this._carEngine.EngineOn)
		{
			this.DistanceTravelled += this._carEngine.Speed * global::UnityEngine.Time.deltaTime;
		}
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x00032A18 File Offset: 0x00030C18
	private void UpdateReflections()
	{
		if (this._carEngine.EngineOn)
		{
			this.ReflectionDistanceTravelled += this._carEngine.Speed * global::UnityEngine.Time.deltaTime;
		}
		foreach (Material material in this._reflectionsToUpdate)
		{
			if (material)
			{
				material.SetFloat("_SpeedZ", this.ReflectionDistanceTravelled * 0.5f);
			}
		}
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x00032ABC File Offset: 0x00030CBC
	private void UpdateWheels()
	{
		if (!this._carEngine.EngineOn)
		{
			foreach (Renderer renderer in this._wheelBlurRenderers)
			{
				if (renderer && renderer.animation && renderer.animation.isPlaying)
				{
					renderer.animation.Stop();
				}
			}
			foreach (Animation animation in this._tireAnimations)
			{
				if (animation.isPlaying)
				{
					animation.Stop();
				}
			}
			this._wheelsBlurred = false;
			return;
		}
		if (this._wheelBlurState == CarController.WHEEL_BLUR_STATE.FORCE_ON || (this._carEngine.Speed > Tuning.Instance.WheelBlurSpeed && this._wheelBlurState == CarController.WHEEL_BLUR_STATE.NONE))
		{
			if (this._wheelsBlurred)
			{
				return;
			}
			this._wheelsBlurred = true;
			this._carEngine.RotateWheels = false;
		}
		else if (this._wheelBlurState == CarController.WHEEL_BLUR_STATE.FORCE_OFF || (this._carEngine.Speed <= Tuning.Instance.WheelBlurSpeed && this._wheelBlurState == CarController.WHEEL_BLUR_STATE.NONE))
		{
			if (!this._wheelsBlurred)
			{
				return;
			}
			this._wheelsBlurred = false;
			this._carEngine.RotateWheels = true;
		}
		foreach (Renderer renderer2 in this._wheelRenderers)
		{
			if (renderer2 != null)
			{
				renderer2.enabled = !this._wheelsBlurred;
			}
		}
		foreach (Renderer renderer3 in this._wheelBlurRenderers)
		{
			if (renderer3 != null)
			{
				renderer3.enabled = this._wheelsBlurred;
				if (this._wheelsBlurred)
				{
					if (renderer3.animation != null && !renderer3.animation.isPlaying)
					{
						renderer3.animation.Play();
					}
				}
				else if (renderer3.animation != null && renderer3.animation.isPlaying)
				{
					renderer3.animation.Stop();
				}
			}
		}
		foreach (Animation animation2 in this._tireAnimations)
		{
			if (this._wheelsBlurred)
			{
				if (!animation2.isPlaying)
				{
					animation2.Play();
				}
			}
			else if (animation2.isPlaying)
			{
				animation2.Stop();
			}
		}
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x00032E04 File Offset: 0x00031004
	private void UpdateSmoke()
	{
		if (!this._smokeOn)
		{
			if (this._forceSmokeOn || this._carEngine.TiresSkidding || this._carEngine.EBraking)
			{
				foreach (ParticleSystem particleSystem in this._rearWheelSmokeParticles)
				{
					particleSystem.enableEmission = true;
				}
				this._smokeOn = true;
			}
		}
		else if (!this._forceSmokeOn || (!this._carEngine.TiresSkidding && !this._carEngine.EBraking))
		{
			foreach (ParticleSystem particleSystem2 in this._rearWheelSmokeParticles)
			{
				particleSystem2.enableEmission = false;
			}
			this._smokeOn = false;
		}
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x00032F1C File Offset: 0x0003111C
	private void UpdateStartSmoke()
	{
		if (!this._startSmokeOn)
		{
			if (this._forceStartSmokeOn || (this._carEngine.Speed == 0f && this._carEngine.TiresSkidding))
			{
				foreach (ParticleSystem particleSystem in this._rearWheelStartSmokeParticles)
				{
					particleSystem.enableEmission = true;
				}
				this._startSmokeOn = true;
			}
		}
		else if (!this._forceStartSmokeOn || (this._carEngine.Speed == 0f && !this._carEngine.TiresSkidding))
		{
			foreach (ParticleSystem particleSystem2 in this._rearWheelStartSmokeParticles)
			{
				particleSystem2.enableEmission = false;
			}
			this._startSmokeOn = false;
		}
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x00033040 File Offset: 0x00031240
	private void UpdateAudio()
	{
		if (this._directorCameraGameObj == null)
		{
			this._directorCameraGameObj = GameObject.FindWithTag("DirectorCamera");
		}
		if (this._directorCameraGameObj == null)
		{
			this._carEngine.DistanceModulateEngineVolume = this._audioMod;
			return;
		}
		float num = 1f - (Mathf.Clamp(Vector3.Distance(base.transform.position, this._directorCameraGameObj.transform.position), Tuning.Instance.SoundMinRadius, Tuning.Instance.SoundMaxRadius) - Tuning.Instance.SoundMinRadius) / this._soundRadiusRange;
		if (this._isAI)
		{
			this._audioMod = num * this._engineSoundVolRange + Tuning.Instance.MinAiEngineSoundModulation;
		}
		else
		{
			this._audioMod = num * this._engineSoundVolRange + Tuning.Instance.MinPlayerEngineSoundModulation;
		}
		this._carEngine.DistanceModulateEngineVolume = this._audioMod;
		if (!this._isAI || !RenderQualitySettings.IsSlowDevice())
		{
			float num2 = num * this._sfxVolRange + Tuning.Instance.MinCarSFXVolume;
			this._carEngine.DistanceModulateSFXVolume = num2;
			if (this._carEngine.TiresSkidding || this._carEngine.EBraking || this._forceTireSkidOn)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kSkid, true, num2);
			}
			else if (!this._carEngine.TiresSkidding && !this._carEngine.EBraking && !this._forceTireSkidOn)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kSkid, false, num2);
			}
			if (!this._carEngine.Braking || (this._carEngine.Braking && this._carEngine.Speed < 10f))
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kBraking, false, num2);
			}
			else if (this._carEngine.Braking)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kBraking, true, num2);
			}
		}
	}

	// Token: 0x0400070A RID: 1802
	private CarEngine _carEngine;

	// Token: 0x0400070B RID: 1803
	private List<Material> _reflectionsToUpdate = new List<Material>();

	// Token: 0x0400070C RID: 1804
	private bool _updateReflections;

	// Token: 0x0400070D RID: 1805
	public float DistanceTravelled;

	// Token: 0x0400070E RID: 1806
	private float ReflectionDistanceTravelled;

	// Token: 0x0400070F RID: 1807
	private List<Renderer> _wheelRenderers = new List<Renderer>();

	// Token: 0x04000710 RID: 1808
	private List<Renderer> _wheelBlurRenderers = new List<Renderer>();

	// Token: 0x04000711 RID: 1809
	private List<Animation> _tireAnimations = new List<Animation>();

	// Token: 0x04000712 RID: 1810
	private bool _wheelsBlurred;

	// Token: 0x04000713 RID: 1811
	private List<ParticleSystem> _rearWheelSmokeParticles = new List<ParticleSystem>();

	// Token: 0x04000714 RID: 1812
	private List<ParticleSystem> _rearWheelStartSmokeParticles = new List<ParticleSystem>();

	// Token: 0x04000715 RID: 1813
	private bool _smokeOn;

	// Token: 0x04000716 RID: 1814
	private bool _forceSmokeOn;

	// Token: 0x04000717 RID: 1815
	private bool _forceTireSkidOn;

	// Token: 0x04000718 RID: 1816
	private bool _startSmokeOn;

	// Token: 0x04000719 RID: 1817
	private bool _forceStartSmokeOn;

	// Token: 0x0400071A RID: 1818
	private CarController.WHEEL_BLUR_STATE _wheelBlurState;

	// Token: 0x0400071B RID: 1819
	private float _audioMod = 1f;

	// Token: 0x0400071C RID: 1820
	private bool _isAI;

	// Token: 0x0400071D RID: 1821
	private float _soundRadiusRange;

	// Token: 0x0400071E RID: 1822
	private float _engineSoundVolRange;

	// Token: 0x0400071F RID: 1823
	private float _sfxVolRange;

	// Token: 0x04000720 RID: 1824
	private GameObject _directorCameraGameObj;

	// Token: 0x0200015A RID: 346
	public enum WHEEL_BLUR_STATE
	{
		// Token: 0x04000722 RID: 1826
		NONE,
		// Token: 0x04000723 RID: 1827
		FORCE_ON,
		// Token: 0x04000724 RID: 1828
		FORCE_OFF
	}
}
