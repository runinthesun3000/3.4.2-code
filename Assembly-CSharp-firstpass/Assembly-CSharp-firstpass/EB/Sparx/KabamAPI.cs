using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000151 RID: 337
	public class KabamAPI
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x0000A916 File Offset: 0x00008B16
		public KabamAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
			this._deviceInfo = Version.GetDeviceInfo();
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00032768 File Offset: 0x00030968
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
				callback(result.localizedError, result.hashtable);
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000327E0 File Offset: 0x000309E0
		private void AddData(Request request)
		{
			request.AddData("platform", Device.MobilePlatform);
			request.AddData("device", Device.DeviceModel);
			request.AddData("version", Version.GetVersion());
			request.AddData("locale", Version.GetLocale());
			request.AddData("lang", Localizer.GetSparxLanguageCode(Hub.Instance.Config.Locale));
			request.AddData("udid", Device.UniqueIdentifier);
			request.AddData("info", this._deviceInfo);
			request.AddData("cellular", (Application.internetReachability != NetworkReachability.ReachableViaCarrierDataNetwork) ? 0 : 1);
			if (!string.IsNullOrEmpty(this._sha1))
			{
				request.AddData("sha1", this._sha1);
			}
			if (!string.IsNullOrEmpty(this._salt))
			{
				request.AddData("salt", this._salt);
			}
			if (!string.IsNullOrEmpty(this._chal))
			{
				request.AddData("chal", this._chal);
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000328F4 File Offset: 0x00030AF4
		public void GetSupportUrl(Action<string, object> callback)
		{
			Request request = this._endPoint.Post("/kabam/support");
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.result);
				}
				else
				{
					callback(result.localizedError, result.result);
				}
			});
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00032940 File Offset: 0x00030B40
		public void ForgotPassword(string email, Action<string, object> callback)
		{
			Request request = this._endPoint.Post("/kabam/forgot");
			request.AddData("email", email);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.result);
				}
				else
				{
					callback(result.localizedError, result.result);
				}
			});
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00032998 File Offset: 0x00030B98
		public void Login(string naid, string email, string password, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/login");
			request.AddData("email", email);
			request.AddData("naid", naid);
			request.AddData("password", password);
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00032A80 File Offset: 0x00030C80
		public void LoginGuest(string naid, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/guest");
			request.AddData("naid", naid);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00032AE0 File Offset: 0x00030CE0
		public void Upgrade(string naid, string email, string password, string password2, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/upgrade");
			request.AddData("email", email);
			request.AddData("naid", naid);
			request.AddData("password", password);
			request.AddData("password2", password2);
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00032BD4 File Offset: 0x00030DD4
		public void Register(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/register");
			request.numRetries = 2;
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00032C30 File Offset: 0x00030E30
		public void LoginFacebook(string naid, string accessToken, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/facebook");
			request.AddData("naid", naid);
			request.AddData("access_token", accessToken);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00032C9C File Offset: 0x00030E9C
		public void SelectName(string name, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/name");
			request.AddData("name", name);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x04000609 RID: 1545
		private EndPoint _endPoint;

		// Token: 0x0400060A RID: 1546
		private Hashtable _deviceInfo;

		// Token: 0x0400060B RID: 1547
		public string _sha1 = string.Empty;

		// Token: 0x0400060C RID: 1548
		public string _salt = string.Empty;

		// Token: 0x0400060D RID: 1549
		public string _chal = string.Empty;
	}
}
