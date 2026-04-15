using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200013E RID: 318
	public class GachaAPI
	{
		// Token: 0x0600084B RID: 2123 RVA: 0x0000A70E File Offset: 0x0000890E
		public GachaAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00031980 File Offset: 0x0002FB80
		public void FetchSets(string[] groups, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/gacha/getSet");
			request.numRetries = 3;
			request.AddData("groups", string.Join(",", groups));
			request.AddData("api", this.GachaAPIVersion);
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

		// Token: 0x0600084D RID: 2125 RVA: 0x000319F8 File Offset: 0x0002FBF8
		public void PickFromBox(string group, string version, string set, string box, string payment, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/gacha/pick");
			request.AddData("group", group);
			request.AddData("api", this.GachaAPIVersion);
			request.AddData("version", version);
			request.AddData("set", set);
			request.AddData("box", box);
			request.AddData("payment", payment);
			request.AddData("nonce", Nonce.Generate());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					Debug.Log("PickFromBox Error: {0}", new object[] { result.localizedError });
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00031AA4 File Offset: 0x0002FCA4
		public void SyncTokens(Action<string, ArrayList> callback)
		{
			Request request = this._api.Get("/gacha/getTokens");
			request.AddData("api", this.GachaAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.arrayList);
				}
				else
				{
					Debug.Log("SyncTokens Error: {0}", new object[] { result.localizedError });
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x040005D8 RID: 1496
		private readonly int GachaAPIVersion = 5;

		// Token: 0x040005D9 RID: 1497
		private EndPoint _api;
	}
}
