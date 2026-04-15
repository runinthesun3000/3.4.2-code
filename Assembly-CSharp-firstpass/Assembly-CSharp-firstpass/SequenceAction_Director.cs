using System;
using EB;
using EB.Director;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CB RID: 203
[MenuItem(Path = "Actions/Director")]
public class SequenceAction_Director : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005FA RID: 1530 RVA: 0x00008AE8 File Offset: 0x00006CE8
	public override void Dispose()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
			this._instance.enabled = false;
		}
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x00029180 File Offset: 0x00027380
	public override void Init()
	{
		GameObject gameObject = GameObject.Find(this.DirectorData.name);
		this._instance = ((!(gameObject != null)) ? null : gameObject.GetComponent<global::EB.Director.Component>());
		if (this._instance == null)
		{
			global::EB.Debug.LogWarning("ERROR: missing director " + this.DirectorData.name + " data on prefab or in pool!", new object[0]);
			global::UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			this._instance.enabled = true;
			global::UnityEngine.Object.DontDestroyOnLoad(this._instance);
			this._instance.Bind(this);
			this._instance.enabled = false;
		}
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00008B12 File Offset: 0x00006D12
	public override bool Update()
	{
		return this._instance != null && this._instance.IsPlaying;
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x0002922C File Offset: 0x0002742C
	[Entry]
	public void Play()
	{
		if (this._instance != null)
		{
			this._instance.enabled = true;
			global::UnityEngine.Time.timeScale = 1f;
			global::EB.Debug.Log("Playing " + this.DirectorData.name + " from " + base.Parent.name, new object[0]);
			this._instance.Play();
			DirectorInformation.CameraToLerpFrom = this.DirectorData.name;
			this.Activate();
		}
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x00008B32 File Offset: 0x00006D32
	[Entry]
	public void Pause()
	{
		if (this._instance != null)
		{
			this._instance.Pause();
		}
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00008B50 File Offset: 0x00006D50
	[Entry]
	public void Resume()
	{
		if (this._instance != null)
		{
			this._instance.Resume();
		}
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x00008B6E File Offset: 0x00006D6E
	[Entry]
	public void Stop()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
		}
	}

	// Token: 0x04000400 RID: 1024
	[Property]
	public GameObject DirectorData;

	// Token: 0x04000401 RID: 1025
	[Variable(Show = false)]
	public Variable[] Groups = new Variable[0];

	// Token: 0x04000402 RID: 1026
	[Trigger(Show = false)]
	public Trigger[] Events = new Trigger[0];

	// Token: 0x04000403 RID: 1027
	private global::EB.Director.Component _instance;

	// Token: 0x04000404 RID: 1028
	[Trigger]
	public Trigger Started = new Trigger();

	// Token: 0x04000405 RID: 1029
	[Trigger]
	public Trigger Stopped = new Trigger();
}
