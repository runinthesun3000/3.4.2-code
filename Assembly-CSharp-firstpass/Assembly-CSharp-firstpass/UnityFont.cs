using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020000D3 RID: 211
public class UnityFont : UIFontBase
{
	// Token: 0x17000096 RID: 150
	// (get) Token: 0x06000632 RID: 1586 RVA: 0x00008F76 File Offset: 0x00007176
	// (set) Token: 0x06000633 RID: 1587 RVA: 0x000055D5 File Offset: 0x000037D5
	public override Material material
	{
		get
		{
			if (this.font != null)
			{
				return this.font.material;
			}
			return null;
		}
		set
		{
		}
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x06000634 RID: 1588 RVA: 0x00008F96 File Offset: 0x00007196
	// (set) Token: 0x06000635 RID: 1589 RVA: 0x000055D5 File Offset: 0x000037D5
	public override float pixelSize
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06000636 RID: 1590 RVA: 0x00008F9D File Offset: 0x0000719D
	public override int size
	{
		get
		{
			return this.fontSize;
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000637 RID: 1591 RVA: 0x00008FA5 File Offset: 0x000071A5
	public override bool premultipliedAlpha
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x00029910 File Offset: 0x00027B10
	private static void SetupCallback(Font font)
	{
		if (font.textureRebuildCallback == null)
		{
			font.material.shader = Shader.Find("Unlit/Transparent Colored Font");
			font.textureRebuildCallback = delegate
			{
				foreach (UnityFont unityFont in UnityFont._fonts)
				{
					if (unityFont && unityFont.font == font)
					{
						unityFont.MarkAsDirty();
					}
				}
			};
		}
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x00008FA8 File Offset: 0x000071A8
	private void SetupCallback()
	{
		if (!UnityFont._fonts.Contains(this))
		{
			UnityFont._fonts.Add(this);
			UnityFont.SetupCallback(this.font);
		}
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x0002996C File Offset: 0x00027B6C
	public override Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		this.SetupCallback();
		Vector2 zero = Vector2.zero;
		if (this.font != null && text != null && text.Length > 0)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = ((float)this.size + this.lineSpace) / (float)this.fontSize;
			bool flag = true;
			int i = 0;
			int length = text.Length;
			while (i < length)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (num > num3)
					{
						num3 = num;
					}
					num = 0f;
					num2 += num4;
				}
				else
				{
					if (encoding && c == '[')
					{
						int num5 = NGUITools.ParseSymbol(text, i, this.mColors, false);
						if (num5 > 0)
						{
							i += num5 - 1;
							goto IL_0178;
						}
					}
					CharacterInfo characterInfo;
					if (c == ' ')
					{
						num += this.spaceWidth / (float)this.fontSize;
					}
					else if (this.font.GetCharacterInfo(c, out characterInfo, this.fontSize, this.fontStyle))
					{
						float num6 = characterInfo.vert.x / (float)characterInfo.size;
						float num7 = num6 + characterInfo.vert.width / (float)characterInfo.size;
						num += num7;
					}
					else if (this.font.HasCharacter(c))
					{
						this.font.RequestCharactersInTexture(text, this.fontSize, this.fontStyle);
						flag = false;
					}
				}
				IL_0178:
				i++;
			}
			if (!flag)
			{
			}
			zero.x = ((num <= num3) ? num3 : num);
			zero.y = num2 + num4;
		}
		return zero;
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x00029B2C File Offset: 0x00027D2C
	private void Align(BetterList<Vector3> verts, int indexOffset, UIFontBase.Alignment alignment, float x, float lineWidth)
	{
		if (alignment != UIFontBase.Alignment.Left && this.fontSize > 0)
		{
			lineWidth /= (float)this.fontSize;
			float num = ((alignment != UIFontBase.Alignment.Right) ? ((lineWidth - x) * 0.5f) : (lineWidth - x));
			for (int i = indexOffset; i < verts.size; i++)
			{
				Vector3 vector = verts.buffer[i];
				vector.x += num;
				verts.buffer[i] = vector;
			}
		}
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x00029BC0 File Offset: 0x00027DC0
	public override void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply)
	{
		if (this.font != null && text != null && text.Length > 0)
		{
			this.mColors.Clear();
			this.mColors.Add(color);
			bool flag = true;
			int num = verts.size;
			float num2 = 0f;
			float num3 = this.yOffset;
			int i = 0;
			int length = text.Length;
			while (i < length)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (alignment != UIFontBase.Alignment.Left)
					{
						this.Align(verts, num, alignment, num2, (float)lineWidth);
						num = verts.size;
					}
					num2 = 0f;
					num3 -= ((float)this.fontSize + this.lineSpace) / (float)this.fontSize;
				}
				else
				{
					if (encoding && c == '[')
					{
						int num4 = NGUITools.ParseSymbol(text, i, this.mColors, premultiply);
						if (num4 > 0)
						{
							color = this.mColors[this.mColors.Count - 1];
							i += num4 - 1;
							goto IL_033F;
						}
					}
					CharacterInfo characterInfo;
					if (c == ' ')
					{
						num2 += this.spaceWidth / (float)this.fontSize;
					}
					else if (this.font.GetCharacterInfo(c, out characterInfo, this.fontSize, this.fontStyle))
					{
						Rect uv = characterInfo.uv;
						float num5 = characterInfo.vert.y / (float)characterInfo.size;
						float num6 = num5 + characterInfo.vert.height / (float)characterInfo.size;
						float num7 = characterInfo.vert.x / (float)characterInfo.size;
						float num8 = characterInfo.vert.width / (float)characterInfo.size;
						float num9 = num7 + num8;
						Vector3 vector = new Vector3(num2 + num7, num3 + num6, 0f);
						Vector2 vector2 = new Vector2(uv.x, uv.y);
						Vector3 vector3 = new Vector3(num2 + num7, num3 + num5, 0f);
						Vector2 vector4 = new Vector2(uv.x, uv.y + uv.height);
						Vector3 vector5 = new Vector3(num2 + num9, num3 + num6, 0f);
						Vector2 vector6 = new Vector2(uv.x + uv.width, uv.y);
						Vector3 vector7 = new Vector3(num2 + num9, num3 + num5, 0f);
						Vector2 vector8 = new Vector2(uv.x + uv.width, uv.y + uv.height);
						verts.Add(vector7);
						verts.Add(vector5);
						verts.Add(vector);
						verts.Add(vector3);
						if (characterInfo.flipped)
						{
							uvs.Add(vector8);
							uvs.Add(vector4);
							uvs.Add(vector2);
							uvs.Add(vector6);
						}
						else
						{
							uvs.Add(vector8);
							uvs.Add(vector6);
							uvs.Add(vector2);
							uvs.Add(vector4);
						}
						cols.Add(color);
						cols.Add(color);
						cols.Add(color);
						cols.Add(color);
						num2 += num9;
					}
					else if (this.font.HasCharacter(c))
					{
						flag = false;
					}
				}
				IL_033F:
				i++;
			}
			if (alignment != UIFontBase.Alignment.Left && num < verts.size)
			{
				this.Align(verts, num, alignment, num2, (float)lineWidth);
			}
			if (!flag)
			{
			}
		}
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x00029F44 File Offset: 0x00028144
	public override string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		int num = Mathf.RoundToInt(maxWidth * (float)this.size);
		if (num < 1)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length * 2);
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
						goto IL_02DA;
					}
					if (i + 7 < length && text[i + 7] == ']' && NGUITools.EncodeColor(NGUITools.ParseColor(text, i + 1)) == text.Substring(i + 1, 6).ToUpper())
					{
						i += 7;
						goto IL_02DA;
					}
				}
				int num6 = 0;
				CharacterInfo characterInfo;
				if (this.font.GetCharacterInfo(c, out characterInfo, this.fontSize, this.fontStyle))
				{
					num6 += (int)(characterInfo.vert.x + characterInfo.vert.width);
				}
				else
				{
					if (c != ' ')
					{
						goto IL_02DA;
					}
					num6 = (int)this.spaceWidth;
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
					}
				}
				else
				{
					num3 = (int)c;
				}
			}
			IL_02DA:
			i++;
		}
		if (num4 < i)
		{
			stringBuilder.Append(text.Substring(num4, i - num4));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x00008FD0 File Offset: 0x000071D0
	public override string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		return text;
	}

	// Token: 0x0400041D RID: 1053
	public Font font;

	// Token: 0x0400041E RID: 1054
	public int fontSize = 32;

	// Token: 0x0400041F RID: 1055
	public float lineSpace = 2f;

	// Token: 0x04000420 RID: 1056
	public float spaceWidth = 2f;

	// Token: 0x04000421 RID: 1057
	public float yOffset;

	// Token: 0x04000422 RID: 1058
	public FontStyle fontStyle;

	// Token: 0x04000423 RID: 1059
	private List<Color> mColors = new List<Color>();

	// Token: 0x04000424 RID: 1060
	private static List<UnityFont> _fonts = new List<UnityFont>();
}
