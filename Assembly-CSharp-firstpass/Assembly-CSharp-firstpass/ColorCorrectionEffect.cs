using System;
using UnityEngine;

// Token: 0x02000303 RID: 771
[AddComponentMenu("Image Effects/Color Correction (Ramp)")]
[ExecuteInEditMode]
public class ColorCorrectionEffect : ImageEffectBase
{
	// Token: 0x06001475 RID: 5237 RVA: 0x0001265F File Offset: 0x0001085F
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture("_RampTex", this.textureRamp);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000F1A RID: 3866
	public Texture textureRamp;
}
