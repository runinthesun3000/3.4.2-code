using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000178 RID: 376
	public class DefaultLoginListener : LoginListener
	{
		// Token: 0x06000961 RID: 2401 RVA: 0x00034B10 File Offset: 0x00032D10
		public void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error)
		{
			if ((flags & LoginScreenFlags.NameSelect) != LoginScreenFlags.None)
			{
				Hub.Instance.LoginManager.SelectName("newb" + Hub.Instance.LoginManager.LocalUserId);
			}
			else
			{
				Hub.Instance.LoginManager.LoginGuest();
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x000055D5 File Offset: 0x000037D5
		public void CloseLoginScreen()
		{
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x000055D5 File Offset: 0x000037D5
		public void EnableInput(bool enabled)
		{
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0000AF2E File Offset: 0x0000912E
		public void OnLoggedIn()
		{
			Util.BroadcastMessage("OnLoggedIn");
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0000AF3A File Offset: 0x0000913A
		public void OnLoginFailed(string error, bool silent, bool fatal)
		{
			Util.BroadcastMessage("OnLoginFailed", error);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0000AF47 File Offset: 0x00009147
		public void OnDisconnected(string error)
		{
			Util.BroadcastMessage("OnDisconnected", error);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0000AF54 File Offset: 0x00009154
		public void OnOfflineDataLoaded()
		{
			Util.BroadcastMessage("OnOfflineDataLoaded");
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0000AF60 File Offset: 0x00009160
		public void OnNewVersionRequired(string storeUrl)
		{
			Util.BroadcastMessage("OnNewVersionRequired", storeUrl);
		}
	}
}
