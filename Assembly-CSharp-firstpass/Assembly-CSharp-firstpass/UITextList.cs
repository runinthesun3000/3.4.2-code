using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020002C9 RID: 713
[AddComponentMenu("NGUI/UI/Text List")]
public class UITextList : MonoBehaviour
{
	// Token: 0x06001279 RID: 4729 RVA: 0x00011138 File Offset: 0x0000F338
	public void Clear()
	{
		this.mParagraphs.Clear();
		this.UpdateVisibleText();
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0001114B File Offset: 0x0000F34B
	public void Add(string text)
	{
		this.Add(text, true);
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x00058D88 File Offset: 0x00056F88
	protected void Add(string text, bool updateVisible)
	{
		UITextList.Paragraph paragraph;
		if (this.mParagraphs.Count < this.maxEntries)
		{
			paragraph = new UITextList.Paragraph();
		}
		else
		{
			paragraph = this.mParagraphs[0];
			this.mParagraphs.RemoveAt(0);
		}
		paragraph.text = text;
		this.mParagraphs.Add(paragraph);
		if (this.textLabel != null && this.textLabel.font != null)
		{
			paragraph.lines = this.textLabel.font.WrapText(paragraph.text, this.maxWidth / this.textLabel.transform.localScale.y, this.textLabel.maxLineCount, this.textLabel.supportEncoding, this.textLabel.symbolStyle).Split(this.mSeparator);
			this.mTotalLines = 0;
			int i = 0;
			int count = this.mParagraphs.Count;
			while (i < count)
			{
				this.mTotalLines += this.mParagraphs[i].lines.Length;
				i++;
			}
		}
		if (updateVisible)
		{
			this.UpdateVisibleText();
		}
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x00058EC4 File Offset: 0x000570C4
	private void Awake()
	{
		if (this.textLabel == null)
		{
			this.textLabel = base.GetComponentInChildren<UILabel>();
		}
		if (this.textLabel != null)
		{
			this.textLabel.lineWidth = 0;
		}
		Collider collider = base.collider;
		if (collider != null)
		{
			if (this.maxHeight <= 0f)
			{
				this.maxHeight = collider.bounds.size.y / base.transform.lossyScale.y;
			}
			if (this.maxWidth <= 0f)
			{
				this.maxWidth = collider.bounds.size.x / base.transform.lossyScale.x;
			}
		}
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x00011155 File Offset: 0x0000F355
	private void OnSelect(bool selected)
	{
		this.mSelected = selected;
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x00058FA4 File Offset: 0x000571A4
	protected void UpdateVisibleText()
	{
		if (this.textLabel != null)
		{
			UIFontBase font = this.textLabel.font;
			if (font != null)
			{
				int num = 0;
				int num2 = ((this.maxHeight <= 0f) ? 100000 : Mathf.FloorToInt(this.maxHeight / this.textLabel.cachedTransform.localScale.y));
				int num3 = Mathf.RoundToInt(this.mScroll);
				if (num2 + num3 > this.mTotalLines)
				{
					num3 = Mathf.Max(0, this.mTotalLines - num2);
					this.mScroll = (float)num3;
				}
				if (this.style == UITextList.Style.Chat)
				{
					num3 = Mathf.Max(0, this.mTotalLines - num2 - num3);
				}
				StringBuilder stringBuilder = new StringBuilder();
				int i = 0;
				int count = this.mParagraphs.Count;
				while (i < count)
				{
					UITextList.Paragraph paragraph = this.mParagraphs[i];
					int j = 0;
					int num4 = paragraph.lines.Length;
					while (j < num4)
					{
						string text = paragraph.lines[j];
						if (num3 > 0)
						{
							num3--;
						}
						else
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append("\n");
							}
							stringBuilder.Append(text);
							num++;
							if (num >= num2)
							{
								break;
							}
						}
						j++;
					}
					if (num >= num2)
					{
						break;
					}
					i++;
				}
				this.textLabel.text = stringBuilder.ToString();
			}
		}
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x00059134 File Offset: 0x00057334
	private void OnScroll(float val)
	{
		if (this.mSelected && this.supportScrollWheel)
		{
			val *= ((this.style != UITextList.Style.Chat) ? (-10f) : 10f);
			this.mScroll = Mathf.Max(0f, this.mScroll + val);
			this.UpdateVisibleText();
		}
	}

	// Token: 0x04000D45 RID: 3397
	public UITextList.Style style;

	// Token: 0x04000D46 RID: 3398
	public UILabel textLabel;

	// Token: 0x04000D47 RID: 3399
	public float maxWidth;

	// Token: 0x04000D48 RID: 3400
	public float maxHeight;

	// Token: 0x04000D49 RID: 3401
	public int maxEntries = 50;

	// Token: 0x04000D4A RID: 3402
	public bool supportScrollWheel = true;

	// Token: 0x04000D4B RID: 3403
	protected char[] mSeparator = new char[] { '\n' };

	// Token: 0x04000D4C RID: 3404
	protected List<UITextList.Paragraph> mParagraphs = new List<UITextList.Paragraph>();

	// Token: 0x04000D4D RID: 3405
	protected float mScroll;

	// Token: 0x04000D4E RID: 3406
	protected bool mSelected;

	// Token: 0x04000D4F RID: 3407
	protected int mTotalLines;

	// Token: 0x020002CA RID: 714
	public enum Style
	{
		// Token: 0x04000D51 RID: 3409
		Text,
		// Token: 0x04000D52 RID: 3410
		Chat
	}

	// Token: 0x020002CB RID: 715
	protected class Paragraph
	{
		// Token: 0x04000D53 RID: 3411
		public string text;

		// Token: 0x04000D54 RID: 3412
		public string[] lines;
	}
}
