using System;

namespace EB.Sparx
{
	// Token: 0x020001FB RID: 507
	public class FacebookUser
	{
		// Token: 0x06000D2B RID: 3371 RVA: 0x0000D444 File Offset: 0x0000B644
		public FacebookUser(string fbId)
		{
			this.FacebookId = fbId;
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0000D453 File Offset: 0x0000B653
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x0000D45B File Offset: 0x0000B65B
		public Id UserId { get; private set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x0000D464 File Offset: 0x0000B664
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x0000D46C File Offset: 0x0000B66C
		public string FacebookId { get; private set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0000D475 File Offset: 0x0000B675
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x0000D47D File Offset: 0x0000B67D
		public string FirstName { get; private set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x0000D486 File Offset: 0x0000B686
		// (set) Token: 0x06000D33 RID: 3379 RVA: 0x0000D48E File Offset: 0x0000B68E
		public string LastName { get; private set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x0000D497 File Offset: 0x0000B697
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x0000D49F File Offset: 0x0000B69F
		public bool IsAppUser { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x0000D4A8 File Offset: 0x0000B6A8
		// (set) Token: 0x06000D37 RID: 3383 RVA: 0x0000D4B0 File Offset: 0x0000B6B0
		public string GameCenterId { get; private set; }

		// Token: 0x06000D38 RID: 3384 RVA: 0x0003E3C0 File Offset: 0x0003C5C0
		public void Update(object data)
		{
			this.UserId = new Id(Dot.Find("uid", data));
			this.FirstName = Dot.String("first_name", data, this.FirstName);
			this.LastName = Dot.String("last_name", data, this.LastName);
			this.IsAppUser = Dot.Bool("is_app_user", data, this.IsAppUser);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0000D4B9 File Offset: 0x0000B6B9
		public string GetImageUrl(FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + this.FacebookId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0000D4DB File Offset: 0x0000B6DB
		public static string GetImageUrlForUser(string fbId, FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + fbId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
		public static string GetImageUrlForUser(string fbId, int width, int height)
		{
			return string.Concat(new string[]
			{
				"https://graph.facebook.com/",
				fbId,
				"/picture?return_ssl_resources=1&width=",
				width.ToString(),
				"&height=",
				height.ToString()
			});
		}

		// Token: 0x020001FC RID: 508
		public enum ImageType
		{
			// Token: 0x040008C2 RID: 2242
			square,
			// Token: 0x040008C3 RID: 2243
			small,
			// Token: 0x040008C4 RID: 2244
			normal,
			// Token: 0x040008C5 RID: 2245
			large
		}
	}
}
