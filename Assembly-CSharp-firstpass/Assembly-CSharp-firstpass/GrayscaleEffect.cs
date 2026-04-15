using System;
using UnityEngine;

// Token: 0x02000307 RID: 775
[AddComponentMenu("Image Effects/Grayscale")]
[ExecuteInEditMode]
public class GrayscaleEffect : ImageEffectBase
{
	// Token: 0x0600148D RID: 5261 RVA: 0x000128B2 File Offset: 0x00010AB2
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture("_RampTex", this.textureRamp);
		base.material.SetFloat("_RampOffset", this.rampOffset);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000F33 RID: 3891
	public Texture textureRamp;

	// Token: 0x04000F34 RID: 3892
	public float rampOffset;
}
