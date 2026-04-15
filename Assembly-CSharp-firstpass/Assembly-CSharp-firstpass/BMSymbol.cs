using System;

// Token: 0x02000278 RID: 632
[Serializable]
public class BMSymbol
{
	// Token: 0x1700021A RID: 538
	// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
	public int length
	{
		get
		{
			if (this.mLength == 0)
			{
				this.mLength = this.sequence.Length;
			}
			return this.mLength;
		}
	}

	// Token: 0x04000B57 RID: 2903
	public string sequence;

	// Token: 0x04000B58 RID: 2904
	public int x;

	// Token: 0x04000B59 RID: 2905
	public int y;

	// Token: 0x04000B5A RID: 2906
	public int width;

	// Token: 0x04000B5B RID: 2907
	public int height;

	// Token: 0x04000B5C RID: 2908
	private int mLength;
}
