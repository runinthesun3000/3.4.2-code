using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D3 RID: 211
[MenuItem(Path = "Actions/Run Target Sequence")]
public class SequenceAction_RunTargetSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000531 RID: 1329 RVA: 0x0002BCE8 File Offset: 0x00029EE8
	[Entry]
	public void RunSequence()
	{
		global::UnityEngine.Object @object = Assets.Load("Prefab_Sequences/" + this.SequenceName.Value);
		if (@object != null)
		{
			this.sequence = global::UnityEngine.Object.Instantiate(@object, Vector3.zero, Quaternion.identity) as GameObject;
			this.sequence.name = @object.name;
			if (GameObject.Find("Sequences") == null)
			{
				GameObject gameObject = new GameObject("Sequences");
			}
			this.sequence.transform.parent = GameObject.Find("Sequences").transform;
			this.isRun = true;
			this.Started.Invoke();
			if (this.Sequence.IsNull)
			{
				return;
			}
			this.Sequence.Value = this.sequence;
		}
		else
		{
			global::EB.Debug.LogError("Unable to find sequence " + this.SequenceName + " in Prefab_Sequences", new object[0]);
		}
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x00005D39 File Offset: 0x00003F39
	public override bool Update()
	{
		if (this.sequence == null && this.isRun)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x04000533 RID: 1331
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable SequenceName = Variable.Null;

	// Token: 0x04000534 RID: 1332
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable Sequence = Variable.Null;

	// Token: 0x04000535 RID: 1333
	private GameObject sequence;

	// Token: 0x04000536 RID: 1334
	private bool isRun;

	// Token: 0x04000537 RID: 1335
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x04000538 RID: 1336
	[Trigger]
	public Trigger Started = new Trigger();
}
