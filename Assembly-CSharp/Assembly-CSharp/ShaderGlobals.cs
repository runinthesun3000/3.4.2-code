using System;
using EB;
using UnityEngine;

// Token: 0x0200022E RID: 558
[ExecuteInEditMode]
public class ShaderGlobals : MonoBehaviour
{
	// Token: 0x06000DA8 RID: 3496 RVA: 0x000599E8 File Offset: 0x00057BE8
	private void UpdateCameras()
	{
		if (!this.DCCamera)
		{
			GameObject gameObject = GameObject.Find("DC");
			if (gameObject && gameObject.camera != null)
			{
				this.DCCamera = gameObject.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamHeist)
		{
			GameObject gameObject2 = GameObject.Find("PlayerCarScreenShotCamHeist");
			if (gameObject2 && gameObject2.camera != null)
			{
				this.PlayerCarScreenShotCamHeist = gameObject2.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamHeistShare)
		{
			GameObject gameObject3 = GameObject.Find("PlayerCarScreenShotCamHeistShare");
			if (gameObject3 && gameObject3.camera != null)
			{
				this.PlayerCarScreenShotCamHeistShare = gameObject3.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamShare)
		{
			GameObject gameObject4 = GameObject.Find("PlayerCarScreenShotCamShare");
			if (gameObject4 && gameObject4.camera != null)
			{
				this.PlayerCarScreenShotCamShare = gameObject4.camera;
			}
		}
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x00059B04 File Offset: 0x00057D04
	private void UpdateSkybox(Camera cam)
	{
		if (cam == null)
		{
			return;
		}
		Skybox component = cam.GetComponent<Skybox>();
		if (component == null)
		{
			return;
		}
		if (this.cameraClearFlags == CameraClearFlags.Skybox && this.skybox != null)
		{
			component.material = this.skybox;
		}
		else
		{
			component.material = null;
		}
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x0000AFA6 File Offset: 0x000091A6
	private void UpdateSkyboxes()
	{
		this.UpdateSkybox(this.DCCamera);
		this.UpdateSkybox(this.PlayerCarScreenShotCamHeist);
		this.UpdateSkybox(this.PlayerCarScreenShotCamHeistShare);
		this.UpdateSkybox(this.PlayerCarScreenShotCamShare);
	}

	// Token: 0x06000DAB RID: 3499 RVA: 0x00059B68 File Offset: 0x00057D68
	public void Apply()
	{
		Shader.SetGlobalColor("_FogColor", this.FogColor);
		Shader.SetGlobalFloat("_FogDistStart", this.FogDistStart);
		Shader.SetGlobalFloat("_FogDistEnd", this.FogDistEnd);
		Shader.SetGlobalFloat("_FogHeightStart", this.FogHeightStart);
		Shader.SetGlobalFloat("_FogHeightEnd", this.FogHeightEnd);
		Shader.SetGlobalColor("_PropAmbient", this.PropAmbient);
		Shader.SetGlobalColor("_PropColor", this.PropColor);
		this.PropLightPosition.Normalize();
		Shader.SetGlobalVector("_PropLightPosition", this.PropLightPosition);
		Vector4 vector = new Vector4(this.PlanarReflectionRoughnessX, this.PlanarReflectionRoughnessY, this.PlanarReflectionOffsetX, this.PlanarReflectionOffset);
		Shader.SetGlobalFloat("_PlanarReflectionRamp", this.PlanarReflectionRamp);
		Shader.SetGlobalVector("_PlanarReflectionRoughnessOffset", vector);
		Shader.SetGlobalColor("_PlanarReflectionColor", this.PlanarReflectionColorRGBPuddleA);
		PlanarReflectionManager.Instance.SetBackgroundColor(this.PlanarReflectionCameraClearColor);
		if (SnowManager.Instance.IsSnowing())
		{
			Shader.SetGlobalVector("_SnowLightmapBoost", this.SnowLightmapBoost);
			Shader.SetGlobalFloat("_SnowAccumlationCar", this.SnowAccumulationCar);
			Shader.SetGlobalFloat("_SnowAccumlationWorld", this.SnowAccumulationWorld);
		}
		this.UpdateCameras();
		if (this.DCCamera != null)
		{
			this.DCCamera.clearFlags = this.cameraClearFlags;
			this.DCCamera.backgroundColor = this.cameraClearColor;
		}
		this.UpdateSkyboxes();
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x00059CE4 File Offset: 0x00057EE4
	public void DidLoad()
	{
		if (this.cameraClearFlags == CameraClearFlags.Skybox && this.skyboxMaterialName != string.Empty)
		{
			this.skybox = Assets.Load<Material>("Bundles/environments/Skyboxes/" + this.skyboxMaterialName);
		}
		else
		{
			this.skybox = null;
		}
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x0000AFD8 File Offset: 0x000091D8
	public void WillUnload()
	{
		if (this.skybox != null)
		{
			Assets.Unload(this.skybox);
			this.skybox = null;
			this.UpdateSkyboxes();
		}
	}

	// Token: 0x04000DE9 RID: 3561
	public Color FogColor = new Color(0.3f, 0.3f, 0.3f, 0f);

	// Token: 0x04000DEA RID: 3562
	public float FogDistStart = 5f;

	// Token: 0x04000DEB RID: 3563
	public float FogDistEnd = 50f;

	// Token: 0x04000DEC RID: 3564
	public float FogHeightStart = -1f;

	// Token: 0x04000DED RID: 3565
	public float FogHeightEnd = 20f;

	// Token: 0x04000DEE RID: 3566
	public Color PropAmbient = new Color(0f, 0f, 0f, 1f);

	// Token: 0x04000DEF RID: 3567
	public Color PropColor = new Color(0.3f, 0.3f, 0.3f, 0f);

	// Token: 0x04000DF0 RID: 3568
	public Vector3 PropLightPosition = new Vector3(1f, 1f, 1f);

	// Token: 0x04000DF1 RID: 3569
	public Color PlanarReflectionCameraClearColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04000DF2 RID: 3570
	public float PlanarReflectionRamp = 3f;

	// Token: 0x04000DF3 RID: 3571
	public Color PlanarReflectionColorRGBPuddleA = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04000DF4 RID: 3572
	public float PlanarReflectionRoughnessX;

	// Token: 0x04000DF5 RID: 3573
	public float PlanarReflectionRoughnessY = 0.2f;

	// Token: 0x04000DF6 RID: 3574
	public float PlanarReflectionOffsetX;

	// Token: 0x04000DF7 RID: 3575
	public float PlanarReflectionOffset = -0.1f;

	// Token: 0x04000DF8 RID: 3576
	public Color SnowLightmapBoost = new Color(0.35f, 0.35f, 0.35f, 1f);

	// Token: 0x04000DF9 RID: 3577
	public float SnowAccumulationWorld = 0.8f;

	// Token: 0x04000DFA RID: 3578
	public float SnowAccumulationCar = 0.8f;

	// Token: 0x04000DFB RID: 3579
	public CameraClearFlags cameraClearFlags = CameraClearFlags.Skybox;

	// Token: 0x04000DFC RID: 3580
	public Color cameraClearColor = Color.black;

	// Token: 0x04000DFD RID: 3581
	public string skyboxMaterialName = string.Empty;

	// Token: 0x04000DFE RID: 3582
	private Material skybox;

	// Token: 0x04000DFF RID: 3583
	private Camera DCCamera;

	// Token: 0x04000E00 RID: 3584
	private Camera PlayerCarScreenShotCamHeist;

	// Token: 0x04000E01 RID: 3585
	private Camera PlayerCarScreenShotCamHeistShare;

	// Token: 0x04000E02 RID: 3586
	private Camera PlayerCarScreenShotCamShare;
}
