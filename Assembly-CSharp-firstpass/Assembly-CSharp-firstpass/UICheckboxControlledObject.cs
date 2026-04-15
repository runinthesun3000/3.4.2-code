using System;
using UnityEngine;

// Token: 0x0200024F RID: 591
[AddComponentMenu("NGUI/Interaction/Checkbox Controlled Object")]
public class UICheckboxControlledObject : MonoBehaviour
{
	// Token: 0x06000F0E RID: 3854 RVA: 0x00044CE8 File Offset: 0x00042EE8
	private void OnEnable()
	{
		UICheckbox component = base.GetComponent<UICheckbox>();
		if (component != null)
		{
			this.OnActivate(component.isChecked);
		}
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x00044D14 File Offset: 0x00042F14
	private void OnActivate(bool isActive)
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, (!this.inverse) ? isActive : (!isActive));
			UIPanel uipanel = NGUITools.FindInParents<UIPanel>(this.target);
			if (uipanel != null)
			{
				uipanel.Refresh();
			}
		}
	}

	// Token: 0x04000A5B RID: 2651
	public GameObject target;

	// Token: 0x04000A5C RID: 2652
	public bool inverse;
}
