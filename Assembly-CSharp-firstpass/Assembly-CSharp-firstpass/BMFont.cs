using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000276 RID: 630
[Serializable]
public class BMFont
{
	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x0000F2FA File Offset: 0x0000D4FA
	public bool isValid
	{
		get
		{
			return this.mSaved.Count > 0 || this.LegacyCheck();
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0000F316 File Offset: 0x0000D516
	// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0000F31E File Offset: 0x0000D51E
	public int charSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			this.mSize = value;
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0000F327 File Offset: 0x0000D527
	// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0000F32F File Offset: 0x0000D52F
	public int baseOffset
	{
		get
		{
			return this.mBase;
		}
		set
		{
			this.mBase = value;
		}
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0000F338 File Offset: 0x0000D538
	// (set) Token: 0x06000FDA RID: 4058 RVA: 0x0000F340 File Offset: 0x0000D540
	public int texWidth
	{
		get
		{
			return this.mWidth;
		}
		set
		{
			this.mWidth = value;
		}
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0000F349 File Offset: 0x0000D549
	// (set) Token: 0x06000FDC RID: 4060 RVA: 0x0000F351 File Offset: 0x0000D551
	public int texHeight
	{
		get
		{
			return this.mHeight;
		}
		set
		{
			this.mHeight = value;
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0000F35A File Offset: 0x0000D55A
	public int glyphCount
	{
		get
		{
			return (!this.isValid) ? 0 : this.mSaved.Count;
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0000F378 File Offset: 0x0000D578
	// (set) Token: 0x06000FDF RID: 4063 RVA: 0x0000F380 File Offset: 0x0000D580
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			this.mSpriteName = value;
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0000F389 File Offset: 0x0000D589
	public List<BMSymbol> symbols
	{
		get
		{
			return this.mSymbols;
		}
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x00049C98 File Offset: 0x00047E98
	public bool LegacyCheck()
	{
		if (this.mGlyphs != null && this.mGlyphs.Length > 0)
		{
			int i = 0;
			int num = this.mGlyphs.Length;
			while (i < num)
			{
				BMGlyph bmglyph = this.mGlyphs[i];
				if (bmglyph != null)
				{
					bmglyph.index = i;
					this.mSaved.Add(bmglyph);
					this.mDict.Add(i, bmglyph);
				}
				i++;
			}
			this.mGlyphs = null;
			return true;
		}
		return false;
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x0000F391 File Offset: 0x0000D591
	private int GetArraySize(int index)
	{
		if (index < 256)
		{
			return 256;
		}
		if (index < 65536)
		{
			return 65536;
		}
		if (index < 262144)
		{
			return 262144;
		}
		return 0;
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x00049D14 File Offset: 0x00047F14
	public BMGlyph GetGlyph(int index, bool createIfMissing)
	{
		BMGlyph bmglyph = null;
		if (this.mDict.Count == 0)
		{
			if (this.mSaved.Count == 0)
			{
				this.LegacyCheck();
			}
			else
			{
				int i = 0;
				int count = this.mSaved.Count;
				while (i < count)
				{
					BMGlyph bmglyph2 = this.mSaved[i];
					this.mDict.Add(bmglyph2.index, bmglyph2);
					i++;
				}
			}
		}
		if (!this.mDict.TryGetValue(index, out bmglyph) && createIfMissing)
		{
			bmglyph = new BMGlyph();
			bmglyph.index = index;
			this.mSaved.Add(bmglyph);
			this.mDict.Add(index, bmglyph);
		}
		return bmglyph;
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x0000F3C7 File Offset: 0x0000D5C7
	public BMGlyph GetGlyph(int index)
	{
		return this.GetGlyph(index, false);
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00049DCC File Offset: 0x00047FCC
	public BMSymbol GetSymbol(string sequence, bool createIfMissing)
	{
		int i = 0;
		int count = this.mSymbols.Count;
		while (i < count)
		{
			BMSymbol bmsymbol = this.mSymbols[i];
			if (bmsymbol.sequence == sequence)
			{
				return bmsymbol;
			}
			i++;
		}
		if (createIfMissing)
		{
			BMSymbol bmsymbol2 = new BMSymbol();
			bmsymbol2.sequence = sequence;
			this.mSymbols.Add(bmsymbol2);
			return bmsymbol2;
		}
		return null;
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00049E3C File Offset: 0x0004803C
	public BMSymbol MatchSymbol(string text, int offset, int textLength)
	{
		int count = this.mSymbols.Count;
		if (count == 0)
		{
			return null;
		}
		textLength -= offset;
		for (int i = 0; i < count; i++)
		{
			BMSymbol bmsymbol = this.mSymbols[i];
			int length = bmsymbol.length;
			if (length != 0 && textLength >= length)
			{
				bool flag = true;
				for (int j = 0; j < length; j++)
				{
					if (text[offset + j] != bmsymbol.sequence[j])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return bmsymbol;
				}
			}
		}
		return null;
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x0000F3D1 File Offset: 0x0000D5D1
	public void Clear()
	{
		this.mGlyphs = null;
		this.mDict.Clear();
		this.mSaved.Clear();
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x00049EE4 File Offset: 0x000480E4
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		if (this.isValid)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph = this.mSaved[i];
				if (bmglyph != null)
				{
					bmglyph.Trim(xMin, yMin, xMax, yMax);
				}
				i++;
			}
		}
	}

	// Token: 0x04000B44 RID: 2884
	[SerializeField]
	[HideInInspector]
	private BMGlyph[] mGlyphs;

	// Token: 0x04000B45 RID: 2885
	[SerializeField]
	[HideInInspector]
	private int mSize;

	// Token: 0x04000B46 RID: 2886
	[HideInInspector]
	[SerializeField]
	private int mBase;

	// Token: 0x04000B47 RID: 2887
	[SerializeField]
	[HideInInspector]
	private int mWidth;

	// Token: 0x04000B48 RID: 2888
	[HideInInspector]
	[SerializeField]
	private int mHeight;

	// Token: 0x04000B49 RID: 2889
	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	// Token: 0x04000B4A RID: 2890
	[SerializeField]
	[HideInInspector]
	private List<BMGlyph> mSaved = new List<BMGlyph>();

	// Token: 0x04000B4B RID: 2891
	[SerializeField]
	[HideInInspector]
	private List<BMSymbol> mSymbols = new List<BMSymbol>();

	// Token: 0x04000B4C RID: 2892
	private Dictionary<int, BMGlyph> mDict = new Dictionary<int, BMGlyph>();
}
