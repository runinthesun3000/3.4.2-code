using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001C9 RID: 457
public class PhotoManager : MonoBehaviour
{
	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000A82 RID: 2690 RVA: 0x000095BA File Offset: 0x000077BA
	// (set) Token: 0x06000A83 RID: 2691 RVA: 0x000095C1 File Offset: 0x000077C1
	public static PhotoManager Instance { get; private set; }

	// Token: 0x06000A84 RID: 2692 RVA: 0x000095C9 File Offset: 0x000077C9
	private void Awake()
	{
		PhotoManager.Instance = this;
		this._photos = new Dictionary<string, Texture2D>();
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x0004AF14 File Offset: 0x00049114
	private void Start()
	{
		string text = "watermark/fb_watermark_logo_" + Misc.GetLocaleSuffix();
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x000095DC File Offset: 0x000077DC
	private void OnTextureLoaded(Texture2D texture)
	{
		this._watermark = texture;
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x000095E5 File Offset: 0x000077E5
	public void StorePhoto(string key, Texture2D val)
	{
		this._photos[key] = val;
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x0004AF4C File Offset: 0x0004914C
	public Texture2D GetPhoto(string key)
	{
		Texture2D texture2D = null;
		this._photos.TryGetValue(key, out texture2D);
		return texture2D;
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x000095F4 File Offset: 0x000077F4
	public bool RemovePhoto(string key)
	{
		return this._photos.Remove(key);
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x00009602 File Offset: 0x00007802
	public void ClearPhotos()
	{
		this._photos.Clear();
	}

	// Token: 0x06000A8B RID: 2699 RVA: 0x0000960F File Offset: 0x0000780F
	private void SetFlagGirlVisibility(bool show)
	{
		if (this._flaggirl == null)
		{
			this._flaggirl = GameObject.Find("flaggirl");
		}
		if (this._flaggirl != null)
		{
			this._flaggirl.SetActive(show);
		}
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x0004AF6C File Offset: 0x0004916C
	public void TakePlayerRaceStartPhoto()
	{
		this.SetFlagGirlVisibility(false);
		GameObject aiCarGameObject = RaceManager.Instance.AiCarGameObject;
		if (aiCarGameObject != null)
		{
			aiCarGameObject.SetActive(false);
		}
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		Camera camera = null;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT || raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCam").camera;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST || raceType == RaceDB.RACE_TYPE.WAREHOUSE || raceType == RaceDB.RACE_TYPE.LAP || raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamHeist").camera;
		}
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject && gameObject.camera)
		{
			gameObject.camera.GetComponent<BlockCull>().EnableAllForAFrame();
		}
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, Tuning.Instance.ResultsWidth, Tuning.Instance.ResultsHeight);
			this.StorePhoto("player", texture2D);
		}
		this.SetFlagGirlVisibility(true);
		if (aiCarGameObject != null)
		{
			aiCarGameObject.SetActive(true);
		}
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x0004B090 File Offset: 0x00049290
	public void TakeAiRaceStartPhoto()
	{
		this.SetFlagGirlVisibility(false);
		RaceManager.Instance.PlayerCarGameObject.SetActive(false);
		Camera camera = GameObject.Find("AICarScreenShotCam").camera;
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, Tuning.Instance.ResultsWidth, Tuning.Instance.ResultsHeight);
			this.StorePhoto("ai", texture2D);
		}
		this.SetFlagGirlVisibility(true);
		RaceManager.Instance.PlayerCarGameObject.SetActive(true);
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x0004B110 File Offset: 0x00049310
	public void TakeSharingPhoto()
	{
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		Camera camera = null;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT || raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamShare").camera;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST || raceType == RaceDB.RACE_TYPE.WAREHOUSE || raceType == RaceDB.RACE_TYPE.LAP || raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamHeist").camera;
		}
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject && gameObject.camera)
		{
			gameObject.camera.GetComponent<BlockCull>().EnableAllForAFrame();
		}
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, 512, 384);
			base.StartCoroutine(this.GenerateCompositeImage(texture2D, delegate(Texture2D compositeTex)
			{
				this.StorePhoto("sharing", compositeTex);
			}));
		}
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x0004B1F8 File Offset: 0x000493F8
	public IEnumerator GenerateCompositeImage(Texture2D sourceImage, global::EB.Action<Texture2D> callback)
	{
		yield return Assets.UnloadUnusedAssets();
		Texture2D outTex = sourceImage;
		global::UnityEngine.Object prefab = Assets.Load("Bundles/global/Branding/ScreenShotContainer");
		if (prefab != null)
		{
			GameObject container = global::UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity) as GameObject;
			Camera cam = container.GetComponentInChildren<Camera>();
			if (cam != null)
			{
				string overlayName = "WatermarkOverlay";
				global::UnityEngine.Object overlayPrefab = Assets.Load("Bundles/global/Branding/" + overlayName);
				if (overlayPrefab != null)
				{
					GameObject overlay = global::UnityEngine.Object.Instantiate(overlayPrefab, Vector3.zero, Quaternion.identity) as GameObject;
					GameObject panel = Util.GetObjectExactMatch(container, "Panel");
					overlay.transform.parent = panel.transform;
					overlay.transform.localPosition = Vector3.back * 5f;
					overlay.transform.localRotation = Quaternion.identity;
					overlay.transform.localScale = Vector3.one;
					UITexture overlayTex = Util.GetObjectExactMatch(overlay, "Texture").GetComponent<UITexture>();
					overlayTex.mainTexture = this._watermark;
					overlayTex.MakePixelPerfect();
					GameObject textureObj = Util.GetObjectExactMatch(container, "Texture");
					UITexture carTex = textureObj.GetComponent<UITexture>();
					if (carTex != null)
					{
						carTex.mainTexture = sourceImage;
						carTex.MakePixelPerfect();
					}
					yield return new WaitForEndOfFrame();
					RenderTexture rt = RenderTexture.GetTemporary(sourceImage.width, sourceImage.height, 32, RenderTextureFormat.ARGB32);
					cam.targetTexture = rt;
					cam.Render();
					cam.targetTexture = null;
					outTex = global::EB.TextureUtils.FromRenderTexture(rt, false, true);
					outTex.wrapMode = TextureWrapMode.Clamp;
					RenderTexture.ReleaseTemporary(rt);
					if (callback != null)
					{
						callback(outTex);
					}
				}
			}
			global::UnityEngine.Object.Destroy(container);
		}
		yield break;
	}

	// Token: 0x04000AF9 RID: 2809
	public const string playerCar = "player";

	// Token: 0x04000AFA RID: 2810
	public const string aiCar = "ai";

	// Token: 0x04000AFB RID: 2811
	public const int MyCarsWidth = 300;

	// Token: 0x04000AFC RID: 2812
	public const int MyCarsHeight = 152;

	// Token: 0x04000AFD RID: 2813
	private Dictionary<string, Texture2D> _photos;

	// Token: 0x04000AFE RID: 2814
	private Texture2D _watermark;

	// Token: 0x04000AFF RID: 2815
	private GameObject _flaggirl;
}
