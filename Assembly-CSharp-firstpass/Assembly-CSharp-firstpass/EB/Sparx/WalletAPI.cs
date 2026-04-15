using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000166 RID: 358
	public class WalletAPI
	{
		// Token: 0x060008D2 RID: 2258 RVA: 0x0000AB62 File Offset: 0x00008D62
		public WalletAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0000AB71 File Offset: 0x00008D71
		public void Fetch(Action<string, Hashtable> callback)
		{
			Coroutines.Run(this._Fetch(callback));
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0003316C File Offset: 0x0003136C
		public int Credit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("credit", value, reason, callback));
			return next;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00033198 File Offset: 0x00031398
		public int Debit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("debit", value, reason, callback));
			return next;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x000331C4 File Offset: 0x000313C4
		public void FetchPayouts(string platform, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/store/payouts");
			request.AddData("platform", platform);
			request.AddData("version", Version.GetVersion());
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

		// Token: 0x060008D7 RID: 2263 RVA: 0x00033224 File Offset: 0x00031424
		public void FetchOfferUrl(string platform, string offerName, Action<string, string> callback)
		{
			Request request = this._api.Get("/store/offerurl");
			request.AddData("offer", offerName);
			request.AddData("platform", platform);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.str);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00033280 File Offset: 0x00031480
		public void VerifyPayout(string platform, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/store/verify-payout");
			request.AddData("data", data);
			request.AddData("platform", platform);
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

		// Token: 0x060008D9 RID: 2265 RVA: 0x000332DC File Offset: 0x000314DC
		private IEnumerator _Fetch(Action<string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/wallet/balance");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback("nsf", null);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00033308 File Offset: 0x00031508
		private IEnumerator _Call(string type, int value, string reason, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/wallet/" + type);
			if (value > 0)
			{
				request.AddData("value", value);
			}
			if (!string.IsNullOrEmpty(reason))
			{
				request.AddData("reason", reason);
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

		// Token: 0x04000630 RID: 1584
		private EndPoint _api;

		// Token: 0x04000631 RID: 1585
		private int _next;

		// Token: 0x04000632 RID: 1586
		private int _done;
	}
}
