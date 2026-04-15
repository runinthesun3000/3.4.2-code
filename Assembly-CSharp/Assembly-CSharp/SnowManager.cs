using System;
using EB;
using UnityEngine;

// Token: 0x0200022F RID: 559
public class SnowManager : MonoBehaviour
{
	// Token: 0x1700028B RID: 651
	// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0000B020 File Offset: 0x00009220
	// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x0000B017 File Offset: 0x00009217
	public bool DoHoliday
	{
		get
		{
			return this._doHoliday;
		}
		set
		{
			this._doHoliday = value;
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00059D3C File Offset: 0x00057F3C
	public static SnowManager Instance
	{
		get
		{
			if (SnowManager._this == null)
			{
				GameObject gameObject = new GameObject("SnowManager");
				SnowManager._this = gameObject.AddComponent<SnowManager>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return SnowManager._this;
		}
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x00059D7C File Offset: 0x00057F7C
	public void Init()
	{
		this.holidayLightAnimator = Assets.Load<HolidayLightAnimator>("Holiday/HolidayLightsAnimations");
		this.holidayLayer = 1 << LayerMask.NameToLayer("holiday");
		if (this.holidayLightAnimator != null)
		{
			this.holidayLightAnimator.Init();
		}
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x00059DCC File Offset: 0x00057FCC
	public void SetDCCamera(GameObject go)
	{
		this.snowParticleSystem = go.GetComponentInChildren<ParticleSystem>();
		this.player = go.transform.parent.gameObject;
		if (this.snowParticleSystem != null)
		{
			this.snowParticleSystem.enableEmission = false;
		}
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x00059E18 File Offset: 0x00058018
	public bool IsSnowing()
	{
		RenderQualitySettings instance = RenderQualitySettings.Instance;
		return this._doHoliday && instance.CurrentLOD() >= RenderQualitySettings.EBG_LOD._200 && (instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.CITY || instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.RUNWAY);
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x00059E64 File Offset: 0x00058064
	public bool IsHolidayLights()
	{
		RenderQualitySettings instance = RenderQualitySettings.Instance;
		return this._doHoliday && instance.CurrentLOD() >= RenderQualitySettings.EBG_LOD._100 && instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.GARAGE;
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x00059E9C File Offset: 0x0005809C
	public void Update()
	{
		if (this.IsSnowing() && this.snowParticleSystem != null)
		{
			Vector3 position = this.player.transform.position;
			Vector3 vector = position - this.lastPosition;
			if (global::UnityEngine.Time.smoothDeltaTime > 0f)
			{
				float num = vector.magnitude / global::UnityEngine.Time.smoothDeltaTime;
				float num2 = Mathf.Min(num, 40f) / 40f;
				this.snowParticleSystem.startLifetime = Mathf.Lerp(2f, 1.3f, num2);
				this.snowParticleSystem.emissionRate = Mathf.Lerp(500f, 1500f, num2);
				this.snowParticleSystem.gravityModifier = Mathf.Lerp(0.1f, 0.2f, num2);
				this.snowParticleSystem.transform.position = position + vector.normalized * num + new Vector3(0f, 4f, 0f);
				this.lastPosition = position;
			}
		}
		if (this.IsHolidayLights() && this.holidayLightAnimator != null)
		{
			this.holidayLightAnimator.DoUpdate();
		}
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x0000B028 File Offset: 0x00009228
	public RenderQualitySettings.EBG_LOD RemapLOD(RenderQualitySettings.EBG_LOD lod)
	{
		if (!this._doHoliday || !this.IsSnowing())
		{
			return lod;
		}
		if (lod >= RenderQualitySettings.EBG_LOD._500)
		{
			return RenderQualitySettings.EBG_LOD._700;
		}
		if (lod >= RenderQualitySettings.EBG_LOD._200)
		{
			return RenderQualitySettings.EBG_LOD._600;
		}
		return lod;
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x00059FD0 File Offset: 0x000581D0
	public void SwitchEnvironment()
	{
		RenderQualitySettings.EBG_ENV ebg_ENV = RenderQualitySettings.Instance.CurrentEnvironment();
		if (ebg_ENV == RenderQualitySettings.EBG_ENV.RUNWAY)
		{
			Shader.EnableKeyword("INV_SNOW_REF_ALPHA");
			Shader.DisableKeyword("SNOW_REF_ALPHA");
		}
		else
		{
			Shader.EnableKeyword("SNOW_REF_ALPHA");
			Shader.DisableKeyword("INV_SNOW_REF_ALPHA");
		}
		if (this.snowParticleSystem != null)
		{
			this.snowParticleSystem.enableEmission = this.IsSnowing();
			this.lastPosition = Vector3.zero;
			if (this.IsSnowing())
			{
				this.snowParticleSystem.Simulate(5f);
				this.snowParticleSystem.Play();
			}
		}
		Camera main = Camera.main;
		if (main != null)
		{
			if (this.IsHolidayLights())
			{
				if (main.cullingMask != 0)
				{
					main.cullingMask |= this.holidayLayer;
				}
			}
			else if (ebg_ENV == RenderQualitySettings.EBG_ENV.GARAGE)
			{
				main.cullingMask &= ~this.holidayLayer;
			}
		}
	}

	// Token: 0x04000E03 RID: 3587
	private static SnowManager _this;

	// Token: 0x04000E04 RID: 3588
	private bool _doHoliday;

	// Token: 0x04000E05 RID: 3589
	private GameObject player;

	// Token: 0x04000E06 RID: 3590
	private ParticleSystem snowParticleSystem;

	// Token: 0x04000E07 RID: 3591
	private HolidayLightAnimator holidayLightAnimator;

	// Token: 0x04000E08 RID: 3592
	private int holidayLayer;

	// Token: 0x04000E09 RID: 3593
	private Vector3 lastPosition = Vector3.zero;
}
