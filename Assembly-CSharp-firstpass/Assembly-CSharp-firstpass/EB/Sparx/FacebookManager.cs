using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000197 RID: 407
	public class FacebookManager : SubSystem
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0000B5C5 File Offset: 0x000097C5
		public string AccessToken
		{
			get
			{
				return this._accessToken;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0000B5CD File Offset: 0x000097CD
		public bool HasAccessToken
		{
			get
			{
				return !string.IsNullOrEmpty(this._accessToken);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0000B5DD File Offset: 0x000097DD
		public FacebookUser[] Friends
		{
			get
			{
				return this._friends.ToArray();
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x0000B5EA File Offset: 0x000097EA
		public FacebookUser[] AppFriends
		{
			get
			{
				return this._appFriends.ToArray();
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0000B5F7 File Offset: 0x000097F7
		public FacebookUser LocalUser
		{
			get
			{
				return this._me;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x0000B5FF File Offset: 0x000097FF
		public FacebookAPI API
		{
			get
			{
				return this._api;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0000B607 File Offset: 0x00009807
		public FacebookSDK SDK
		{
			get
			{
				return this._sdk;
			}
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0000B60F File Offset: 0x0000980F
		public override void Initialize(Config config)
		{
			this._config = config.FacebookConfig;
			this._sdk = new FacebookSDK_Android();
			this._users = new Dictionary<string, FacebookUser>();
			this._friends = new List<FacebookUser>();
			this._appFriends = new List<FacebookUser>();
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x000370F0 File Offset: 0x000352F0
		public FacebookUser GetUser(Id id)
		{
			foreach (FacebookUser facebookUser in this._users.Values)
			{
				if (facebookUser.UserId == id)
				{
					return facebookUser;
				}
			}
			return null;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0000B649 File Offset: 0x00009849
		public void Invite(string message)
		{
			this._sdk.Invite(message);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00037164 File Offset: 0x00035364
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00037178 File Offset: 0x00035378
		public void Authorize(bool silent, Action<string> callback)
		{
			this._sdk.Authorize(silent, this._config.Scope, delegate(string err, string access_token)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err);
					return;
				}
				if (string.IsNullOrEmpty(access_token))
				{
					callback("ID_SPARX_ERROR_FACEBOOK");
					return;
				}
				this._accessToken = access_token;
				this._api = new FacebookAPI(access_token);
				callback(null);
			});
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x000371BC File Offset: 0x000353BC
		public void FetchUsers(List<string> fbIds, Action<List<FacebookUser>> cb)
		{
			Request request = base.Hub.ApiEndPoint.Post("/login/facebook/lookup");
			request.AddData("ids", fbIds);
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful && res.arrayList != null)
				{
					List<FacebookUser> list = new List<FacebookUser>();
					foreach (object obj in res.arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						FacebookUser facebookUser = this.LoadUser(hashtable);
						if (facebookUser.UserId.Valid)
						{
							list.Add(facebookUser);
						}
					}
					cb(list);
				}
			});
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0000B657 File Offset: 0x00009857
		public override void Connect()
		{
			if (this._api == null)
			{
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.FetchMe();
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0000B676 File Offset: 0x00009876
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this._sdk.Logout();
				this._accessToken = string.Empty;
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00037220 File Offset: 0x00035420
		private void FetchMe()
		{
			if (this._api != null && this._config.FetchMe)
			{
				this._api.Get("/me", null, new Action<string, object>(this.OnFetchMe));
			}
			else
			{
				this.FetchFriends();
			}
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00037274 File Offset: 0x00035474
		private void OnFetchMe(string err, object result)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.Hub.FatalError(err);
				return;
			}
			if (result == null)
			{
				base.Hub.FatalError("Failed to fetch user");
				return;
			}
			Hashtable hashtable = (Hashtable)result;
			hashtable["fbid"] = hashtable["id"];
			hashtable["uid"] = base.Hub.LoginManager.LocalUserId;
			this._me = this.LoadUser(hashtable);
			this.FetchFriends();
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x000372FC File Offset: 0x000354FC
		private FacebookUser LoadUser(Hashtable data)
		{
			string text = Dot.String("fbid", data, string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			FacebookUser facebookUser;
			if (!this._users.TryGetValue(text, out facebookUser))
			{
				facebookUser = new FacebookUser(text);
				this._users.Add(text, facebookUser);
			}
			facebookUser.Update(data);
			return facebookUser;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00037358 File Offset: 0x00035558
		private void FetchFriends()
		{
			if (this._api != null && this._config.FetchFriends)
			{
				string text = "SELECT uid,first_name,last_name,is_app_user from user where uid in (select uid2 from friend where uid1=me())";
				this._api.Get("/fql", new Hashtable { { "q", text } }, new Action<string, object>(this.OnFetchFriends));
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x000373C4 File Offset: 0x000355C4
		private void DoLookup(List<string> fbIds)
		{
			Request request = base.Hub.ApiEndPoint.Post("/login/facebook/lookup");
			request.AddData("ids", fbIds.ToArray());
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful && res.arrayList != null)
				{
					foreach (object obj2 in res.arrayList)
					{
						Hashtable hashtable = (Hashtable)obj2;
						this.LoadUser(hashtable);
					}
				}
				this._appFriends.RemoveAll((FacebookUser obj) => !obj.UserId.Valid);
				base.State = SubSystemState.Connected;
			});
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00037418 File Offset: 0x00035618
		private void OnFetchFriends(string err, object results)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.Hub.FatalError(err);
				return;
			}
			this._friends.Clear();
			this._appFriends.Clear();
			List<string> list = new List<string>();
			ArrayList arrayList = Dot.Array("data", results, null);
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					hashtable["fbid"] = hashtable["uid"];
					hashtable.Remove("uid");
					FacebookUser facebookUser = this.LoadUser(hashtable);
					if (facebookUser.IsAppUser)
					{
						this._appFriends.Add(facebookUser);
						if (!facebookUser.UserId.Valid)
						{
							list.Add(facebookUser.FacebookId);
						}
					}
					this._friends.Add(facebookUser);
				}
			}
			if (list.Count > 0)
			{
				this.DoLookup(list);
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x04000716 RID: 1814
		private FacebookAPI _api;

		// Token: 0x04000717 RID: 1815
		private FacebookSDK _sdk;

		// Token: 0x04000718 RID: 1816
		private FacebookConfig _config;

		// Token: 0x04000719 RID: 1817
		private Dictionary<string, FacebookUser> _users;

		// Token: 0x0400071A RID: 1818
		private string _accessToken = string.Empty;

		// Token: 0x0400071B RID: 1819
		private List<FacebookUser> _friends;

		// Token: 0x0400071C RID: 1820
		private List<FacebookUser> _appFriends;

		// Token: 0x0400071D RID: 1821
		private FacebookUser _me;
	}
}
