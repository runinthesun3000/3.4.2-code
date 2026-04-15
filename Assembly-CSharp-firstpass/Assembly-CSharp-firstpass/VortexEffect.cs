using System;
using UnityEngine;

// Token: 0x02000310 RID: 784
[AddComponentMenu("Image Effects/Vortex")]
[ExecuteInEditMode]
public class VortexEffect : ImageEffectBase
{
	// Token: 0x060014AD RID: 5293 RVA: 0x00012AE9 File Offset: 0x00010CE9
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		ImageEffects.RenderDistortion(base.material, source, destination, this.angle, this.center, this.radius);
	}

	// Token: 0x04000F5E RID: 3934
	public Vector2 radius = new Vector2(0.4f, 0.4f);

	// Token: 0x04000F5F RID: 3935
	public float angle = 50f;

	// Token: 0x04000F60 RID: 3936
	public Vector2 center = new Vector2(0.5f, 0.5f);
}
