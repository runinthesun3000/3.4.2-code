using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000107 RID: 263
[MenuItem(Path = "Actions/Run Sequence")]
public class SequenceAction_RunSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000786 RID: 1926 RVA: 0x0002F214 File Offset: 0x0002D414
	[Entry]
	public void RunSequence()
	{
		global::UnityEngine.Object @object = Assets.Load("Prefab_Sequences/" + this.sequenceName);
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
			global::EB.Debug.LogError("Unable to find sequence " + this.sequenceName + " in Prefab_Sequences", new object[0]);
		}
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x00009D3E File Offset: 0x00007F3E
	public override bool Update()
	{
		if (this.sequence == null && this.isRun)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x04000519 RID: 1305
	[Property(Hint = "Sequence", NonEditable = true)]
	public string sequenceName = string.Empty;

	// Token: 0x0400051A RID: 1306
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;

	// Token: 0x0400051B RID: 1307
	private GameObject sequence;

	// Token: 0x0400051C RID: 1308
	private bool isRun;

	// Token: 0x0400051D RID: 1309
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x0400051E RID: 1310
	[Trigger]
	public Trigger Started = new Trigger();
}
