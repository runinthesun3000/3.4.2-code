using System;
using UnityEngine;

// Token: 0x02000035 RID: 53
public class AudioJukebox : MonoBehaviour
{
	// Token: 0x060001D1 RID: 465 RVA: 0x00019F7C File Offset: 0x0001817C
	public void Awake()
	{
		GlobalSettings.SetUpGlobalGameSettingsGameObject();
		this.m_CurrentAudioEvent = this.m_AudioEvent;
		this.m_AudioEmitters[0] = base.gameObject.AddComponent<AudioEmitter>();
		this.m_AudioEmitters[0].m_AudioEvent = this.m_AudioEvent;
		this.m_AudioEmitters[1] = base.gameObject.AddComponent<AudioEmitter>();
		this.m_AudioEmitters[1].m_AudioEvent = this.m_AudioEvent;
		this.m_AudioEmitters[0].Stop();
		this.m_AudioEmitters[1].Stop();
		this.m_CurrentAudioEmitterID = 0;
		this.m_CycleTimer = new Timer(this.m_CycleTime, true);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0001A01C File Offset: 0x0001821C
	public void Start()
	{
		if (this.m_IsForMusic)
		{
			bool flag = false;
			Messenger<bool>.Broadcast(GlobalSettings.GetGlobalSettingsGameObject(), "GetIsMusicMuted", ref flag);
			this.Mute(flag);
		}
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0001A050 File Offset: 0x00018250
	public void OnEnable()
	{
		Messenger.AddListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger<bool, bool>.AddListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
		Messenger<AudioEvent>.AddListener(base.gameObject, "SetAudioJukeboxAudioEvent", new Callback<AudioEvent>(this.OnSetAudioJukeboxAudioEvent));
		Messenger.AddListener(base.gameObject, "SetAudioJukeboxAudioEventNull", new Callback(this.OnSetAudioJukeboxAudioEventNull));
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0001A0D0 File Offset: 0x000182D0
	public void OnDisable()
	{
		Messenger.RemoveListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger<bool, bool>.RemoveListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
		Messenger<AudioEvent>.RemoveListener(base.gameObject, "SetAudioJukeboxAudioEvent", new Callback<AudioEvent>(this.OnSetAudioJukeboxAudioEvent));
		Messenger.RemoveListener(base.gameObject, "SetAudioJukeboxAudioEventNull", new Callback(this.OnSetAudioJukeboxAudioEventNull));
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00006338 File Offset: 0x00004538
	public void Update()
	{
		if (!this._paused)
		{
			this.m_CycleTimer.Update();
			if (this.m_CycleTimer.GetIsElapsed())
			{
				this.PlayNewAudioClip();
				this.m_CycleTimer.Reset();
			}
		}
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00006371 File Offset: 0x00004571
	private void OnRestart()
	{
		this._paused = false;
		this.SetAudioEvent(this.m_AudioEvent);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00006386 File Offset: 0x00004586
	private void OnMuteAudioJukebox(ref bool DoMute, ref bool OnlyIfIsForMusic)
	{
		if (!OnlyIfIsForMusic || this.m_IsForMusic)
		{
			this.Mute(DoMute);
		}
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x000063A2 File Offset: 0x000045A2
	private void OnSetAudioJukeboxAudioEventNull()
	{
		this.SetAudioEvent(null);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x000063AB File Offset: 0x000045AB
	private void OnSetAudioJukeboxAudioEvent(ref AudioEvent AudioEvent)
	{
		this.SetAudioEvent(AudioEvent);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x000063B5 File Offset: 0x000045B5
	private void Mute(bool DoMute)
	{
		this.m_AudioEmitters[0].Mute(DoMute);
		this.m_AudioEmitters[1].Mute(DoMute);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x000063D3 File Offset: 0x000045D3
	private void SetAudioEvent(AudioEvent AudioEvent)
	{
		this.m_CurrentAudioEvent = AudioEvent;
		this.m_AudioEmitters[0].m_AudioEvent = AudioEvent;
		this.m_AudioEmitters[1].m_AudioEvent = AudioEvent;
		this.PlayNewAudioClip();
		this.m_CycleTimer.Reset();
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0001A150 File Offset: 0x00018350
	private void PlayNewAudioClip()
	{
		this.FadeOutCurrentAudioEmitter(this.m_FadeOutTime);
		this.m_CurrentAudioEmitterID = ((this.m_CurrentAudioEmitterID != 0) ? 0 : 1);
		this.m_AudioEmitters[this.m_CurrentAudioEmitterID].Play();
		this.m_AudioEmitters[this.m_CurrentAudioEmitterID].FadeIn(this.m_FadeInTime);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00006409 File Offset: 0x00004609
	private void FadeOutCurrentAudioEmitter(float FadeTime)
	{
		if (this.m_AudioEmitters[this.m_CurrentAudioEmitterID].GetIsPlaying())
		{
			this.m_AudioEmitters[this.m_CurrentAudioEmitterID].FadeOut(FadeTime);
		}
	}

	// Token: 0x04000186 RID: 390
	public AudioEvent m_AudioEvent;

	// Token: 0x04000187 RID: 391
	public float m_FadeInTime = 1f;

	// Token: 0x04000188 RID: 392
	public float m_FadeOutTime = 1f;

	// Token: 0x04000189 RID: 393
	public float m_CycleTime = 60f;

	// Token: 0x0400018A RID: 394
	public bool m_IsForMusic = true;

	// Token: 0x0400018B RID: 395
	private AudioEmitter[] m_AudioEmitters = new AudioEmitter[2];

	// Token: 0x0400018C RID: 396
	private AudioEvent m_CurrentAudioEvent;

	// Token: 0x0400018D RID: 397
	private int m_CurrentAudioEmitterID;

	// Token: 0x0400018E RID: 398
	private Timer m_CycleTimer;

	// Token: 0x0400018F RID: 399
	private bool _paused = true;
}
