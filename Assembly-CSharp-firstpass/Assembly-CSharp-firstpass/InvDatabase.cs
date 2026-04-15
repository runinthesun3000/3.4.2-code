using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000220 RID: 544
[AddComponentMenu("NGUI/Examples/Item Database")]
[ExecuteInEditMode]
public class InvDatabase : MonoBehaviour
{
	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0000DEBD File Offset: 0x0000C0BD
	public static InvDatabase[] list
	{
		get
		{
			if (InvDatabase.mIsDirty)
			{
				InvDatabase.mIsDirty = false;
				InvDatabase.mList = global::UnityEngine.Object.FindSceneObjectsOfType(typeof(InvDatabase)) as InvDatabase[];
			}
			return InvDatabase.mList;
		}
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x0000DEB5 File Offset: 0x0000C0B5
	private void OnEnable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x0000DEB5 File Offset: 0x0000C0B5
	private void OnDisable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x00041AEC File Offset: 0x0003FCEC
	private InvBaseItem GetItem(int id16)
	{
		int i = 0;
		int count = this.items.Count;
		while (i < count)
		{
			InvBaseItem invBaseItem = this.items[i];
			if (invBaseItem.id16 == id16)
			{
				return invBaseItem;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x00041B34 File Offset: 0x0003FD34
	private static InvDatabase GetDatabase(int dbID)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.databaseID == dbID)
			{
				return invDatabase;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x00041B74 File Offset: 0x0003FD74
	public static InvBaseItem FindByID(int id32)
	{
		InvDatabase database = InvDatabase.GetDatabase(id32 >> 16);
		return (!(database != null)) ? null : database.GetItem(id32 & 65535);
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x00041BAC File Offset: 0x0003FDAC
	public static InvBaseItem FindByName(string exact)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			int j = 0;
			int count = invDatabase.items.Count;
			while (j < count)
			{
				InvBaseItem invBaseItem = invDatabase.items[j];
				if (invBaseItem.name == exact)
				{
					return invBaseItem;
				}
				j++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x00041C20 File Offset: 0x0003FE20
	public static int FindItemID(InvBaseItem item)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.items.Contains(item))
			{
				return (invDatabase.databaseID << 16) | item.id16;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x0400097E RID: 2430
	private static InvDatabase[] mList;

	// Token: 0x0400097F RID: 2431
	private static bool mIsDirty = true;

	// Token: 0x04000980 RID: 2432
	public int databaseID;

	// Token: 0x04000981 RID: 2433
	public List<InvBaseItem> items = new List<InvBaseItem>();

	// Token: 0x04000982 RID: 2434
	public UIAtlas iconAtlas;
}
