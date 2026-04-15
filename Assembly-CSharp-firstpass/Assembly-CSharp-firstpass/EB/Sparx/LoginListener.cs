using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200017E RID: 382
	public interface LoginListener
	{
		// Token: 0x06000983 RID: 2435
		void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error);

		// Token: 0x06000984 RID: 2436
		void CloseLoginScreen();

		// Token: 0x06000985 RID: 2437
		void EnableInput(bool enabled);

		// Token: 0x06000986 RID: 2438
		void OnLoggedIn();

		// Token: 0x06000987 RID: 2439
		void OnLoginFailed(string error, bool silent, bool fatal);

		// Token: 0x06000988 RID: 2440
		void OnDisconnected(string error);

		// Token: 0x06000989 RID: 2441
		void OnOfflineDataLoaded();

		// Token: 0x0600098A RID: 2442
		void OnNewVersionRequired(string storeUrl);
	}
}
