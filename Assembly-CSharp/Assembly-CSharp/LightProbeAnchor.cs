using System;
using EB;
using UnityEngine;

// Token: 0x02000093 RID: 147
public class LightProbeAnchor : MonoBehaviour
{
	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x06000443 RID: 1091 RVA: 0x00004DB6 File Offset: 0x00002FB6
	public static LightProbeAnchor Instance
	{
		get
		{
			return LightProbeAnchor._instance;
		}
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x00004DBD File Offset: 0x00002FBD
	private void Awake()
	{
		LightProbeAnchor._instance = this;
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00028290 File Offset: 0x00026490
	private void Update()
	{
		if (this._car == null)
		{
			this._car = GameObject.Find((!this.isAICar) ? "LOCATOR_PLAYER" : "LOCATOR_AI");
		}
		if (this._carController == null)
		{
			this._carController = this._car.GetComponentInChildren<CarController>();
		}
		if (this._car != null && this._carController != null)
		{
			float distanceTravelled = this._carController.DistanceTravelled;
			this.timer = distanceTravelled % this.distanceBetweenLights / this.distanceBetweenLights;
			this.timer = Mathf.Abs(this.timer - 0.5f) * 2f;
			base.transform.position = Vector3.Lerp(this.startPosition, this.endPosition, this.timer);
			this.UpdateLightProbes(this._car);
		}
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x00028384 File Offset: 0x00026584
	public void UpdateLightProbes(GameObject car)
	{
		Renderer[] componentsInChildren = car.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.lightProbeAnchor = base.transform;
		}
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x000283C0 File Offset: 0x000265C0
	public void AssignLightProbes(GameObject car, CarDB.ENVIRONMENT_TYPE env)
	{
		LightProbes lightProbes;
		switch (env)
		{
		case CarDB.ENVIRONMENT_TYPE.CITY:
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			if (raceDB.sceneName.Contains("tunnel"))
			{
				lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Tunnel");
				RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.TUNNEL, false);
			}
			else
			{
				lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_City");
				RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.CITY, false);
			}
			break;
		}
		case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Warehouse");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.WAREHOUSE, false);
			break;
		case CarDB.ENVIRONMENT_TYPE.AIRPORT:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Runway");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.RUNWAY, false);
			break;
		default:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Garage");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.GARAGE, false);
			break;
		}
		if (lightProbes != null)
		{
			LightmapSettings.lightProbes = lightProbes;
		}
		Renderer[] componentsInChildren = car.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.useLightProbes = true;
		}
	}

	// Token: 0x04000460 RID: 1120
	public Vector3 startPosition;

	// Token: 0x04000461 RID: 1121
	public Vector3 endPosition;

	// Token: 0x04000462 RID: 1122
	public float distanceBetweenLights = 50f;

	// Token: 0x04000463 RID: 1123
	public float timer = 1f;

	// Token: 0x04000464 RID: 1124
	public bool isAICar;

	// Token: 0x04000465 RID: 1125
	private Vector3 _carStart = Vector3.zero;

	// Token: 0x04000466 RID: 1126
	private GameObject _car;

	// Token: 0x04000467 RID: 1127
	private CarController _carController;

	// Token: 0x04000468 RID: 1128
	private static LightProbeAnchor _instance;
}
