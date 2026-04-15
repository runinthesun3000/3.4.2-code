using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000201 RID: 513
	public class User
	{
		// Token: 0x06000D77 RID: 3447 RVA: 0x0000D751 File Offset: 0x0000B951
		public User(Id id)
		{
			this.Id = id;
			this.Name = string.Empty;
			this.GameCenterId = string.Empty;
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x0000D776 File Offset: 0x0000B976
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x0000D77E File Offset: 0x0000B97E
		public Id Id { get; private set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0000D787 File Offset: 0x0000B987
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x0000D78F File Offset: 0x0000B98F
		public string Name { get; private set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x0000D798 File Offset: 0x0000B998
		public bool HasName
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x0000D7B0 File Offset: 0x0000B9B0
		public string Email { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0000D7B9 File Offset: 0x0000B9B9
		public bool HasEmail
		{
			get
			{
				return !string.IsNullOrEmpty(this.Email);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0000D7C9 File Offset: 0x0000B9C9
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x0000D7D1 File Offset: 0x0000B9D1
		public string FacebookId { get; private set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0000D7DA File Offset: 0x0000B9DA
		public bool HasFacebookId
		{
			get
			{
				return !string.IsNullOrEmpty(this.FacebookId);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x0000D7EA File Offset: 0x0000B9EA
		public bool IsGuest
		{
			get
			{
				return !this.HasEmail;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0000D7F5 File Offset: 0x0000B9F5
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x0000D7FD File Offset: 0x0000B9FD
		public string GameCenterId { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0000D806 File Offset: 0x0000BA06
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x0000D80E File Offset: 0x0000BA0E
		public int CohortDate { get; set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x0000D817 File Offset: 0x0000BA17
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0000D81F File Offset: 0x0000BA1F
		public int Revenue { get; set; }

		// Token: 0x06000D8A RID: 3466 RVA: 0x0003E5F8 File Offset: 0x0003C7F8
		public void Update(object data)
		{
			this.Name = Dot.String("name", data, this.Name);
			this.Email = Dot.String("email", data, string.Empty);
			this.GameCenterId = Dot.String("gcid", data, this.GameCenterId);
			this.FacebookId = Dot.String("fbid", data, this.FacebookId);
			this.CohortDate = Dot.Integer("cohort", data, this.CohortDate);
			this.Revenue = Dot.Integer("revenue", data, this.Revenue);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0003E690 File Offset: 0x0003C890
		private Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.Id;
			hashtable["name"] = this.Name;
			return hashtable;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0000D828 File Offset: 0x0000BA28
		public void Load(string key)
		{
			this.Update(SecurePrefs.GetJSON(key));
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0000D836 File Offset: 0x0000BA36
		public void Save(string key)
		{
			SecurePrefs.SetJSON(key, this.ToHashtable());
		}
	}
}
