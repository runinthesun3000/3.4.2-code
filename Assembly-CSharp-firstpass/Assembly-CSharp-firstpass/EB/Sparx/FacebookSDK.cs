using System;

namespace EB.Sparx
{
	// Token: 0x02000172 RID: 370
	public interface FacebookSDK
	{
		// Token: 0x06000939 RID: 2361
		void Init(string appId);

		// Token: 0x0600093A RID: 2362
		void Authorize(bool silent, string[] scope, Action<string, string> callback);

		// Token: 0x0600093B RID: 2363
		void Logout();

		// Token: 0x0600093C RID: 2364
		void Invite(string message);

		// Token: 0x0600093D RID: 2365
		void Request(string to, string message, string dataStr, Action<string, object> callback);

		// Token: 0x0600093E RID: 2366
		void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL);

		// Token: 0x0600093F RID: 2367
		void Buy(string itemId);
	}
}
