using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000173 RID: 371
	public class FacebookSDK_Android : FacebookSDK
	{
		// Token: 0x06000940 RID: 2368 RVA: 0x000343B0 File Offset: 0x000325B0
		public FacebookSDK_Android()
		{
			Debug.Log("!*!*!*Facebook ctr", new object[0]);
			GameObject gameObject = new GameObject(this.kMessageHandlerName, new Type[] { typeof(SparxFacebookSDK_Android) });
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this.Callbacks = gameObject.GetComponent<SparxFacebookSDK_Android>();
			if (this.Callbacks != null)
			{
				Debug.Log("!*!*!*Facebook ctr: Success", new object[0]);
			}
			else
			{
				Debug.LogError("!*!*!*Facebook ctr: Failed - Couldn't construct callback object", new object[0]);
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00034450 File Offset: 0x00032650
		public void Init(string appId)
		{
			Debug.Log("!*!*!*Facebook Init: appId = " + appId, new object[0]);
			if (!string.IsNullOrEmpty(appId))
			{
				if (string.IsNullOrEmpty(this.AppId))
				{
					this.AppId = appId;
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					if (androidJavaClass != null)
					{
						this.CurrentActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
						if (this.CurrentActivity != null)
						{
							bool flag = this.CurrentActivity.Call<bool>("FacebookInit", new object[] { this.AppId });
							if (flag)
							{
								Debug.Log("!*!*!*Facebook Init: Success", new object[0]);
							}
							else
							{
								Debug.LogError("!*!*!*Facebook Init: Failed - FacebookInit returned false. Check FacebookIAP stream for more info", new object[0]);
							}
						}
						else
						{
							Debug.LogError("!*!*!*Facebook Init: Failed - Could not get the currentActivity", new object[0]);
						}
					}
					else
					{
						Debug.LogError("!*!*!*Facebook Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
					}
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Init: Failed - Duplicate initialization", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Init: Failed - appId is empty or null", new object[0]);
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00034564 File Offset: 0x00032764
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			string text = string.Join(",", scope);
			Debug.Log("!*!*!*Facebook Authorize: silent = " + silent.ToString() + " scope = " + text, new object[0]);
			if (this.CurrentActivity != null)
			{
				this.Callbacks.Emitter.Once<object>("authorize", delegate(object result)
				{
					string text2 = Dot.String("err", result, null);
					string text3 = Dot.String("access_token", result, null);
					callback(text2, text3);
				});
				bool flag = !silent;
				bool flag2 = this.CurrentActivity.Call<bool>("FacebookLogin", new object[] { text, flag, this.kMessageHandlerName, "OnAuthorize", "OnAuthorizeFailed" });
				if (flag2)
				{
					Debug.Log("!*!*!*Facebook Authorize: Pending - Login request is pending completion. Waiting for Callback", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Authorize: Failed - FacebookLogin returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Authorize: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0003465C File Offset: 0x0003285C
		public void Logout()
		{
			Debug.Log("!*!*!*Facebook Logout", new object[0]);
			if (this.CurrentActivity != null)
			{
				bool flag = this.CurrentActivity.Call<bool>("FacebookLogout", new object[0]);
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Logout: Success", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Logout: Failed - FacebookLogout returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Logout: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000346DC File Offset: 0x000328DC
		public void Invite(string message)
		{
			Debug.Log("!*!*!*Facebook Invite: message = " + message, new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["message"] = message;
				hashtable["data"] = JSON.Stringify(new Hashtable { { "type", "invite" } });
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"apprequests",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnInviteSuccess",
					"OnInviteFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Invite: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Invite: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Invite: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x000347C4 File Offset: 0x000329C4
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
			Debug.Log(string.Concat(new string[] { "!*!*!*Facebook Request: to = ", to, " message = ", message, " dataStr = ", dataStr }), new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["method"] = "apprequests";
				hashtable["message"] = message;
				hashtable["to"] = to;
				hashtable["data"] = dataStr;
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"apprequests",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnRequestSuccess",
					"OnRequestFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Request: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Request: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Request: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x000348D4 File Offset: 0x00032AD4
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
			Debug.Log(string.Concat(new string[] { "!*!*!*Facebook StreamPost: title = ", title, " subTitle = ", subTitle, " desc = ", desc, " ImageURL = ", ImageURL, " LinkURL = ", LinkURL }), new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["method"] = "feed";
				hashtable["name"] = title;
				hashtable["link"] = LinkURL;
				hashtable["caption"] = subTitle;
				hashtable["picture"] = ImageURL;
				hashtable["description"] = desc;
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"feed",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnStreamPostSuccess",
					"OnStreamPostFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook StreamPost: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook StreamPost: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook StreamPost: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Buy(string itemId)
		{
		}

		// Token: 0x0400067F RID: 1663
		private readonly string kMessageHandlerName = "FacebookSDK_Android_Callbacks";

		// Token: 0x04000680 RID: 1664
		private SparxFacebookSDK_Android Callbacks;

		// Token: 0x04000681 RID: 1665
		private string AppId = string.Empty;

		// Token: 0x04000682 RID: 1666
		private AndroidJavaObject CurrentActivity;
	}
}
