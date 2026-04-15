using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020001C1 RID: 449
	public abstract class LoginManager : SubSystem
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x0000C117 File Offset: 0x0000A317
		public User LocalUser
		{
			get
			{
				return this._onlineUser ?? this._offlineUser;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0000C12C File Offset: 0x0000A32C
		public Id LocalUserId
		{
			get
			{
				if (this.LocalUser != null)
				{
					return this.LocalUser.Id;
				}
				return Id.Null;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0000C14A File Offset: 0x0000A34A
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x0000C152 File Offset: 0x0000A352
		public LoginState LoginState { get; private set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0000C15B File Offset: 0x0000A35B
		public Hashtable LoginData
		{
			get
			{
				return this._loginData;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x0000C163 File Offset: 0x0000A363
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x0000C16B File Offset: 0x0000A36B
		public bool IsSilentLoginFlow { get; protected set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x0000C174 File Offset: 0x0000A374
		public bool IsGuestAccount
		{
			get
			{
				return this._onlineUser == null || !this._onlineUser.HasEmail;
			}
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0003985C File Offset: 0x00037A5C
		public override void Initialize(Config config)
		{
			this._config = config.LoginConfig;
			this.LoginState = LoginState.Disconnected;
			if (this._config.Listener == null)
			{
				throw new ApplicationException("Missing Login Listener");
			}
			this._offlineUser = base.Hub.UserManager.GetUser(new Hashtable { 
			{
				"uid",
				Id.Offline
			} });
			this._loginData = new Hashtable();
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x000398D0 File Offset: 0x00037AD0
		public override IEnumerator LoadOfflineData()
		{
			this._offlineUser = base.Hub.UserManager.GetUser(new Hashtable { 
			{
				"uid",
				Id.Offline
			} });
			this._offlineUser.Load("user");
			yield break;
		}

		// Token: 0x06000B47 RID: 2887
		public abstract void Login(bool silent);

		// Token: 0x06000B48 RID: 2888
		public abstract void LoginEmail(string email, string password);

		// Token: 0x06000B49 RID: 2889
		public abstract void LoginGuest();

		// Token: 0x06000B4A RID: 2890
		public abstract void LoginFacebook();

		// Token: 0x06000B4B RID: 2891
		public abstract void Logout();

		// Token: 0x06000B4C RID: 2892
		public abstract void ForgotPassword(string email);

		// Token: 0x06000B4D RID: 2893
		public abstract void MergeAccount(string email, string password, Hashtable data);

		// Token: 0x06000B4E RID: 2894
		public abstract void CreateAccount(string email, string password, string password2, Hashtable data);

		// Token: 0x06000B4F RID: 2895
		public abstract void SelectName(string name);

		// Token: 0x06000B50 RID: 2896 RVA: 0x000398EC File Offset: 0x00037AEC
		public virtual void ChangeName()
		{
			this._loginData = null;
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.NameSelect;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0000C191 File Offset: 0x0000A391
		public virtual void Upgrade()
		{
			this.IsSilentLoginFlow = false;
			this._config.Listener.ShowLoginScreen(LoginScreenFlags.None, null, string.Empty);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0000C1B1 File Offset: 0x0000A3B1
		protected Action<string, Hashtable> GetLoginHandler()
		{
			if (this.IsSilentLoginFlow)
			{
				return new Action<string, Hashtable>(this.OnSilentLoginResult);
			}
			return new Action<string, Hashtable>(this.OnLoginResult);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0000C1D7 File Offset: 0x0000A3D7
		protected void ClearLoginData()
		{
			this._loginData = new Hashtable();
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0003991C File Offset: 0x00037B1C
		protected void SetState(LoginState state)
		{
			LoginState loginState = this.LoginState;
			this.LoginState = state;
			if (loginState != state || state == LoginState.LoggedIn)
			{
				base.Hub.SendMessage("OnLoginStateChanged", state);
			}
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0003995C File Offset: 0x00037B5C
		protected void ShowLoginScreen()
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.AllowSkip;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0003998C File Offset: 0x00037B8C
		protected void ShowNameSelect()
		{
			this.SetState(LoginState.NameSelect);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.NameSelect;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000399BC File Offset: 0x00037BBC
		protected void ShowAccountMerge(Hashtable data)
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.AccountMerge;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, data, string.Empty);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000399EC File Offset: 0x00037BEC
		protected void ShowCreateAccount(Hashtable data)
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.CreateAccount;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, data, string.Empty);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00039A1C File Offset: 0x00037C1C
		protected void OnSilentLoginResult(string error, Hashtable data)
		{
			this._config.Listener.EnableInput(true);
			Hashtable hashtable = Dot.Object("user", data, null);
			if (!string.IsNullOrEmpty(error) || hashtable == null)
			{
				this._config.Listener.OnLoginFailed(string.Empty, true, false);
			}
			else
			{
				this.OnLoginResult(null, data);
			}
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00039A7C File Offset: 0x00037C7C
		protected void OnLoginResult(string error, Hashtable data)
		{
			this._config.Listener.EnableInput(true);
			if (string.IsNullOrEmpty(error))
			{
				Hashtable hashtable = Dot.Object("user", data, null);
				this._onlineUser = base.Hub.UserManager.GetUser(hashtable);
				this._loginData = Dot.Object("data", data, this._loginData);
				string text = string.Empty;
				text = Dot.String("naid", data, text);
				OtherLevelsPlugin.Instance.naid = text;
				this._offlineUser.Update(hashtable);
				this._offlineUser.Save("user");
				BugReport.AddData("uid", this._onlineUser.Id.ToString());
				if (this._config.RequireName && (!this.LocalUser.HasName || !ProfanityFilter.IsOk(this.LocalUser.Name)) && !this.IsSilentLoginFlow)
				{
					this.SetState(LoginState.NameSelect);
					this.ShowNameSelect();
				}
				else
				{
					SecurePrefs.SetInt("guestlogin", (!this.LocalUser.IsGuest) ? 0 : 1);
					SecurePrefs.SetInt("facebooklogin", (!this.LocalUser.HasFacebookId || !base.Hub.FacebookManager.HasAccessToken) ? 0 : 1);
					this.SetState(LoginState.LoggedIn);
				}
				return;
			}
			if (Dot.Bool("merge", data, false))
			{
				this.ShowAccountMerge(data);
				return;
			}
			if (Dot.Bool("create", data, false))
			{
				this.ShowCreateAccount(data);
				return;
			}
			if (Dot.Bool("invalid_credentials", data, false))
			{
				LoginScreenFlags loginScreenFlags = LoginScreenFlags.InvalidCredential;
				this._config.Listener.ShowLoginScreen(loginScreenFlags, data, error);
				return;
			}
			string text2 = Dot.String("url", data, null);
			if (!string.IsNullOrEmpty(text2))
			{
				if (this.IsSilentLoginFlow)
				{
					this._config.Listener.OnLoginFailed(error, this.IsSilentLoginFlow, Dot.Bool("fatal", data, false));
				}
				else
				{
					this._config.Listener.OnNewVersionRequired(text2);
				}
				return;
			}
			bool flag = Dot.Bool("fatal", data, false);
			if (flag || this._onlineUser == null)
			{
				SecurePrefs.DeleteKey(new string[] { "credentials" });
				SecurePrefs.DeleteKey(new string[] { "guestlogin" });
				SecurePrefs.DeleteKey(new string[] { "facebooklogin" });
			}
			if (this._onlineUser != null && flag)
			{
				base.FatalError(error);
			}
			else
			{
				this._config.Listener.OnLoginFailed(error, this.IsSilentLoginFlow, flag);
			}
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00039D2C File Offset: 0x00037F2C
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginManager.<>f__switch$map4 == null)
				{
					LoginManager.<>f__switch$map4 = new Dictionary<string, int>(1) { { "logout", 0 } };
				}
				int num;
				if (LoginManager.<>f__switch$map4.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Debug.LogError("Got forced logout from the server {0}", new object[] { payload });
						string text2 = "ID_SPARX_ERROR_UNKNOWN";
						if (payload != null)
						{
							string text3 = payload.ToString();
							if (Localizer.HasString(text3))
							{
								text2 = text3;
							}
						}
						base.FatalError(Localizer.GetString(text2));
					}
				}
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0000C1ED File Offset: 0x0000A3ED
		public override void Disconnect(bool isLogout)
		{
			this._onlineUser = null;
			this.LoginState = LoginState.Disconnected;
		}

		// Token: 0x040007A7 RID: 1959
		public const string kCachedUserKey = "user";

		// Token: 0x040007A8 RID: 1960
		public const string kIsGuestLogin = "guestlogin";

		// Token: 0x040007A9 RID: 1961
		public const string kUserCredentials = "credentials";

		// Token: 0x040007AA RID: 1962
		public const string kIsFacebookLogin = "facebooklogin";

		// Token: 0x040007AB RID: 1963
		protected LoginConfig _config;

		// Token: 0x040007AC RID: 1964
		protected User _offlineUser;

		// Token: 0x040007AD RID: 1965
		protected User _onlineUser;

		// Token: 0x040007AE RID: 1966
		protected Hashtable _loginData;
	}
}
