using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200014D RID: 333
	public class InventoryAPI
	{
		// Token: 0x06000878 RID: 2168 RVA: 0x0000A8BB File Offset: 0x00008ABB
		public InventoryAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00032298 File Offset: 0x00030498
		public int Sync(Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Sync(callback));
			return next;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x000322BC File Offset: 0x000304BC
		public int Add(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("add", items, -1, callback));
			return next;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000322E8 File Offset: 0x000304E8
		public int Use(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("use", items, -1, callback));
			return next;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00032314 File Offset: 0x00030514
		public int Purchase(Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("purchase", items, cost, callback));
			return next;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0000A8CA File Offset: 0x00008ACA
		public bool IsDone(int id)
		{
			return id < this._done;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0000A8D5 File Offset: 0x00008AD5
		public Coroutine Wait(int id)
		{
			return Coroutines.Run(this._Wait(id));
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00032340 File Offset: 0x00030540
		private IEnumerator _Wait(int id)
		{
			while (!this.IsDone(id))
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0003236C File Offset: 0x0003056C
		private IEnumerator _Sync(Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/inventory");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(result.id, null, result.hashtable);
				}
				else
				{
					callback(result.id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00032398 File Offset: 0x00030598
		private IEnumerator _Call(string type, Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/inventory/" + type);
			if (cost >= 0)
			{
				request.AddData("cost", cost);
			}
			if (items != null)
			{
				request.AddData("items", items);
			}
			request.AddData("nonce", nonce);
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(id, null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback(id, "nsf", null);
				}
				else
				{
					callback(id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x040005EC RID: 1516
		private EndPoint _api;

		// Token: 0x040005ED RID: 1517
		private int _next;

		// Token: 0x040005EE RID: 1518
		private int _done;
	}
}
