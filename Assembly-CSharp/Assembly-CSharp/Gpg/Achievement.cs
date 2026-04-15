using System;
using UnityEngine;

namespace Gpg
{
	// Token: 0x02000002 RID: 2
	public class Achievement
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00011734 File Offset: 0x0000F934
		public Achievement(AndroidJavaObject obj)
		{
			this.Id = obj.Call<string>("getAchievementId", new object[0]);
			this.Name = obj.Call<string>("getName", new object[0]);
			this.Description = obj.Call<string>("getDescription", new object[0]);
			Achievement.Type type = (Achievement.Type)obj.Call<int>("getType", new object[0]);
			Achievement.State state = (Achievement.State)obj.Call<int>("getState", new object[0]);
			this.IsIncremental = type == Achievement.Type.TYPE_INCREMENTAL;
			switch (state)
			{
			case Achievement.State.STATE_UNLOCKED:
				this.IsRevealed = true;
				this.IsUnlocked = true;
				break;
			case Achievement.State.STATE_REVEALED:
				this.IsRevealed = true;
				this.IsUnlocked = false;
				break;
			case Achievement.State.STATE_HIDDEN:
				this.IsRevealed = false;
				this.IsUnlocked = false;
				break;
			}
			if (this.IsIncremental)
			{
				this.CurrentSteps = obj.Call<int>("getCurrentSteps", new object[0]);
				this.TotalSteps = obj.Call<int>("getTotalSteps", new object[0]);
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000021A0 File Offset: 0x000003A0
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000021A8 File Offset: 0x000003A8
		public string Id { get; private set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000021B1 File Offset: 0x000003B1
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000021B9 File Offset: 0x000003B9
		public string Name { get; private set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021C2 File Offset: 0x000003C2
		// (set) Token: 0x06000007 RID: 7 RVA: 0x000021CA File Offset: 0x000003CA
		public string Description { get; private set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000021D3 File Offset: 0x000003D3
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000021DB File Offset: 0x000003DB
		public bool IsRevealed { get; private set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000021E4 File Offset: 0x000003E4
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000021EC File Offset: 0x000003EC
		public bool IsUnlocked { get; private set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000021F5 File Offset: 0x000003F5
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000021FD File Offset: 0x000003FD
		public bool IsIncremental { get; private set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002206 File Offset: 0x00000406
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000220E File Offset: 0x0000040E
		public int CurrentSteps { get; private set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002217 File Offset: 0x00000417
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000221F File Offset: 0x0000041F
		public int TotalSteps { get; private set; }

		// Token: 0x06000012 RID: 18 RVA: 0x00011848 File Offset: 0x0000FA48
		public override string ToString()
		{
			string text = "[Achievement " + this.Name;
			text = text + ", " + ((!this.IsRevealed) ? "Hidden" : ((!this.IsUnlocked) ? "Revealed" : "Unlocked"));
			if (this.IsIncremental)
			{
				string text2 = text;
				text = string.Concat(new object[] { text2, ", ", this.CurrentSteps, " / ", this.TotalSteps });
			}
			return text + "]";
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002228 File Offset: 0x00000428
		internal void Increment(int steps)
		{
			this.IsRevealed = true;
			this.CurrentSteps += steps;
			if (this.CurrentSteps >= this.TotalSteps)
			{
				this.CurrentSteps = this.TotalSteps;
				this.IsUnlocked = true;
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002263 File Offset: 0x00000463
		internal void Reveal()
		{
			this.IsRevealed = true;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000226C File Offset: 0x0000046C
		internal void Unlock()
		{
			this.IsRevealed = true;
			this.CurrentSteps = this.TotalSteps;
			this.IsUnlocked = true;
		}

		// Token: 0x02000003 RID: 3
		private enum State
		{
			// Token: 0x0400000A RID: 10
			STATE_HIDDEN = 2,
			// Token: 0x0400000B RID: 11
			STATE_REVEALED = 1,
			// Token: 0x0400000C RID: 12
			STATE_UNLOCKED = 0
		}

		// Token: 0x02000004 RID: 4
		private enum Type
		{
			// Token: 0x0400000E RID: 14
			TYPE_INCREMENTAL = 1,
			// Token: 0x0400000F RID: 15
			TYPE_STANDARD = 0
		}
	}
}
