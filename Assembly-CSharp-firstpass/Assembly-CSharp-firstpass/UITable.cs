using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200026D RID: 621
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : MonoBehaviour
{
	// Token: 0x06000FBD RID: 4029 RVA: 0x0000EE1C File Offset: 0x0000D01C
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x06000FBE RID: 4030 RVA: 0x00049204 File Offset: 0x00047404
	public List<Transform> children
	{
		get
		{
			if (this.mChildren.Count == 0)
			{
				Transform transform = base.transform;
				this.mChildren.Clear();
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (child && child.gameObject && (!this.hideInactive || NGUITools.GetActive(child.gameObject)))
					{
						this.mChildren.Add(child);
					}
				}
				if (this.sorted)
				{
					this.mChildren.Sort(new Comparison<Transform>(UITable.SortByName));
				}
			}
			return this.mChildren;
		}
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x000492BC File Offset: 0x000474BC
	private void RepositionVariableSize(List<Transform> children)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = ((this.columns <= 0) ? 1 : (children.Count / this.columns + 1));
		int num4 = ((this.columns <= 0) ? children.Count : this.columns);
		Bounds[,] array = new Bounds[num3, num4];
		Bounds[] array2 = new Bounds[num4];
		Bounds[] array3 = new Bounds[num3];
		int num5 = 0;
		int num6 = 0;
		int i = 0;
		int count = children.Count;
		while (i < count)
		{
			Transform transform = children[i];
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform);
			Vector3 localScale = transform.localScale;
			bounds.min = Vector3.Scale(bounds.min, localScale);
			bounds.max = Vector3.Scale(bounds.max, localScale);
			array[num6, num5] = bounds;
			array2[num5].Encapsulate(bounds);
			array3[num6].Encapsulate(bounds);
			if (++num5 >= this.columns && this.columns > 0)
			{
				num5 = 0;
				num6++;
			}
			i++;
		}
		num5 = 0;
		num6 = 0;
		int j = 0;
		int count2 = children.Count;
		while (j < count2)
		{
			Transform transform2 = children[j];
			Bounds bounds2 = array[num6, num5];
			Bounds bounds3 = array2[num5];
			Bounds bounds4 = array3[num6];
			Vector3 localPosition = transform2.localPosition;
			localPosition.x = num + bounds2.extents.x - bounds2.center.x;
			localPosition.x += bounds2.min.x - bounds3.min.x + this.padding.x;
			if (this.direction == UITable.Direction.Down)
			{
				localPosition.y = -num2 - bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - this.padding.y;
			}
			else
			{
				localPosition.y = num2 + bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - this.padding.y;
			}
			num += bounds3.max.x - bounds3.min.x + this.padding.x * 2f;
			transform2.localPosition = localPosition;
			if (++num5 >= this.columns && this.columns > 0)
			{
				num5 = 0;
				num6++;
				num = 0f;
				num2 += bounds4.size.y + this.padding.y * 2f;
			}
			j++;
		}
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x00049674 File Offset: 0x00047874
	public void Reposition()
	{
		if (this.mStarted)
		{
			Transform transform = base.transform;
			this.mChildren.Clear();
			List<Transform> children = this.children;
			if (children.Count > 0)
			{
				this.RepositionVariableSize(children);
			}
			if (this.mDrag != null)
			{
				this.mDrag.UpdateScrollbars(true);
				this.mDrag.RestrictWithinBounds(true);
			}
			else if (this.mPanel != null)
			{
				this.mPanel.ConstrainTargetToBounds(transform, true);
			}
			if (this.onReposition != null)
			{
				this.onReposition();
			}
		}
		else
		{
			this.repositionNow = true;
		}
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x0000F263 File Offset: 0x0000D463
	private void Start()
	{
		this.mStarted = true;
		if (this.keepWithinPanel)
		{
			this.mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
			this.mDrag = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		}
		this.Reposition();
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x0000F29F File Offset: 0x0000D49F
	private void LateUpdate()
	{
		if (this.repositionNow)
		{
			this.repositionNow = false;
			this.Reposition();
		}
	}

	// Token: 0x04000B14 RID: 2836
	public int columns;

	// Token: 0x04000B15 RID: 2837
	public UITable.Direction direction;

	// Token: 0x04000B16 RID: 2838
	public Vector2 padding = Vector2.zero;

	// Token: 0x04000B17 RID: 2839
	public bool sorted;

	// Token: 0x04000B18 RID: 2840
	public bool hideInactive = true;

	// Token: 0x04000B19 RID: 2841
	public bool repositionNow;

	// Token: 0x04000B1A RID: 2842
	public bool keepWithinPanel;

	// Token: 0x04000B1B RID: 2843
	public UITable.OnReposition onReposition;

	// Token: 0x04000B1C RID: 2844
	private UIPanel mPanel;

	// Token: 0x04000B1D RID: 2845
	private UIDraggablePanel mDrag;

	// Token: 0x04000B1E RID: 2846
	private bool mStarted;

	// Token: 0x04000B1F RID: 2847
	private List<Transform> mChildren = new List<Transform>();

	// Token: 0x0200026E RID: 622
	public enum Direction
	{
		// Token: 0x04000B21 RID: 2849
		Down,
		// Token: 0x04000B22 RID: 2850
		Up
	}

	// Token: 0x0200026F RID: 623
	// (Invoke) Token: 0x06000FC4 RID: 4036
	public delegate void OnReposition();
}
