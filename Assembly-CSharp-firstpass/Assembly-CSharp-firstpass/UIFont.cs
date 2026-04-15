using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020002B2 RID: 690
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Font")]
public class UIFont : UIFontBase
{
	// Token: 0x17000260 RID: 608
	// (get) Token: 0x06001198 RID: 4504 RVA: 0x0001071F File Offset: 0x0000E91F
	public BMFont bmFont
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mFont : this.mReplacement.bmFont;
		}
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x06001199 RID: 4505 RVA: 0x00010748 File Offset: 0x0000E948
	public int texWidth
	{
		get
		{
			return (!(this.mReplacement != null)) ? ((this.mFont == null) ? 1 : this.mFont.texWidth) : this.mReplacement.texWidth;
		}
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x0600119A RID: 4506 RVA: 0x00010787 File Offset: 0x0000E987
	public int texHeight
	{
		get
		{
			return (!(this.mReplacement != null)) ? ((this.mFont == null) ? 1 : this.mFont.texHeight) : this.mReplacement.texHeight;
		}
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x0600119B RID: 4507 RVA: 0x000107C6 File Offset: 0x0000E9C6
	// (set) Token: 0x0600119C RID: 4508 RVA: 0x000529BC File Offset: 0x00050BBC
	public UIAtlas atlas
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mAtlas : this.mReplacement.atlas;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.atlas = value;
			}
			else if (this.mAtlas != value)
			{
				if (value == null)
				{
					if (this.mAtlas != null)
					{
						this.mMat = this.mAtlas.spriteMaterial;
					}
					if (this.sprite != null)
					{
						this.mUVRect = this.uvRect;
					}
				}
				this.mPMA = -1;
				this.mAtlas = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x0600119D RID: 4509 RVA: 0x00052A58 File Offset: 0x00050C58
	// (set) Token: 0x0600119E RID: 4510 RVA: 0x00052AAC File Offset: 0x00050CAC
	public override Material material
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.material;
			}
			return (!(this.mAtlas != null)) ? this.mMat : this.mAtlas.spriteMaterial;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.material = value;
			}
			else if (this.mAtlas == null && this.mMat != value)
			{
				this.mPMA = -1;
				this.mMat = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x0600119F RID: 4511 RVA: 0x00052B14 File Offset: 0x00050D14
	// (set) Token: 0x060011A0 RID: 4512 RVA: 0x00052B64 File Offset: 0x00050D64
	public override float pixelSize
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.pixelSize;
			}
			if (this.mAtlas != null)
			{
				return this.mAtlas.pixelSize;
			}
			return this.mPixelSize;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.pixelSize = value;
			}
			else if (this.mAtlas != null)
			{
				this.mAtlas.pixelSize = value;
			}
			else
			{
				float num = Mathf.Clamp(value, 0.25f, 4f);
				if (this.mPixelSize != num)
				{
					this.mPixelSize = num;
					this.MarkAsDirty();
				}
			}
		}
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00052BE0 File Offset: 0x00050DE0
	public override bool premultipliedAlpha
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.premultipliedAlpha;
			}
			if (this.mAtlas != null)
			{
				return this.mAtlas.premultipliedAlpha;
			}
			if (this.mPMA == -1)
			{
				Material material = this.material;
				this.mPMA = ((!(material != null) || !(material.shader != null) || !material.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00052C88 File Offset: 0x00050E88
	public Texture2D texture
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.texture;
			}
			Material material = this.material;
			return (!(material != null)) ? null : (material.mainTexture as Texture2D);
		}
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00052CD8 File Offset: 0x00050ED8
	// (set) Token: 0x060011A4 RID: 4516 RVA: 0x00052E4C File Offset: 0x0005104C
	public Rect uvRect
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.uvRect;
			}
			if (this.mAtlas != null && this.mSprite == null && this.sprite != null)
			{
				Texture texture = this.mAtlas.texture;
				if (texture != null)
				{
					this.mUVRect = this.mSprite.outer;
					if (this.mAtlas.coordinates == UIAtlas.Coordinates.Pixels)
					{
						this.mUVRect = NGUIMath.ConvertToTexCoords(this.mUVRect, texture.width, texture.height);
					}
					if (this.mSprite.hasPadding)
					{
						Rect rect = this.mUVRect;
						this.mUVRect.xMin = rect.xMin - this.mSprite.paddingLeft * rect.width;
						this.mUVRect.yMin = rect.yMin - this.mSprite.paddingBottom * rect.height;
						this.mUVRect.xMax = rect.xMax + this.mSprite.paddingRight * rect.width;
						this.mUVRect.yMax = rect.yMax + this.mSprite.paddingTop * rect.height;
					}
					if (this.mSprite.hasPadding)
					{
						this.Trim();
					}
				}
			}
			return this.mUVRect;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.uvRect = value;
			}
			else if (this.sprite == null && this.mUVRect != value)
			{
				this.mUVRect = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x060011A5 RID: 4517 RVA: 0x000107EF File Offset: 0x0000E9EF
	// (set) Token: 0x060011A6 RID: 4518 RVA: 0x00052EA4 File Offset: 0x000510A4
	public string spriteName
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mFont.spriteName : this.mReplacement.spriteName;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.spriteName = value;
			}
			else if (this.mFont.spriteName != value)
			{
				this.mFont.spriteName = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0001081D File Offset: 0x0000EA1D
	// (set) Token: 0x060011A8 RID: 4520 RVA: 0x00010846 File Offset: 0x0000EA46
	public int horizontalSpacing
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mSpacingX : this.mReplacement.horizontalSpacing;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.horizontalSpacing = value;
			}
			else if (this.mSpacingX != value)
			{
				this.mSpacingX = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x060011A9 RID: 4521 RVA: 0x00010883 File Offset: 0x0000EA83
	// (set) Token: 0x060011AA RID: 4522 RVA: 0x000108AC File Offset: 0x0000EAAC
	public int verticalSpacing
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mSpacingY : this.mReplacement.verticalSpacing;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.verticalSpacing = value;
			}
			else if (this.mSpacingY != value)
			{
				this.mSpacingY = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x060011AB RID: 4523 RVA: 0x000108E9 File Offset: 0x0000EAE9
	public override int size
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mFont.charSize : this.mReplacement.size;
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x060011AC RID: 4524 RVA: 0x00052EFC File Offset: 0x000510FC
	public UIAtlas.Sprite sprite
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.sprite;
			}
			if (!this.mSpriteSet)
			{
				this.mSprite = null;
			}
			if (this.mSprite == null && this.mAtlas != null && !string.IsNullOrEmpty(this.mFont.spriteName))
			{
				this.mSprite = this.mAtlas.GetSprite(this.mFont.spriteName);
				if (this.mSprite == null)
				{
					this.mSprite = this.mAtlas.GetSprite(base.name);
				}
				this.mSpriteSet = true;
				if (this.mSprite == null)
				{
					this.mFont.spriteName = null;
				}
			}
			return this.mSprite;
		}
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x060011AD RID: 4525 RVA: 0x00010917 File Offset: 0x0000EB17
	// (set) Token: 0x060011AE RID: 4526 RVA: 0x00052FCC File Offset: 0x000511CC
	public UIFont replacement
	{
		get
		{
			return this.mReplacement;
		}
		set
		{
			UIFont uifont = value;
			if (uifont == this)
			{
				uifont = null;
			}
			if (this.mReplacement != uifont)
			{
				if (uifont != null && uifont.replacement == this)
				{
					uifont.replacement = null;
				}
				if (this.mReplacement != null)
				{
					this.MarkAsDirty();
				}
				this.mReplacement = uifont;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x00053044 File Offset: 0x00051244
	private void Trim()
	{
		Texture texture = this.mAtlas.texture;
		if (texture != null && this.mSprite != null)
		{
			Rect rect = NGUIMath.ConvertToPixels(this.mUVRect, this.texture.width, this.texture.height, true);
			Rect rect2 = ((this.mAtlas.coordinates != UIAtlas.Coordinates.TexCoords) ? this.mSprite.outer : NGUIMath.ConvertToPixels(this.mSprite.outer, texture.width, texture.height, true));
			int num = Mathf.RoundToInt(rect2.xMin - rect.xMin);
			int num2 = Mathf.RoundToInt(rect2.yMin - rect.yMin);
			int num3 = Mathf.RoundToInt(rect2.xMax - rect.xMin);
			int num4 = Mathf.RoundToInt(rect2.yMax - rect.yMin);
			this.mFont.Trim(num, num2, num3, num4);
		}
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x00053140 File Offset: 0x00051340
	public override bool References(UIFontBase font)
	{
		return !(font == null) && (font == this || font.material == this.material || (this.mReplacement != null && this.mReplacement.References(font)));
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x0001091F File Offset: 0x0000EB1F
	public override void MarkAsDirty()
	{
		if (this.mReplacement != null)
		{
			this.mReplacement.MarkAsDirty();
		}
		this.mSprite = null;
		base.MarkAsDirty();
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x000531A4 File Offset: 0x000513A4
	public override Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.CalculatePrintedSize(text, encoding, symbolStyle);
		}
		Vector2 zero = Vector2.zero;
		if (this.mFont != null && this.mFont.isValid && !string.IsNullOrEmpty(text))
		{
			if (encoding)
			{
				text = NGUITools.StripSymbols(text);
			}
			int length = text.Length;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = this.mFont.charSize + this.mSpacingY;
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (num2 > num)
					{
						num = num2;
					}
					num2 = 0;
					num3 += num5;
					num4 = 0;
				}
				else if (c < ' ')
				{
					num4 = 0;
				}
				else
				{
					BMSymbol bmsymbol = ((!encoding || symbolStyle == UIFontBase.SymbolStyle.None) ? null : this.mFont.MatchSymbol(text, i, length));
					if (bmsymbol == null)
					{
						BMGlyph glyph = this.mFont.GetGlyph((int)c);
						if (glyph != null)
						{
							num2 += this.mSpacingX + ((num4 == 0) ? glyph.advance : (glyph.advance + glyph.GetKerning(num4)));
							num4 = (int)c;
						}
					}
					else
					{
						num2 += this.mSpacingX + bmsymbol.width;
						i += bmsymbol.length - 1;
						num4 = 0;
					}
				}
			}
			float num6 = ((this.mFont.charSize <= 0) ? 1f : (1f / (float)this.mFont.charSize));
			zero.x = num6 * (float)((num2 <= num) ? num : num2);
			zero.y = num6 * (float)(num3 + num5);
		}
		return zero;
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x00053378 File Offset: 0x00051578
	public static void EndLine(ref StringBuilder s)
	{
		int num = s.Length - 1;
		if (num > 0 && s[num] == ' ')
		{
			s[num] = '\n';
		}
		else
		{
			s.Append('\n');
		}
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x000533C0 File Offset: 0x000515C0
	public override string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetEndOfLineThatFits(text, maxWidth, encoding, symbolStyle);
		}
		int num = Mathf.RoundToInt(maxWidth * (float)this.size);
		if (num < 1)
		{
			return text;
		}
		int length = text.Length;
		int num2 = num;
		BMGlyph bmglyph = null;
		int num3 = length;
		while (num3 > 0 && num2 > 0)
		{
			char c = text[--num3];
			BMSymbol bmsymbol = ((!encoding || symbolStyle == UIFontBase.SymbolStyle.None) ? null : this.mFont.MatchSymbol(text, num3, length));
			BMGlyph bmglyph2 = ((bmsymbol != null) ? null : this.mFont.GetGlyph((int)c));
			int num4 = this.mSpacingX;
			if (bmsymbol != null)
			{
				num4 += bmsymbol.width;
			}
			else
			{
				if (bmglyph2 == null)
				{
					bmglyph = null;
					continue;
				}
				num4 += bmglyph2.advance + ((bmglyph != null) ? bmglyph.GetKerning((int)c) : 0);
				bmglyph = bmglyph2;
			}
			num2 -= num4;
		}
		if (num2 < 0)
		{
			num3++;
		}
		return text.Substring(num3, length - num3);
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x000534F0 File Offset: 0x000516F0
	public override string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.WrapText(text, maxWidth, maxLineCount, encoding, symbolStyle);
		}
		int num = Mathf.RoundToInt(maxWidth * (float)this.size);
		if (num < 1)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int length = text.Length;
		int num2 = num;
		int num3 = 0;
		int num4 = 0;
		int i = 0;
		bool flag = true;
		bool flag2 = maxLineCount != 1;
		int num5 = 1;
		while (i < length)
		{
			char c = text[i];
			if (c == '\n')
			{
				if (!flag2 || num5 == maxLineCount)
				{
					break;
				}
				num2 = num;
				if (num4 < i)
				{
					stringBuilder.Append(text.Substring(num4, i - num4 + 1));
				}
				else
				{
					stringBuilder.Append(c);
				}
				flag = true;
				num5++;
				num4 = i + 1;
				num3 = 0;
			}
			else
			{
				if (c == ' ' && num3 != 32 && num4 < i)
				{
					stringBuilder.Append(text.Substring(num4, i - num4 + 1));
					flag = false;
					num4 = i + 1;
					num3 = (int)c;
				}
				if (encoding && c == '[' && i + 2 < length)
				{
					if (text[i + 1] == '-' && text[i + 2] == ']')
					{
						i += 2;
						goto IL_0346;
					}
					if (i + 7 < length && text[i + 7] == ']' && NGUITools.EncodeColor(NGUITools.ParseColor(text, i + 1)) == text.Substring(i + 1, 6).ToUpper())
					{
						i += 7;
						goto IL_0346;
					}
				}
				BMSymbol bmsymbol = ((!encoding || symbolStyle == UIFontBase.SymbolStyle.None) ? null : this.mFont.MatchSymbol(text, i, length));
				BMGlyph bmglyph = ((bmsymbol != null) ? null : this.mFont.GetGlyph((int)c));
				int num6 = this.mSpacingX;
				if (bmsymbol != null)
				{
					num6 += bmsymbol.width;
				}
				else
				{
					if (bmglyph == null)
					{
						goto IL_0346;
					}
					num6 += ((num3 == 0) ? bmglyph.advance : (bmglyph.advance + bmglyph.GetKerning(num3)));
				}
				num2 -= num6;
				if (num2 < 0)
				{
					if (flag || !flag2 || num5 == maxLineCount)
					{
						stringBuilder.Append(text.Substring(num4, Mathf.Max(0, i - num4)));
						if (!flag2 || num5 == maxLineCount)
						{
							num4 = i;
							break;
						}
						UIFont.EndLine(ref stringBuilder);
						flag = true;
						num5++;
						if (c == ' ')
						{
							num4 = i + 1;
							num2 = num;
						}
						else
						{
							num4 = i;
							num2 = num - num6;
						}
						num3 = 0;
					}
					else
					{
						while (num4 < length && text[num4] == ' ')
						{
							num4++;
						}
						flag = true;
						num2 = num;
						i = num4 - 1;
						num3 = 0;
						if (!flag2 || num5 == maxLineCount)
						{
							break;
						}
						num5++;
						UIFont.EndLine(ref stringBuilder);
						goto IL_0346;
					}
				}
				else
				{
					num3 = (int)c;
				}
				if (bmsymbol != null)
				{
					i += bmsymbol.length - 1;
					num3 = 0;
				}
			}
			IL_0346:
			i++;
		}
		if (num4 < i)
		{
			stringBuilder.Append(text.Substring(num4, i - num4));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x0001094A File Offset: 0x0000EB4A
	public string WrapText(string text, float maxWidth, int maxLineCount, bool encoding)
	{
		return this.WrapText(text, maxWidth, maxLineCount, encoding, UIFontBase.SymbolStyle.None);
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x00010958 File Offset: 0x0000EB58
	public string WrapText(string text, float maxWidth, int maxLineCount)
	{
		return this.WrapText(text, maxWidth, maxLineCount, false, UIFontBase.SymbolStyle.None);
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x00053874 File Offset: 0x00051A74
	private void Align(BetterList<Vector3> verts, int indexOffset, UIFontBase.Alignment alignment, int x, int lineWidth)
	{
		if (alignment != UIFontBase.Alignment.Left && this.mFont.charSize > 0)
		{
			float num = ((alignment != UIFontBase.Alignment.Right) ? ((float)(lineWidth - x) * 0.5f) : ((float)(lineWidth - x)));
			num = (float)Mathf.RoundToInt(num);
			if (num < 0f)
			{
				num = 0f;
			}
			num /= (float)this.mFont.charSize;
			for (int i = indexOffset; i < verts.size; i++)
			{
				Vector3 vector = verts.buffer[i];
				vector.x += num;
				verts.buffer[i] = vector;
			}
		}
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0005392C File Offset: 0x00051B2C
	public override void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply)
	{
		if (this.mReplacement != null)
		{
			this.mReplacement.Print(text, color, verts, uvs, cols, encoding, symbolStyle, alignment, lineWidth, premultiply);
		}
		else if (this.mFont != null && text != null)
		{
			if (!this.mFont.isValid)
			{
				Debug.LogError("Attempting to print using an invalid font!");
				return;
			}
			this.mColors.Clear();
			this.mColors.Add(color);
			Vector2 vector = ((this.mFont.charSize <= 0) ? Vector2.one : new Vector2(1f / (float)this.mFont.charSize, 1f / (float)this.mFont.charSize));
			int num = verts.size;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = this.mFont.charSize + this.mSpacingY;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector2 zero3 = Vector2.zero;
			Vector2 zero4 = Vector2.zero;
			float num7 = this.uvRect.width / (float)this.mFont.texWidth;
			float num8 = this.mUVRect.height / (float)this.mFont.texHeight;
			int length = text.Length;
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (num3 > num2)
					{
						num2 = num3;
					}
					if (alignment != UIFontBase.Alignment.Left)
					{
						this.Align(verts, num, alignment, num3, lineWidth);
						num = verts.size;
					}
					num3 = 0;
					num4 += num6;
					num5 = 0;
				}
				else if (c < ' ')
				{
					num5 = 0;
				}
				else
				{
					if (encoding && c == '[')
					{
						int num9 = NGUITools.ParseSymbol(text, i, this.mColors, premultiply);
						if (num9 > 0)
						{
							color = this.mColors[this.mColors.Count - 1];
							i += num9 - 1;
							goto IL_06A4;
						}
					}
					BMSymbol bmsymbol = ((!encoding || symbolStyle == UIFontBase.SymbolStyle.None) ? null : this.mFont.MatchSymbol(text, i, length));
					if (bmsymbol == null)
					{
						BMGlyph glyph = this.mFont.GetGlyph((int)c);
						if (glyph == null)
						{
							goto IL_06A4;
						}
						if (num5 != 0)
						{
							num3 += glyph.GetKerning(num5);
						}
						if (c == ' ')
						{
							num3 += this.mSpacingX + glyph.advance;
							num5 = (int)c;
							goto IL_06A4;
						}
						zero.x = vector.x * (float)(num3 + glyph.offsetX);
						zero.y = -vector.y * (float)(num4 + glyph.offsetY);
						zero2.x = zero.x + vector.x * (float)glyph.width;
						zero2.y = zero.y - vector.y * (float)glyph.height;
						zero3.x = this.mUVRect.xMin + num7 * (float)glyph.x;
						zero3.y = this.mUVRect.yMax - num8 * (float)glyph.y;
						zero4.x = zero3.x + num7 * (float)glyph.width;
						zero4.y = zero3.y - num8 * (float)glyph.height;
						num3 += this.mSpacingX + glyph.advance;
						num5 = (int)c;
						if (glyph.channel == 0 || glyph.channel == 15)
						{
							for (int j = 0; j < 4; j++)
							{
								cols.Add(color);
							}
						}
						else
						{
							Color color2 = color;
							color2 *= 0.49f;
							switch (glyph.channel)
							{
							case 1:
								color2.b += 0.51f;
								break;
							case 2:
								color2.g += 0.51f;
								break;
							case 4:
								color2.r += 0.51f;
								break;
							case 8:
								color2.a += 0.51f;
								break;
							}
							for (int k = 0; k < 4; k++)
							{
								cols.Add(color2);
							}
						}
					}
					else
					{
						zero.x = vector.x * (float)num3;
						zero.y = -vector.y * (float)num4;
						zero2.x = zero.x + vector.x * (float)bmsymbol.width;
						zero2.y = zero.y - vector.y * (float)bmsymbol.height;
						zero3.x = this.mUVRect.xMin + num7 * (float)bmsymbol.x;
						zero3.y = this.mUVRect.yMax - num8 * (float)bmsymbol.y;
						zero4.x = zero3.x + num7 * (float)bmsymbol.width;
						zero4.y = zero3.y - num8 * (float)bmsymbol.height;
						num3 += this.mSpacingX + bmsymbol.width;
						i += bmsymbol.length - 1;
						num5 = 0;
						if (symbolStyle == UIFontBase.SymbolStyle.Colored)
						{
							for (int l = 0; l < 4; l++)
							{
								cols.Add(color);
							}
						}
						else
						{
							Color32 color3 = Color.white;
							color3.a = color.a;
							for (int m = 0; m < 4; m++)
							{
								cols.Add(color3);
							}
						}
					}
					verts.Add(new Vector3(zero2.x, zero.y));
					verts.Add(new Vector3(zero2.x, zero2.y));
					verts.Add(new Vector3(zero.x, zero2.y));
					verts.Add(new Vector3(zero.x, zero.y));
					uvs.Add(new Vector2(zero4.x, zero3.y));
					uvs.Add(new Vector2(zero4.x, zero4.y));
					uvs.Add(new Vector2(zero3.x, zero4.y));
					uvs.Add(new Vector2(zero3.x, zero3.y));
				}
				IL_06A4:;
			}
			if (alignment != UIFontBase.Alignment.Left && num < verts.size)
			{
				this.Align(verts, num, alignment, num3, lineWidth);
				num = verts.size;
			}
		}
	}

	// Token: 0x04000C9B RID: 3227
	[HideInInspector]
	[SerializeField]
	private Material mMat;

	// Token: 0x04000C9C RID: 3228
	[SerializeField]
	[HideInInspector]
	private Rect mUVRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04000C9D RID: 3229
	[HideInInspector]
	[SerializeField]
	private BMFont mFont = new BMFont();

	// Token: 0x04000C9E RID: 3230
	[HideInInspector]
	[SerializeField]
	private int mSpacingX;

	// Token: 0x04000C9F RID: 3231
	[HideInInspector]
	[SerializeField]
	private int mSpacingY;

	// Token: 0x04000CA0 RID: 3232
	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas;

	// Token: 0x04000CA1 RID: 3233
	[HideInInspector]
	[SerializeField]
	private UIFont mReplacement;

	// Token: 0x04000CA2 RID: 3234
	[SerializeField]
	[HideInInspector]
	private float mPixelSize = 1f;

	// Token: 0x04000CA3 RID: 3235
	private UIAtlas.Sprite mSprite;

	// Token: 0x04000CA4 RID: 3236
	private int mPMA = -1;

	// Token: 0x04000CA5 RID: 3237
	private bool mSpriteSet;

	// Token: 0x04000CA6 RID: 3238
	private List<Color> mColors = new List<Color>();
}
