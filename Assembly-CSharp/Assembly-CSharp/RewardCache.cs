using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x02000205 RID: 517
public class RewardCache
{
	// Token: 0x06000CD1 RID: 3281 RVA: 0x0000A87C File Offset: 0x00008A7C
	public RewardCache(Profile prof)
	{
		this._profile = prof;
		this._rewards = new List<RewardCache.RewardItem>();
	}

	// Token: 0x06000CD2 RID: 3282 RVA: 0x00055A28 File Offset: 0x00053C28
	public void AddRewardItem(string key, RewardCache.RewardType type, int quantity)
	{
		RewardCache.RewardItem rewardItem = new RewardCache.RewardItem(key, type, quantity);
		this._rewards.Add(rewardItem);
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x00055A4C File Offset: 0x00053C4C
	public void RemoveRewards(string key)
	{
		int i = 0;
		while (i < this._rewards.Count)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			if (rewardItem._key.Equals(key))
			{
				this._rewards.Remove(rewardItem);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x00055AA8 File Offset: 0x00053CA8
	public void GrantReward(RewardCache.RewardItem reward)
	{
		switch (reward._type)
		{
		case RewardCache.RewardType.SoftCurrency:
			this._profile.AddSoftCurrency(reward._quantity);
			break;
		case RewardCache.RewardType.Xp:
			this._profile.AddXP(reward._quantity);
			break;
		case RewardCache.RewardType.HardCurrency:
			if (reward._quantity > 0)
			{
				Hub.Instance.WalletManager.Credit(reward._quantity, "heistHardCur");
			}
			break;
		case RewardCache.RewardType.Respect:
			this._profile.AddRespectPoints(reward._quantity);
			break;
		default:
			Debug.LogError("Not implemented", new object[0]);
			break;
		}
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x00055B5C File Offset: 0x00053D5C
	public void GrantRewards(string key)
	{
		int i = 0;
		while (i < this._rewards.Count)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			if (rewardItem._key.Equals(key))
			{
				this.GrantReward(rewardItem);
				this._rewards.Remove(rewardItem);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x00055BBC File Offset: 0x00053DBC
	public void GrantAllRewards()
	{
		foreach (RewardCache.RewardItem rewardItem in this._rewards)
		{
			this.GrantReward(rewardItem);
		}
		this._rewards.Clear();
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x00055C24 File Offset: 0x00053E24
	public void Save(ref Hashtable data)
	{
		data["rewardcachesize"] = this._rewards.Count;
		for (int i = 0; i < this._rewards.Count; i++)
		{
			RewardCache.RewardItem rewardItem = this._rewards[i];
			data["rewardcache" + i.ToString()] = rewardItem.ToHashtable();
		}
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x00055C94 File Offset: 0x00053E94
	public void Load(ref Hashtable data)
	{
		this._rewards.Clear();
		int num = Dot.Integer("rewardcachesize", data, 0);
		for (int i = 0; i < num; i++)
		{
			this._rewards.Add(new RewardCache.RewardItem(Dot.Object("rewardcache" + i.ToString(), data, new Hashtable())));
		}
	}

	// Token: 0x04000C7F RID: 3199
	private Profile _profile;

	// Token: 0x04000C80 RID: 3200
	private List<RewardCache.RewardItem> _rewards;

	// Token: 0x02000206 RID: 518
	public enum RewardType
	{
		// Token: 0x04000C82 RID: 3202
		SoftCurrency,
		// Token: 0x04000C83 RID: 3203
		Xp,
		// Token: 0x04000C84 RID: 3204
		HardCurrency,
		// Token: 0x04000C85 RID: 3205
		Respect
	}

	// Token: 0x02000207 RID: 519
	public class RewardItem
	{
		// Token: 0x06000CD9 RID: 3289 RVA: 0x0000A896 File Offset: 0x00008A96
		public RewardItem(string key, RewardCache.RewardType type, int quantity)
		{
			this._key = key;
			this._type = type;
			this._quantity = quantity;
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00055CFC File Offset: 0x00053EFC
		public RewardItem(Hashtable obj)
		{
			this._key = Dot.String("key", obj, string.Empty);
			this._type = (RewardCache.RewardType)Dot.Integer("type", obj, 0);
			this._quantity = Dot.Integer("num", obj, 0);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00055D4C File Offset: 0x00053F4C
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["key"] = this._key;
			hashtable["type"] = this._type;
			hashtable["num"] = this._quantity;
			return hashtable;
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0000A8B3 File Offset: 0x00008AB3
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x04000C86 RID: 3206
		public string _key;

		// Token: 0x04000C87 RID: 3207
		public RewardCache.RewardType _type;

		// Token: 0x04000C88 RID: 3208
		public int _quantity;
	}
}
