using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000193 RID: 403
	public class DataManager : Manager
	{
		// Token: 0x06000A23 RID: 2595 RVA: 0x0000B53C File Offset: 0x0000973C
		public override void Initialize(Config config)
		{
			this._api = new DataAPI(base.Hub.ApiEndPoint);
			this._data = new Dictionary<Id, Data>();
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00036E60 File Offset: 0x00035060
		public override IEnumerator LoadOfflineData()
		{
			this._data.Clear();
			Data data = this.GetData(Id.Offline);
			data.Load("offline-data");
			Debug.Log("OfflineData:\n" + JSON.Stringify(data.fragments), new object[0]);
			yield break;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0000B55F File Offset: 0x0000975F
		public void ClearOfflineData()
		{
			SecurePrefs.DeleteKey(new string[] { "offline-data" });
			this._data.Clear();
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00036E7C File Offset: 0x0003507C
		public Data GetData(Id userId)
		{
			Data data;
			if (!this._data.TryGetValue(userId, out data))
			{
				data = new Data(userId);
				this._data.Add(userId, data);
			}
			return data;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00036EB4 File Offset: 0x000350B4
		public void Load(Id userId, string key, Action<string, Data> callback)
		{
			if (userId == Id.Offline)
			{
				callback(null, this.GetData(userId));
				return;
			}
			Data data = this.GetData(userId);
			if (userId == base.Hub.LoginManager.LocalUserId)
			{
				Hashtable hashtable = Dot.Object("ds", base.Hub.LoginManager.LoginData, null);
				if (hashtable != null)
				{
					data.StoreResult(hashtable, true);
					callback(null, data);
					return;
				}
			}
			this._api.Load(userId, key, delegate(string error, Hashtable result)
			{
				if (!string.IsNullOrEmpty(error))
				{
					callback(error, data);
					return;
				}
				bool flag = string.IsNullOrEmpty(key);
				data.StoreResult(result, flag);
				callback(null, data);
			});
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00036F84 File Offset: 0x00035184
		public void Save(Id userId, Hashtable obj, Action<string> callback)
		{
			Data data = this.GetData(userId);
			Hashtable hashtable = data.Delta(obj);
			if (hashtable.Count == 0)
			{
				Debug.Log("Nothing to save", new object[0]);
				callback(null);
				return;
			}
			data.StoreResult(obj, false);
			data.Save("offline-data");
			if (base.Hub.State != HubState.Idle && userId != Id.Offline)
			{
				this._api.Save(userId, hashtable, callback);
			}
			else
			{
				callback(string.Empty);
			}
		}

		// Token: 0x04000709 RID: 1801
		public const string kOfflineDataKey = "offline-data";

		// Token: 0x0400070A RID: 1802
		private DataAPI _api;

		// Token: 0x0400070B RID: 1803
		private Dictionary<Id, Data> _data;
	}
}
