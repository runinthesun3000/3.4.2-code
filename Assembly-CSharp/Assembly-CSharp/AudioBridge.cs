using System;
using EB;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class AudioBridge : MonoBehaviour
{
	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000138 RID: 312 RVA: 0x00017FA4 File Offset: 0x000161A4
	private static AudioBridge Instance
	{
		get
		{
			if (AudioBridge._instance == null)
			{
				GameObject gameObject = new GameObject("AudioBridge", new Type[]
				{
					typeof(AudioBridge),
					typeof(AudioEmitter)
				});
				AudioBridge._instance = gameObject.GetComponent<AudioBridge>();
				AudioBridge._instance._emitter = gameObject.AddComponent<AudioEmitter>();
				AudioBridge._instance._emitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
			}
			return AudioBridge._instance;
		}
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00002F7E File Offset: 0x0000117E
	public static bool Playing(AudioEvent e)
	{
		return AudioBridge.Instance._emitter.GetIsPlaying(e);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00002F90 File Offset: 0x00001190
	public static void Play(AudioEvent e)
	{
		global::EB.Debug.Log(">>>>> Playing..." + e, new object[0]);
		AudioBridge.Instance._emitter.Play(e);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00002FB9 File Offset: 0x000011B9
	public static AudioEmitter PlayLooping(AudioEvent e)
	{
		global::EB.Debug.Log(">>>>> Playing looped..." + e, new object[0]);
		return AudioBridge.Instance._Play(e);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x0001801C File Offset: 0x0001621C
	private AudioEmitter _Play(AudioEvent e)
	{
		AudioEmitter audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		audioEmitter.Play(e);
		return audioEmitter;
	}

	// Token: 0x04000125 RID: 293
	private static AudioBridge _instance;

	// Token: 0x04000126 RID: 294
	private AudioEmitter _emitter;
}
