using System;
using UnityEngine;

// Token: 0x02000305 RID: 773
[AddComponentMenu("Image Effects/Edge Detection (Color)")]
[ExecuteInEditMode]
public class EdgeDetectEffect : ImageEffectBase
{
	// Token: 0x06001481 RID: 5249 RVA: 0x000127A8 File Offset: 0x000109A8
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat("_Treshold", this.threshold * this.threshold);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000F28 RID: 3880
	public float threshold = 0.2f;
}
