using System;
using UnityEngine;

// Token: 0x020003BD RID: 957
public class NGUIAlphaAnim : MonoBehaviour
{
	// Token: 0x06001951 RID: 6481 RVA: 0x000AA1FC File Offset: 0x000A83FC
	private void Update()
	{
		if (this.clip.isPlaying)
		{
			if (this.widget != null && this.widget.alpha > 0.001f && this.widget.alpha < 0.999f)
			{
				this.widget.alpha = this.widget.alpha + 0.0001f;
			}
			if (this.panel != null && this.panel.alpha > 0.001f && this.panel.alpha < 0.999f)
			{
				this.panel.alpha = this.panel.alpha + 0.0001f;
			}
		}
	}

	// Token: 0x04001BBC RID: 7100
	public Animation clip;

	// Token: 0x04001BBD RID: 7101
	public UIWidget widget;

	// Token: 0x04001BBE RID: 7102
	public UIPanel panel;
}
