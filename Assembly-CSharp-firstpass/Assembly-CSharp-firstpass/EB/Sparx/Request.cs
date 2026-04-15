using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001FF RID: 511
	public class Request
	{
		// Token: 0x06000D49 RID: 3401 RVA: 0x0003E4D0 File Offset: 0x0003C6D0
		public Request(string url, bool isPost)
		{
			this._url = new Uri(url);
			this._isPost = isPost;
			this.numRetries = 5;
			this._query = QueryString.Parse(this._url.Query);
			if (isPost)
			{
				this._data = new Hashtable();
			}
			else
			{
				this._data = this._query;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0000D5C9 File Offset: 0x0000B7C9
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x0000D5D1 File Offset: 0x0000B7D1
		public object userData { get; set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0000D5DA File Offset: 0x0000B7DA
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x0000D5E2 File Offset: 0x0000B7E2
		public int id { get; set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0000D5EB File Offset: 0x0000B7EB
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x0000D5F3 File Offset: 0x0000B7F3
		public Action<byte[]> dataCallback { get; set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x0000D604 File Offset: 0x0000B804
		public Action<WebRequest> headersCallback { get; set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0000D60D File Offset: 0x0000B80D
		public Hashtable query
		{
			get
			{
				return this._query;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0000D615 File Offset: 0x0000B815
		public Hashtable data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x0000D61D File Offset: 0x0000B81D
		public bool isPost
		{
			get
			{
				return this._isPost;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0000D625 File Offset: 0x0000B825
		public Uri uri
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0000D62D File Offset: 0x0000B82D
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x0000D635 File Offset: 0x0000B835
		public int numRetries { get; set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0003E538 File Offset: 0x0003C738
		public string url
		{
			get
			{
				return string.Concat(new string[]
				{
					this._url.Scheme,
					"://",
					this._url.HostAndPort,
					this._url.Path,
					"?",
					QueryString.Stringify(this._query)
				});
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0000D63E File Offset: 0x0000B83E
		public void AddQuery(string key, object value)
		{
			this._query[key] = value;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0000D64D File Offset: 0x0000B84D
		public void AddData(string key, object value)
		{
			this._data[key] = value;
		}

		// Token: 0x040008CA RID: 2250
		private Hashtable _data;

		// Token: 0x040008CB RID: 2251
		private Hashtable _query;

		// Token: 0x040008CC RID: 2252
		private Uri _url;

		// Token: 0x040008CD RID: 2253
		private bool _isPost;
	}
}
