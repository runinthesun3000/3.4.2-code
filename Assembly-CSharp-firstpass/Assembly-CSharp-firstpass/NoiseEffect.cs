using System;
using UnityEngine;

// Token: 0x0200030B RID: 779
[AddComponentMenu("Image Effects/Noise")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class NoiseEffect : MonoBehaviour
{
	// Token: 0x0600149B RID: 5275 RVA: 0x000650CC File Offset: 0x000632CC
	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.shaderRGB == null || this.shaderYUV == null)
		{
			Debug.Log("Noise shaders are not set up! Disabling noise effect.");
			base.enabled = false;
		}
		else if (!this.shaderRGB.isSupported)
		{
			base.enabled = false;
		}
		else if (!this.shaderYUV.isSupported)
		{
			this.rgbFallback = true;
		}
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x0600149C RID: 5276 RVA: 0x00065158 File Offset: 0x00063358
	protected Material material
	{
		get
		{
			if (this.m_MaterialRGB == null)
			{
				this.m_MaterialRGB = new Material(this.shaderRGB);
				this.m_MaterialRGB.hideFlags = HideFlags.HideAndDontSave;
			}
			if (this.m_MaterialYUV == null && !this.rgbFallback)
			{
				this.m_MaterialYUV = new Material(this.shaderYUV);
				this.m_MaterialYUV.hideFlags = HideFlags.HideAndDontSave;
			}
			return (this.rgbFallback || this.monochrome) ? this.m_MaterialRGB : this.m_MaterialYUV;
		}
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x000129CF File Offset: 0x00010BCF
	protected void OnDisable()
	{
		if (this.m_MaterialRGB)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_MaterialRGB);
		}
		if (this.m_MaterialYUV)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_MaterialYUV);
		}
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x000651F8 File Offset: 0x000633F8
	private void SanitizeParameters()
	{
		this.grainIntensityMin = Mathf.Clamp(this.grainIntensityMin, 0f, 5f);
		this.grainIntensityMax = Mathf.Clamp(this.grainIntensityMax, 0f, 5f);
		this.scratchIntensityMin = Mathf.Clamp(this.scratchIntensityMin, 0f, 5f);
		this.scratchIntensityMax = Mathf.Clamp(this.scratchIntensityMax, 0f, 5f);
		this.scratchFPS = Mathf.Clamp(this.scratchFPS, 1f, 30f);
		this.scratchJitter = Mathf.Clamp(this.scratchJitter, 0f, 1f);
		this.grainSize = Mathf.Clamp(this.grainSize, 0.1f, 50f);
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x000652C4 File Offset: 0x000634C4
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.SanitizeParameters();
		if (this.scratchTimeLeft <= 0f)
		{
			this.scratchTimeLeft = global::UnityEngine.Random.value * 2f / this.scratchFPS;
			this.scratchX = global::UnityEngine.Random.value;
			this.scratchY = global::UnityEngine.Random.value;
		}
		this.scratchTimeLeft -= Time.deltaTime;
		Material material = this.material;
		material.SetTexture("_GrainTex", this.grainTexture);
		material.SetTexture("_ScratchTex", this.scratchTexture);
		float num = 1f / this.grainSize;
		material.SetVector("_GrainOffsetScale", new Vector4(global::UnityEngine.Random.value, global::UnityEngine.Random.value, (float)Screen.width / (float)this.grainTexture.width * num, (float)Screen.height / (float)this.grainTexture.height * num));
		material.SetVector("_ScratchOffsetScale", new Vector4(this.scratchX + global::UnityEngine.Random.value * this.scratchJitter, this.scratchY + global::UnityEngine.Random.value * this.scratchJitter, (float)Screen.width / (float)this.scratchTexture.width, (float)Screen.height / (float)this.scratchTexture.height));
		material.SetVector("_Intensity", new Vector4(global::UnityEngine.Random.Range(this.grainIntensityMin, this.grainIntensityMax), global::UnityEngine.Random.Range(this.scratchIntensityMin, this.scratchIntensityMax), 0f, 0f));
		Graphics.Blit(source, destination, material);
	}

	// Token: 0x04000F3A RID: 3898
	public bool monochrome = true;

	// Token: 0x04000F3B RID: 3899
	private bool rgbFallback;

	// Token: 0x04000F3C RID: 3900
	public float grainIntensityMin = 0.1f;

	// Token: 0x04000F3D RID: 3901
	public float grainIntensityMax = 0.2f;

	// Token: 0x04000F3E RID: 3902
	public float grainSize = 2f;

	// Token: 0x04000F3F RID: 3903
	public float scratchIntensityMin = 0.05f;

	// Token: 0x04000F40 RID: 3904
	public float scratchIntensityMax = 0.25f;

	// Token: 0x04000F41 RID: 3905
	public float scratchFPS = 10f;

	// Token: 0x04000F42 RID: 3906
	public float scratchJitter = 0.01f;

	// Token: 0x04000F43 RID: 3907
	public Texture grainTexture;

	// Token: 0x04000F44 RID: 3908
	public Texture scratchTexture;

	// Token: 0x04000F45 RID: 3909
	public Shader shaderRGB;

	// Token: 0x04000F46 RID: 3910
	public Shader shaderYUV;

	// Token: 0x04000F47 RID: 3911
	private Material m_MaterialRGB;

	// Token: 0x04000F48 RID: 3912
	private Material m_MaterialYUV;

	// Token: 0x04000F49 RID: 3913
	private float scratchTimeLeft;

	// Token: 0x04000F4A RID: 3914
	private float scratchX;

	// Token: 0x04000F4B RID: 3915
	private float scratchY;
}
