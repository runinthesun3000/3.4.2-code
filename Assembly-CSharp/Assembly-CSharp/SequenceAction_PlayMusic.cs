using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CC RID: 204
[MenuItem(Path = "Actions/PLayMusic")]
public class SequenceAction_PlayMusic : EB.Sequence.Runtime.Action
{
	// Token: 0x06000516 RID: 1302 RVA: 0x0002B150 File Offset: 0x00029350
	[Entry]
	public void Play()
	{
		if (this._audioEvent == null || this._audioEvent.GetComponent<AudioEvent>() == null)
		{
			Messenger.BroadcastToAllListeners("SetAudioJukeboxAudioEventNull");
		}
		else
		{
			AudioEvent component = this._audioEvent.GetComponent<AudioEvent>();
			Messenger<AudioEvent>.BroadcastToAllListeners("SetAudioJukeboxAudioEvent", ref component);
		}
	}

	// Token: 0x0400050F RID: 1295
	[Property]
	public GameObject _audioEvent;

	// Token: 0x04000510 RID: 1296
	[Trigger]
	public Trigger Finished = new Trigger();
}
