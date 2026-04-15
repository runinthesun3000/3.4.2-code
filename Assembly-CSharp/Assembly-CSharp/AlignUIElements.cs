using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200039F RID: 927
[ExecuteInEditMode]
public class AlignUIElements : MonoBehaviour
{
	// Token: 0x060018C1 RID: 6337 RVA: 0x000108BC File Offset: 0x0000EABC
	private void Awake()
	{
		this.Reposition();
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x000A767C File Offset: 0x000A587C
	private void Update()
	{
		if (!Application.isPlaying)
		{
			this.Reposition();
		}
		else
		{
			bool flag = false;
			foreach (AlignUIElements.AlignedObject alignedObject in this.alignedObjects)
			{
				if (alignedObject.widget != null && alignedObject.widget.HasChanged())
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.Reposition();
			}
		}
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x000A7718 File Offset: 0x000A5918
	private float GetPixelSize(AlignUIElements.AlignedObject obj, AlignUIElements.Direction dir)
	{
		float num;
		if (obj.widget is UILabel)
		{
			UILabel uilabel = obj.widget as UILabel;
			Vector2 labelTextSize = UIUtils.GetLabelTextSize(uilabel, true);
			num = ((dir != AlignUIElements.Direction.Horizontal) ? labelTextSize.y : labelTextSize.x);
		}
		else
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(obj.container.transform, obj.widget.transform);
			float num2 = ((dir != AlignUIElements.Direction.Horizontal) ? bounds.min.y : bounds.min.x);
			float num3 = ((dir != AlignUIElements.Direction.Horizontal) ? bounds.max.y : bounds.max.x);
			num = Mathf.Abs(num3 - num2);
		}
		return num;
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x000A77F0 File Offset: 0x000A59F0
	public void Reposition()
	{
		if (this.alignedObjects == null)
		{
			return;
		}
		float num = 0f;
		foreach (AlignUIElements.AlignedObject alignedObject in this.alignedObjects)
		{
			if (alignedObject != null && alignedObject.widget != null && alignedObject.container != null && alignedObject.container.activeInHierarchy)
			{
				float pixelSize = this.GetPixelSize(alignedObject, this.alignmentDirection);
				num += pixelSize;
				num += ((!alignedObject.overrideOffset) ? this.defaultOffset : alignedObject.customOffset);
			}
		}
		float num2 = 1f;
		switch (this.alignment)
		{
		case AlignUIElements.Alignment.Decreasing:
			num2 = 1f;
			break;
		case AlignUIElements.Alignment.Centered:
			num2 = 0.5f;
			break;
		case AlignUIElements.Alignment.Increasing:
			num2 = 0f;
			break;
		default:
			global::UnityEngine.Debug.LogError("Unhandled Alignment!");
			break;
		}
		float num3 = ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (num * num2) : (-num * num2));
		foreach (AlignUIElements.AlignedObject alignedObject2 in this.alignedObjects)
		{
			if (alignedObject2 != null && alignedObject2.widget != null && alignedObject2.container != null && alignedObject2.container.activeInHierarchy)
			{
				Vector3 localPosition = alignedObject2.container.transform.localPosition;
				if (this.alignmentDirection == AlignUIElements.Direction.Horizontal)
				{
					localPosition.x = num3;
				}
				else
				{
					localPosition.y = num3;
				}
				alignedObject2.container.transform.localPosition = localPosition;
				float pixelSize2 = this.GetPixelSize(alignedObject2, this.alignmentDirection);
				num3 += ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (-pixelSize2) : pixelSize2);
				float num4 = ((!alignedObject2.overrideOffset) ? this.defaultOffset : alignedObject2.customOffset);
				num3 += ((this.alignmentDirection != AlignUIElements.Direction.Horizontal) ? (-num4) : num4);
			}
		}
	}

	// Token: 0x04001AEE RID: 6894
	public AlignUIElements.Direction alignmentDirection;

	// Token: 0x04001AEF RID: 6895
	public AlignUIElements.Alignment alignment = AlignUIElements.Alignment.Centered;

	// Token: 0x04001AF0 RID: 6896
	public List<AlignUIElements.AlignedObject> alignedObjects;

	// Token: 0x04001AF1 RID: 6897
	public float defaultOffset;

	// Token: 0x020003A0 RID: 928
	public enum Direction
	{
		// Token: 0x04001AF3 RID: 6899
		Vertical,
		// Token: 0x04001AF4 RID: 6900
		Horizontal
	}

	// Token: 0x020003A1 RID: 929
	public enum Alignment
	{
		// Token: 0x04001AF6 RID: 6902
		Decreasing,
		// Token: 0x04001AF7 RID: 6903
		Centered,
		// Token: 0x04001AF8 RID: 6904
		Increasing
	}

	// Token: 0x020003A2 RID: 930
	[global::System.Serializable]
	public class AlignedObject
	{
		// Token: 0x04001AF9 RID: 6905
		public GameObject container;

		// Token: 0x04001AFA RID: 6906
		public UIWidget widget;

		// Token: 0x04001AFB RID: 6907
		public bool overrideOffset;

		// Token: 0x04001AFC RID: 6908
		public float customOffset;
	}
}
