using System;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class UVAnimator2 : MonoBehaviour
{
	// Token: 0x0600012E RID: 302 RVA: 0x00002EA9 File Offset: 0x000010A9
	private void Start()
	{
		if (!base.renderer)
		{
			base.enabled = false;
			return;
		}
		this.material = base.renderer.material;
		this.UpdateTiling();
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00002EDA File Offset: 0x000010DA
	public void UpdateTiling()
	{
		this._tilingU = 1f / (float)this.NumTilesU;
		this._tilingV = 1f / (float)this.NumTilesV;
		this.distanceToTravel = this._tilingV;
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00002F0E File Offset: 0x0000110E
	private void UpdateTarget()
	{
		if (this.reverse)
		{
			this.targetDistance = this.startDistance - this.distanceToTravel;
		}
		else
		{
			this.targetDistance = this.startDistance + this.distanceToTravel;
		}
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00017D10 File Offset: 0x00015F10
	private void Update()
	{
		if (this.material != null)
		{
			if (this.refresh)
			{
				this.currentTime = 0f;
				this.currentDistance = 0f;
				this.startDistance = 0f;
				this.UpdateTiling();
				this.UpdateTarget();
				this.refresh = false;
			}
			if (!this.delayActive)
			{
				this.currentTime += Time.deltaTime * this.speed;
				this.currentTime = Mathf.Clamp(this.currentTime, 0f, 1f);
				this.currentDistance = Mathf.Lerp(this.startDistance, this.targetDistance, this.currentTime);
				if (this.currentTime >= 1f)
				{
					this.delayActive = true;
					this.currentTime = 0f;
					this.startDistance = this.targetDistance;
					this.UpdateTarget();
				}
			}
			else
			{
				if (this.currentTime >= this.delayTime)
				{
					this.currentTime = 0f;
					this.delayActive = false;
				}
				this.currentTime += Time.deltaTime;
			}
			this.material.SetTextureScale(this.TextureName, new Vector2(this._tilingU, this._tilingV));
			if (this.horizontal)
			{
				this.material.SetTextureOffset(this.TextureName, new Vector2(this.currentDistance, 0f));
			}
			else
			{
				this.material.SetTextureOffset(this.TextureName, new Vector2(0f, this.currentDistance));
			}
			if (RenderQualitySettings.IsSlowDevice())
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x0400010F RID: 271
	public int NumTilesU = 1;

	// Token: 0x04000110 RID: 272
	public int NumTilesV = 1;

	// Token: 0x04000111 RID: 273
	public float speed = 1f;

	// Token: 0x04000112 RID: 274
	public string TextureName = "_MainTex";

	// Token: 0x04000113 RID: 275
	public bool horizontal;

	// Token: 0x04000114 RID: 276
	public bool reverse;

	// Token: 0x04000115 RID: 277
	private float distanceToTravel;

	// Token: 0x04000116 RID: 278
	private float currentDistance;

	// Token: 0x04000117 RID: 279
	private float startDistance;

	// Token: 0x04000118 RID: 280
	private float targetDistance;

	// Token: 0x04000119 RID: 281
	public float delayTime = 3f;

	// Token: 0x0400011A RID: 282
	private bool delayActive;

	// Token: 0x0400011B RID: 283
	private float currentTime;

	// Token: 0x0400011C RID: 284
	private float _tilingU = 1f;

	// Token: 0x0400011D RID: 285
	private float _tilingV = 1f;

	// Token: 0x0400011E RID: 286
	public bool refresh;

	// Token: 0x0400011F RID: 287
	private Material material;
}
