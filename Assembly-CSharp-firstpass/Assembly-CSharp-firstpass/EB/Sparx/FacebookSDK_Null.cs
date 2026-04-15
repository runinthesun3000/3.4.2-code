using System;

namespace EB.Sparx
{
	// Token: 0x02000176 RID: 374
	public class FacebookSDK_Null : FacebookSDK
	{
		// Token: 0x06000955 RID: 2389 RVA: 0x0000AF02 File Offset: 0x00009102
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Logout()
		{
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Init(string appId)
		{
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Invite(string message)
		{
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000055D5 File Offset: 0x000037D5
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Buy(string itemId)
		{
		}
	}
}
