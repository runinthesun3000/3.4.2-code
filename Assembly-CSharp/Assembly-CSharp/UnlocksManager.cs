using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020003D0 RID: 976
public class UnlocksManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x060019E2 RID: 6626 RVA: 0x000115E2 File Offset: 0x0000F7E2
	// (set) Token: 0x060019E3 RID: 6627 RVA: 0x000115E9 File Offset: 0x0000F7E9
	public static UnlocksManager Instance { get; private set; }

	// Token: 0x060019E4 RID: 6628 RVA: 0x000115F1 File Offset: 0x0000F7F1
	private void Awake()
	{
		UnlocksManager.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x060019E5 RID: 6629 RVA: 0x00011609 File Offset: 0x0000F809
	public static void UnlockAll()
	{
		if (UnlocksManager.Instance != null)
		{
			UnlocksManager.Instance._unlockAll = true;
			UnlocksManager instance = UnlocksManager.Instance;
			instance._unlockVersion = SafeInt.op_Increment(instance._unlockVersion);
		}
	}

	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x060019E6 RID: 6630 RVA: 0x00011640 File Offset: 0x0000F840
	public int Version
	{
		get
		{
			return this._unlockVersion;
		}
	}

	// Token: 0x060019E7 RID: 6631 RVA: 0x0001164D File Offset: 0x0000F84D
	public bool IsUnlocked(string id)
	{
		return this._unlockAll || this._unlocks.Contains(id) || this._defaults.Contains(id);
	}

	// Token: 0x060019E8 RID: 6632 RVA: 0x0001167F File Offset: 0x0000F87F
	public List<string> GetUnlocks()
	{
		return this._unlocks;
	}

	// Token: 0x060019E9 RID: 6633 RVA: 0x000AC470 File Offset: 0x000AA670
	public bool AreAnyUnlocked(params string[] ids)
	{
		foreach (string text in ids)
		{
			if (this.IsUnlocked(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x000AC4A8 File Offset: 0x000AA6A8
	public bool AreAllUnlocked(params string[] ids)
	{
		foreach (string text in ids)
		{
			if (!this.IsUnlocked(text))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060019EB RID: 6635 RVA: 0x00011687 File Offset: 0x0000F887
	public void UnlockDefault(string id)
	{
		if (!this._defaults.Contains(id))
		{
			this._defaults.Add(id);
		}
	}

	// Token: 0x060019EC RID: 6636 RVA: 0x000AC4E0 File Offset: 0x000AA6E0
	public Coroutine Unlock(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		if (!this.IsUnlocked(id))
		{
			this._unlocks.Add(id);
			this._unlockVersion = SafeInt.op_Increment(this._unlockVersion);
			if (this._canSave)
			{
				return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
			}
			global::EB.Debug.LogError("Can't save until we have loaded!", new object[0]);
		}
		return null;
	}

	// Token: 0x060019ED RID: 6637 RVA: 0x000AC55C File Offset: 0x000AA75C
	public IEnumerator Save(Id userId, Hashtable data)
	{
		data["values"] = this._unlocks.ToArray();
		yield break;
	}

	// Token: 0x060019EE RID: 6638 RVA: 0x000AC588 File Offset: 0x000AA788
	public IEnumerator Load(Id userId, Hashtable data)
	{
		ArrayList tmp = Dot.Array("values", data, new ArrayList());
		this._unlocks.Clear();
		foreach (object item in tmp)
		{
			string str = item.ToString();
			if (!string.IsNullOrEmpty(str) && !this.IsUnlocked(str))
			{
				global::EB.Debug.LogWarning("adding unlock " + str, new object[0]);
				this._unlocks.Add(str);
			}
		}
		this._unlockVersion = SafeInt.op_Increment(this._unlockVersion);
		this._canSave = true;
		if (DebugSettings.UnlockAll)
		{
			UnlocksManager.UnlockAll();
		}
		yield break;
	}

	// Token: 0x060019EF RID: 6639 RVA: 0x000AC5B4 File Offset: 0x000AA7B4
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x060019F0 RID: 6640 RVA: 0x000116A6 File Offset: 0x0000F8A6
	public string Key
	{
		get
		{
			return "unlocks";
		}
	}

	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x060019F1 RID: 6641 RVA: 0x00006DAA File Offset: 0x00004FAA
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04001C4B RID: 7243
	private List<string> _unlocks = new List<string>();

	// Token: 0x04001C4C RID: 7244
	private List<string> _defaults = new List<string>();

	// Token: 0x04001C4D RID: 7245
	private SafeInt _unlockVersion = 1;

	// Token: 0x04001C4E RID: 7246
	private bool _canSave;

	// Token: 0x04001C4F RID: 7247
	private SafeBool _unlockAll = false;
}
