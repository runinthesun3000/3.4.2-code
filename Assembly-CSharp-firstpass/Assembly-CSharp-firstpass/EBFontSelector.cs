using System;
using EB;
using UnityEngine;

// Token: 0x020000D1 RID: 209
public class EBFontSelector : UIFontBase
{
	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06000623 RID: 1571 RVA: 0x00008DE3 File Offset: 0x00006FE3
	private UIFontBase _font
	{
		get
		{
			this.SelectFont();
			return this._selected;
		}
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x000297DC File Offset: 0x000279DC
	private void SelectFont()
	{
		Language language = ((!Application.isPlaying) ? Language.English : Localizer.Current);
		if (this._selected && language == this._selectedLanguage)
		{
			return;
		}
		this._selectedLanguage = language;
		foreach (EBFontSelector.FontOption fontOption in this.Fonts)
		{
			if (fontOption.language == language)
			{
				global::UnityEngine.Debug.Log("Loading: " + fontOption.fontPath);
				this._selected = Assets.Load<UIFontBase>(fontOption.fontPath, false);
				return;
			}
		}
		foreach (EBFontSelector.FontOption fontOption2 in this.Fonts)
		{
			if (fontOption2.language == Language.Unknown)
			{
				global::UnityEngine.Debug.Log("Loading Default: " + fontOption2.fontPath);
				this._selected = Assets.Load<UIFontBase>(fontOption2.fontPath, false);
				return;
			}
		}
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x00008DF1 File Offset: 0x00006FF1
	public override Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.CalculatePrintedSize(text, encoding, symbolStyle);
		}
		return Vector2.zero;
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x000298D4 File Offset: 0x00027AD4
	public override void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply)
	{
		if (this._font)
		{
			this._font.Print(text, color, verts, uvs, cols, encoding, symbolStyle, alignment, lineWidth, premultiply);
		}
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x00008E17 File Offset: 0x00007017
	public override string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.WrapText(text, maxWidth, maxLineCount, encoding, symbolStyle);
		}
		return text;
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x00008E3D File Offset: 0x0000703D
	public override string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.GetEndOfLineThatFits(text, maxWidth, encoding, symbolStyle);
		}
		return string.Empty;
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x06000629 RID: 1577 RVA: 0x00008E65 File Offset: 0x00007065
	// (set) Token: 0x0600062A RID: 1578 RVA: 0x00008E84 File Offset: 0x00007084
	public override Material material
	{
		get
		{
			if (this._font)
			{
				return this._font.material;
			}
			return null;
		}
		set
		{
			if (this._font)
			{
				this._font.material = this.material;
			}
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x0600062B RID: 1579 RVA: 0x00008EA7 File Offset: 0x000070A7
	// (set) Token: 0x0600062C RID: 1580 RVA: 0x00008ECA File Offset: 0x000070CA
	public override float pixelSize
	{
		get
		{
			if (this._font)
			{
				return this._font.pixelSize;
			}
			return 1f;
		}
		set
		{
			if (this._font)
			{
				this._font.pixelSize = value;
			}
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x0600062D RID: 1581 RVA: 0x00008EE8 File Offset: 0x000070E8
	public override int size
	{
		get
		{
			if (this._font)
			{
				return this._font.size;
			}
			return 1;
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x0600062E RID: 1582 RVA: 0x00008F07 File Offset: 0x00007107
	public override bool premultipliedAlpha
	{
		get
		{
			return this._font && this._font.premultipliedAlpha;
		}
	}

	// Token: 0x04000418 RID: 1048
	private UIFontBase _selected;

	// Token: 0x04000419 RID: 1049
	private Language _selectedLanguage;

	// Token: 0x0400041A RID: 1050
	public EBFontSelector.FontOption[] Fonts = new EBFontSelector.FontOption[0];

	// Token: 0x020000D2 RID: 210
	[global::System.Serializable]
	public class FontOption
	{
		// Token: 0x0400041B RID: 1051
		public Language language;

		// Token: 0x0400041C RID: 1052
		public string fontPath = string.Empty;
	}
}
