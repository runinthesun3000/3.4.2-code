using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000226 RID: 550
public class RenderQualitySettings : MonoBehaviour
{
	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00059084 File Offset: 0x00057284
	public static RenderQualitySettings Instance
	{
		get
		{
			if (RenderQualitySettings._this == null)
			{
				GameObject gameObject = new GameObject("RenderQualitySettings");
				gameObject.AddComponent<RenderQualitySettings>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return RenderQualitySettings._this;
		}
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0000AE9A File Offset: 0x0000909A
	public static bool IsSlowDevice()
	{
		return RenderQualitySettings.s_isSlowDevice;
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x0000AEA1 File Offset: 0x000090A1
	public RenderQualitySettings.EBG_ANDROID QualitySetting()
	{
		return this.m_qualitySetting;
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x0000AEA9 File Offset: 0x000090A9
	public bool IsInitialized()
	{
		return this.m_isInitialized;
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x0000AEB1 File Offset: 0x000090B1
	private void Awake()
	{
		if (RenderQualitySettings._this != null)
		{
			global::UnityEngine.Debug.LogError("More than one RenderQualitySettings");
		}
		RenderQualitySettings._this = this;
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0000AED3 File Offset: 0x000090D3
	private void LateUpdate()
	{
		if (!this.m_isInitialized)
		{
			this.m_environmentSetting = RenderQualitySettings.EBG_ENV.GARAGE;
			this.SetupEnvironment(false);
		}
		if (this.m_ShaderGlobal != null)
		{
		}
		PlanarReflectionManager.Instance.Render(this.m_environmentSetting);
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x000590C0 File Offset: 0x000572C0
	private IEnumerator Start()
	{
		this.SetupEnvironment(false);
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		yield break;
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x000590DC File Offset: 0x000572DC
	private void LoadDeviceRenderSettings(bool forceReload)
	{
		if (this.m_RenderSettings != null && !forceReload)
		{
			return;
		}
		this.m_qualitySetting = RenderQualitySettings.EBG_ANDROID.max1x;
		if (this.PlatformOverride != RenderQualitySettings.EBG_PLATFORM_OVERRIDE.NoOverride)
		{
			this.m_qualitySetting = (RenderQualitySettings.EBG_ANDROID)this.PlatformOverride;
		}
		else
		{
			TextAsset textAsset = Assets.Load("DeviceMappingAndroid", typeof(TextAsset)) as TextAsset;
			Hashtable hashtable = (Hashtable)JSON.Parse(textAsset.text);
			string text = SystemInfo.deviceModel.ToLower();
			string text2 = SystemInfo.graphicsDeviceName.ToLower();
			string text3 = Dot.String("device." + text + ".gpu." + text2, hashtable, "MISSING");
			if (text3 == "MISSING")
			{
				text3 = Dot.String("device." + text + ".qs", hashtable, "MISSING");
				if (text3 == "MISSING")
				{
					text3 = Dot.String("gpu." + text2 + ".qs", hashtable, "MISSING");
					if (text3 == "MISSING")
					{
						text3 = RenderQualitySettings.EBG_ANDROID.base1x.ToString();
						global::EB.Debug.Log("No device or GPU mapping, using Base1x", new object[0]);
					}
					else
					{
						global::EB.Debug.Log("Found GPU mapping " + text3, new object[0]);
					}
				}
				else
				{
					global::EB.Debug.Log("Found device mapping " + text3, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.Log("Found device and gpu mapping " + text3, new object[0]);
			}
			try
			{
				this.m_qualitySetting = (RenderQualitySettings.EBG_ANDROID)((int)Enum.Parse(typeof(RenderQualitySettings.EBG_ANDROID), text3));
			}
			catch (Exception ex)
			{
				this.m_qualitySetting = RenderQualitySettings.EBG_ANDROID.base1x;
			}
		}
		TextAsset textAsset2 = Assets.Load("RenderSettingsAndroid", typeof(TextAsset)) as TextAsset;
		Hashtable hashtable2 = (Hashtable)JSON.Parse(textAsset2.text);
		this.m_RenderSettings = Dot.Object(this.m_qualitySetting.ToString(), hashtable2, null);
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x000592F8 File Offset: 0x000574F8
	private void SetupEnvironment(bool forceReload = false)
	{
		this.LoadDeviceRenderSettings(forceReload);
		if (this.m_RenderSettings != null)
		{
			this.m_QualitySettingsName = Dot.String("qs", this.m_RenderSettings, "High");
			this.m_LOD = SnowManager.Instance.RemapLOD((RenderQualitySettings.EBG_LOD)Dot.Integer("lod." + this.m_environmentSetting.ToString(), this.m_RenderSettings, 500));
			ArrayList arrayList = Dot.Array("hide." + this.m_environmentSetting.ToString(), this.m_RenderSettings, null);
			RenderQualitySettings.m_lastPlatformHiddenLayerMask = RenderQualitySettings.m_platformHiddenLayerMask;
			RenderQualitySettings.m_platformHiddenLayerMask = 0;
			foreach (object obj in arrayList)
			{
				string text = (string)obj;
				RenderQualitySettings.m_platformHiddenLayerMask |= 1 << LayerMask.NameToLayer(text);
			}
			ArrayList arrayList2 = Dot.Array("reflect." + this.m_environmentSetting.ToString(), this.m_RenderSettings, null);
			RenderQualitySettings.m_platformReflectionLayerMask = 0;
			foreach (object obj2 in arrayList2)
			{
				string text2 = (string)obj2;
				RenderQualitySettings.m_platformReflectionLayerMask |= 1 << LayerMask.NameToLayer(text2);
			}
			this.m_platformReflectionQuality = (PlanarReflectionManager.REFLECTION_QUALITY)Dot.Integer("reflectionq", this.m_RenderSettings, 0);
			RenderQualitySettings.s_isSlowDevice = Dot.Bool("slow", this.m_RenderSettings, false);
			this.m_MSAA = (RenderQualitySettings.EBG_MSAA)Dot.Integer("msaa", this.m_RenderSettings, 0);
		}
		else
		{
			global::EB.Debug.Log(this.m_qualitySetting + " could not be found in render settings", new object[0]);
			this.m_QualitySettingsName = "Low";
			this.m_LOD = SnowManager.Instance.RemapLOD(RenderQualitySettings.EBG_LOD._100);
			QualitySettings.antiAliasing = 1;
			RenderQualitySettings.m_platformHiddenLayerMask = 0;
			foreach (string text3 in "blur,road_decal,props,fx,light_blooms,crowd".Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
			{
				RenderQualitySettings.m_platformHiddenLayerMask |= 1 << LayerMask.NameToLayer(text3);
			}
			RenderQualitySettings.s_isSlowDevice = true;
			RenderQualitySettings.m_platformReflectionLayerMask = 0;
		}
		if (this.SetQualitySetting())
		{
			Shader.globalMaximumLOD = (int)this.m_LOD;
		}
		else
		{
			global::EB.Debug.LogError("Unknow Quality Settings " + this.m_QualitySettingsName, new object[0]);
			this.SetDefaultQualitySettings();
		}
		if (RenderQualitySettings.m_platformReflectionLayerMask != 0)
		{
			PlanarReflectionManager.Instance.Init(this.m_platformReflectionQuality);
		}
		PlanarReflectionManager.Instance.SetLayerMask(RenderQualitySettings.m_platformReflectionLayerMask);
		this.SetCullingMasks();
		this.SetupShaderGlobals();
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x00059638 File Offset: 0x00057838
	private void SetDefaultQualitySettings()
	{
		this.m_QualitySettingsName = "High";
		if (!this.SetQualitySetting())
		{
			global::EB.Debug.LogError("Unknow High Quality Settings!", new object[0]);
		}
		Shader.globalMaximumLOD = (int)SnowManager.Instance.RemapLOD(RenderQualitySettings.EBG_LOD._500);
		QualitySettings.antiAliasing = 1;
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x00059688 File Offset: 0x00057888
	private bool SetQualitySetting()
	{
		string[] names = QualitySettings.names;
		for (int i = 0; i < names.Length; i++)
		{
			if (this.m_QualitySettingsName.Equals(names[i]))
			{
				QualitySettings.SetQualityLevel(i, true);
				QualitySettings.antiAliasing = (int)this.m_MSAA;
				this.m_isInitialized = true;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x000596E0 File Offset: 0x000578E0
	private void SetCullingMasks()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null && gameObject.camera != null)
		{
			gameObject.camera.cullingMask |= RenderQualitySettings.m_lastPlatformHiddenLayerMask;
			gameObject.camera.cullingMask &= ~RenderQualitySettings.m_platformHiddenLayerMask;
			SnowManager.Instance.SetDCCamera(gameObject);
		}
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x0005975C File Offset: 0x0005795C
	private void SetupShaderGlobals()
	{
		Shader.EnableKeyword((!this.m_packUVs) ? "DONT_PACK_UVS" : "PACK_UVS");
		Shader.DisableKeyword((!this.m_packUVs) ? "PACK_UVS" : "DONT_PACK_UVS");
		string text = this.m_environmentSetting.ToString().ToLower();
		if (this.last_env_name != text)
		{
			if (this.m_ShaderGlobal != null)
			{
				this.m_ShaderGlobal.WillUnload();
				Assets.Unload(this.m_ShaderGlobal);
			}
			this.m_ShaderGlobal = Assets.Load<ShaderGlobals>("RenderSettings/" + text + ((!SnowManager.Instance.IsSnowing()) ? "_render_settings" : "_snow_render_settings"));
			if (this.m_ShaderGlobal != null)
			{
				this.m_ShaderGlobal.DidLoad();
			}
			else
			{
				global::EB.Debug.LogError("Couldn't load any render settings", new object[0]);
			}
			this.last_env_name = text;
		}
		if (this.m_ShaderGlobal != null)
		{
			this.m_ShaderGlobal.Apply();
		}
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x0000AF0F File Offset: 0x0000910F
	public void LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV env, bool forceReload = false)
	{
		this.m_environmentSetting = env;
		this.SetupEnvironment(forceReload);
		SnowManager.Instance.SwitchEnvironment();
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x0000AF29 File Offset: 0x00009129
	public void ReloadEnvironmentSettings()
	{
		this.LoadEnvironmentSettings(this.m_environmentSetting, true);
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x0000AF38 File Offset: 0x00009138
	public RenderQualitySettings.EBG_ENV CurrentEnvironment()
	{
		return this.m_environmentSetting;
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0000AF40 File Offset: 0x00009140
	public RenderQualitySettings.EBG_LOD CurrentLOD()
	{
		return this.m_LOD;
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0000AF48 File Offset: 0x00009148
	public bool PackUVs()
	{
		return this.m_packUVs;
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0000AF50 File Offset: 0x00009150
	public void SetPackUVs(bool packUVs)
	{
		this.m_packUVs = packUVs;
		this.SetupShaderGlobals();
	}

	// Token: 0x04000D7E RID: 3454
	public RenderQualitySettings.EBG_PLATFORM_OVERRIDE PlatformOverride = RenderQualitySettings.EBG_PLATFORM_OVERRIDE.NoOverride;

	// Token: 0x04000D7F RID: 3455
	private static RenderQualitySettings _this;

	// Token: 0x04000D80 RID: 3456
	private static bool s_isSlowDevice = false;

	// Token: 0x04000D81 RID: 3457
	public static LayerMask m_platformHiddenLayerMask = 0;

	// Token: 0x04000D82 RID: 3458
	private static LayerMask m_lastPlatformHiddenLayerMask = 0;

	// Token: 0x04000D83 RID: 3459
	private static LayerMask m_platformReflectionLayerMask = 0;

	// Token: 0x04000D84 RID: 3460
	private PlanarReflectionManager.REFLECTION_QUALITY m_platformReflectionQuality;

	// Token: 0x04000D85 RID: 3461
	private RenderQualitySettings.EBG_LOD m_LOD;

	// Token: 0x04000D86 RID: 3462
	private RenderQualitySettings.EBG_ENV m_environmentSetting;

	// Token: 0x04000D87 RID: 3463
	private RenderQualitySettings.EBG_MSAA m_MSAA = RenderQualitySettings.EBG_MSAA.x1;

	// Token: 0x04000D88 RID: 3464
	private bool m_packUVs;

	// Token: 0x04000D89 RID: 3465
	private string m_QualitySettingsName;

	// Token: 0x04000D8A RID: 3466
	private ShaderGlobals m_ShaderGlobal;

	// Token: 0x04000D8B RID: 3467
	private Hashtable m_RenderSettings;

	// Token: 0x04000D8C RID: 3468
	private bool m_isInitialized;

	// Token: 0x04000D8D RID: 3469
	public bool m_showOnStart;

	// Token: 0x04000D8E RID: 3470
	private static string m_platformInfoDEBUG;

	// Token: 0x04000D8F RID: 3471
	private RenderQualitySettings.EBG_ANDROID m_qualitySetting;

	// Token: 0x04000D90 RID: 3472
	private string last_env_name = string.Empty;

	// Token: 0x02000227 RID: 551
	public enum EBG_IOS
	{
		// Token: 0x04000D92 RID: 3474
		Unknown,
		// Token: 0x04000D93 RID: 3475
		iPhone,
		// Token: 0x04000D94 RID: 3476
		iPhone3G,
		// Token: 0x04000D95 RID: 3477
		iPhone3GS,
		// Token: 0x04000D96 RID: 3478
		iPodTouch1Gen,
		// Token: 0x04000D97 RID: 3479
		iPodTouch2Gen,
		// Token: 0x04000D98 RID: 3480
		iPodTouch3Gen,
		// Token: 0x04000D99 RID: 3481
		iPad1Gen,
		// Token: 0x04000D9A RID: 3482
		iPhone4,
		// Token: 0x04000D9B RID: 3483
		iPodTouch4Gen,
		// Token: 0x04000D9C RID: 3484
		iPad2Gen,
		// Token: 0x04000D9D RID: 3485
		iPhone4S,
		// Token: 0x04000D9E RID: 3486
		iPad3Gen,
		// Token: 0x04000D9F RID: 3487
		iPhone5,
		// Token: 0x04000DA0 RID: 3488
		iPodTouch5Gen,
		// Token: 0x04000DA1 RID: 3489
		iPadMini1Gen,
		// Token: 0x04000DA2 RID: 3490
		iPad4Gen,
		// Token: 0x04000DA3 RID: 3491
		iPhone5C,
		// Token: 0x04000DA4 RID: 3492
		iPhone5S,
		// Token: 0x04000DA5 RID: 3493
		iPhoneUnknown = 10001,
		// Token: 0x04000DA6 RID: 3494
		iPadUnknown,
		// Token: 0x04000DA7 RID: 3495
		iPodTouchUnknown
	}

	// Token: 0x02000228 RID: 552
	public enum EBG_ANDROID
	{
		// Token: 0x04000DA9 RID: 3497
		base1x = 10004,
		// Token: 0x04000DAA RID: 3498
		base2x,
		// Token: 0x04000DAB RID: 3499
		low1x,
		// Token: 0x04000DAC RID: 3500
		low2x,
		// Token: 0x04000DAD RID: 3501
		low4x,
		// Token: 0x04000DAE RID: 3502
		med1x,
		// Token: 0x04000DAF RID: 3503
		med2x,
		// Token: 0x04000DB0 RID: 3504
		med4x,
		// Token: 0x04000DB1 RID: 3505
		medhigh1x,
		// Token: 0x04000DB2 RID: 3506
		medhigh2x,
		// Token: 0x04000DB3 RID: 3507
		medhigh4x,
		// Token: 0x04000DB4 RID: 3508
		high1x,
		// Token: 0x04000DB5 RID: 3509
		high2x,
		// Token: 0x04000DB6 RID: 3510
		high4x,
		// Token: 0x04000DB7 RID: 3511
		higher1x,
		// Token: 0x04000DB8 RID: 3512
		higher2x,
		// Token: 0x04000DB9 RID: 3513
		higher4x,
		// Token: 0x04000DBA RID: 3514
		max1x,
		// Token: 0x04000DBB RID: 3515
		max2x,
		// Token: 0x04000DBC RID: 3516
		max4x
	}

	// Token: 0x02000229 RID: 553
	public enum EBG_PLATFORM_OVERRIDE
	{
		// Token: 0x04000DBE RID: 3518
		base1x = 10004,
		// Token: 0x04000DBF RID: 3519
		base2x,
		// Token: 0x04000DC0 RID: 3520
		low1x,
		// Token: 0x04000DC1 RID: 3521
		low2x,
		// Token: 0x04000DC2 RID: 3522
		low4x,
		// Token: 0x04000DC3 RID: 3523
		med1x,
		// Token: 0x04000DC4 RID: 3524
		med2x,
		// Token: 0x04000DC5 RID: 3525
		med4x,
		// Token: 0x04000DC6 RID: 3526
		medhigh1x,
		// Token: 0x04000DC7 RID: 3527
		medhigh2x,
		// Token: 0x04000DC8 RID: 3528
		medhigh4x,
		// Token: 0x04000DC9 RID: 3529
		high1x,
		// Token: 0x04000DCA RID: 3530
		high2x,
		// Token: 0x04000DCB RID: 3531
		high4x,
		// Token: 0x04000DCC RID: 3532
		higher1x,
		// Token: 0x04000DCD RID: 3533
		higher2x,
		// Token: 0x04000DCE RID: 3534
		higher4x,
		// Token: 0x04000DCF RID: 3535
		max1x,
		// Token: 0x04000DD0 RID: 3536
		max2x,
		// Token: 0x04000DD1 RID: 3537
		max4x,
		// Token: 0x04000DD2 RID: 3538
		NoOverride
	}

	// Token: 0x0200022A RID: 554
	public enum EBG_ENV
	{
		// Token: 0x04000DD4 RID: 3540
		GARAGE,
		// Token: 0x04000DD5 RID: 3541
		CITY,
		// Token: 0x04000DD6 RID: 3542
		TUNNEL,
		// Token: 0x04000DD7 RID: 3543
		WAREHOUSE,
		// Token: 0x04000DD8 RID: 3544
		RUNWAY,
		// Token: 0x04000DD9 RID: 3545
		COUNT
	}

	// Token: 0x0200022B RID: 555
	public enum EBG_LOD
	{
		// Token: 0x04000DDB RID: 3547
		_100 = 100,
		// Token: 0x04000DDC RID: 3548
		_200 = 200,
		// Token: 0x04000DDD RID: 3549
		_300 = 300,
		// Token: 0x04000DDE RID: 3550
		_400 = 400,
		// Token: 0x04000DDF RID: 3551
		_500 = 500,
		// Token: 0x04000DE0 RID: 3552
		_600 = 600,
		// Token: 0x04000DE1 RID: 3553
		_700 = 700
	}

	// Token: 0x0200022C RID: 556
	public enum EBG_MSAA
	{
		// Token: 0x04000DE3 RID: 3555
		x1 = 1,
		// Token: 0x04000DE4 RID: 3556
		x2,
		// Token: 0x04000DE5 RID: 3557
		x4 = 4
	}
}
