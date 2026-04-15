using System;
using UnityEngine;

// Token: 0x020003CF RID: 975
[RequireComponent(typeof(Collider))]
[AddComponentMenu("NGUI/UICallback")]
public class UICallback : MonoBehaviour
{
	// Token: 0x060019E0 RID: 6624 RVA: 0x000AC41C File Offset: 0x000AA61C
	private void OnClick()
	{
		if (this.Target != null)
		{
			this.Target.SendMessage(this.Method, base.gameObject, SendMessageOptions.RequireReceiver);
		}
		else
		{
			base.gameObject.SendMessage(this.Method, base.gameObject, SendMessageOptions.RequireReceiver);
		}
	}

	// Token: 0x04001C49 RID: 7241
	public MonoBehaviour Target;

	// Token: 0x04001C4A RID: 7242
	public string Method;
}
