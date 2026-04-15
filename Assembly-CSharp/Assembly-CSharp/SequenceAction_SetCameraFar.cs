using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D6 RID: 214
[MenuItem(Path = "Actions/Set Camera Far")]
public class SequenceAction_SetCameraFar : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000538 RID: 1336 RVA: 0x0002BE58 File Offset: 0x0002A058
	[Entry]
	public void SetCameraFar()
	{
		if (this._cameraName != null)
		{
			GameObject gameObject = GameObject.Find(this._cameraName);
			if (gameObject != null)
			{
				Camera camera = gameObject.camera;
				if (camera != null)
				{
					camera.far = this._farValue;
				}
				else
				{
					global::EB.Debug.LogWarning("NO CAMERA FOUND ON OBJECT: " + this._cameraName, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("CANNOT FIND OBJECT: " + this._cameraName, new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("PLEASE ENTER CAMERA NAME ON SEQUENCEACTION_SETCAMERAFAR", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400053E RID: 1342
	[Property]
	public string _cameraName = string.Empty;

	// Token: 0x0400053F RID: 1343
	[Property]
	public float _farValue = 150f;

	// Token: 0x04000540 RID: 1344
	[Trigger]
	public Trigger Finished = new Trigger();
}
