using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[MenuItem(Path = "Actions/Spawn")]
public class SequenceAction_Spawn : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000555 RID: 1365 RVA: 0x0002C574 File Offset: 0x0002A774
	[Entry]
	public void Spawn()
	{
		GameObject prefab = this.GetPrefab();
		if (prefab == null)
		{
			global::EB.Debug.LogError(string.Concat(new object[]
			{
				"Invalid prefab on node ",
				base.Id,
				" parent: ",
				base.Parent.name
			}), new object[0]);
			return;
		}
		bool flag = this.locatorTarget != null && this.locatorTarget != string.Empty;
		GameObject gameObject = null;
		if (flag)
		{
			gameObject = GameObject.Find(this.locatorTarget);
			if (gameObject == null)
			{
				global::EB.Debug.Log("Creating new GameObject: " + this.locatorTarget, new object[0]);
				gameObject = new GameObject(this.locatorTarget);
			}
		}
		if (gameObject != null)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate(prefab, gameObject.transform.position + new Vector3(this.X, this.Y, this.Z), gameObject.transform.rotation) as GameObject;
			gameObject2.hideFlags = HideFlags.DontSave;
			gameObject2.transform.parent = gameObject.transform;
			if (this._useXYZLocally)
			{
				gameObject2.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			}
			this.Spawned.Value = gameObject2;
		}
		else if (!flag)
		{
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
			gameObject3.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			this.Spawned.Value = gameObject3;
		}
		else
		{
			global::EB.Debug.LogError("Cannot find a suitable locator for spawning Object " + prefab.name, new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x0000601E File Offset: 0x0000421E
	private GameObject GetPrefab()
	{
		return this.Prefab;
	}

	// Token: 0x04000561 RID: 1377
	[Property]
	public GameObject Prefab;

	// Token: 0x04000562 RID: 1378
	[Property]
	public string locatorTarget;

	// Token: 0x04000563 RID: 1379
	[Property]
	public float X;

	// Token: 0x04000564 RID: 1380
	[Property]
	public float Y;

	// Token: 0x04000565 RID: 1381
	[Property]
	public float Z;

	// Token: 0x04000566 RID: 1382
	[Property]
	public bool _useXYZLocally;

	// Token: 0x04000567 RID: 1383
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x04000568 RID: 1384
	[Trigger]
	public Trigger Finished = new Trigger();
}
