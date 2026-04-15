using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000180 RID: 384
	public class LoginManagerKabam : LoginManager
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0000B005 File Offset: 0x00009205
		public string Country
		{
			get
			{
				return this._country;
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0000B00D File Offset: 0x0000920D
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._api = new KabamAPI(base.Hub.ApiEndPoint);
			if (Application.internetReachability != NetworkReachability.NotReachable)
			{
				this._api.Register(new Action<string, Hashtable>(this.OnSilentRegister));
			}
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0000B04D File Offset: 0x0000924D
		private void OnSilentRegister(string error, Hashtable data)
		{
			this._naid = Dot.String("naid", data, string.Empty);
			this._country = Dot.String("country", data, string.Empty);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00034B64 File Offset: 0x00032D64
		public void GetSupportUrl(Action<string, string> callback)
		{
			this._api.GetSupportUrl(delegate(string err, object res)
			{
				callback(err, Dot.String("url", res, null));
			});
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0000B07B File Offset: 0x0000927B
		public override void Login(bool silent)
		{
			Debug.Log("Login: " + silent, new object[0]);
			base.IsSilentLoginFlow = silent;
			Coroutines.Run(Protect.CalculateSha1(delegate(string sha1)
			{
				this._api._sha1 = sha1;
				this._api.Register(new Action<string, Hashtable>(this.OnRegister));
			}));
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0000B0B6 File Offset: 0x000092B6
		public override void LoginFacebook()
		{
			this._config.Listener.EnableInput(false);
			base.Hub.FacebookManager.Authorize(base.IsSilentLoginFlow, new Action<string>(this.OnFacebookAuthorize));
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0000B0EB File Offset: 0x000092EB
		public override void MergeAccount(string email, string password, Hashtable data)
		{
			this._config.Listener.EnableInput(false);
			this._api.Login(this._naid, email, password, data, base.GetLoginHandler());
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00034B98 File Offset: 0x00032D98
		public override void ForgotPassword(string email)
		{
			this._config.Listener.EnableInput(false);
			this._api.ForgotPassword(email, delegate(string err, object obj1)
			{
				this._config.Listener.EnableInput(true);
				if (!string.IsNullOrEmpty(err))
				{
					this._config.Listener.OnLoginFailed(err, this.IsSilentLoginFlow, false);
				}
				else
				{
					this._config.Listener.OnLoginFailed(Localizer.Format("ID_SPARX_ERROR_EMAIL_RESET", new object[] { email }), this.IsSilentLoginFlow, false);
				}
			});
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00034BE8 File Offset: 0x00032DE8
		public override void LoginEmail(string email, string password)
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			this.SaveCredentials(email, password);
			this._api.Login(this._naid, email, password, null, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00034C34 File Offset: 0x00032E34
		public override void CreateAccount(string email, string password, string password2, Hashtable data)
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			this.SaveCredentials(email, password);
			this._api.Upgrade(this._naid, email, password, password2, data, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0000B118 File Offset: 0x00009318
		public override void LoginGuest()
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			this._api.LoginGuest(this._naid, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00034C84 File Offset: 0x00032E84
		public override void SelectName(string name)
		{
			this._config.Listener.EnableInput(false);
			if (!ProfanityFilter.IsOk(name))
			{
				Coroutines.NextFrame(delegate
				{
					base.OnLoginResult("ID_SPARX_ERROR_PROFANITY", null);
				});
			}
			else
			{
				this._api.SelectName(name, new Action<string, Hashtable>(base.OnLoginResult));
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00034CDC File Offset: 0x00032EDC
		private void SaveCredentials(string email, string password)
		{
			Hashtable hashtable = new Hashtable
			{
				{ "email", email },
				{ "password", password }
			};
			SecurePrefs.SetJSON("credentials", hashtable);
			SecurePrefs.Save();
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00034D1C File Offset: 0x00032F1C
		private void OnRegister(string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				string text = Dot.String("url", data, null);
				if (text != null && !base.IsSilentLoginFlow)
				{
					this._config.Listener.OnNewVersionRequired(text);
				}
				else
				{
					this._config.Listener.OnLoginFailed(error, base.IsSilentLoginFlow, Dot.Bool("fatal", data, false));
				}
				return;
			}
			this._naid = Dot.String("naid", data, this._naid);
			this._country = Dot.String("country", data, this._country);
			this._loginData = new Hashtable();
			if (string.IsNullOrEmpty(this._naid))
			{
				this._config.Listener.OnLoginFailed(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), base.IsSilentLoginFlow, true);
				return;
			}
			string text2 = Dot.String("fbAppId", data, this._naid);
			if (!string.IsNullOrEmpty(text2))
			{
				base.Hub.FacebookManager.SDK.Init(text2);
			}
			MobileAppTrackerPlugin.SetUserId(this._naid);
			int @int = SecurePrefs.GetInt("facebooklogin", 0);
			if (@int != 0)
			{
				this.LoginFacebook();
				return;
			}
			string salt = Dot.String("salt", data, string.Empty);
			Coroutines.Run(Protect.CalculateHmac(salt, delegate(string challenge)
			{
				this._api._salt = salt;
				this._api._chal = challenge;
				object json = SecurePrefs.GetJSON("credentials");
				string text3 = Dot.String("email", json, string.Empty);
				string text4 = Dot.String("password", json, string.Empty);
				if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
				{
					this._api.Login(this._naid, text3, text4, null, this.GetLoginHandler());
				}
				else if (this.IsSilentLoginFlow)
				{
					this._api.LoginGuest(this._naid, this.GetLoginHandler());
				}
				else
				{
					this.ShowLoginScreen();
				}
			}));
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0000B14E File Offset: 0x0000934E
		public override void Disconnect(bool isLogout)
		{
			base.Disconnect(isLogout);
			this._naid = string.Empty;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00034E90 File Offset: 0x00033090
		public override void Logout()
		{
			this._naid = string.Empty;
			SecurePrefs.DeleteKey(new string[] { "credentials" });
			SecurePrefs.DeleteKey(new string[] { "user" });
			SecurePrefs.DeleteKey(new string[] { "guestlogin" });
			SecurePrefs.DeleteKey(new string[] { "facebooklogin" });
			base.Hub.Disconnect(true);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00034F00 File Offset: 0x00033100
		private void OnFacebookAuthorize(string err)
		{
			Debug.Log("Kabam:OnFacebookAuthorize {0}", new object[] { err });
			if (!string.IsNullOrEmpty(err))
			{
				this._config.Listener.EnableInput(true);
				this._config.Listener.OnLoginFailed(err, base.IsSilentLoginFlow, false);
				return;
			}
			this._config.Listener.EnableInput(false);
			this._api.LoginFacebook(this._naid, base.Hub.FacebookManager.AccessToken, base.GetLoginHandler());
		}

		// Token: 0x0400068C RID: 1676
		private KabamAPI _api;

		// Token: 0x0400068D RID: 1677
		private string _naid = string.Empty;

		// Token: 0x0400068E RID: 1678
		private string _country = string.Empty;
	}
}
