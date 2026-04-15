using System;
using EB;
using UnityEngine;

// Token: 0x02000272 RID: 626
public class BlockingOperationUI : MonoBehaviour
{
	// Token: 0x06000F98 RID: 3992 RVA: 0x0000BECA File Offset: 0x0000A0CA
	public void SetParameters(string title, string description)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelTitle", title);
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", description);
	}
}
