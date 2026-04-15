using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020001DD RID: 477
	public class UserManager : Manager
	{
		// Token: 0x06000C29 RID: 3113 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Initialize(Config config)
		{
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0003BC4C File Offset: 0x00039E4C
		public override IEnumerator LoadOfflineData()
		{
			this._users.Clear();
			yield break;
		}

		// Token: 0x17000176 RID: 374
		public User this[Id id]
		{
			get
			{
				User user;
				this._users.TryGetValue(id, out user);
				return user;
			}
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0003BC88 File Offset: 0x00039E88
		public User GetUser(Hashtable data)
		{
			Id id = new Id(Dot.Find("uid", data));
			if (id.Valid)
			{
				User user;
				if (!this._users.TryGetValue(id, out user))
				{
					user = new User(id);
					this._users[user.Id] = user;
				}
				user.Update(data);
				return user;
			}
			return null;
		}

		// Token: 0x0400082D RID: 2093
		private Dictionary<Id, User> _users = new Dictionary<Id, User>();
	}
}
