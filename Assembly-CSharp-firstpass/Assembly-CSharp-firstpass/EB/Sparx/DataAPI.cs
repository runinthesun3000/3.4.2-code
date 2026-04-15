using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000139 RID: 313
	public class DataAPI
	{
		// Token: 0x06000838 RID: 2104 RVA: 0x0000A658 File Offset: 0x00008858
		public DataAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x000314BC File Offset: 0x0002F6BC
		public void Load(Id userId, string key, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get(string.Format("/ds/{0}/{1}", userId, key));
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback(result.localizedError, null);
			});
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00031508 File Offset: 0x0002F708
		public void Save(Id userId, Hashtable data, Action<string> callback)
		{
			Request request = this._api.Post(string.Format("/ds/{0}", userId));
			request.AddData("data", data);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
					return;
				}
				callback(result.localizedError);
			});
		}

		// Token: 0x040005C0 RID: 1472
		private EndPoint _api;
	}
}
