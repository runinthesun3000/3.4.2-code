using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F2 RID: 242
[MenuItem(Path = "Actions/Toggle Scene GameObject")]
public class SequenceAction_ToggleSceneGameObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000581 RID: 1409 RVA: 0x00006380 File Offset: 0x00004580
	[Entry]
	public void Enable()
	{
		this.ToggleGameObj(true);
		this.Finished.Invoke();
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x00006394 File Offset: 0x00004594
	[Entry]
	public void Disable()
	{
		this.ToggleGameObj(false);
		this.Finished.Invoke();
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x0002D860 File Offset: 0x0002BA60
	private void ToggleGameObj(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find(this._parentGameObjName), this._gameObjName);
		if (objectExactMatch != null)
		{
			objectExactMatch.SetActive(enable);
		}
	}

	// Token: 0x04000598 RID: 1432
	[Property]
	public string _gameObjName = string.Empty;

	// Token: 0x04000599 RID: 1433
	[Property]
	public string _parentGameObjName = string.Empty;

	// Token: 0x0400059A RID: 1434
	[Trigger]
	public Trigger Finished = new Trigger();
}
