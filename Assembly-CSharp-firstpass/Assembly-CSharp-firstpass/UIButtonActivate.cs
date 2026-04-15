using System;
using UnityEngine;

// Token: 0x0200023E RID: 574
[AddComponentMenu("NGUI/Interaction/Button Activate")]
public class UIButtonActivate : MonoBehaviour
{
	// Token: 0x06000EB3 RID: 3763 RVA: 0x0000E333 File Offset: 0x0000C533
	private void OnClick()
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, this.state);
		}
	}

	// Token: 0x040009F1 RID: 2545
	public GameObject target;

	// Token: 0x040009F2 RID: 2546
	public bool state = true;
}
