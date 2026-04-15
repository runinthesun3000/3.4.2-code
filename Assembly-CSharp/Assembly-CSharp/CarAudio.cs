using System;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class CarAudio : MonoBehaviour
{
	// Token: 0x06000159 RID: 345 RVA: 0x00018374 File Offset: 0x00016574
	private void Awake()
	{
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		int[] engineUpgradeList = Profile.Instance.Recipe._engineUpgradeList;
		this._gearboxLevel = engineUpgradeList[3] + 1;
		this._nitrouslevel = engineUpgradeList[7] + 1;
		int num = engineUpgradeList[0];
		num = Mathf.Clamp(num + 1, 0, this._turboMapping.Length - 1);
		this._turboLevel = this._turboMapping[num];
		this._loopingEmitters = new CarAudio.LoopingEmitter[Enum.GetValues(typeof(CarAudio.LoopingAudioType)).Length];
		if (this._revLimiter != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._revLimiter;
			this._loopingEmitters[0] = new CarAudio.LoopingEmitter(audioEmitter);
		}
		if (this._skidding != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._skidding;
			this._loopingEmitters[1] = new CarAudio.LoopingEmitter(audioEmitter);
		}
		if (this._braking != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._braking;
			this._loopingEmitters[2] = new CarAudio.LoopingEmitter(audioEmitter);
		}
		if (this._superchargerWhine != null)
		{
			AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
			audioEmitter.m_AudioEvent = this._superchargerWhine;
			this._loopingEmitters[3] = new CarAudio.LoopingEmitter(audioEmitter);
			this._superchargerWhineBasePitch = this._superchargerWhine.m_PitchST;
		}
		this._soundsEnabled = true;
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x0600015B RID: 347 RVA: 0x0000316E File Offset: 0x0000136E
	// (set) Token: 0x0600015A RID: 346 RVA: 0x00003165 File Offset: 0x00001365
	public bool AI { private get; set; }

	// Token: 0x0600015C RID: 348 RVA: 0x000184EC File Offset: 0x000166EC
	public void Shift()
	{
		if (this._soundsEnabled && !this.AI)
		{
			this._audioEmitter.Play(this._shiftLevels[this._gearboxLevel]);
			if (this._eAspirationType == CarTorque.ASPIRATION_TYPE.TURBO_CHARGED || DebugSettings.AlwaysTurbocharged)
			{
				this._audioEmitter.Play(this._turboBlowoffLevels[this._turboLevel]);
			}
		}
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00018558 File Offset: 0x00016758
	public void Nitrous(int level, float volume)
	{
		if (this._soundsEnabled && this._nitrouslevel != -1)
		{
			this._audioEmitter.SetVolumeScalar(volume);
			this._audioEmitter.Play(this._nitrousLevels[Mathf.Clamp(level, 0, this._nitrousLevels.Length - 1)]);
		}
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00003176 File Offset: 0x00001376
	public void StartRace()
	{
		if (this._soundsEnabled)
		{
			this.WheelSpin();
		}
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00003189 File Offset: 0x00001389
	private void WheelSpin()
	{
		this._audioEmitter.Play(this._wheelspin);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0000319D File Offset: 0x0000139D
	public void LoopingAudio(CarAudio.LoopingAudioType eLAT, bool enable)
	{
		this.LoopingAudio(eLAT, enable, 1f);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x000185AC File Offset: 0x000167AC
	public void LoopingAudio(CarAudio.LoopingAudioType eLAT, bool enable, float volume)
	{
		if (this._soundsEnabled)
		{
			CarAudio.LoopingEmitter loopingEmitter = this._loopingEmitters[(int)eLAT];
			if (enable && eLAT == CarAudio.LoopingAudioType.kRevLimiter && !this.AllowRevLimiter)
			{
				return;
			}
			loopingEmitter.Play(enable);
			loopingEmitter.SetVolume(volume);
		}
	}

	// Token: 0x06000162 RID: 354 RVA: 0x000185F4 File Offset: 0x000167F4
	public void EnableSounds(bool enable, CarTorque.ASPIRATION_TYPE eAspiration)
	{
		this._eAspirationType = eAspiration;
		this._soundsEnabled = enable;
		if (!enable)
		{
			foreach (CarAudio.LoopingEmitter loopingEmitter in this._loopingEmitters)
			{
				loopingEmitter.Play(false);
			}
		}
		else if (this._eAspirationType == CarTorque.ASPIRATION_TYPE.SUPER_CHARGED || DebugSettings.AlwaysSupercharged)
		{
			this.LoopingAudio(CarAudio.LoopingAudioType.kSuperCharger, true);
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000163 RID: 355 RVA: 0x000031AC File Offset: 0x000013AC
	// (set) Token: 0x06000164 RID: 356 RVA: 0x000031B4 File Offset: 0x000013B4
	public bool AllowRevLimiter
	{
		get
		{
			return this._allowRevLimiter;
		}
		set
		{
			if (!value)
			{
				this._loopingEmitters[0].Play(false);
			}
			this._allowRevLimiter = value;
		}
	}

	// Token: 0x1700003B RID: 59
	// (set) Token: 0x06000165 RID: 357 RVA: 0x00018660 File Offset: 0x00016860
	public float RPM
	{
		set
		{
			float num = this._superchargerWhineBasePitch + value * 1f;
			this._loopingEmitters[3].SetPitch(num);
		}
	}

	// Token: 0x04000139 RID: 313
	public AudioEvent[] _shiftLevels;

	// Token: 0x0400013A RID: 314
	public AudioEvent[] _nitrousLevels;

	// Token: 0x0400013B RID: 315
	public AudioEvent[] _turboBlowoffLevels;

	// Token: 0x0400013C RID: 316
	public AudioEvent _wheelspin;

	// Token: 0x0400013D RID: 317
	public AudioEvent _revLimiter;

	// Token: 0x0400013E RID: 318
	public AudioEvent _skidding;

	// Token: 0x0400013F RID: 319
	public AudioEvent _braking;

	// Token: 0x04000140 RID: 320
	public AudioEvent _superchargerWhine;

	// Token: 0x04000141 RID: 321
	public float _superChargerPitchSpreadST = 1f;

	// Token: 0x04000142 RID: 322
	private CarAudio.LoopingEmitter[] _loopingEmitters;

	// Token: 0x04000143 RID: 323
	private AudioEmitter _audioEmitter;

	// Token: 0x04000144 RID: 324
	private int _gearboxLevel;

	// Token: 0x04000145 RID: 325
	private int _nitrouslevel;

	// Token: 0x04000146 RID: 326
	private int _turboLevel;

	// Token: 0x04000147 RID: 327
	private bool _soundsEnabled;

	// Token: 0x04000148 RID: 328
	private readonly int[] _turboMapping = new int[] { 0, 0, 1, 1, 2, 3 };

	// Token: 0x04000149 RID: 329
	private CarTorque.ASPIRATION_TYPE _eAspirationType;

	// Token: 0x0400014A RID: 330
	private float _superchargerWhineBasePitch;

	// Token: 0x0400014B RID: 331
	private bool _allowRevLimiter = true;

	// Token: 0x02000030 RID: 48
	[HideInInspector]
	public enum LoopingAudioType
	{
		// Token: 0x0400014E RID: 334
		kRevLimiter,
		// Token: 0x0400014F RID: 335
		kSkid,
		// Token: 0x04000150 RID: 336
		kBraking,
		// Token: 0x04000151 RID: 337
		kSuperCharger
	}

	// Token: 0x02000031 RID: 49
	private class LoopingEmitter
	{
		// Token: 0x06000166 RID: 358 RVA: 0x000031D1 File Offset: 0x000013D1
		public LoopingEmitter(AudioEmitter e)
		{
			this._emitter = e;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0001868C File Offset: 0x0001688C
		public void Play(bool enable)
		{
			if (enable && !this._playing)
			{
				this._emitter.Play();
			}
			else if (!enable && this._playing)
			{
				this._emitter.FadeOut(0.5f);
			}
			this._playing = enable;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000031E0 File Offset: 0x000013E0
		public void SetPitch(float pitch)
		{
			if (this._playing)
			{
				this._emitter.SetPitchST(pitch);
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000031F9 File Offset: 0x000013F9
		public void SetVolume(float volume)
		{
			if (this._playing)
			{
				this._emitter.SetVolumeScalar(AudioControl.SFXLevel * volume);
			}
		}

		// Token: 0x04000152 RID: 338
		public AudioEmitter _emitter;

		// Token: 0x04000153 RID: 339
		public bool _playing;
	}
}
