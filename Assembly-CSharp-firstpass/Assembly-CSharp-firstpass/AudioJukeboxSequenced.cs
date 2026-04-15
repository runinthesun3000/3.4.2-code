using System;
using EB;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class AudioJukeboxSequenced : MonoBehaviour
{
	// Token: 0x060001DF RID: 479 RVA: 0x0001A1B0 File Offset: 0x000183B0
	public void Awake()
	{
		GlobalSettings.SetUpGlobalGameSettingsGameObject();
		this.m_AudioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this.m_AudioEmitter.m_PlayAtStart = false;
		this.m_AudioEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this.m_Timer = new Timer(0f, true);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0001A1FC File Offset: 0x000183FC
	public void Start()
	{
		if (this.m_IsForMusic)
		{
			bool flag = Options.SFX == 0f;
			Messenger<bool>.Broadcast(GlobalSettings.GetGlobalSettingsGameObject(), "GetIsMusicMuted", ref flag);
			this.Mute(flag);
		}
		this.Restart();
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0001A240 File Offset: 0x00018440
	public void OnEnable()
	{
		global::UnityEngine.Debug.Log("Adding audiojukebox callbacks.");
		Messenger.AddListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger.AddListener(base.gameObject, "AudioJukeboxAdvance", new Callback(this.OnAudioJukeboxAdvance));
		Messenger<bool, bool>.AddListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0001A2AC File Offset: 0x000184AC
	public void OnDisable()
	{
		global::UnityEngine.Debug.Log("Removing audiojukebox callbacks.");
		Messenger.RemoveListener(base.gameObject, "Restart", new Callback(this.OnRestart));
		Messenger.RemoveListener(base.gameObject, "AudioJukeboxAdvance", new Callback(this.OnAudioJukeboxAdvance));
		Messenger<bool, bool>.RemoveListener(base.gameObject, "MuteAudioJukebox", new Callback<bool, bool>(this.OnMuteAudioJukebox));
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0001A318 File Offset: 0x00018518
	public void Update()
	{
		if (!this.m_Timer.GetIsElapsed())
		{
			this.m_Timer.Update();
			if (this.m_Timer.GetIsElapsed())
			{
				this.Advance();
			}
		}
		else if (this.m_CurrentAudioJukeboxSequenceNodeIndex < this.m_AudioJukeboxSequenceNodes.Length && !this.m_AudioEmitter.GetIsPlaying(this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_AudioEvent))
		{
			this.Advance();
		}
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000644C File Offset: 0x0000464C
	private void OnRestart()
	{
		this.Restart();
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00006454 File Offset: 0x00004654
	private void OnAudioJukeboxAdvance()
	{
		this.Advance();
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000645C File Offset: 0x0000465C
	private void OnMuteAudioJukebox(ref bool DoMute, ref bool OnlyIfIsForMusic)
	{
		if (!OnlyIfIsForMusic || this.m_IsForMusic)
		{
			this.Mute(DoMute);
		}
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0001A398 File Offset: 0x00018598
	private void Restart()
	{
		int nextNodeIndex = this.GetNextNodeIndex(-1);
		if (nextNodeIndex != this.m_CurrentAudioJukeboxSequenceNodeIndex)
		{
			this.m_CurrentAudioJukeboxSequenceNodeIndex = -1;
			this.Advance();
		}
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00006478 File Offset: 0x00004678
	private void Mute(bool DoMute)
	{
		this.m_AudioEmitter.Mute(DoMute);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00006486 File Offset: 0x00004686
	private int GetNextNodeIndex(int CurrentNodeIndex)
	{
		do
		{
			CurrentNodeIndex++;
		}
		while (CurrentNodeIndex < this.m_AudioJukeboxSequenceNodes.Length && null == this.m_AudioJukeboxSequenceNodes[CurrentNodeIndex].m_AudioEvent);
		return CurrentNodeIndex;
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0001A3C8 File Offset: 0x000185C8
	private void Advance()
	{
		if (this.m_CurrentAudioJukeboxSequenceNodeIndex < this.m_AudioJukeboxSequenceNodes.Length)
		{
			this.m_CurrentAudioJukeboxSequenceNodeIndex = this.GetNextNodeIndex(this.m_CurrentAudioJukeboxSequenceNodeIndex);
			if (this.m_CurrentAudioJukeboxSequenceNodeIndex < this.m_AudioJukeboxSequenceNodes.Length)
			{
				this.m_AudioEmitter.m_AudioEvent = this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_AudioEvent;
				this.m_Timer.Elapse();
				if (this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_Duration > 0f)
				{
					this.m_Timer.SetLength(this.m_AudioJukeboxSequenceNodes[this.m_CurrentAudioJukeboxSequenceNodeIndex].m_Duration);
					this.m_Timer.Reset();
				}
				this.m_AudioEmitter.Stop(false, true);
				this.m_AudioEmitter.Play();
			}
		}
	}

	// Token: 0x04000190 RID: 400
	public AudioJukeboxSequenced.AudioJukeboxSequenceNode[] m_AudioJukeboxSequenceNodes;

	// Token: 0x04000191 RID: 401
	public bool m_IsForMusic = true;

	// Token: 0x04000192 RID: 402
	private AudioEmitter m_AudioEmitter;

	// Token: 0x04000193 RID: 403
	private int m_CurrentAudioJukeboxSequenceNodeIndex = -1;

	// Token: 0x04000194 RID: 404
	private Timer m_Timer;

	// Token: 0x02000037 RID: 55
	[global::System.Serializable]
	public class AudioJukeboxSequenceNode
	{
		// Token: 0x04000195 RID: 405
		public AudioEvent m_AudioEvent;

		// Token: 0x04000196 RID: 406
		public float m_Duration;
	}
}
