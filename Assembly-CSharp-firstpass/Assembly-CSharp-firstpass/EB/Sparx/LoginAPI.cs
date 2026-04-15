using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200015A RID: 346
	public class LoginAPI
	{
		// Token: 0x060008B1 RID: 2225 RVA: 0x0000AA3F File Offset: 0x00008C3F
		public LoginAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00032CF4 File Offset: 0x00030EF4
		private void HandleLoginResult(Response result, Action<string, Hashtable> callback)
		{
			if (result.sucessful)
			{
				string text = Dot.String("stoken", result.hashtable, null);
				if (!string.IsNullOrEmpty(text))
				{
					this._endPoint.AddData("stoken", text);
					BugReport.AddData("stoken", text);
				}
				callback(null, result.hashtable);
			}
			else
			{
				callback(result.localizedError, null);
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00032D64 File Offset: 0x00030F64
		public void LoginEmail(string email, string password, Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: LoginEmail " + email, new object[0]);
			Request request = this._endPoint.Post("/login/email");
			request.AddData("email", email);
			request.AddData("password", password);
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00032DF0 File Offset: 0x00030FF0
		public void CreateAccount(string email, string password, string password2, Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: Create Account" + email, new object[0]);
			Request request = this._endPoint.Post("/login/new");
			request.AddData("email", email);
			request.AddData("password", password);
			request.AddData("password2", password2);
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00032E88 File Offset: 0x00031088
		public void CreateTempAccount(Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: CreateTempAccount ", new object[0]);
			Request request = this._endPoint.Post("/login/temp");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00032EF4 File Offset: 0x000310F4
		public void SelectName(string name, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/login/name");
			request.AddData("name", name);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00032F4C File Offset: 0x0003114C
		public void LoginUDID(Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: LoginUDID ", new object[0]);
			Request request = this._endPoint.Post("/login/udid");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00032FB8 File Offset: 0x000311B8
		public void LoginFacebook(string access_token, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/login/facebook");
			request.AddData("udid", Device.UniqueIdentifier);
			request.AddData("access_token", access_token);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00033020 File Offset: 0x00031220
		public void LoginFacebookEditor(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/facebook/editor");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0003307C File Offset: 0x0003127C
		public void GetFacebookAccessToken(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Get("/facebook/editor");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0400061C RID: 1564
		private EndPoint _endPoint;
	}
}
