using System;
using UnityEngine;

// Token: 0x02000304 RID: 772
[AddComponentMenu("Image Effects/Contrast Stretch")]
[ExecuteInEditMode]
public class ContrastStretchEffect : MonoBehaviour
{
	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06001477 RID: 5239 RVA: 0x000126B9 File Offset: 0x000108B9
	protected Material materialLum
	{
		get
		{
			if (this.m_materialLum == null)
			{
				this.m_materialLum = new Material(this.shaderLum);
				this.m_materialLum.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialLum;
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06001478 RID: 5240 RVA: 0x000126F0 File Offset: 0x000108F0
	protected Material materialReduce
	{
		get
		{
			if (this.m_materialReduce == null)
			{
				this.m_materialReduce = new Material(this.shaderReduce);
				this.m_materialReduce.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialReduce;
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06001479 RID: 5241 RVA: 0x00012727 File Offset: 0x00010927
	protected Material materialAdapt
	{
		get
		{
			if (this.m_materialAdapt == null)
			{
				this.m_materialAdapt = new Material(this.shaderAdapt);
				this.m_materialAdapt.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialAdapt;
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x0600147A RID: 5242 RVA: 0x0001275E File Offset: 0x0001095E
	protected Material materialApply
	{
		get
		{
			if (this.m_materialApply == null)
			{
				this.m_materialApply = new Material(this.shaderApply);
				this.m_materialApply.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialApply;
		}
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x00064838 File Offset: 0x00062A38
	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (!this.shaderAdapt.isSupported || !this.shaderApply.isSupported || !this.shaderLum.isSupported || !this.shaderReduce.isSupported)
		{
			base.enabled = false;
			return;
		}
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x000648A0 File Offset: 0x00062AA0
	private void OnEnable()
	{
		for (int i = 0; i < 2; i++)
		{
			if (!this.adaptRenderTex[i])
			{
				this.adaptRenderTex[i] = new RenderTexture(1, 1, 32);
				this.adaptRenderTex[i].hideFlags = HideFlags.HideAndDontSave;
			}
		}
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x000648F4 File Offset: 0x00062AF4
	private void OnDisable()
	{
		for (int i = 0; i < 2; i++)
		{
			global::UnityEngine.Object.DestroyImmediate(this.adaptRenderTex[i]);
			this.adaptRenderTex[i] = null;
		}
		if (this.m_materialLum)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialLum);
		}
		if (this.m_materialReduce)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialReduce);
		}
		if (this.m_materialAdapt)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialAdapt);
		}
		if (this.m_materialApply)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialApply);
		}
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x00064998 File Offset: 0x00062B98
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		RenderTexture renderTexture = RenderTexture.GetTemporary(source.width / 1, source.height / 1);
		Graphics.Blit(source, renderTexture, this.materialLum);
		while (renderTexture.width > 1 || renderTexture.height > 1)
		{
			int num = renderTexture.width / 2;
			if (num < 1)
			{
				num = 1;
			}
			int num2 = renderTexture.height / 2;
			if (num2 < 1)
			{
				num2 = 1;
			}
			RenderTexture temporary = RenderTexture.GetTemporary(num, num2);
			Graphics.Blit(renderTexture, temporary, this.materialReduce);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		this.CalculateAdaptation(renderTexture);
		this.materialApply.SetTexture("_AdaptTex", this.adaptRenderTex[this.curAdaptIndex]);
		Graphics.Blit(source, destination, this.materialApply);
		RenderTexture.ReleaseTemporary(renderTexture);
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x00064A68 File Offset: 0x00062C68
	private void CalculateAdaptation(Texture curTexture)
	{
		int num = this.curAdaptIndex;
		this.curAdaptIndex = (this.curAdaptIndex + 1) % 2;
		float num2 = 1f - Mathf.Pow(1f - this.adaptationSpeed, 30f * Time.deltaTime);
		num2 = Mathf.Clamp(num2, 0.01f, 1f);
		this.materialAdapt.SetTexture("_CurTex", curTexture);
		this.materialAdapt.SetVector("_AdaptParams", new Vector4(num2, this.limitMinimum, this.limitMaximum, 0f));
		Graphics.Blit(this.adaptRenderTex[num], this.adaptRenderTex[this.curAdaptIndex], this.materialAdapt);
	}

	// Token: 0x04000F1B RID: 3867
	public float adaptationSpeed = 0.02f;

	// Token: 0x04000F1C RID: 3868
	public float limitMinimum = 0.2f;

	// Token: 0x04000F1D RID: 3869
	public float limitMaximum = 0.6f;

	// Token: 0x04000F1E RID: 3870
	private RenderTexture[] adaptRenderTex = new RenderTexture[2];

	// Token: 0x04000F1F RID: 3871
	private int curAdaptIndex;

	// Token: 0x04000F20 RID: 3872
	public Shader shaderLum;

	// Token: 0x04000F21 RID: 3873
	private Material m_materialLum;

	// Token: 0x04000F22 RID: 3874
	public Shader shaderReduce;

	// Token: 0x04000F23 RID: 3875
	private Material m_materialReduce;

	// Token: 0x04000F24 RID: 3876
	public Shader shaderAdapt;

	// Token: 0x04000F25 RID: 3877
	private Material m_materialAdapt;

	// Token: 0x04000F26 RID: 3878
	public Shader shaderApply;

	// Token: 0x04000F27 RID: 3879
	private Material m_materialApply;
}
