using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001F8 RID: 504
	public abstract class EndPoint : IDisposable
	{
		// Token: 0x06000D10 RID: 3344 RVA: 0x0000D38A File Offset: 0x0000B58A
		public EndPoint(string url, EndPointOptions options)
		{
			this.Url = url;
			this.Options = options;
			if (Hub.Instance != null)
			{
				Hub.Instance.OnUpdate += this.Update;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x0000D3C7 File Offset: 0x0000B5C7
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x0000D3CF File Offset: 0x0000B5CF
		public EndPointOptions Options { get; private set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x0000D3D8 File Offset: 0x0000B5D8
		// (set) Token: 0x06000D14 RID: 3348 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		public string Url { get; private set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0000D3E9 File Offset: 0x0000B5E9
		protected bool HasInternetConnectivity
		{
			get
			{
				return Application.internetReachability != NetworkReachability.NotReachable;
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void StartKeepAlive()
		{
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void StopKeepAlive()
		{
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0003E200 File Offset: 0x0003C400
		public virtual void Dispose()
		{
			try
			{
				if (Hub.Instance != null)
				{
					Hub.Instance.OnUpdate -= this.Update;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0000565D File Offset: 0x0000385D
		public virtual void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0000D3F6 File Offset: 0x0000B5F6
		public virtual Request Get(string path)
		{
			return new Request(this.Url + path, false);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0000D40A File Offset: 0x0000B60A
		public virtual Request Post(string path)
		{
			return new Request(this.Url + path, true);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void AddData(string key, string value)
		{
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0000D41E File Offset: 0x0000B61E
		public virtual string GetData(string key)
		{
			return string.Empty;
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void Update()
		{
		}

		// Token: 0x06000D1F RID: 3359
		public abstract int Service(Request request, Action<Response> callback);

		// Token: 0x06000D20 RID: 3360
		public abstract bool IsDone(int requestId);

		// Token: 0x06000D21 RID: 3361 RVA: 0x0003E250 File Offset: 0x0003C450
		public Coroutine ServiceCoroutine(Request request, Action<Response> callback)
		{
			int num = this.Service(request, callback);
			return this.Wait(num);
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0000D425 File Offset: 0x0000B625
		public Coroutine Wait(int requestId)
		{
			return Coroutines.Run(this._Wait(requestId));
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0003E270 File Offset: 0x0003C470
		private IEnumerator _Wait(int requestId)
		{
			while (!this.IsDone(requestId))
			{
				yield return 1;
			}
			yield break;
		}
	}
}
