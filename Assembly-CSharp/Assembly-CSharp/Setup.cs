using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using EB;
using EB.Net;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200023F RID: 575
public class Setup : MonoBehaviour
{
	// Token: 0x1700029C RID: 668
	// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0000B37B File Offset: 0x0000957B
	// (set) Token: 0x06000E2A RID: 3626 RVA: 0x0000B382 File Offset: 0x00009582
	public static Setup Instance { get; set; }

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0000B38A File Offset: 0x0000958A
	public global::InventoryListener InventoryListener
	{
		get
		{
			return this._inventoryListener;
		}
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0000B392 File Offset: 0x00009592
	public bool RestartRace
	{
		get
		{
			return this._restartRace;
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06000E2D RID: 3629 RVA: 0x0000B39A File Offset: 0x0000959A
	// (set) Token: 0x06000E2E RID: 3630 RVA: 0x0000B3A2 File Offset: 0x000095A2
	public IntroVideoUI.INTRO_VIDEO_STATUS IntroVideoStatus
	{
		get
		{
			return this._introVideoStatus;
		}
		set
		{
			this._introVideoStatus = value;
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0000B3AB File Offset: 0x000095AB
	// (set) Token: 0x06000E30 RID: 3632 RVA: 0x0000B3B3 File Offset: 0x000095B3
	public bool FirstLoadingScreenDisplayed
	{
		get
		{
			return this._firstLoadingScreenDisplayed;
		}
		set
		{
			this._firstLoadingScreenDisplayed = value;
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0000B3BC File Offset: 0x000095BC
	// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0000B3C4 File Offset: 0x000095C4
	public bool LoadMainSceneOnLogin { get; set; }

	// Token: 0x06000E33 RID: 3635 RVA: 0x0005C91C File Offset: 0x0005AB1C
	private void Awake()
	{
		Setup.Instance = this;
		base.gameObject.AddComponent<EBGamepad>();
		global::UnityEngine.Debug.Log("**********************************");
		global::UnityEngine.Debug.Log("Model " + SystemInfo.deviceModel);
		global::UnityEngine.Debug.Log("CPU " + SystemInfo.processorType);
		global::UnityEngine.Debug.Log("GPU " + SystemInfo.graphicsDeviceName);
		global::UnityEngine.Debug.Log("**********************************");
		this.didShowCrash = false;
		string text = global::EB.Version.GetCountryCode().ToLower();
		Options.defaultUnit = ((!text.Equals("us") && !text.Equals("uk")) ? 0 : 1);
		this._nextScreenStack = new List<string>();
		this._nextScreenStack.Add("HomeUI");
		this._nextScreenStack.Add("GarageUI");
		this._loading = false;
		this.LoadMainSceneOnLogin = true;
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x0005C9FC File Offset: 0x0005ABFC
	private void LoadTracking()
	{
		GameObject gameObject = Assets.Load<GameObject>("Tracking_android");
		if (gameObject)
		{
			global::UnityEngine.Object.DontDestroyOnLoad(global::UnityEngine.Object.Instantiate(gameObject));
		}
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x0005CA28 File Offset: 0x0005AC28
	public void OnLoggedIn()
	{
		Profile.Instance.Language = Setup.Locale;
		if (this._inventoryListener != null)
		{
			this._inventoryListener.CheckInventory();
		}
		if (this.fastGachaManager != null && !this.fastGachaManager.IsReady())
		{
			this.fastGachaManager.Initialize();
		}
		if (this.beginnerSaleManager != null)
		{
			this.beginnerSaleManager.Initialize();
		}
		RaceWarsManager.Instance.Initialize();
		if (this.LoadMainSceneOnLogin)
		{
			this.LoadMainScene();
		}
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x0005CAB4 File Offset: 0x0005ACB4
	public void LoadTuningData()
	{
		Tuning.Instance.LoadTuningData();
		CarDB.LoadTuningData();
		RaceDB.LoadTuningData();
		Profile.Instance.UpdateTuningData();
		CarManager.Instance.UpdateTuningData();
		OtherLevelsPlugin.Instance.InitSettings(Tuning.Instance.OtherLevelsChannel, Tuning.Instance.OtherLevelsAuth);
		if (Tuning.Instance.OtherLevelsEnabled)
		{
			OtherLevelsPlugin.enabledInTuning = true;
		}
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0005CB1C File Offset: 0x0005AD1C
	public static void LoadCertificates()
	{
		foreach (TextAsset textAsset in Assets.LoadAll("Crypto/Certs", typeof(TextAsset)))
		{
			string[] array2 = textAsset.text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
			List<byte> list = new List<byte>();
			foreach (string text in array2)
			{
				if (!text.StartsWith("-----"))
				{
					foreach (byte b in Encoding.FromBase64String(text.Trim()))
					{
						list.Add(b);
					}
				}
			}
			TcpClientBouncy.AddCertificate(list.ToArray());
			Assets.Unload(textAsset);
		}
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0005CBEC File Offset: 0x0005ADEC
	private void SetupSparx()
	{
		Setup.LoadCertificates();
		Config config = new Config();
		config.ApiEndpoint = Setup.ApiEndPoint;
		config.ApiKey = new Key("/N(6%;$@J#9+p}w/sopYzV*cD+3R_jk0f/]^0`KKw`^q;Dwe-EvUOOIV%?A3xuQm");
		config.Locale = ((Setup.Locale != Language.Unknown) ? Setup.Locale : global::EB.Version.GetDefaultLanguageFromLanguageCode());
		config.LoadLocalizer = false;
		this.loginListener = base.gameObject.AddComponent<global::LoginListener>();
		this.beginnerSaleManager = base.gameObject.AddComponent<BeginnerSaleManager>();
		config.LoginConfig.Listener = this.loginListener;
		config.WalletConfig.Listener = base.gameObject.AddComponent<global::WalletListener>();
		config.LoginConfig.LoginManagerType = typeof(LoginManagerKabam);
		config.LoginConfig.RequireName = false;
		config.GameManagerConfig.Enabled = false;
		this._inventoryListener = base.gameObject.AddComponent<global::InventoryListener>();
		config.InventoryConfig.Listener = this._inventoryListener;
		config.GameCenterConfig.LeaderboardPrefix = "FF_LEADERBOARD_";
		config.GameCenterConfig.AchievementPrefix = "ACH_";
		config.FacebookConfig.Scope = new string[] { "email, publish_stream" };
		config.GameComponents.Add(typeof(CarManager));
		config.WalletConfig.IAPPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtNxlanMbtucmtn1tkDPDbiZjMv8T0hzaoKMQ31mUFUi4FVKybl3ha6n/kycyi7dUQkZPaRzZ9PT65YB9PiscLU28pqCtY0HO95EUXWlNEkZNWH54L/38k3G8kr/C7A7VaALhzEgUn3YsjhEXBB3z2gtOauQKXs6+A7n52r1+xegkIFpfkvTN4lk4Yk1ISask9pycnTf8T62EjTyUUuYvr6pcQWH+sjJzfXCAAgOd/mOsavvm3pOVmxmaXWvQ11kG8G6YVnRZLv1KPtbmGBVEjZCB4Nm4B7atdfwfI0eljprxCiwL1bhTon5qgCVmwtnOM7Y56Xb9ogahHQxEYocRowIDAQAB";
		config.WalletConfig.ReceiptPersistance = Profile.Instance;
		config.AppiraterConfig.AppId = "619375712";
		config.AppiraterConfig.UsesUntilPrompt = 10;
		config.AppiraterConfig.DaysUntilPrompt = 3.0;
		config.AppiraterConfig.SignificantEventsUntilPrompt = -1;
		config.AppiraterConfig.TimeBeforeReminding = 3.0;
		config.AppiraterConfig.Listener = new global::AppiraterListener();
		config.AppiraterConfig.CanPromptOnUse = true;
		config.AppiraterConfig.CanPromptOnLaunched = false;
		config.AppiraterConfig.CanPromptOnEvent = false;
		config.AppiraterConfig.Title = "ID_UI_APPIRATER_TITLE";
		config.AppiraterConfig.Message = "ID_UI_APPIRATER_MESSAGE";
		config.AppiraterConfig.RateButton = "ID_UI_APPIRATER_RATE";
		config.AppiraterConfig.CancelButton = "ID_UI_APPIRATER_CANCEL";
		config.AppiraterConfig.RemindButton = "ID_UI_APPIRATER_REMIND";
		config.GameComponents.Add(typeof(TournamentManager));
		config.GameComponents.Add(typeof(MessengerManager));
		config.GachaConfig.Groups = FastGachaManager.Groups;
		Hub.Create(config);
		this.fastGachaManager = base.gameObject.AddComponent<FastGachaManager>();
		if (Setup.NoStats)
		{
			global::UnityEngine.Debug.Log("excluding stats");
			Hub.Instance.ApiEndPoint.AddData("nostats", "1");
		}
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x0000B3CD File Offset: 0x000095CD
	private IEnumerator Start()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		base.gameObject.AddComponent<OtherLevelsPlugin>();
		base.gameObject.AddComponent<Profile>();
		this.SetupSparx();
		Language lang = global::EB.Version.GetDefaultLanguageFromLanguageCode();
		bool required = false;
		required = global::EB.Version.GetChangeList() > 0;
		Localizer.Clear();
		Localizer.LoadAllFromResouces(lang, true);
		yield return new WaitForFixedUpdate();
		int prev = Screen.sleepTimeout;
		Screen.sleepTimeout = -1;
		GameObject loading = ScreenManager.Instance.OpenPopup("DownloadingUI", false);
		global::EB.Action<string> <>9__1;
		for (;;)
		{
			Setup.<>c__DisplayClass26_1 CS$<>8__locals2 = new Setup.<>c__DisplayClass26_1();
			ObbManager contentManager = new ObbManager();
			ObbManager obbManager = contentManager;
			global::EB.Action<string> action;
			if ((action = <>9__1) == null)
			{
				action = (<>9__1 = delegate(string s)
				{
					UIUtils.SetLabelContents(loading, "Label", s);
				});
			}
			obbManager.ProgessCallback = action;
			yield return contentManager.Check();
			if (contentManager.IsMounted || !required)
			{
				break;
			}
			string text = "ID_SPARX_CONTENT_FAILED";
			if (!string.IsNullOrEmpty(contentManager.Error))
			{
				text = contentManager.Error;
			}
			CS$<>8__locals2.retry = false;
			ScreenManager.Instance.ShowConfirmation("ID_UI_ERROR_TITLE", text, true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				CS$<>8__locals2.retry = true;
			});
			while (!CS$<>8__locals2.retry)
			{
				yield return 1;
			}
			CS$<>8__locals2 = null;
			contentManager = null;
		}
		UIUtils.SetLabelContents(loading, "Label", "ID_UI_LOADING");
		yield return Assets.LoadPacks(true);
		this.LoadTracking();
		Utils.Initialize(new Assembly[]
		{
			typeof(global::EB.Sequence.Component).Assembly,
			typeof(Sequence).Assembly
		});
		object obj = "Scenes {0}";
		object[] array = new object[2];
		array[0] = this._levels;
		global::EB.Debug.Log(obj, array);
		this._isReady = true;
		CarDB.Initialize();
		EngineUpgradeDB.Initialize();
		TrackDB.Initialize();
		RaceDB.Initialize(this._raceDB);
		yield return Assets.LoadAsync("Tuning", typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			global::UnityEngine.Object.DontDestroyOnLoad(global::UnityEngine.Object.Instantiate(asset));
		});
		base.gameObject.AddComponent<StatManager>();
		base.gameObject.AddComponent<UnlocksManager>();
		base.gameObject.AddComponent<CarStatsDisplayHelper>();
		base.gameObject.AddComponent<SequenceVariableManager>();
		base.gameObject.AddComponent<PhotoManager>();
		base.gameObject.AddComponent<TexturePoolManager>();
		base.gameObject.AddComponent<MoviePlayer>().enabled = false;
		base.gameObject.AddComponent<TutorialManager>();
		base.gameObject.AddComponent<RaceManager>();
		base.gameObject.AddComponent<DailyRaceManager>();
		base.gameObject.AddComponent<AchievementManager>();
		base.gameObject.AddComponent<LocalNotificationManager>();
		base.gameObject.AddComponent<UserGuideManager>();
		base.gameObject.AddComponent<OnlineRaceManager>();
		base.gameObject.AddComponent<GameCenterChallengeManager>();
		base.gameObject.AddComponent<TournamentCarUseTracker>();
		base.gameObject.AddComponent<PremiumAccountManager>();
		base.gameObject.AddComponent<RaceWarsManager>();
		base.gameObject.AddComponent<TournamentCarUseTracker>();
		new GameObject("WebViewCallbacks", new Type[] { typeof(WebViewCallbacks) });
		RenderQualitySettings rqs = RenderQualitySettings.Instance;
		while (!rqs.IsInitialized())
		{
			yield return null;
		}
		TextureCompositeManager.Create();
		SnowManager.Instance.Init();
		List<string> startingCars = CarDB.GetStartingCars();
		TextAsset textAsset = Assets.Load<TextAsset>("DefaultUnlocks");
		if (textAsset != null)
		{
			object obj2 = JSON.Parse(textAsset.text);
			foreach (object obj3 in Dot.Array("default_unlocks", obj2, null))
			{
				startingCars.Add(obj3.ToString());
			}
		}
		foreach (string text2 in startingCars)
		{
			UnlocksManager.Instance.UnlockDefault(text2);
		}
		if (Setup.ForceSelectLanguage)
		{
			lang = ((Setup.Locale == Language.Unknown) ? global::EB.Version.GetDefaultLanguageFromLanguageCode() : Setup.Locale);
			Localizer.Clear();
		}
		Setup.Locale = lang;
		Localizer.LoadAllFromResouces(lang, true);
		NameDB.Initialize();
		LoadingTipDB.Initialize();
		ScreenManager.Instance.ClosePopup("DownloadingUI");
		this.Login(false);
		if (EBGamepad.TheGamepadType() == EBGamepad.GAMEPAD_TYPE.NONE)
		{
			Screen.sleepTimeout = prev;
		}
		yield break;
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0000B3DC File Offset: 0x000095DC
	private void OnFacebookAuthorize(string err)
	{
		if (!string.IsNullOrEmpty(err))
		{
			global::UnityEngine.Debug.LogWarning("OnFacebookAuthorize: " + err);
			return;
		}
		Hub.Instance.FacebookManager.State = SubSystemState.Connecting;
		Hub.Instance.FacebookManager.Connect();
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0000B416 File Offset: 0x00009616
	public void LoadMainScene()
	{
		if (!this._loading)
		{
			base.StartCoroutine("LoadAsync");
		}
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0000B42C File Offset: 0x0000962C
	private IEnumerator LoadAsync()
	{
		this._loading = true;
		global::UnityEngine.Time.timeScale = 1f;
		if (this.introDone)
		{
			ScreenManager.Instance.DisplayLoadingScreen(true, "LoadingMainScene");
		}
		this.DestroyAllSequences();
		ScreenManager.Instance.CloseAllScreens();
		yield return new WaitForEndOfFrame();
		Assets.FlushAllAndUnload();
		yield return new WaitForEndOfFrame();
		yield return Assets.ForceLoadLevel(this.bootToThisScene);
		yield return new WaitForEndOfFrame();
		this.InstantiateMasterSequence();
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoadingMainScene");
		this._loading = false;
		yield break;
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0005CE98 File Offset: 0x0005B098
	public void DestroyAllSequences()
	{
		GameObject gameObject = GameObject.Find("Sequences");
		if (gameObject != null)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0005CEC0 File Offset: 0x0005B0C0
	private void InstantiateMasterSequence()
	{
		GameObject gameObject = new GameObject("Sequences");
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		((GameObject)global::UnityEngine.Object.Instantiate(Assets.Load("Prefab_Sequences/sequence_master"))).transform.parent = gameObject.transform;
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x0005CF04 File Offset: 0x0005B104
	public void ReturnToFrontendScreen()
	{
		ScreenManager instance = ScreenManager.Instance;
		instance.CloseAllScreens();
		foreach (string text in this._nextScreenStack)
		{
			global::UnityEngine.Debug.Log("Opening Screen " + text);
			instance.OpenScreen(text, false);
		}
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x0000B43B File Offset: 0x0000963B
	public void Login(bool silent)
	{
		this.loginListener.Login(silent);
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x0000B449 File Offset: 0x00009649
	public void Logout()
	{
		this.loginListener.Logout();
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0000B456 File Offset: 0x00009656
	public void Restart()
	{
		this._restartRace = true;
		this.LoadMainScene();
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x0000B465 File Offset: 0x00009665
	public void Restarted()
	{
		this._restartRace = false;
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x0005CF78 File Offset: 0x0005B178
	private void Update()
	{
		Memory.Update(20);
		if (BugReport.DidCrash && !this.didShowCrash)
		{
			this.didShowCrash = true;
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				Application.Quit();
			});
		}
		if (Device.MobilePlatform == "amazonapp")
		{
			if (SystemInfo.deviceModel == "Amazon KFAPWA" || SystemInfo.deviceModel == "Amazon KFAPWI" || SystemInfo.deviceModel == "Amazon KFTHWA" || SystemInfo.deviceModel == "Amazon KFTHWI" || SystemInfo.deviceModel == "Amazon KFSOWI")
			{
				if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
				{
					Screen.orientation = ScreenOrientation.LandscapeRight;
					return;
				}
				if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
				{
					Screen.orientation = ScreenOrientation.LandscapeLeft;
					return;
				}
			}
			else
			{
				if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
				{
					Screen.orientation = ScreenOrientation.LandscapeLeft;
					return;
				}
				if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
				{
					Screen.orientation = ScreenOrientation.LandscapeRight;
				}
			}
		}
	}

	// Token: 0x04000E5B RID: 3675
	private const string MASTER_SEQUENCE = "sequence_master";

	// Token: 0x04000E5C RID: 3676
	public string[] _levels = new string[0];

	// Token: 0x04000E5D RID: 3677
	public bool _isReady;

	// Token: 0x04000E5E RID: 3678
	public List<string> _nextScreenStack;

	// Token: 0x04000E5F RID: 3679
	public string _raceDB;

	// Token: 0x04000E60 RID: 3680
	public static string ApiEndPoint = "http://192.168.1.11";

	// Token: 0x04000E61 RID: 3681
	public static Language Locale;

	// Token: 0x04000E62 RID: 3682
	public static bool ForceSelectLanguage;

	// Token: 0x04000E63 RID: 3683
	public string bootToThisScene = "garage_clean";

	// Token: 0x04000E64 RID: 3684
	public global::LoginListener loginListener;

	// Token: 0x04000E65 RID: 3685
	public FastGachaManager fastGachaManager;

	// Token: 0x04000E66 RID: 3686
	public BeginnerSaleManager beginnerSaleManager;

	// Token: 0x04000E67 RID: 3687
	public bool introDone;

	// Token: 0x04000E68 RID: 3688
	public static bool NoStats;

	// Token: 0x04000E69 RID: 3689
	private bool _firstLoadingScreenDisplayed;

	// Token: 0x04000E6A RID: 3690
	private IntroVideoUI.INTRO_VIDEO_STATUS _introVideoStatus;

	// Token: 0x04000E6B RID: 3691
	private bool _restartRace;

	// Token: 0x04000E6C RID: 3692
	private bool didShowCrash;

	// Token: 0x04000E6D RID: 3693
	private bool _loading;

	// Token: 0x04000E6E RID: 3694
	private global::InventoryListener _inventoryListener;
}
