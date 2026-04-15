using System;
using UnityEngine;

// Token: 0x020002B3 RID: 691
public abstract class UIFontBase : MonoBehaviour
{
	// Token: 0x1700026F RID: 623
	// (get) Token: 0x060011BB RID: 4539
	// (set) Token: 0x060011BC RID: 4540
	public abstract Material material { get; set; }

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x060011BD RID: 4541
	// (set) Token: 0x060011BE RID: 4542
	public abstract float pixelSize { get; set; }

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x060011BF RID: 4543
	public abstract int size { get; }

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x060011C0 RID: 4544
	public abstract bool premultipliedAlpha { get; }

	// Token: 0x060011C1 RID: 4545
	public abstract Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060011C2 RID: 4546
	public abstract string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060011C3 RID: 4547
	public abstract void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply);

	// Token: 0x060011C4 RID: 4548
	public abstract string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060011C5 RID: 4549 RVA: 0x00010965 File Offset: 0x0000EB65
	public static bool CheckIfRelated(UIFontBase a, UIFontBase b)
	{
		return !(a == null) && !(b == null) && (a == b || a.References(b) || b.References(a));
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x000109A3 File Offset: 0x0000EBA3
	public virtual bool References(UIFontBase font)
	{
		return !(font == null) && (font == this || font.material == this.material);
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x00054014 File Offset: 0x00052214
	public virtual void MarkAsDirty()
	{
		UILabel[] array = NGUITools.FindActive<UILabel>();
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			UILabel uilabel = array[i];
			if (uilabel.enabled && NGUITools.GetActive(uilabel.gameObject) && UIFontBase.CheckIfRelated(this, uilabel.font))
			{
				uilabel.MarkAsChanged();
			}
			i++;
		}
	}

	// Token: 0x04000CA7 RID: 3239
	public bool onlyUppercase;

	// Token: 0x020002B4 RID: 692
	public enum Alignment
	{
		// Token: 0x04000CA9 RID: 3241
		Left,
		// Token: 0x04000CAA RID: 3242
		Center,
		// Token: 0x04000CAB RID: 3243
		Right
	}

	// Token: 0x020002B5 RID: 693
	public enum SymbolStyle
	{
		// Token: 0x04000CAD RID: 3245
		None,
		// Token: 0x04000CAE RID: 3246
		Uncolored,
		// Token: 0x04000CAF RID: 3247
		Colored
	}
}
