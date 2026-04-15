using System;
using System.Collections.Generic;

// Token: 0x02000277 RID: 631
[Serializable]
public class BMGlyph
{
	// Token: 0x06000FEA RID: 4074 RVA: 0x00049F38 File Offset: 0x00048138
	public int GetKerning(int previousChar)
	{
		if (this.kerning != null)
		{
			int i = 0;
			int count = this.kerning.Count;
			while (i < count)
			{
				if (this.kerning[i] == previousChar)
				{
					return this.kerning[i + 1];
				}
				i += 2;
			}
		}
		return 0;
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x00049F90 File Offset: 0x00048190
	public void SetKerning(int previousChar, int amount)
	{
		if (this.kerning == null)
		{
			this.kerning = new List<int>();
		}
		for (int i = 0; i < this.kerning.Count; i += 2)
		{
			if (this.kerning[i] == previousChar)
			{
				this.kerning[i + 1] = amount;
				return;
			}
		}
		this.kerning.Add(previousChar);
		this.kerning.Add(amount);
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x0004A00C File Offset: 0x0004820C
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		int num = this.x + this.width;
		int num2 = this.y + this.height;
		if (this.x < xMin)
		{
			int num3 = xMin - this.x;
			this.x += num3;
			this.width -= num3;
			this.offsetX += num3;
		}
		if (this.y < yMin)
		{
			int num4 = yMin - this.y;
			this.y += num4;
			this.height -= num4;
			this.offsetY += num4;
		}
		if (num > xMax)
		{
			this.width -= num - xMax;
		}
		if (num2 > yMax)
		{
			this.height -= num2 - yMax;
		}
	}

	// Token: 0x04000B4D RID: 2893
	public int index;

	// Token: 0x04000B4E RID: 2894
	public int x;

	// Token: 0x04000B4F RID: 2895
	public int y;

	// Token: 0x04000B50 RID: 2896
	public int width;

	// Token: 0x04000B51 RID: 2897
	public int height;

	// Token: 0x04000B52 RID: 2898
	public int offsetX;

	// Token: 0x04000B53 RID: 2899
	public int offsetY;

	// Token: 0x04000B54 RID: 2900
	public int advance;

	// Token: 0x04000B55 RID: 2901
	public int channel;

	// Token: 0x04000B56 RID: 2902
	public List<int> kerning;
}
