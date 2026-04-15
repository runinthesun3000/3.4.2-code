using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000112 RID: 274
[MenuItem(Path = "Conditions/Is Garage Loaded")]
public class SequenceCondition_IsGarageLoaded : Condition
{
	// Token: 0x060005DC RID: 1500 RVA: 0x0002EDD8 File Offset: 0x0002CFD8
	public override bool Update()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_GARAGE");
		if (gameObject != null && gameObject.transform.childCount > 0 && gameObject.transform.GetChild(0).gameObject.activeSelf)
		{
			this.GarageLoaded.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.GarageNotLoaded.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000613 RID: 1555
	[Trigger(EditorName = "Garage Loaded")]
	public Trigger GarageLoaded = new Trigger();

	// Token: 0x04000614 RID: 1556
	[Trigger(EditorName = "Garage Not Loaded")]
	public Trigger GarageNotLoaded = new Trigger();

	// Token: 0x04000615 RID: 1557
	[Property]
	public bool onlyTriggerOnce;
}
