using System;
using UnityEngine;

// Token: 0x0200030F RID: 783
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Twirl")]
public class TwirlEffect : ImageEffectBase
{
	// Token: 0x060014AB RID: 5291 RVA: 0x00012A8B File Offset: 0x00010C8B
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		ImageEffects.RenderDistortion(base.material, source, destination, this.angle, this.center, this.radius);
	}

	// Token: 0x04000F5B RID: 3931
	public Vector2 radius = new Vector2(0.3f, 0.3f);

	// Token: 0x04000F5C RID: 3932
	public float angle = 50f;

	// Token: 0x04000F5D RID: 3933
	public Vector2 center = new Vector2(0.5f, 0.5f);
}
