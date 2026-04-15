using System;
using UnityEngine;

// Token: 0x02000306 RID: 774
[AddComponentMenu("Image Effects/Glow")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class GlowEffect : MonoBehaviour
{
	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06001483 RID: 5251 RVA: 0x000127D4 File Offset: 0x000109D4
	protected Material compositeMaterial
	{
		get
		{
			if (this.m_CompositeMaterial == null)
			{
				this.m_CompositeMaterial = new Material(this.compositeShader);
				this.m_CompositeMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_CompositeMaterial;
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06001484 RID: 5252 RVA: 0x0001280B File Offset: 0x00010A0B
	protected Material blurMaterial
	{
		get
		{
			if (this.m_BlurMaterial == null)
			{
				this.m_BlurMaterial = new Material(this.blurShader);
				this.m_BlurMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_BlurMaterial;
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06001485 RID: 5253 RVA: 0x00012842 File Offset: 0x00010A42
	protected Material downsampleMaterial
	{
		get
		{
			if (this.m_DownsampleMaterial == null)
			{
				this.m_DownsampleMaterial = new Material(this.downsampleShader);
				this.m_DownsampleMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_DownsampleMaterial;
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x00064B68 File Offset: 0x00062D68
	protected void OnDisable()
	{
		if (this.m_CompositeMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_CompositeMaterial);
		}
		if (this.m_BlurMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_BlurMaterial);
		}
		if (this.m_DownsampleMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_DownsampleMaterial);
		}
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x00064BC8 File Offset: 0x00062DC8
	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.downsampleShader == null)
		{
			Debug.Log("No downsample shader assigned! Disabling glow.");
			base.enabled = false;
		}
		else
		{
			if (!this.blurMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!this.compositeMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!this.downsampleMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x00064C64 File Offset: 0x00062E64
	public void FourTapCone(RenderTexture source, RenderTexture dest, int iteration)
	{
		float num = 0.5f + (float)iteration * this.blurSpread;
		Graphics.BlitMultiTap(source, dest, this.blurMaterial, new Vector2[]
		{
			new Vector2(num, num),
			new Vector2(-num, num),
			new Vector2(num, -num),
			new Vector2(-num, -num)
		});
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x00064CE4 File Offset: 0x00062EE4
	private void DownSample4x(RenderTexture source, RenderTexture dest)
	{
		this.downsampleMaterial.color = new Color(this.glowTint.r, this.glowTint.g, this.glowTint.b, this.glowTint.a / 4f);
		Graphics.Blit(source, dest, this.downsampleMaterial);
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x00064D40 File Offset: 0x00062F40
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.glowIntensity = Mathf.Clamp(this.glowIntensity, 0f, 10f);
		this.blurIterations = Mathf.Clamp(this.blurIterations, 0, 30);
		this.blurSpread = Mathf.Clamp(this.blurSpread, 0.5f, 1f);
		RenderTexture temporary = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		this.DownSample4x(source, temporary);
		float num = Mathf.Clamp01((this.glowIntensity - 1f) / 4f);
		this.blurMaterial.color = new Color(1f, 1f, 1f, 0.25f + num);
		bool flag = true;
		for (int i = 0; i < this.blurIterations; i++)
		{
			if (flag)
			{
				this.FourTapCone(temporary, temporary2, i);
			}
			else
			{
				this.FourTapCone(temporary2, temporary, i);
			}
			flag = !flag;
		}
		Graphics.Blit(source, destination);
		if (flag)
		{
			this.BlitGlow(temporary, destination);
		}
		else
		{
			this.BlitGlow(temporary2, destination);
		}
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x00012879 File Offset: 0x00010A79
	public void BlitGlow(RenderTexture source, RenderTexture dest)
	{
		this.compositeMaterial.color = new Color(1f, 1f, 1f, Mathf.Clamp01(this.glowIntensity));
		Graphics.Blit(source, dest, this.compositeMaterial);
	}

	// Token: 0x04000F29 RID: 3881
	public float glowIntensity = 1.5f;

	// Token: 0x04000F2A RID: 3882
	public int blurIterations = 3;

	// Token: 0x04000F2B RID: 3883
	public float blurSpread = 0.7f;

	// Token: 0x04000F2C RID: 3884
	public Color glowTint = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04000F2D RID: 3885
	public Shader compositeShader;

	// Token: 0x04000F2E RID: 3886
	private Material m_CompositeMaterial;

	// Token: 0x04000F2F RID: 3887
	public Shader blurShader;

	// Token: 0x04000F30 RID: 3888
	private Material m_BlurMaterial;

	// Token: 0x04000F31 RID: 3889
	public Shader downsampleShader;

	// Token: 0x04000F32 RID: 3890
	private Material m_DownsampleMaterial;
}
