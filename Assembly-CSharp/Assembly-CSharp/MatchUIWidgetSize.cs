using System;
using EB;
using UnityEngine;

// Token: 0x020003BA RID: 954
[ExecuteInEditMode]
public class MatchUIWidgetSize : MonoBehaviour
{
	// Token: 0x06001948 RID: 6472 RVA: 0x00010F11 File Offset: 0x0000F111
	private void Awake()
	{
		if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
		{
			this.resizeMe = base.GetComponent<UIWidget>();
		}
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x000A9D8C File Offset: 0x000A7F8C
	private void Update()
	{
		if (!Application.isPlaying && this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
		{
			this.resizeMe = base.GetComponent<UIWidget>();
		}
		if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget && this.resizeMe == null)
		{
			return;
		}
		if (this.widgetToMatch == null)
		{
			return;
		}
		if (this.widgetToMatch != this.prevWidgetToMatch)
		{
			this.prevWidgetToMatch = this.widgetToMatch;
			if (this.widgetToMatch is UILabel)
			{
				this.labelToMatch = this.widgetToMatch as UILabel;
			}
			else
			{
				this.labelToMatch = null;
			}
			this.Resize();
		}
		else if (this.widgetToMatch.HasChanged() || !Application.isPlaying)
		{
			this.Resize();
		}
		else if (this.labelToMatch != null && this.lastMatchedText != this.labelToMatch.text)
		{
			this.lastMatchedText = this.labelToMatch.text;
			this.Resize();
		}
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x00010F2A File Offset: 0x0000F12A
	public void Resize()
	{
		if (this.labelToMatch != null)
		{
			this.ResizeToMatchLabel();
		}
		else
		{
			this.ResizeToMatchWidget();
		}
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x000A9EAC File Offset: 0x000A80AC
	private int GetHeight(UIWidget w)
	{
		float num = 0f;
		if (w != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform, w.cachedTransform);
			num = bounds.max.y - bounds.min.y;
		}
		return Mathf.RoundToInt(num);
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x000A9EAC File Offset: 0x000A80AC
	private int GetWidth(UIWidget w)
	{
		float num = 0f;
		if (w != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform, w.cachedTransform);
			num = bounds.max.y - bounds.min.y;
		}
		return Mathf.RoundToInt(num);
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x000A9F04 File Offset: 0x000A8104
	private void ResizeToMatchWidget()
	{
		if (this.resizeMe != null && this.widgetToMatch != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this.resizeMe.cachedTransform, this.widgetToMatch.cachedTransform);
			Vector2 vector = new Vector2(bounds.max.x - bounds.min.x, bounds.max.y - bounds.min.y);
			this.ResizeToMatch(vector);
		}
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x000A9FA0 File Offset: 0x000A81A0
	private void ResizeToMatchLabel()
	{
		Vector2 labelTextSize = UIUtils.GetLabelTextSize(this.labelToMatch, true);
		this.ResizeToMatch(labelTextSize);
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x000A9FC4 File Offset: 0x000A81C4
	private void ResizeToMatch(Vector2 targetSize)
	{
		if (this.matchDirection == MatchUIWidgetSize.MatchDirection.Vertical)
		{
			int num = Mathf.RoundToInt(targetSize.y);
			if (this.minSize > 0)
			{
				num = Mathf.Max(this.minSize, num);
			}
			if (this.maxSize > 0)
			{
				num = Mathf.Min(this.maxSize, num);
			}
			if (this.tileSize > 1)
			{
				num += this.tileSize - num % this.tileSize;
			}
			num += this.offset;
			int num2;
			if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
			{
				num2 = this.GetHeight(this.resizeMe);
			}
			else
			{
				num2 = Mathf.RoundToInt(base.transform.localScale.y);
			}
			if (num2 != num)
			{
				if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
				{
					Vector3 localScale = this.resizeMe.cachedTransform.localScale;
					localScale.y = (float)num;
					this.resizeMe.cachedTransform.localScale = localScale;
				}
				else
				{
					Vector3 localScale2 = base.transform.localScale;
					localScale2.y = (float)num;
					base.transform.localScale = localScale2;
				}
			}
		}
		else
		{
			int num3 = Mathf.RoundToInt(targetSize.x);
			if (this.minSize > 0)
			{
				num3 = Mathf.Max(this.minSize, num3);
			}
			if (this.maxSize > 0)
			{
				num3 = Mathf.Min(this.maxSize, num3);
			}
			if (this.tileSize > 1)
			{
				num3 += this.tileSize - num3 % this.tileSize;
			}
			num3 += this.offset;
			int num4;
			if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
			{
				num4 = this.GetWidth(this.resizeMe);
			}
			else
			{
				num4 = Mathf.RoundToInt(base.transform.localScale.x);
			}
			if (num4 != num3)
			{
				if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
				{
					Vector3 localScale3 = this.resizeMe.cachedTransform.localScale;
					localScale3.x = (float)num3;
					this.resizeMe.cachedTransform.localScale = localScale3;
				}
				else
				{
					Vector3 localScale4 = base.transform.localScale;
					localScale4.x = (float)num3;
					base.transform.localScale = localScale4;
				}
			}
		}
	}

	// Token: 0x04001BAB RID: 7083
	public UIWidget widgetToMatch;

	// Token: 0x04001BAC RID: 7084
	public MatchUIWidgetSize.MatchDirection matchDirection;

	// Token: 0x04001BAD RID: 7085
	public MatchUIWidgetSize.WhatToResize whatToResize;

	// Token: 0x04001BAE RID: 7086
	public int offset;

	// Token: 0x04001BAF RID: 7087
	public int minSize;

	// Token: 0x04001BB0 RID: 7088
	public int maxSize;

	// Token: 0x04001BB1 RID: 7089
	public int tileSize;

	// Token: 0x04001BB2 RID: 7090
	private UIWidget prevWidgetToMatch;

	// Token: 0x04001BB3 RID: 7091
	private UILabel labelToMatch;

	// Token: 0x04001BB4 RID: 7092
	private UIWidget resizeMe;

	// Token: 0x04001BB5 RID: 7093
	private string lastMatchedText = string.Empty;

	// Token: 0x020003BB RID: 955
	public enum MatchDirection
	{
		// Token: 0x04001BB7 RID: 7095
		Horizontal,
		// Token: 0x04001BB8 RID: 7096
		Vertical
	}

	// Token: 0x020003BC RID: 956
	public enum WhatToResize
	{
		// Token: 0x04001BBA RID: 7098
		UIWidget,
		// Token: 0x04001BBB RID: 7099
		Transform
	}
}
