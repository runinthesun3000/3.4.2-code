using System;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class UVAnimator : MonoBehaviour
{
	// Token: 0x0600012A RID: 298 RVA: 0x00002E78 File Offset: 0x00001078
	private void Start()
	{
		this._tilingU = 1f / (float)this.NumTilesU;
		this._tilingV = 1f / (float)this.NumTilesV;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00017BD8 File Offset: 0x00015DD8
	private void Update()
	{
		if (!base.renderer)
		{
			base.enabled = false;
			return;
		}
		if (!this._paused)
		{
			Material material = base.renderer.material;
			if (material != null)
			{
				int num = this.NumTilesU * this.NumTilesV;
				int num2 = (int)(Time.timeSinceLevelLoad * this.SpeedU) % num;
				if (this.bRandomize)
				{
					num2 = global::UnityEngine.Random.Range(0, num);
				}
				int num3 = num2 % this.NumTilesU;
				int num4 = num2 / this.NumTilesU;
				material.SetTextureScale(this.TextureName, new Vector2(this._tilingU, this._tilingV));
				material.SetTextureOffset(this.TextureName, new Vector2(this._tilingU * (float)num3, this._tilingV * (float)num4));
				if (RenderQualitySettings.IsSlowDevice())
				{
					base.enabled = false;
				}
			}
		}
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00002EA0 File Offset: 0x000010A0
	public void TogglePause(bool paused)
	{
		this._paused = paused;
	}

	// Token: 0x04000106 RID: 262
	public int NumTilesU = 1;

	// Token: 0x04000107 RID: 263
	public int NumTilesV = 1;

	// Token: 0x04000108 RID: 264
	public float SpeedU = 1f;

	// Token: 0x04000109 RID: 265
	public float SpeedV = 1f;

	// Token: 0x0400010A RID: 266
	public string TextureName = "_MainTex";

	// Token: 0x0400010B RID: 267
	private float _tilingU = 1f;

	// Token: 0x0400010C RID: 268
	private float _tilingV = 1f;

	// Token: 0x0400010D RID: 269
	public bool bRandomize;

	// Token: 0x0400010E RID: 270
	private bool _paused;
}
