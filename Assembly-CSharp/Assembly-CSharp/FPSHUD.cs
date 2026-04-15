using System;
using EB;
using UnityEngine;

// Token: 0x0200008D RID: 141
public class FPSHUD : MonoBehaviour
{
	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x0600042B RID: 1067 RVA: 0x00004D05 File Offset: 0x00002F05
	// (set) Token: 0x0600042C RID: 1068 RVA: 0x00004D0C File Offset: 0x00002F0C
	public static FPSHUD Instance { get; private set; }

	// Token: 0x0600042D RID: 1069 RVA: 0x00004D14 File Offset: 0x00002F14
	private void Awake()
	{
		FPSHUD.Instance = this;
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x00004D1C File Offset: 0x00002F1C
	private void Start()
	{
		this._lastInterval = global::UnityEngine.Time.realtimeSinceStartup;
		this._frames = 0;
		base.useGUILayout = false;
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x000275C0 File Offset: 0x000257C0
	private void Init()
	{
		if (DebugSettings.FpsOn)
		{
			this._lastInterval = global::UnityEngine.Time.realtimeSinceStartup;
			this._frames = 0;
			GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
			if (@object != null)
			{
				string text = "Misc/fpsHUD";
				this.screen = Util.GetObjectExactMatch(@object, text);
				if (this.screen == null)
				{
					GameObject gameObject = Resources.Load(text) as GameObject;
					this.screen = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
					this.screen.transform.parent = @object.transform;
					this.screen.transform.localScale = Vector3.one;
					this.screen.transform.localPosition = Vector3.zero;
					this.screen.name = gameObject.name;
					global::UnityEngine.Object.DontDestroyOnLoad(this.screen);
				}
			}
		}
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x000276A8 File Offset: 0x000258A8
	private void Update()
	{
		this._frames++;
		float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
		if (realtimeSinceStartup > this._lastInterval + this._updateInterval)
		{
			this._fps = (float)this._frames / (realtimeSinceStartup - this._lastInterval);
			this._frames = 0;
			this._lastInterval = realtimeSinceStartup;
			if (this._captureAvgRaceFps)
			{
				this._avgRaceFps = (this._avgRaceFps * (float)this._totalCapturedRaceFps + this._fps) / (float)(++this._totalCapturedRaceFps);
			}
		}
		if (DebugSettings.FpsOn)
		{
			if (this.screen != null)
			{
				UIUtils.SetLabelContents(this.screen, this._fps.ToString("f2"));
			}
			else
			{
				this.Init();
			}
		}
		else if (this.screen != null)
		{
			global::UnityEngine.Object.Destroy(this.screen);
			this.screen = null;
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x06000431 RID: 1073 RVA: 0x00004D37 File Offset: 0x00002F37
	public float FPS
	{
		get
		{
			return this._fps;
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x06000432 RID: 1074 RVA: 0x00004D3F File Offset: 0x00002F3F
	public float AverageRaceFPS
	{
		get
		{
			return this._avgRaceFps;
		}
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x00004D47 File Offset: 0x00002F47
	public void ToggleCaptureAverageRaceFps(bool capture)
	{
		if (!this._captureAvgRaceFps && capture)
		{
			this._totalCapturedRaceFps = 0;
			this._avgRaceFps = 0f;
		}
		this._captureAvgRaceFps = capture;
	}

	// Token: 0x04000438 RID: 1080
	public float _updateInterval = 0.5f;

	// Token: 0x04000439 RID: 1081
	private float _lastInterval;

	// Token: 0x0400043A RID: 1082
	private int _frames;

	// Token: 0x0400043B RID: 1083
	private float _fps;

	// Token: 0x0400043C RID: 1084
	private float _avgRaceFps;

	// Token: 0x0400043D RID: 1085
	private bool _captureAvgRaceFps;

	// Token: 0x0400043E RID: 1086
	private int _totalCapturedRaceFps;

	// Token: 0x0400043F RID: 1087
	private GameObject screen;
}
