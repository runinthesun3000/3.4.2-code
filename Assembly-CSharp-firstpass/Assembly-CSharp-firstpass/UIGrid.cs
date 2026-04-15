using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200025A RID: 602
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : MonoBehaviour
{
	// Token: 0x06000F53 RID: 3923 RVA: 0x0000EDF3 File Offset: 0x0000CFF3
	private void Start()
	{
		this.mStarted = true;
		this.Reposition();
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x0000EE02 File Offset: 0x0000D002
	private void Update()
	{
		if (this.repositionNow)
		{
			this.repositionNow = false;
			this.Reposition();
		}
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x0000EE1C File Offset: 0x0000D01C
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x00046A04 File Offset: 0x00044C04
	public void Reposition()
	{
		if (!this.mStarted)
		{
			this.repositionNow = true;
			return;
		}
		Transform transform = base.transform;
		int num = 0;
		int num2 = 0;
		if (this.sorted)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child && (!this.hideInactive || NGUITools.GetActive(child.gameObject)))
				{
					list.Add(child);
				}
			}
			list.Sort(new Comparison<Transform>(UIGrid.SortByName));
			int j = 0;
			int count = list.Count;
			while (j < count)
			{
				Transform transform2 = list[j];
				if (NGUITools.GetActive(transform2.gameObject) || !this.hideInactive)
				{
					float z = transform2.localPosition.z;
					transform2.localPosition = ((this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
				j++;
			}
		}
		else
		{
			for (int k = 0; k < transform.childCount; k++)
			{
				Transform child2 = transform.GetChild(k);
				if (NGUITools.GetActive(child2.gameObject) || !this.hideInactive)
				{
					float z2 = child2.localPosition.z;
					child2.localPosition = ((this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z2) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z2));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
			}
		}
		UIDraggablePanel uidraggablePanel = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		if (uidraggablePanel != null)
		{
			uidraggablePanel.UpdateScrollbars(true);
		}
	}

	// Token: 0x04000AAE RID: 2734
	public UIGrid.Arrangement arrangement;

	// Token: 0x04000AAF RID: 2735
	public int maxPerLine;

	// Token: 0x04000AB0 RID: 2736
	public float cellWidth = 200f;

	// Token: 0x04000AB1 RID: 2737
	public float cellHeight = 200f;

	// Token: 0x04000AB2 RID: 2738
	public bool repositionNow;

	// Token: 0x04000AB3 RID: 2739
	public bool sorted;

	// Token: 0x04000AB4 RID: 2740
	public bool hideInactive = true;

	// Token: 0x04000AB5 RID: 2741
	private bool mStarted;

	// Token: 0x0200025B RID: 603
	public enum Arrangement
	{
		// Token: 0x04000AB7 RID: 2743
		Horizontal,
		// Token: 0x04000AB8 RID: 2744
		Vertical
	}
}
