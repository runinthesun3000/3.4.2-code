using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001B9 RID: 441
	public class InventoryManager : SubSystem
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0000BF03 File Offset: 0x0000A103
		private Hashtable _inventory
		{
			get
			{
				return (this._overrides.Count <= 0 && !this.ForceOverride) ? this._data : this._overrides;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x0000BF32 File Offset: 0x0000A132
		public bool IsOverriden
		{
			get
			{
				return this._overrides.Count > 0 || this.ForceOverride;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0000BF4E File Offset: 0x0000A14E
		public int OverrideCount
		{
			get
			{
				return this._overrides.Count;
			}
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0000BF5B File Offset: 0x0000A15B
		public string GetOverrideItem(int index)
		{
			if (index < this._overrideKeys.Count)
			{
				return this._overrideKeys[index];
			}
			Debug.LogWarning("Warning: index out of range, returning empty string", new object[0]);
			return string.Empty;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00038F74 File Offset: 0x00037174
		public override void Initialize(Config config)
		{
			Debug.LogWarning("Inventory initialize", new object[0]);
			this._config = config.InventoryConfig;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Must provide a valid inventory listener");
			}
			this._api = new InventoryAPI(base.Hub.ApiEndPoint);
			this._used = new Hashtable();
			this._data = new Hashtable();
			this._overrides = new Hashtable();
			this._overrideKeys = new List<string>();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00039008 File Offset: 0x00037208
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0003901C File Offset: 0x0003721C
		public override void Connect()
		{
			Debug.LogWarning("Inventory Connect", new object[0]);
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("inventory", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnSync(0, null, hashtable);
			}
			else
			{
				this.Sync();
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0000BF90 File Offset: 0x0000A190
		public void Override(Hashtable items)
		{
			this._overrides = this.SafeNames(items);
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0000BF9F File Offset: 0x0000A19F
		public void ClearOverride()
		{
			this._overrides.Clear();
			this._overrideKeys.Clear();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0000BFC5 File Offset: 0x0000A1C5
		public void AddOverride(string name, int count)
		{
			name = this.SafeName(name);
			this._overrides[name] = count;
			this.AddOverrideKey(name);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0000BFE9 File Offset: 0x0000A1E9
		public void AddOverrideKey(string key)
		{
			this._overrideKeys.Add(key);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0000BFF7 File Offset: 0x0000A1F7
		public void ClearOverrideKeys()
		{
			this._overrideKeys.Clear();
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0000C004 File Offset: 0x0000A204
		public void SinglePlayerClearUsedInventory()
		{
			this._used.Clear();
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00039078 File Offset: 0x00037278
		public bool IsEmpty()
		{
			if (this.EverythingFree)
			{
				return false;
			}
			foreach (object obj in this._inventory.Keys)
			{
				string text = (string)obj;
				if (this.GetCount(text) > 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00039100 File Offset: 0x00037300
		public int GetCount(string item)
		{
			item = this.SafeName(item);
			int num = Dot.Integer(item, this._inventory, 0);
			int num2 = Dot.Integer(item, this._used, 0);
			return Mathf.Max(0, num - num2);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0003913C File Offset: 0x0003733C
		public int AddItem(string item, int quantity)
		{
			Hashtable hashtable = new Hashtable { { item, quantity } };
			return this.AddItems(hashtable);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00039168 File Offset: 0x00037368
		public int UseItem(string item, int quantity)
		{
			Hashtable hashtable = new Hashtable { { item, quantity } };
			return this.UseItems(hashtable);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0000C011 File Offset: 0x0000A211
		public int UseItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Use(items, new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00039194 File Offset: 0x00037394
		public bool UseInGame(string item, int quantity)
		{
			item = this.SafeName(item);
			if (this.GetCount(item) >= quantity)
			{
				int num = Dot.Integer(item, this._used, 0);
				num += quantity;
				this._used[item] = num;
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game != null)
				{
					base.Hub.GameManager.Game.SendGameCommand(0U, "use", new Hashtable { { item, quantity } });
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0000C034 File Offset: 0x0000A234
		public int AddItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00039234 File Offset: 0x00037434
		public int PurchaseItems(Hashtable items, int cost)
		{
			items = this.SafeNames(items);
			if (cost > 0)
			{
				return this._api.Purchase(items, cost, new Action<int, string, Hashtable>(this.OnPurchase));
			}
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00039284 File Offset: 0x00037484
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (InventoryManager.<>f__switch$map6 == null)
				{
					InventoryManager.<>f__switch$map6 = new Dictionary<string, int>(1) { { "sync", 0 } };
				}
				int num;
				if (InventoryManager.<>f__switch$map6.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Debug.Log("recieved sync notification", new object[0]);
						this.Sync();
					}
				}
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0000C057 File Offset: 0x0000A257
		public int Sync()
		{
			Debug.LogWarning("Sync", new object[0]);
			return this._api.Sync(new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0000C080 File Offset: 0x0000A280
		public Coroutine Wait(int requestId)
		{
			return this._api.Wait(requestId);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x000392FC File Offset: 0x000374FC
		private void OnPurchase(int transId, string err, Hashtable data)
		{
			if (err == "nsf")
			{
				this._config.Listener.OnInventoryPurchaseFailed(transId);
				return;
			}
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			Hashtable hashtable = Dot.Object("__wallet", data, null);
			if (hashtable != null)
			{
				base.Hub.WalletManager.StoreBalance(hashtable);
				data.Remove("__wallet");
			}
			else
			{
				base.Hub.WalletManager.Fetch();
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00039408 File Offset: 0x00037608
		private void OnAdd(int transId, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x000394A8 File Offset: 0x000376A8
		private void OnSync(int transId, string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				Debug.LogWarning("OnSync", new object[0]);
				base.State = SubSystemState.Connected;
				if (data == null)
				{
					Debug.LogWarning("data is null", new object[0]);
					this._data = new Hashtable();
					if (this._config.StartingInventory.Count > 0)
					{
						Debug.Log("initializing inventory", new object[0]);
						this.AddItems(this._config.StartingInventory);
					}
				}
				else
				{
					Debug.LogWarning("data is not null", new object[0]);
					Debug.Log("_data.Count is " + data.Count, new object[0]);
					foreach (object obj in data)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						Debug.Log("Entry: " + dictionaryEntry.Key.ToString() + " : " + dictionaryEntry.Value.ToString(), new object[0]);
					}
					this._data = this.SafeNames(data);
				}
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game == null)
				{
					this._used.Clear();
				}
				this._config.Listener.OnInventorySynced(transId);
				return;
			}
			if (err == "nsf")
			{
				return;
			}
			base.FatalError(err);
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0000C08E File Offset: 0x0000A28E
		public string SafeName(string src)
		{
			return StringUtil.SafeKey(src);
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00039648 File Offset: 0x00037848
		private Hashtable SafeNames(Hashtable src)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in src)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				hashtable[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			return hashtable;
		}

		// Token: 0x04000788 RID: 1928
		private InventoryConfig _config;

		// Token: 0x04000789 RID: 1929
		private InventoryAPI _api;

		// Token: 0x0400078A RID: 1930
		private Hashtable _data;

		// Token: 0x0400078B RID: 1931
		private Hashtable _used;

		// Token: 0x0400078C RID: 1932
		private Hashtable _overrides;

		// Token: 0x0400078D RID: 1933
		public bool ForceOverride;

		// Token: 0x0400078E RID: 1934
		public bool EverythingFree;

		// Token: 0x0400078F RID: 1935
		private List<string> _overrideKeys;
	}
}
