using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000045 RID: 69
public class PrefabPointer : MonoBehaviour
{
	// Token: 0x06000257 RID: 599 RVA: 0x000068AE File Offset: 0x00004AAE
	public void Awake()
	{
		PrefabPointer.BuildPrefabPointers(false);
		this.BuildGUIDIfNecessary();
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0001BAD8 File Offset: 0x00019CD8
	public static void BuildPrefabPointers(bool ForceRebuild)
	{
		if (ForceRebuild || PrefabPointer.s_PrefabPointers == null)
		{
			global::UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(PrefabPointer));
			global::UnityEngine.Object[] array2 = global::UnityEngine.Object.FindObjectsOfType(typeof(PrefabPointer));
			foreach (global::UnityEngine.Object @object in array)
			{
				if (Array.IndexOf<global::UnityEngine.Object>(array2, @object) < 0)
				{
					PrefabPointer prefabPointer = @object as PrefabPointer;
					prefabPointer.BuildGUIDIfNecessary();
				}
			}
		}
	}

	// Token: 0x06000259 RID: 601 RVA: 0x000068BC File Offset: 0x00004ABC
	public static void BuildPrefabPointers()
	{
		PrefabPointer.BuildPrefabPointers(false);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0001BB58 File Offset: 0x00019D58
	public GameObject GetPrefab()
	{
		if (null == this.m_Prefab)
		{
			PrefabPointer.BuildPrefabPointers(false);
			foreach (global::UnityEngine.Object @object in PrefabPointer.s_PrefabPointers)
			{
				PrefabPointer prefabPointer = @object as PrefabPointer;
				if (this.Is(prefabPointer))
				{
					this.m_Prefab = prefabPointer.gameObject;
					break;
				}
			}
		}
		return this.m_Prefab;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000068C4 File Offset: 0x00004AC4
	public bool Is(PrefabPointer TestPrefabPointer)
	{
		if (null == TestPrefabPointer)
		{
			return false;
		}
		this.BuildGUIDIfNecessary();
		TestPrefabPointer.BuildGUIDIfNecessary();
		return this.m_GUID == TestPrefabPointer.m_GUID;
	}

	// Token: 0x0600025C RID: 604 RVA: 0x000068F1 File Offset: 0x00004AF1
	public void GenerateGUID()
	{
		this.m_GUID = Guid.NewGuid();
		this.m_GUIDSerialized = this.m_GUID.ToString();
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0000690F File Offset: 0x00004B0F
	public string GetGUIDAsString()
	{
		this.BuildGUIDIfNecessary();
		return this.m_GUID.ToString();
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00006922 File Offset: 0x00004B22
	public bool IsGUIDEmpty()
	{
		this.BuildGUIDIfNecessary();
		return this.m_GUID == Guid.Empty;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000693A File Offset: 0x00004B3A
	private void BuildGUIDIfNecessary()
	{
		if (Guid.Empty == this.m_GUID)
		{
			this.m_GUID = new Guid(this.m_GUIDSerialized);
		}
	}

	// Token: 0x040001BE RID: 446
	[SerializeField]
	private string m_GUIDSerialized = Guid.Empty.ToString();

	// Token: 0x040001BF RID: 447
	private Guid m_GUID;

	// Token: 0x040001C0 RID: 448
	private GameObject m_Prefab;

	// Token: 0x040001C1 RID: 449
	private static IEnumerable<global::UnityEngine.Object> s_PrefabPointers;
}
