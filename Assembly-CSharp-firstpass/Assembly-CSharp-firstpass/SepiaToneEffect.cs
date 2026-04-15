using System;
using UnityEngine;

// Token: 0x0200030E RID: 782
[AddComponentMenu("Image Effects/Sepia Tone")]
[ExecuteInEditMode]
public class SepiaToneEffect : ImageEffectBase
{
	// Token: 0x060014A9 RID: 5289 RVA: 0x00012A3F File Offset: 0x00010C3F
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Graphics.Blit(source, destination, base.material);
	}
}
