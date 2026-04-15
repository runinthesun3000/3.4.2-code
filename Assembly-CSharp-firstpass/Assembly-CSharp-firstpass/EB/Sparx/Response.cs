using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000200 RID: 512
	public class Response
	{
		// Token: 0x06000D5B RID: 3419 RVA: 0x0000D65C File Offset: 0x0000B85C
		public Response(Request r)
		{
			this.request = r;
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0000D66B File Offset: 0x0000B86B
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x0000D673 File Offset: 0x0000B873
		public Request request { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x0000D67C File Offset: 0x0000B87C
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x0000D684 File Offset: 0x0000B884
		public bool sucessful { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0000D68D File Offset: 0x0000B88D
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x0000D695 File Offset: 0x0000B895
		public int timeTaken { get; set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0000D69E File Offset: 0x0000B89E
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x0000D6A6 File Offset: 0x0000B8A6
		public string text { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0000D6AF File Offset: 0x0000B8AF
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x0000D6B7 File Offset: 0x0000B8B7
		public object result { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x0000D6C8 File Offset: 0x0000B8C8
		public object error { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0000D6D1 File Offset: 0x0000B8D1
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x0000D6D9 File Offset: 0x0000B8D9
		public bool fatal { get; set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0000D6E2 File Offset: 0x0000B8E2
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x0000D6EA File Offset: 0x0000B8EA
		public bool sessionError { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0000D6F3 File Offset: 0x0000B8F3
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x0000D6FB File Offset: 0x0000B8FB
		public Hashtable hashtable { get; set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0000D704 File Offset: 0x0000B904
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x0000D70C File Offset: 0x0000B90C
		public ArrayList arrayList { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0000D715 File Offset: 0x0000B915
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x0000D71D File Offset: 0x0000B91D
		public double number { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0000D726 File Offset: 0x0000B926
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x0000D72E File Offset: 0x0000B92E
		public string str { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0003E59C File Offset: 0x0003C79C
		public string localizedError
		{
			get
			{
				if (this.error == null)
				{
					return string.Empty;
				}
				string text = this.error.ToString();
				string empty = string.Empty;
				if (Localizer.GetString(text, out empty))
				{
					return empty;
				}
				if (text.StartsWith("^"))
				{
					return text;
				}
				return Localizer.GetString("ID_SPARX_ERROR_NOT_CONNECTED");
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x0000D737 File Offset: 0x0000B937
		public int id
		{
			get
			{
				return this.request.id;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x0000D744 File Offset: 0x0000B944
		public string url
		{
			get
			{
				return this.request.url;
			}
		}
	}
}
