using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000163 RID: 355
	public class PushAPI
	{
		// Token: 0x060008CB RID: 2251 RVA: 0x0000AAEE File Offset: 0x00008CEE
		public PushAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x000330D8 File Offset: 0x000312D8
		public void GetPushToken(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/push/token");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0003311C File Offset: 0x0003131C
		public void SetApplePushToken(string token, Action<string> callback)
		{
			Request request = this._api.Post("/push/apple");
			request.AddData("token", token);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(result.localizedError);
				}
			});
		}

		// Token: 0x0400062D RID: 1581
		private EndPoint _api;
	}
}
