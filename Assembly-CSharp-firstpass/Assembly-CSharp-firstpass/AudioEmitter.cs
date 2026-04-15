using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class AudioEmitter : MonoBehaviour
{
	// Token: 0x060001A9 RID: 425 RVA: 0x00019328 File Offset: 0x00017528
	public void Awake()
	{
		AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.volume = 1f;
		this.AddAudioSourceTracker(audioSource);
		this.m_FadeTimer = new Timer(0f, true);
		this.m_VolumeScalar = Utilities.VolumeDecibelsToScalar(this.m_InitialVolumeDB);
		this.m_PitchScalar = Utilities.PitchSemitonesToScalar(this.m_InitialPitchST);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00006169 File Offset: 0x00004369
	public void Start()
	{
		if (this.m_PlayAtStart)
		{
			this.Play();
		}
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00019390 File Offset: 0x00017590
	public void OnDestroy()
	{
		for (int i = 1; i < this.m_AudioSourceTrackers.Count; i++)
		{
			AudioEmitter.AudioSourceTracker audioSourceTracker = this.m_AudioSourceTrackers[i];
			if (null != audioSourceTracker.m_AudioSource)
			{
				global::UnityEngine.Object.Destroy(audioSourceTracker.m_AudioSource.gameObject);
			}
		}
		this.m_AudioSourceTrackers.Clear();
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000617D File Offset: 0x0000437D
	public void Update()
	{
		this.UpdateAudioSources();
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00006185 File Offset: 0x00004385
	public void Update(float TimeDelta)
	{
		this.UpdateAudioSources(TimeDelta);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000618E File Offset: 0x0000438E
	public void SetVolumeScalar(float VolumeScalar)
	{
		this.m_VolumeScalar = Mathf.Clamp(VolumeScalar, 0.0001f, 1f);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x000061A6 File Offset: 0x000043A6
	public void SetVolumeDB(float VolumeDB)
	{
		this.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(VolumeDB));
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000061B4 File Offset: 0x000043B4
	public void SetPitchScalar(float PitchScalar)
	{
		this.m_PitchScalar = Mathf.Clamp(PitchScalar, 0.0625f, 16f);
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060001B1 RID: 433 RVA: 0x000061CC File Offset: 0x000043CC
	public float PitchScalar
	{
		get
		{
			return this.m_PitchScalar;
		}
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x000061D4 File Offset: 0x000043D4
	public void SetPitchST(float PitchST)
	{
		this.SetPitchScalar(Utilities.PitchSemitonesToScalar(PitchST));
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000061E2 File Offset: 0x000043E2
	public bool Play()
	{
		return this.SelectAndPlayAudioClip();
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x000061EA File Offset: 0x000043EA
	public bool Play(AudioEvent NewAudioEvent)
	{
		this.m_AudioEvent = NewAudioEvent;
		return this.Play();
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x000193F4 File Offset: 0x000175F4
	public bool Stop(bool OnlyLoops, bool AllowNativeFadeOut)
	{
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			if (null != audioSourceTracker.m_AudioSource && (!OnlyLoops || audioSourceTracker.m_AudioSource.loop))
			{
				if (null != audioSourceTracker.m_AudioEvent && AllowNativeFadeOut && audioSourceTracker.m_AudioEvent.m_FadeOutTime > 0f)
				{
					this.SetFade(audioSourceTracker.m_FadeTimer, ref audioSourceTracker.m_FadeState, AudioEmitter.FadeState.Out, audioSourceTracker.m_AudioEvent.m_FadeOutTime);
				}
				else
				{
					audioSourceTracker.m_AudioSource.Stop();
				}
			}
		}
		return true;
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x000061F9 File Offset: 0x000043F9
	public bool Stop(bool OnlyLoops)
	{
		return this.Stop(OnlyLoops, true);
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00006203 File Offset: 0x00004403
	public bool Stop()
	{
		return this.Stop(false, true);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000620D File Offset: 0x0000440D
	public bool FadeIn(float FadeTime)
	{
		this.SetFade(this.m_FadeTimer, ref this.m_FadeState, AudioEmitter.FadeState.In, FadeTime);
		this.UpdateAudioSources();
		return true;
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000622A File Offset: 0x0000442A
	public bool FadeOut(float FadeTime)
	{
		this.SetFade(this.m_FadeTimer, ref this.m_FadeState, AudioEmitter.FadeState.Out, FadeTime);
		this.UpdateAudioSources();
		return true;
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000194CC File Offset: 0x000176CC
	public bool GetIsPlaying(AudioEvent TestAudioEvent)
	{
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			if (null != audioSourceTracker.m_AudioSource && (AudioListener.pause || audioSourceTracker.m_AudioSource.isPlaying) && (null == TestAudioEvent || (null != audioSourceTracker.m_AudioEvent && TestAudioEvent.GetInstanceID() == audioSourceTracker.m_AudioEvent.GetInstanceID())))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00006247 File Offset: 0x00004447
	public bool GetIsPlaying()
	{
		return this.GetIsPlaying(null);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00019588 File Offset: 0x00017788
	public void Mute(bool DoMute)
	{
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			audioSourceTracker.m_AudioSource.mute = DoMute;
		}
		this.m_IsMuted = DoMute;
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000195F0 File Offset: 0x000177F0
	private AudioEmitter.AudioSourceTracker AddAudioSourceTracker(AudioSource AudioSourceToTrack)
	{
		AudioEmitter.AudioSourceTracker audioSourceTracker = new AudioEmitter.AudioSourceTracker();
		audioSourceTracker.m_AudioSource = AudioSourceToTrack;
		audioSourceTracker.m_NativeVolumeScalar = AudioSourceToTrack.volume;
		audioSourceTracker.m_NativePitchScalar = AudioSourceToTrack.pitch;
		this.m_AudioSourceTrackers.Add(audioSourceTracker);
		return audioSourceTracker;
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00006250 File Offset: 0x00004450
	private void RemoveAudioSourceTracker(int AudioSourceTrackerIndex)
	{
		this.m_AudioSourceTrackers.RemoveAt(AudioSourceTrackerIndex);
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00019630 File Offset: 0x00017830
	private void SetFade(Timer FadeTimer, ref AudioEmitter.FadeState CurrentFadeState, AudioEmitter.FadeState NewFadeState, float FadeTime)
	{
		if (NewFadeState == AudioEmitter.FadeState.None)
		{
			FadeTimer.Elapse();
			CurrentFadeState = AudioEmitter.FadeState.None;
		}
		else
		{
			FadeTime = Mathf.Max(FadeTime, 0.0001f);
			float length = FadeTimer.GetLength();
			float elapsed = FadeTimer.GetElapsed();
			float remaining = FadeTimer.GetRemaining();
			FadeTimer.SetLength(FadeTime);
			if (NewFadeState == AudioEmitter.FadeState.In)
			{
				if (CurrentFadeState == AudioEmitter.FadeState.Out)
				{
					FadeTimer.SetRemaining(elapsed / length * FadeTime);
				}
				else if (CurrentFadeState == AudioEmitter.FadeState.In)
				{
					FadeTimer.SetRemaining(remaining / length * FadeTime);
				}
				else
				{
					FadeTimer.Reset();
				}
				CurrentFadeState = AudioEmitter.FadeState.In;
			}
			else if (NewFadeState == AudioEmitter.FadeState.Out)
			{
				if (CurrentFadeState == AudioEmitter.FadeState.In)
				{
					FadeTimer.SetRemaining(elapsed / length * FadeTime);
				}
				else if (CurrentFadeState == AudioEmitter.FadeState.Out)
				{
					FadeTimer.SetRemaining(remaining / length * FadeTime);
				}
				else
				{
					FadeTimer.Reset();
				}
				CurrentFadeState = AudioEmitter.FadeState.Out;
			}
		}
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00019708 File Offset: 0x00017908
	private bool SelectAndPlayAudioClip()
	{
		bool flag = false;
		if (null != this.m_AudioEvent && this.m_AudioEvent.GetHasAudioClips())
		{
			AudioSource audioSource = null;
			AudioEmitter.AudioSourceTracker audioSourceTracker = null;
			switch (this.m_PlayMode)
			{
			case AudioEmitter.PlayMode.Interrupt:
				audioSourceTracker = this.m_AudioSourceTrackers[0];
				audioSourceTracker.m_AudioSource.Stop();
				audioSourceTracker.m_FadeState = AudioEmitter.FadeState.None;
				audioSource = audioSourceTracker.m_AudioSource;
				if (!this.m_AudioEvent.PrimeAudioSource(audioSource))
				{
					global::EB.Debug.LogError(base.name + ":  Failed to prime AudioSource using AudioEvent " + this.m_AudioEvent.name, new object[0]);
				}
				else
				{
					flag = true;
				}
				audioSourceTracker.m_NativeVolumeScalar = audioSource.volume;
				audioSourceTracker.m_NativePitchScalar = audioSource.pitch;
				break;
			case AudioEmitter.PlayMode.Stack:
			case AudioEmitter.PlayMode.Breadcrumb:
			case AudioEmitter.PlayMode.Orphan:
			{
				GameObject gameObject = new GameObject(base.gameObject.name + "_AudioEmitter");
				audioSource = gameObject.AddComponent<AudioSource>();
				if (!this.m_AudioEvent.PrimeAudioSource(audioSource))
				{
					global::EB.Debug.LogError(base.name + ":  Failed to prime AudioSource using AudioEvent " + this.m_AudioEvent.name, new object[0]);
					global::UnityEngine.Object.Destroy(gameObject);
				}
				else if (null == audioSource.clip)
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
				else
				{
					audioSource.volume = this.m_AudioEvent.m_AudioCategory.GetVolumeScalar();
					if (this.m_PlayMode != AudioEmitter.PlayMode.Orphan)
					{
						audioSourceTracker = this.AddAudioSourceTracker(audioSource);
					}
					if (this.m_PlayMode == AudioEmitter.PlayMode.Stack)
					{
						gameObject.transform.parent = base.gameObject.transform;
						gameObject.transform.localPosition = Vector3.zero;
					}
					else
					{
						gameObject.transform.Translate(base.transform.position, Space.World);
					}
					flag = true;
				}
				break;
			}
			default:
				global::EB.Debug.LogError("Invalid SourceMode " + this.m_PlayMode + " !", new object[0]);
				break;
			}
			if (flag && null != audioSource.clip)
			{
				if (this.m_PlayMode == AudioEmitter.PlayMode.Orphan)
				{
					AudioSource audioSource2 = audioSource;
					float volume = audioSource2.volume;
					float volumeScalar = this.m_VolumeScalar;
					audioSource.volume = volumeScalar;
					audioSource2.volume = volume * volumeScalar;
					audioSource.Play();
					global::UnityEngine.Object.Destroy(audioSource.gameObject, audioSource.clip.length);
				}
				else
				{
					audioSourceTracker.m_AudioEvent = this.m_AudioEvent;
					if (this.m_AudioEvent.m_FadeInTime > 0f)
					{
						this.SetFade(audioSourceTracker.m_FadeTimer, ref audioSourceTracker.m_FadeState, AudioEmitter.FadeState.In, this.m_AudioEvent.m_FadeInTime);
					}
					else
					{
						this.SetFade(audioSourceTracker.m_FadeTimer, ref audioSourceTracker.m_FadeState, AudioEmitter.FadeState.None, this.m_AudioEvent.m_FadeInTime);
					}
					float fadeVolumeScalar = AudioEmitter.GetFadeVolumeScalar(this.m_FadeState, this.m_FadeTimer);
					float fadeVolumeScalar2 = AudioEmitter.GetFadeVolumeScalar(audioSourceTracker.m_FadeState, audioSourceTracker.m_FadeTimer);
					audioSource.volume = this.m_VolumeScalar * audioSourceTracker.m_NativeVolumeScalar * audioSourceTracker.m_AudioEvent.GetAudioCategoryVolumeScalar() * fadeVolumeScalar * fadeVolumeScalar2;
					audioSource.pitch = this.m_PitchScalar * audioSourceTracker.m_NativePitchScalar;
					audioSource.mute = this.m_IsMuted;
					audioSource.Play();
				}
			}
		}
		return flag;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00019A40 File Offset: 0x00017C40
	private static float GetFadeVolumeScalar(AudioEmitter.FadeState FadeState, Timer FadeTimer)
	{
		float num = 1f;
		switch (FadeState)
		{
		case AudioEmitter.FadeState.None:
			num = 1f;
			break;
		case AudioEmitter.FadeState.In:
			num = FadeTimer.GetElapsedRatio();
			break;
		case AudioEmitter.FadeState.Out:
			num = FadeTimer.GetRemainingRatio();
			break;
		}
		return num;
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00019A90 File Offset: 0x00017C90
	private void HousecleanAudioSources()
	{
		for (int i = this.m_AudioSourceTrackers.Count - 1; i > 0; i--)
		{
			AudioEmitter.AudioSourceTracker audioSourceTracker = this.m_AudioSourceTrackers[i];
			if (null != audioSourceTracker.m_AudioSource && !AudioListener.pause && !audioSourceTracker.m_AudioSource.isPlaying)
			{
				global::UnityEngine.Object.Destroy(audioSourceTracker.m_AudioSource.gameObject);
				audioSourceTracker.m_AudioSource = null;
			}
			if (null == audioSourceTracker.m_AudioSource)
			{
				this.RemoveAudioSourceTracker(i);
			}
		}
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00019B24 File Offset: 0x00017D24
	private void UpdateAudioSources(float TimeDelta)
	{
		this.HousecleanAudioSources();
		this.m_FadeTimer.Update(TimeDelta);
		float fadeVolumeScalar = AudioEmitter.GetFadeVolumeScalar(this.m_FadeState, this.m_FadeTimer);
		foreach (AudioEmitter.AudioSourceTracker audioSourceTracker in this.m_AudioSourceTrackers)
		{
			audioSourceTracker.m_FadeTimer.Update(TimeDelta);
			float fadeVolumeScalar2 = AudioEmitter.GetFadeVolumeScalar(audioSourceTracker.m_FadeState, audioSourceTracker.m_FadeTimer);
			audioSourceTracker.m_AudioSource.volume = this.m_VolumeScalar * audioSourceTracker.m_NativeVolumeScalar * fadeVolumeScalar * fadeVolumeScalar2;
			if (null != audioSourceTracker.m_AudioEvent)
			{
				audioSourceTracker.m_AudioSource.volume *= audioSourceTracker.m_AudioEvent.GetAudioCategoryVolumeScalar();
			}
			audioSourceTracker.m_AudioSource.mute = this.m_IsMuted;
			if (audioSourceTracker.m_FadeState == AudioEmitter.FadeState.Out && audioSourceTracker.m_FadeTimer.GetIsElapsed())
			{
				audioSourceTracker.m_AudioSource.Stop();
				audioSourceTracker.m_FadeState = AudioEmitter.FadeState.None;
			}
			audioSourceTracker.m_AudioSource.pitch = this.m_PitchScalar * audioSourceTracker.m_NativePitchScalar;
		}
		if (this.m_FadeState == AudioEmitter.FadeState.Out && this.m_FadeTimer.GetIsElapsed())
		{
			this.Stop(false, false);
			this.m_FadeState = AudioEmitter.FadeState.None;
		}
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000625E File Offset: 0x0000445E
	private void UpdateAudioSources()
	{
		this.UpdateAudioSources(global::UnityEngine.Time.deltaTime);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000626B File Offset: 0x0000446B
	private void OnClick()
	{
		if (!this.IgnoreOnClickMessages)
		{
			this.Play();
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000627F File Offset: 0x0000447F
	// (set) Token: 0x060001C7 RID: 455 RVA: 0x00006287 File Offset: 0x00004487
	public bool IgnoreOnClickMessages { get; set; }

	// Token: 0x04000155 RID: 341
	private const string s_ClonedAudioSourceGameObjectNameSuffix = "_AudioEmitter";

	// Token: 0x04000156 RID: 342
	public bool m_PlayAtStart;

	// Token: 0x04000157 RID: 343
	public AudioEvent m_AudioEvent;

	// Token: 0x04000158 RID: 344
	public AudioEmitter.PlayMode m_PlayMode;

	// Token: 0x04000159 RID: 345
	[HideInInspector]
	public float m_InitialVolumeDB;

	// Token: 0x0400015A RID: 346
	[HideInInspector]
	public float m_InitialPitchST;

	// Token: 0x0400015B RID: 347
	private float m_VolumeScalar = 1f;

	// Token: 0x0400015C RID: 348
	private float m_PitchScalar = 1f;

	// Token: 0x0400015D RID: 349
	private List<AudioEmitter.AudioSourceTracker> m_AudioSourceTrackers = new List<AudioEmitter.AudioSourceTracker>();

	// Token: 0x0400015E RID: 350
	private Timer m_FadeTimer;

	// Token: 0x0400015F RID: 351
	private AudioEmitter.FadeState m_FadeState;

	// Token: 0x04000160 RID: 352
	private bool m_IsMuted;

	// Token: 0x02000030 RID: 48
	public enum PlayMode
	{
		// Token: 0x04000163 RID: 355
		Interrupt,
		// Token: 0x04000164 RID: 356
		Stack,
		// Token: 0x04000165 RID: 357
		Breadcrumb,
		// Token: 0x04000166 RID: 358
		Orphan
	}

	// Token: 0x02000031 RID: 49
	public enum FadeState
	{
		// Token: 0x04000168 RID: 360
		None,
		// Token: 0x04000169 RID: 361
		In,
		// Token: 0x0400016A RID: 362
		Out
	}

	// Token: 0x02000032 RID: 50
	private class AudioSourceTracker
	{
		// Token: 0x0400016B RID: 363
		public AudioEvent m_AudioEvent;

		// Token: 0x0400016C RID: 364
		public AudioSource m_AudioSource;

		// Token: 0x0400016D RID: 365
		public float m_NativeVolumeScalar = 1f;

		// Token: 0x0400016E RID: 366
		public float m_NativePitchScalar = 1f;

		// Token: 0x0400016F RID: 367
		public Timer m_FadeTimer = new Timer(0f, true);

		// Token: 0x04000170 RID: 368
		public AudioEmitter.FadeState m_FadeState;
	}
}
