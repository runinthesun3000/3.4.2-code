using System;
using UnityEngine;

// Token: 0x0200021C RID: 540
public class EvalFillRate : MonoBehaviour
{
	// Token: 0x06000D61 RID: 3425 RVA: 0x0000AC87 File Offset: 0x00008E87
	private void Awake()
	{
		this.SetupTest();
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0000AC8F File Offset: 0x00008E8F
	private void Update()
	{
		this.frame++;
		if (this.frame > 5)
		{
			EvalFillRate.Cost = Time.deltaTime * 1000f;
			this.frame = 0;
		}
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x0000ACC2 File Offset: 0x00008EC2
	public void SetupTest()
	{
		EvalFillRate.Cost = 0f;
		this._appTargetFrameRate = Application.targetFrameRate;
		Application.targetFrameRate = -1;
		this._vSyncCount = QualitySettings.vSyncCount;
		QualitySettings.vSyncCount = 0;
		this._enableTest = true;
	}

	// Token: 0x06000D64 RID: 3428 RVA: 0x00058224 File Offset: 0x00056424
	private void OnPostRender()
	{
		if (!this._enableTest)
		{
			return;
		}
		Shader shader = Shader.Find("EBG/Resources/EBG_FillRate");
		if (!shader.isSupported)
		{
			EvalFillRate.Cost = -1f;
			return;
		}
		Material material = new Material(shader);
		Texture2D texture2D = new Texture2D(1, 1, TextureFormat.RGBA32, false);
		texture2D.SetPixel(0, 0, Color.black);
		texture2D.Apply();
		material.SetTexture("_MainTex", texture2D);
		material.SetTexture("_MainTex2", texture2D);
		material.SetTexture("_MainTex3", texture2D);
		material.SetTexture("_MainTex4", texture2D);
		Vector3[] array = new Vector3[]
		{
			new Vector3(0f, 0f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(1f, 1f, 0f),
			new Vector3(1f, 0f, 0f)
		};
		GL.PushMatrix();
		material.SetPass(0);
		GL.LoadOrtho();
		GL.Begin(7);
		foreach (Vector3 vector in array)
		{
			GL.Vertex(vector);
			GL.TexCoord(vector);
		}
		GL.End();
		GL.PopMatrix();
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0000ACF7 File Offset: 0x00008EF7
	public void DisableTest()
	{
		this._enableTest = false;
		Application.targetFrameRate = this._appTargetFrameRate;
		QualitySettings.vSyncCount = this._vSyncCount;
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x0000AD16 File Offset: 0x00008F16
	private void OnDestroy()
	{
		this.DisableTest();
	}

	// Token: 0x04000D4D RID: 3405
	public static float Cost;

	// Token: 0x04000D4E RID: 3406
	private int _appTargetFrameRate;

	// Token: 0x04000D4F RID: 3407
	private int _vSyncCount;

	// Token: 0x04000D50 RID: 3408
	private bool _enableTest;

	// Token: 0x04000D51 RID: 3409
	private int frame;
}
