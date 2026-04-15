using System;
using UnityEngine;

// Token: 0x02000224 RID: 548
public class PlanarReflectionManager : MonoBehaviour
{
	// Token: 0x06000D7F RID: 3455 RVA: 0x00058724 File Offset: 0x00056924
	public PlanarReflectionManager()
	{
		float[] array = new float[5];
		array[0] = 0.07f;
		this.m_ReflectionPlaneHeight = array;
		this.m_ReflectionWidth = new int[] { 1024, 512 };
		this.m_ReflectionHeight = new int[] { 512, 256 };
		this.mBlurWidth = new int[] { 512, 256 };
		this.mBlurHeight = new int[] { 256, 128 };
		this.mBlurWidth2 = new int[] { 256, 256 };
		this.mBlurHeight2 = new int[] { 128, 128 };
		this.mBlurWidth3 = new int[] { 256, 256 };
		this.mBlurHeight3 = new int[] { 128, 128 };
		base..ctor();
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06000D80 RID: 3456 RVA: 0x00058858 File Offset: 0x00056A58
	public static PlanarReflectionManager Instance
	{
		get
		{
			if (PlanarReflectionManager._this == null)
			{
				GameObject gameObject = new GameObject("PlanarReflectionManager");
				PlanarReflectionManager._this = gameObject.AddComponent<PlanarReflectionManager>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return PlanarReflectionManager._this;
		}
	}

	// Token: 0x06000D81 RID: 3457 RVA: 0x00058898 File Offset: 0x00056A98
	public void Init(PlanarReflectionManager.REFLECTION_QUALITY quality)
	{
		if (this.m_inited)
		{
			return;
		}
		this.m_ReplacementShader = Shader.Find("EBG/Effects/EBG_ReflectionReplacement");
		this.m_renderTexture = new RenderTexture(this.m_ReflectionWidth[(int)quality], this.m_ReflectionHeight[(int)quality], 24);
		this.m_renderTexture.isPowerOfTwo = true;
		this.m_renderTexture.hideFlags = HideFlags.DontSave;
		this.m_renderTexture.name = "PlanarReflectionTexture";
		this.m_renderTexture.Create();
		GameObject gameObject = new GameObject("Mirror Refl Camera", new Type[]
		{
			typeof(Camera),
			typeof(Skybox)
		});
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		this.m_ReflectionCamera = gameObject.camera;
		this.m_ReflectionCamera.enabled = false;
		this.m_ReflectionCamera.transform.position = Vector3.zero;
		this.m_ReflectionCamera.transform.rotation = Quaternion.identity;
		this.m_ReflectionCamera.targetTexture = this.m_renderTexture;
		this.m_ReflectionCamera.backgroundColor = Color.black;
		this.m_ReflectionCamera.clearFlags = CameraClearFlags.Color;
		this.m_blurTexture1 = new RenderTexture(this.mBlurWidth[(int)quality], this.mBlurHeight[(int)quality], 0);
		this.m_BlurTexture2 = new RenderTexture(this.mBlurWidth2[(int)quality], this.mBlurHeight2[(int)quality], 0);
		this.m_BlurTexture3 = new RenderTexture(this.mBlurWidth3[(int)quality], this.mBlurHeight3[(int)quality], 0);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_blurTexture1);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_BlurTexture2);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_BlurTexture3);
		this.m_blurTexture1.Create();
		this.m_BlurTexture2.Create();
		this.m_BlurTexture3.Create();
		this.m_powerBlitShader = Shader.Find("EBG/Effects/PowerBlit");
		this.m_vBlurShader = Shader.Find("EBG/Effects/VBlur");
		this.m_powerBlitMaterial = new Material(this.m_powerBlitShader);
		this.m_vBlurMaterial = new Material(this.m_vBlurShader);
		this.m_powerBlitMaterial.hideFlags = HideFlags.NotEditable;
		this.m_vBlurMaterial.hideFlags = HideFlags.NotEditable;
		this.m_inited = true;
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x00058AB4 File Offset: 0x00056CB4
	public void Render(RenderQualitySettings.EBG_ENV environment)
	{
		if (this.m_paused || this.m_layerMask == 0)
		{
			return;
		}
		int pixelLightCount = QualitySettings.pixelLightCount;
		QualitySettings.pixelLightCount = 0;
		Camera camera = null;
		if (environment == RenderQualitySettings.EBG_ENV.GARAGE)
		{
			camera = Camera.mainCamera;
		}
		else
		{
			GameObject gameObject = GameObject.Find("DC");
			if (gameObject != null)
			{
				camera = gameObject.camera;
			}
		}
		if (!camera)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		zero.y = this.m_ReflectionPlaneHeight[(int)environment];
		Vector3 up = Vector3.up;
		this.UpdateCameraModes(camera, this.m_ReflectionCamera);
		float num = -Vector3.Dot(up, zero) - this.m_ClipPlaneOffset;
		Vector4 vector = new Vector4(up.x, up.y, up.z, num);
		Matrix4x4 matrix4x = PlanarReflectionManager.CalculateReflectionMatrix(vector);
		Vector3 position = camera.transform.position;
		Vector3 vector2 = matrix4x.MultiplyPoint(position);
		this.m_ReflectionCamera.worldToCameraMatrix = camera.worldToCameraMatrix * matrix4x;
		Vector4 vector3 = this.CameraSpacePlane(this.m_ReflectionCamera, zero, up, 1f);
		Matrix4x4 projectionMatrix = camera.projectionMatrix;
		PlanarReflectionManager.CalculateObliqueMatrix(ref projectionMatrix, vector3);
		this.m_ReflectionCamera.projectionMatrix = projectionMatrix;
		this.m_ReflectionCamera.farClipPlane = this.m_ReflectionCamera.farClipPlane;
		GL.SetRevertBackfacing(true);
		this.m_ReflectionCamera.transform.position = vector2;
		Vector3 eulerAngles = camera.transform.eulerAngles;
		this.m_ReflectionCamera.transform.eulerAngles = new Vector3(0f, eulerAngles.y, eulerAngles.z);
		this.m_ReflectionCamera.cullingMask = this.m_layerMask.value;
		if (!this.UseReplacementShaders)
		{
			this.m_ReflectionCamera.Render();
		}
		else
		{
			this.m_ReflectionCamera.RenderWithShader(this.m_ReplacementShader, "RenderType");
		}
		this.m_ReflectionCamera.transform.position = position;
		GL.SetRevertBackfacing(false);
		QualitySettings.pixelLightCount = pixelLightCount;
		this.m_BlurTexture3.DiscardContents();
		Graphics.Blit(this.m_renderTexture, this.m_blurTexture1);
		this.m_renderTexture.DiscardContents();
		Graphics.Blit(this.m_blurTexture1, this.m_BlurTexture2, this.m_powerBlitMaterial, 0);
		this.m_blurTexture1.DiscardContents();
		Graphics.Blit(this.m_BlurTexture2, this.m_BlurTexture3, this.m_vBlurMaterial, 0);
		this.m_BlurTexture2.DiscardContents();
		Shader.SetGlobalTexture(this.m_textureName, this.m_BlurTexture3);
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0000ADFF File Offset: 0x00008FFF
	public void Pause()
	{
		this.m_paused = true;
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0000AE08 File Offset: 0x00009008
	public void Resume()
	{
		this.m_paused = false;
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0000AE11 File Offset: 0x00009011
	public void SetBackgroundColor(Color color)
	{
		this.m_backgroundColor = color;
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0000AE1A File Offset: 0x0000901A
	public void SetLayerMask(LayerMask mask)
	{
		this.m_layerMask = mask;
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x00058D34 File Offset: 0x00056F34
	private void UpdateCameraModes(Camera src, Camera dest)
	{
		if (dest == null)
		{
			return;
		}
		dest.clearFlags = src.clearFlags;
		dest.backgroundColor = this.m_backgroundColor;
		dest.farClipPlane = src.farClipPlane;
		dest.nearClipPlane = src.nearClipPlane;
		dest.orthographic = src.orthographic;
		dest.fieldOfView = src.fieldOfView;
		dest.aspect = src.aspect;
		dest.orthographicSize = src.orthographicSize;
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0000AE23 File Offset: 0x00009023
	private static float sgn(float a)
	{
		if (a > 0f)
		{
			return 1f;
		}
		if (a < 0f)
		{
			return -1f;
		}
		return 0f;
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x00058DB0 File Offset: 0x00056FB0
	private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
	{
		Vector3 vector = pos + normal * this.m_ClipPlaneOffset;
		Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
		Vector3 vector2 = worldToCameraMatrix.MultiplyPoint(vector);
		Vector3 vector3 = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
		return new Vector4(vector3.x, vector3.y, vector3.z, -Vector3.Dot(vector2, vector3));
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x00058E1C File Offset: 0x0005701C
	private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
	{
		Vector4 vector = projection.inverse * new Vector4(PlanarReflectionManager.sgn(clipPlane.x), PlanarReflectionManager.sgn(clipPlane.y), 1f, 1f);
		Vector4 vector2 = clipPlane * (2f / Vector4.Dot(clipPlane, vector));
		projection[2] = vector2.x - projection[3];
		projection[6] = vector2.y - projection[7];
		projection[10] = vector2.z - projection[11];
		projection[14] = vector2.w - projection[15];
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x00058ECC File Offset: 0x000570CC
	private static Matrix4x4 CalculateReflectionMatrix(Vector4 plane)
	{
		Matrix4x4 matrix4x;
		matrix4x.m00 = 1f - 2f * plane[0] * plane[0];
		matrix4x.m01 = -2f * plane[0] * plane[1];
		matrix4x.m02 = -2f * plane[0] * plane[2];
		matrix4x.m03 = -2f * plane[3] * plane[0];
		matrix4x.m10 = -2f * plane[1] * plane[0];
		matrix4x.m11 = 1f - 2f * plane[1] * plane[1];
		matrix4x.m12 = -2f * plane[1] * plane[2];
		matrix4x.m13 = -2f * plane[3] * plane[1];
		matrix4x.m20 = -2f * plane[2] * plane[0];
		matrix4x.m21 = -2f * plane[2] * plane[1];
		matrix4x.m22 = 1f - 2f * plane[2] * plane[2];
		matrix4x.m23 = -2f * plane[3] * plane[2];
		matrix4x.m30 = 0f;
		matrix4x.m31 = 0f;
		matrix4x.m32 = 0f;
		matrix4x.m33 = 1f;
		return matrix4x;
	}

	// Token: 0x04000D60 RID: 3424
	public LayerMask m_layerMask = -1;

	// Token: 0x04000D61 RID: 3425
	private Color m_backgroundColor = Color.black;

	// Token: 0x04000D62 RID: 3426
	private string m_textureName = "_PlanarReflectionTex";

	// Token: 0x04000D63 RID: 3427
	private float m_ClipPlaneOffset = 0.07f;

	// Token: 0x04000D64 RID: 3428
	private float[] m_ReflectionPlaneHeight;

	// Token: 0x04000D65 RID: 3429
	public Camera m_ReflectionCamera;

	// Token: 0x04000D66 RID: 3430
	private Shader m_ReplacementShader;

	// Token: 0x04000D67 RID: 3431
	private int[] m_ReflectionWidth;

	// Token: 0x04000D68 RID: 3432
	private int[] m_ReflectionHeight;

	// Token: 0x04000D69 RID: 3433
	private RenderTexture m_renderTexture;

	// Token: 0x04000D6A RID: 3434
	private int[] mBlurWidth;

	// Token: 0x04000D6B RID: 3435
	private int[] mBlurHeight;

	// Token: 0x04000D6C RID: 3436
	private int[] mBlurWidth2;

	// Token: 0x04000D6D RID: 3437
	private int[] mBlurHeight2;

	// Token: 0x04000D6E RID: 3438
	private int[] mBlurWidth3;

	// Token: 0x04000D6F RID: 3439
	private int[] mBlurHeight3;

	// Token: 0x04000D70 RID: 3440
	private RenderTexture m_blurTexture1;

	// Token: 0x04000D71 RID: 3441
	private RenderTexture m_BlurTexture2;

	// Token: 0x04000D72 RID: 3442
	private RenderTexture m_BlurTexture3;

	// Token: 0x04000D73 RID: 3443
	private Shader m_powerBlitShader;

	// Token: 0x04000D74 RID: 3444
	private Shader m_vBlurShader;

	// Token: 0x04000D75 RID: 3445
	private Material m_powerBlitMaterial;

	// Token: 0x04000D76 RID: 3446
	private Material m_vBlurMaterial;

	// Token: 0x04000D77 RID: 3447
	private bool m_paused;

	// Token: 0x04000D78 RID: 3448
	private bool m_inited;

	// Token: 0x04000D79 RID: 3449
	public bool UseReplacementShaders;

	// Token: 0x04000D7A RID: 3450
	private static PlanarReflectionManager _this;

	// Token: 0x02000225 RID: 549
	public enum REFLECTION_QUALITY
	{
		// Token: 0x04000D7C RID: 3452
		HIGH,
		// Token: 0x04000D7D RID: 3453
		LOW
	}
}
