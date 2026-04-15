using System;
using UnityEngine;

// Token: 0x0200024E RID: 590
[AddComponentMenu("NGUI/Interaction/Checkbox Controlled Component")]
public class UICheckboxControlledComponent : MonoBehaviour
{
	// Token: 0x06000F0A RID: 3850 RVA: 0x00044C9C File Offset: 0x00042E9C
	private void Start()
	{
		UICheckbox component = base.GetComponent<UICheckbox>();
		if (component != null)
		{
			this.mUsingDelegates = true;
			UICheckbox uicheckbox = component;
			uicheckbox.onStateChange = (UICheckbox.OnStateChange)Delegate.Combine(uicheckbox.onStateChange, new UICheckbox.OnStateChange(this.OnActivateDelegate));
		}
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0000E908 File Offset: 0x0000CB08
	private void OnActivateDelegate(bool isActive)
	{
		if (base.enabled && this.target != null)
		{
			this.target.enabled = ((!this.inverse) ? isActive : (!isActive));
		}
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x0000E946 File Offset: 0x0000CB46
	private void OnActivate(bool isActive)
	{
		if (!this.mUsingDelegates)
		{
			this.OnActivateDelegate(isActive);
		}
	}

	// Token: 0x04000A58 RID: 2648
	public MonoBehaviour target;

	// Token: 0x04000A59 RID: 2649
	public bool inverse;

	// Token: 0x04000A5A RID: 2650
	private bool mUsingDelegates;
}
