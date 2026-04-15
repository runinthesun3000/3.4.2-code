using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200016F RID: 367
	public class Hub : MonoBehaviour
	{
		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060008F2 RID: 2290 RVA: 0x0000AC75 File Offset: 0x00008E75
		// (remove) Token: 0x060008F3 RID: 2291 RVA: 0x0000AC8E File Offset: 0x00008E8E
		public event Action OnUpdate;

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0000ACA7 File Offset: 0x00008EA7
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0000ACAE File Offset: 0x00008EAE
		public static Hub Instance { get; private set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0000ACB6 File Offset: 0x00008EB6
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x0000ACBE File Offset: 0x00008EBE
		public Config Config { get; private set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0000ACC7 File Offset: 0x00008EC7
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0000ACCF File Offset: 0x00008ECF
		public HubState State { get; private set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0000ACD8 File Offset: 0x00008ED8
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0000ACE0 File Offset: 0x00008EE0
		public EndPoint ApiEndPoint { get; private set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0000ACE9 File Offset: 0x00008EE9
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0000ACF1 File Offset: 0x00008EF1
		public LoginManager LoginManager { get; private set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0000ACFA File Offset: 0x00008EFA
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0000AD02 File Offset: 0x00008F02
		public UserManager UserManager { get; private set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0000AD0B File Offset: 0x00008F0B
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x0000AD13 File Offset: 0x00008F13
		public GameManager GameManager { get; private set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0000AD1C File Offset: 0x00008F1C
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0000AD24 File Offset: 0x00008F24
		public DataManager DataManager { get; private set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0000AD2D File Offset: 0x00008F2D
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x0000AD35 File Offset: 0x00008F35
		public SaveLoadManager SaveLoadManager { get; private set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0000AD3E File Offset: 0x00008F3E
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0000AD46 File Offset: 0x00008F46
		public PushManager PushManager { get; private set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0000AD4F File Offset: 0x00008F4F
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0000AD57 File Offset: 0x00008F57
		public InventoryManager InventoryManager { get; private set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x0000AD60 File Offset: 0x00008F60
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x0000AD68 File Offset: 0x00008F68
		public WalletManager WalletManager { get; private set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0000AD71 File Offset: 0x00008F71
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x0000AD79 File Offset: 0x00008F79
		public GameCenterManager GameCenterManager { get; private set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0000AD82 File Offset: 0x00008F82
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0000AD8A File Offset: 0x00008F8A
		public TelemetryManager TelemetryManager { get; private set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0000AD93 File Offset: 0x00008F93
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0000AD9B File Offset: 0x00008F9B
		public LeaderboardManager LeaderboardManager { get; private set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0000ADA4 File Offset: 0x00008FA4
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0000ADAC File Offset: 0x00008FAC
		public TuningManager TuningManager { get; private set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0000ADB5 File Offset: 0x00008FB5
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0000ADBD File Offset: 0x00008FBD
		public FacebookManager FacebookManager { get; private set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0000ADC6 File Offset: 0x00008FC6
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0000ADCE File Offset: 0x00008FCE
		public AppiraterManager AppiraterManager { get; private set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0000ADD7 File Offset: 0x00008FD7
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x0000ADDF File Offset: 0x00008FDF
		public GachaManager GachaManager { get; private set; }

		// Token: 0x0600091A RID: 2330 RVA: 0x00033754 File Offset: 0x00031954
		public static Hub Create(Config config)
		{
			if (Hub.Instance != null)
			{
				throw new ApplicationException("Sparx is already initialized");
			}
			new GameObject("sparxhub", new Type[] { config.HubType });
			Hub.Instance.Initialize(config);
			return Hub.Instance;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x000337A8 File Offset: 0x000319A8
		private void Initialize(Config config)
		{
			this.Config = config;
			BugReport.Init(config.ApiEndpoint + "/bugs");
			if (config.LoadLocalizer)
			{
				Localizer.LoadStrings(this.Config.Locale, "sparx");
			}
			TextAsset textAsset = Assets.Load<TextAsset>("profanity");
			if (textAsset != null)
			{
				ProfanityFilter.Init(textAsset.text);
			}
			EndPointOptions endPointOptions = new EndPointOptions
			{
				Key = config.ApiKey.Value
			};
			if (config.ApiKeepAlive > 0)
			{
				endPointOptions.KeepAlive = true;
				endPointOptions.KeepAliveUrl = "/util/ping";
				endPointOptions.KeepAliveInterval = config.ApiKeepAlive;
			}
			this.ApiEndPoint = EndPointFactory.Create(config.ApiEndpoint, endPointOptions);
			Memory.OnBreach += delegate
			{
				this.FatalError("ID_SPARX_ERROR_UNKNOWN");
			};
			this.InitializeComponents();
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		public Coroutine LoadOffineData()
		{
			return base.StartCoroutine(this._LoadOffineData());
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00033888 File Offset: 0x00031A88
		private IEnumerator _LoadOffineData()
		{
			foreach (Manager manager in this._managers)
			{
				yield return base.StartCoroutine(manager.LoadOfflineData());
			}
			this.Config.LoginConfig.Listener.OnOfflineDataLoaded();
			yield break;
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x000338A4 File Offset: 0x00031AA4
		protected virtual void InitializeComponents()
		{
			this.TuningManager = this.AddManager<TuningManager>();
			this.TelemetryManager = this.AddManager<TelemetryManager>();
			this.UserManager = this.AddManager<UserManager>();
			this.LoginManager = this.AddManager<LoginManager>(this.Config.LoginConfig.LoginManagerType);
			this.DataManager = this.AddManager<DataManager>();
			this.SaveLoadManager = this.AddManager<SaveLoadManager>();
			this.WalletManager = this.AddManager<WalletManager>();
			this.LeaderboardManager = this.AddManager<LeaderboardManager>();
			this.FacebookManager = this.AddManager<FacebookManager>();
			this.AppiraterManager = this.AddManager<AppiraterManager>();
			this.GachaManager = this.AddManager<GachaManager>();
			if (this.Config.GameCenterConfig.Enabled)
			{
				this.GameCenterManager = this.AddManager<GameCenterManager>();
			}
			if (this.Config.GameManagerConfig.Enabled)
			{
				this.GameManager = this.AddManager<GameManager>();
			}
			if (this.Config.UsePush)
			{
				this.PushManager = this.AddManager<PushManager>();
			}
			if (this.Config.InventoryConfig.Enabled)
			{
				this.InventoryManager = this.AddManager<InventoryManager>();
			}
			foreach (Type type in this.Config.GameComponents)
			{
				this.AddManager<Manager>(type);
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0000ADF6 File Offset: 0x00008FF6
		protected T AddManager<T>() where T : Manager, new()
		{
			return this.AddManager<T>(typeof(T));
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00033A18 File Offset: 0x00031C18
		protected T AddManager<T>(Type type) where T : Manager
		{
			T t = (T)((object)Activator.CreateInstance(type));
			t.Initialize(this.Config);
			this.AddManager(t);
			return t;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00033A54 File Offset: 0x00031C54
		public Manager GetManager(string name)
		{
			string text = "EB.Sparx." + name;
			foreach (Manager manager in this._managers)
			{
				string name2 = manager.GetType().Name;
				if (name2 == name || name2 == text)
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00033AE4 File Offset: 0x00031CE4
		public Manager GetManager(Type type)
		{
			foreach (Manager manager in this._managers)
			{
				if (manager.GetType() == type || manager.GetType().IsSubclassOf(type))
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0000AE08 File Offset: 0x00009008
		public T GetManager<T>() where T : Manager
		{
			return (T)((object)this.GetManager(typeof(T)));
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00033B60 File Offset: 0x00031D60
		private void AddManager(Manager manager)
		{
			this._managers.Add(manager);
			if (manager is SubSystem)
			{
				this._subsystems.Add((SubSystem)manager);
			}
			if (manager is Updatable)
			{
				this._update.Add((Updatable)manager);
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00033BB4 File Offset: 0x00031DB4
		private void OnDestroy()
		{
			this.ApiEndPoint.Dispose();
			foreach (Manager manager in this._managers)
			{
				manager.Dispose();
			}
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00033C18 File Offset: 0x00031E18
		private void OnLoginStateChanged(LoginState state)
		{
			if (state == LoginState.LoggedIn)
			{
				this.SubSystemConnect();
			}
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00033C40 File Offset: 0x00031E40
		public void FatalError(string error)
		{
			Debug.LogError("Sparx Fatal Error: " + error, new object[0]);
			bool flag = this.State == HubState.Connected;
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				if (flag)
				{
					this.Config.LoginConfig.Listener.OnDisconnected(error);
				}
				else
				{
					bool isSilentLoginFlow = this.LoginManager.IsSilentLoginFlow;
					this.Config.LoginConfig.Listener.OnLoginFailed(error, isSilentLoginFlow, true);
				}
				this.Config.LoginConfig.Listener.EnableInput(true);
			}
			this.SubSystemDisconnect(false);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00033CEC File Offset: 0x00031EEC
		public void Disconnect(bool isLogout)
		{
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				this.Config.LoginConfig.Listener.OnDisconnected(string.Empty);
			}
			this.SubSystemDisconnect(isLogout);
			if (isLogout)
			{
				this.LoadOffineData();
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00033D44 File Offset: 0x00031F44
		private void SubSystemConnect()
		{
			Debug.Log("SparxHub: SubSystemConnect", new object[0]);
			this.Config.LoginConfig.Listener.EnableInput(false);
			this.State = HubState.Connecting;
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.State = SubSystemState.Connecting;
				subSystem.Connect();
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00033DD4 File Offset: 0x00031FD4
		private void SubSystemConnecting()
		{
			bool flag = true;
			foreach (SubSystem subSystem in this._subsystems)
			{
				switch (subSystem.State)
				{
				case SubSystemState.Disconnected:
				case SubSystemState.Connecting:
					flag = false;
					break;
				case SubSystemState.Error:
					this.FatalError(Localizer.GetString("ID_SPARX_ERROR_NOT_CONNECTED"));
					return;
				}
			}
			if (flag)
			{
				Debug.Log("SparxHub: SubSystemConnected", new object[0]);
				this.State = HubState.Connected;
				this.ApiEndPoint.StartKeepAlive();
				if (this.Config.LoginConfig.Listener != null)
				{
					this.Config.LoginConfig.Listener.OnLoggedIn();
				}
				foreach (Manager manager in this._managers)
				{
					manager.OnLoggedIn();
				}
				this.Config.LoginConfig.Listener.EnableInput(true);
			}
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00033F20 File Offset: 0x00032120
		private void SubSystemUpdate()
		{
			bool flag = this.State != HubState.Idle;
			foreach (Updatable updatable in this._update)
			{
				if (updatable.UpdateOffline || flag)
				{
					updatable.Update();
				}
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00033F98 File Offset: 0x00032198
		private void SubSystemDisconnect(bool isLogout)
		{
			Debug.Log("SparxHub: SubSystemDisconnect", new object[0]);
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.Disconnect(isLogout);
				subSystem.State = SubSystemState.Disconnected;
			}
			this.ApiEndPoint.StopKeepAlive();
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00034014 File Offset: 0x00032214
		private void Update()
		{
			this.SubSystemUpdate();
			HubState state = this.State;
			if (state == HubState.Connecting)
			{
				this.SubSystemConnecting();
			}
			if (this.OnUpdate != null)
			{
				this.OnUpdate();
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0000AE1F File Offset: 0x0000901F
		private void Awake()
		{
			Hub.Instance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0003405C File Offset: 0x0003225C
		private void OnApplicationPause(bool pause)
		{
			if (this.Config.BackgroundOnPause && pause)
			{
				foreach (Manager manager in this._managers)
				{
					manager.OnEnteredBackground();
				}
				this._wasLoggedIn = this.State == HubState.Connected;
				this._enteredBackground = Time.Now;
				this.ApiEndPoint.StopKeepAlive();
			}
			else if (this.Config.BackgroundOnPause && !pause)
			{
				foreach (Manager manager2 in this._managers)
				{
					manager2.OnEnteredForeground();
				}
				if (this._enteredBackground == 0)
				{
					return;
				}
				int num = Time.Since(this._enteredBackground);
				Debug.Log("since: " + num, new object[0]);
				Debug.Log("reachability: " + Application.internetReachability, new object[0]);
				Debug.Log("_wasLoggedIn:" + this._wasLoggedIn, new object[0]);
				if (this._wasLoggedIn)
				{
					Request request = this.ApiEndPoint.Post("/util/ping");
					this.ApiEndPoint.Service(request, delegate(Response r)
					{
						if (r.sucessful)
						{
							Debug.Log("ping is ok!", new object[0]);
							this.ApiEndPoint.StartKeepAlive();
						}
						else
						{
							Debug.Log("Relogin", new object[0]);
							this.Disconnect(false);
							this.LoginManager.Login(false);
						}
					});
				}
				this._enteredBackground = 0;
			}
		}

		// Token: 0x04000661 RID: 1633
		private List<Manager> _managers = new List<Manager>();

		// Token: 0x04000662 RID: 1634
		private List<SubSystem> _subsystems = new List<SubSystem>();

		// Token: 0x04000663 RID: 1635
		private List<Updatable> _update = new List<Updatable>();

		// Token: 0x04000664 RID: 1636
		private bool _wasLoggedIn;

		// Token: 0x04000665 RID: 1637
		private int _enteredBackground;
	}
}
