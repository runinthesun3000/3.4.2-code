using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E1 RID: 225
[MenuItem(Path = "Actions/Show Object")]
public class SequenceAction_ShowObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000550 RID: 1360 RVA: 0x0002C1DC File Offset: 0x0002A3DC
	[Entry]
	public void ShowObject()
	{
		foreach (string text in this._objects)
		{
			GameObject gameObject = GameObject.Find(text);
			if (gameObject != null)
			{
				if (this.isMeshRenderer)
				{
					if (gameObject.GetComponent<MeshRenderer>() != null)
					{
						gameObject.GetComponent<MeshRenderer>().enabled = this.show;
					}
					else
					{
						global::EB.Debug.LogWarning("Object is missing a renderer! - Sequence Action Show Object", new object[0]);
					}
				}
				else if (gameObject.renderer != null)
				{
					gameObject.renderer.enabled = this.show;
				}
				else
				{
					global::EB.Debug.LogWarning("Object is missing a renderer! - Sequence Action Show Object", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("Object is missing! - Sequence Action Show Object", new object[0]);
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400055B RID: 1371
	[Property]
	public string[] _objects = new string[0];

	// Token: 0x0400055C RID: 1372
	[Property]
	public bool show;

	// Token: 0x0400055D RID: 1373
	[Property]
	public bool isMeshRenderer;

	// Token: 0x0400055E RID: 1374
	[Trigger]
	public Trigger Finished = new Trigger();
}
