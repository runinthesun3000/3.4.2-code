using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000184 RID: 388
	public class LoginManagerSparx : LoginManager
	{
		// Token: 0x060009AE RID: 2478 RVA: 0x0000B1B7 File Offset: 0x000093B7
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._api = new LoginAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0000B1D6 File Offset: 0x000093D6
		public override void Login(bool silent)
		{
			this.LoginAndroid(silent);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0000AF02 File Offset: 0x00009102
		public override void ForgotPassword(string email)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0000AF02 File Offset: 0x00009102
		public override void MergeAccount(string email, string password, Hashtable data)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0000B1DF File Offset: 0x000093DF
		public override void LoginEmail(string email, string password)
		{
			this._config.Listener.EnableInput(false);
			this._api.LoginEmail(email, password, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0000B20B File Offset: 0x0000940B
		public override void CreateAccount(string email, string password, string password2, Hashtable data)
		{
			this._config.Listener.EnableInput(false);
			this._api.CreateAccount(email, password, password2, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0000B238 File Offset: 0x00009438
		public override void LoginGuest()
		{
			this._config.Listener.EnableInput(false);
			this._api.CreateTempAccount(new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0000B262 File Offset: 0x00009462
		public override void SelectName(string name)
		{
			this._config.Listener.EnableInput(false);
			this._api.SelectName(name, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0000B28D File Offset: 0x0000948D
		private void LoginStandAlone(bool silent)
		{
			Debug.Log("LoginStandAlone", new object[0]);
			base.ShowLoginScreen();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0000B2A5 File Offset: 0x000094A5
		private void LoginAndroid(bool silent)
		{
			if (silent)
			{
				this._api.LoginUDID(new Action<string, Hashtable>(this.OnLoginUDID));
			}
			else
			{
				base.ShowLoginScreen();
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0003510C File Offset: 0x0003330C
		private void OnLoginUDID(string error, Hashtable data)
		{
			Hashtable hashtable = Dot.Object("user", data, null);
			if (hashtable != null)
			{
				base.OnLoginResult(null, data);
			}
			else
			{
				base.ShowLoginScreen();
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0000B2CF File Offset: 0x000094CF
		public override void Logout()
		{
			base.Hub.Disconnect(true);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0000B2DD File Offset: 0x000094DD
		public override void LoginFacebook()
		{
			base.Hub.FacebookManager.Authorize(base.IsSilentLoginFlow, new Action<string>(this.OnFacebookAuthorize));
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00035140 File Offset: 0x00033340
		private void OnFacebookAuthorize(string err)
		{
			if (!string.IsNullOrEmpty(err))
			{
				this._config.Listener.OnLoginFailed(err, base.IsSilentLoginFlow, false);
				return;
			}
			this._api.LoginFacebook(base.Hub.FacebookManager.AccessToken, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x04000694 RID: 1684
		private LoginAPI _api;
	}
}
