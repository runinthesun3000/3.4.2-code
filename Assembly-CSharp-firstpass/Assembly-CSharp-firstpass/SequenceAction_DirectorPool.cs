using System;
using EB.Director;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CC RID: 204
[MenuItem(Path = "Actions/Director Pool")]
public class SequenceAction_DirectorPool : EB.Sequence.Runtime.Action
{
	// Token: 0x06000602 RID: 1538 RVA: 0x000292B4 File Offset: 0x000274B4
	[Entry]
	public void Populate()
	{
		GameObject gameObject = GameObject.Find("Directors");
		if (gameObject != null)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		gameObject = new GameObject("Directors");
		int num = 0;
		DirectorInformation.LocalToWorldDirectors.Clear();
		foreach (GameObject gameObject2 in this.DirectorData)
		{
			if (gameObject2 != null)
			{
				GameObject gameObject3 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject2);
				gameObject3.transform.parent = gameObject.transform;
				gameObject3.name = gameObject2.name;
				gameObject3.GetComponent<EB.Director.Component>().enabled = false;
				num++;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000406 RID: 1030
	[Property]
	public GameObject[] DirectorData;

	// Token: 0x04000407 RID: 1031
	[Trigger]
	public Trigger Out = new Trigger();
}
