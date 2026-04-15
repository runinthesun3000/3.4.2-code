using System;
using EB;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class AudioControl : MonoBehaviour
{
	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600013E RID: 318 RVA: 0x00002FDC File Offset: 0x000011DC
	// (set) Token: 0x0600013F RID: 319 RVA: 0x00002FE3 File Offset: 0x000011E3
	public static AudioControl Instance { get; private set; }

	// Token: 0x06000140 RID: 320 RVA: 0x00018040 File Offset: 0x00016240
	private void Awake()
	{
		AudioControl.Instance = this;
		this._audioMix = base.GetComponent<AudioMix>();
		AudioControl.Instance._MusicLevel = Options.Music;
		AudioControl.Instance._SFXLevel = Options.SFX;
		RevEngineModel.GlobalVolume = AudioControl.SFXLevel;
		this._utilityOneshot = base.GetComponent<AudioEmitter>();
		this._pauseMix = Util.GetObjectExactMatch(base.gameObject, "PauseMix").GetComponent<AudioMix>();
		this._muteMix = Util.GetObjectExactMatch(base.gameObject, "MuteMix").GetComponent<AudioMix>();
		global::EB.Debug.Log(string.Format("AudioControl on startup : output sample rate {0}Hz", AudioSettings.outputSampleRate), new object[0]);
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000142 RID: 322 RVA: 0x00002FFE File Offset: 0x000011FE
	// (set) Token: 0x06000141 RID: 321 RVA: 0x00002FEB File Offset: 0x000011EB
	public static float MusicLevel
	{
		get
		{
			return AudioControl.Instance._MusicLevel;
		}
		set
		{
			AudioControl.Instance._MusicLevel = value;
			Options.Music = value;
		}
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000144 RID: 324 RVA: 0x0000300A File Offset: 0x0000120A
	// (set) Token: 0x06000143 RID: 323 RVA: 0x000180E8 File Offset: 0x000162E8
	private float _MusicLevel
	{
		get
		{
			return this._musicLevel;
		}
		set
		{
			foreach (AudioCategory audioCategory in this._audioMix.AudioCategories)
			{
				if (audioCategory.name.EndsWith("MX"))
				{
					audioCategory.Modulate = value;
				}
			}
			this._musicLevel = value;
		}
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000146 RID: 326 RVA: 0x0000302B File Offset: 0x0000122B
	// (set) Token: 0x06000145 RID: 325 RVA: 0x00003012 File Offset: 0x00001212
	public static float SFXLevel
	{
		get
		{
			return AudioControl.Instance._SFXLevel;
		}
		set
		{
			AudioControl.Instance._SFXLevel = value;
			Options.SFX = value;
			RevEngineModel.GlobalVolume = value;
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000148 RID: 328 RVA: 0x00003037 File Offset: 0x00001237
	// (set) Token: 0x06000147 RID: 327 RVA: 0x0001813C File Offset: 0x0001633C
	private float _SFXLevel
	{
		get
		{
			return this._sfxLevel;
		}
		set
		{
			foreach (AudioCategory audioCategory in this._audioMix.AudioCategories)
			{
				if (!audioCategory.name.EndsWith("MX"))
				{
					audioCategory.Modulate = value;
				}
			}
			this._sfxLevel = value;
		}
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00018190 File Offset: 0x00016390
	public static void Pause(bool pause)
	{
		if (pause != AudioControl.Paused)
		{
			bool flag = true;
			if (pause)
			{
				Messenger<AudioMix>.BroadcastToAllListeners("ActivateAudioMix", ref AudioControl.Instance._pauseMix);
			}
			else
			{
				Messenger<AudioMix, bool>.BroadcastToAllListeners("DeactivateAudioMix", ref AudioControl.Instance._pauseMix, ref flag);
			}
			AudioControl.Paused = pause;
		}
	}

	// Token: 0x0600014A RID: 330 RVA: 0x000181E8 File Offset: 0x000163E8
	public static void Mute(bool mute)
	{
		if (mute != AudioControl.Muted)
		{
			bool flag = true;
			if (mute)
			{
				Messenger<AudioMix>.BroadcastToAllListeners("ActivateAudioMix", ref AudioControl.Instance._muteMix);
			}
			else
			{
				Messenger<AudioMix, bool>.BroadcastToAllListeners("DeactivateAudioMix", ref AudioControl.Instance._muteMix, ref flag);
			}
			AudioControl.Muted = mute;
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600014B RID: 331 RVA: 0x0000303F File Offset: 0x0000123F
	// (set) Token: 0x0600014C RID: 332 RVA: 0x00003046 File Offset: 0x00001246
	private static bool Paused { get; set; }

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x0600014D RID: 333 RVA: 0x0000304E File Offset: 0x0000124E
	// (set) Token: 0x0600014E RID: 334 RVA: 0x00003055 File Offset: 0x00001255
	private static bool Muted { get; set; }

	// Token: 0x0600014F RID: 335 RVA: 0x00018240 File Offset: 0x00016440
	private void _Pause(bool pause)
	{
		foreach (AudioCategory audioCategory in this._audioMix.AudioCategories)
		{
			if (!audioCategory.name.EndsWith("MX"))
			{
				audioCategory.Muted = pause;
			}
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0000305D File Offset: 0x0000125D
	public static void EnableJukebox(bool enable)
	{
		if (enable)
		{
			Messenger.BroadcastToAllListeners("Restart");
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00003070 File Offset: 0x00001270
	public static void PlaySoftCurrencyUp()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._softCurrencyUp);
		}
	}

	// Token: 0x06000152 RID: 338 RVA: 0x0000309C File Offset: 0x0000129C
	public static void PlayHardCurrencyUp()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._hardCurrencyUp);
		}
	}

	// Token: 0x06000153 RID: 339 RVA: 0x000030C8 File Offset: 0x000012C8
	public static void PlayEnergyUp()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._energyUp);
		}
	}

	// Token: 0x06000154 RID: 340 RVA: 0x000030F4 File Offset: 0x000012F4
	public static void PlayOutOfFuel()
	{
		if (AudioControl.Instance != null)
		{
			AudioControl.Instance._utilityOneshot.Play(AudioControl.Instance._outOfFuel);
		}
	}

	// Token: 0x04000127 RID: 295
	public AudioEvent _softCurrencyUp;

	// Token: 0x04000128 RID: 296
	public AudioEvent _hardCurrencyUp;

	// Token: 0x04000129 RID: 297
	public AudioEvent _energyUp;

	// Token: 0x0400012A RID: 298
	public AudioEvent _energyFull;

	// Token: 0x0400012B RID: 299
	public AudioEvent _outOfFuel;

	// Token: 0x0400012C RID: 300
	private AudioEmitter _utilityOneshot;

	// Token: 0x0400012D RID: 301
	private AudioMix _pauseMix;

	// Token: 0x0400012E RID: 302
	private AudioMix _muteMix;

	// Token: 0x0400012F RID: 303
	private AudioMix _audioMix;

	// Token: 0x04000130 RID: 304
	private float _musicLevel;

	// Token: 0x04000131 RID: 305
	private float _sfxLevel;
}
