using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E4 RID: 228
[MenuItem(Path = "Actions/Spawn Adv")]
public class SequenceAction_SpawnAdv : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000558 RID: 1368 RVA: 0x0002C74C File Offset: 0x0002A94C
	[Entry]
	public void Spawn()
	{
		global::EB.Debug.Log("Type: " + this.Transform.GetType(), new object[0]);
		GameObject[] transforms = this.GetTransforms();
		GameObject prefab = this.GetPrefab();
		if (prefab == null)
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Prefab");
		}
		foreach (GameObject gameObject in transforms)
		{
			for (int j = 0; j < this.Count; j++)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate(prefab, gameObject.transform.position, gameObject.transform.rotation) as GameObject;
				if (gameObject2 != null)
				{
					this.Spawned.Value = gameObject2;
				}
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x00006062 File Offset: 0x00004262
	private GameObject GetPrefab()
	{
		if (!this.Prefab.IsNull)
		{
			return this.Prefab.Value as GameObject;
		}
		return null;
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x0002C824 File Offset: 0x0002AA24
	private GameObject[] GetTransforms()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Variable variable in this.Transform)
		{
			GameObject[] objectList = Utils.GetObjectList<GameObject>(variable.Value);
			foreach (GameObject gameObject in objectList)
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	// Token: 0x04000569 RID: 1385
	[Property]
	public int Count = 1;

	// Token: 0x0400056A RID: 1386
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable[] Transform = new Variable[0];

	// Token: 0x0400056B RID: 1387
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Prefab = Variable.Null;

	// Token: 0x0400056C RID: 1388
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x0400056D RID: 1389
	[Trigger]
	public Trigger Finished = new Trigger();
}
