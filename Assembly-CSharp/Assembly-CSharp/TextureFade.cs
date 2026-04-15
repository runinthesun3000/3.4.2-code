using System;
using UnityEngine;

// Token: 0x02000375 RID: 885
public class TextureFade : MonoBehaviour
{
	// Token: 0x06001772 RID: 6002 RVA: 0x0000FF5A File Offset: 0x0000E15A
	public void HideTexture()
	{
		if (this.tex != null)
		{
			this.tex.alpha = 0f;
			this.fade = false;
		}
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x0000FF84 File Offset: 0x0000E184
	public void SetTexture(UITexture t)
	{
		this.tex = t;
		if (this.tex != null)
		{
			this.tex.alpha = 0f;
			this.alpha = 0f;
			this.fade = true;
		}
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x0009E5A4 File Offset: 0x0009C7A4
	private void Update()
	{
		if (this.fade)
		{
			this.alpha += Time.deltaTime * this.speedMult;
			if (this.alpha >= 1f)
			{
				this.alpha = 1f;
			}
			this.tex.alpha = this.alpha;
		}
	}

	// Token: 0x04001963 RID: 6499
	public UITexture tex;

	// Token: 0x04001964 RID: 6500
	private bool fade;

	// Token: 0x04001965 RID: 6501
	private float alpha;

	// Token: 0x04001966 RID: 6502
	private float speedMult = 2f;
}
