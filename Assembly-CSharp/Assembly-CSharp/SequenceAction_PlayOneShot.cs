using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CD RID: 205
[MenuItem(Path = "Actions/Play One Shot Audio")]
public class SequenceAction_PlayOneShot : EB.Sequence.Runtime.Action
{
	// Token: 0x06000518 RID: 1304 RVA: 0x0002B1B0 File Offset: 0x000293B0
	[Entry]
	public void Play()
	{
		if (this._audioEvent != null && this._audioEvent.GetComponent<AudioEvent>() != null)
		{
			AudioEvent component = this._audioEvent.GetComponent<AudioEvent>();
			if (component.m_Loop)
			{
				this._audioEmitter = AudioBridge.PlayLooping(component);
			}
			else
			{
				AudioBridge.Play(component);
				this.Finished.Invoke();
			}
		}
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00005B87 File Offset: 0x00003D87
	[Entry]
	public void Stop()
	{
		if (this._audioEmitter != null)
		{
			this._audioEmitter.Stop(false, false);
			global::UnityEngine.Object.Destroy(this._audioEmitter);
			this.Finished.Invoke();
		}
	}

	// Token: 0x04000511 RID: 1297
	[Property]
	public GameObject _audioEvent;

	// Token: 0x04000512 RID: 1298
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x04000513 RID: 1299
	private AudioEmitter _audioEmitter;
}
