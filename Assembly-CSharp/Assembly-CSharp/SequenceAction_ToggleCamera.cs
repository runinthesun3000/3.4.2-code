using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000ED RID: 237
[MenuItem(Path = "Actions/Toggle Camera")]
public class SequenceAction_ToggleCamera : EB.Sequence.Runtime.Action
{
	// Token: 0x06000571 RID: 1393 RVA: 0x000061FF File Offset: 0x000043FF
	[Entry]
	public void Enable()
	{
		this.ToggleCamera(true);
		this.Out.Invoke();
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x00006213 File Offset: 0x00004413
	[Entry]
	public void Disable()
	{
		this.ToggleCamera(false);
		this.Out.Invoke();
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x0002D6A4 File Offset: 0x0002B8A4
	private void ToggleCamera(bool enable)
	{
		if (this._camera == null)
		{
			this._camera = GameObject.Find(this.CameraObjectName);
		}
		if (this._camera == null)
		{
			Debug.LogError("Camera couldn't be found: " + this.CameraObjectName);
		}
		else
		{
			this._camera.camera.enabled = enable;
		}
	}

	// Token: 0x0400058C RID: 1420
	[Property]
	public string CameraObjectName;

	// Token: 0x0400058D RID: 1421
	private GameObject _camera;

	// Token: 0x0400058E RID: 1422
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
