using System;
using EB;
using UnityEngine;

// Token: 0x020002BC RID: 700
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Label")]
public class UILabel : UIWidget
{
	// Token: 0x17000276 RID: 630
	// (get) Token: 0x060011E8 RID: 4584 RVA: 0x00054C44 File Offset: 0x00052E44
	// (set) Token: 0x060011E9 RID: 4585 RVA: 0x00054CDC File Offset: 0x00052EDC
	private bool hasChanged
	{
		get
		{
			return this.mShouldBeProcessed || this.mLastText != this.text || this.mLastWidth != this.mMaxLineWidth || this.mLastEncoding != this.mEncoding || this.mLastCount != this.mMaxLineCount || this.mLastPass != this.mPassword || this.mLastShow != this.mShowLastChar || this.mLastEffect != this.mEffectStyle;
		}
		set
		{
			if (value)
			{
				this.mChanged = true;
				this.mShouldBeProcessed = true;
			}
			else
			{
				this.mShouldBeProcessed = false;
				this.mLastText = this.text;
				this.mLastWidth = this.mMaxLineWidth;
				this.mLastEncoding = this.mEncoding;
				this.mLastCount = this.mMaxLineCount;
				this.mLastPass = this.mPassword;
				this.mLastShow = this.mShowLastChar;
				this.mLastEffect = this.mEffectStyle;
			}
		}
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x060011EA RID: 4586 RVA: 0x00010ADC File Offset: 0x0000ECDC
	// (set) Token: 0x060011EB RID: 4587 RVA: 0x00054D60 File Offset: 0x00052F60
	public UIFontBase font
	{
		get
		{
			return this.mFont;
		}
		set
		{
			if (this.mFont != value)
			{
				this.mFont = value;
				this.material = ((!(this.mFont != null)) ? null : this.mFont.material);
				this.mChanged = true;
				this.hasChanged = true;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x060011EC RID: 4588 RVA: 0x00010AE4 File Offset: 0x0000ECE4
	// (set) Token: 0x060011ED RID: 4589 RVA: 0x00054DC4 File Offset: 0x00052FC4
	public string text
	{
		get
		{
			return this.mText;
		}
		set
		{
			if (Application.isPlaying && value != null && value.StartsWith("ID_"))
			{
				this._id = value;
				value = Localizer.GetString(value);
				if (this.font.onlyUppercase)
				{
					value = value.ToUpper();
				}
			}
			else
			{
				this._id = string.Empty;
			}
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(this.mText))
				{
					this.mText = string.Empty;
				}
				this.hasChanged = true;
			}
			else if (this.mText != value)
			{
				this.mText = value;
				this.ProcessText();
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x060011EE RID: 4590 RVA: 0x00010AEC File Offset: 0x0000ECEC
	// (set) Token: 0x060011EF RID: 4591 RVA: 0x00010AF4 File Offset: 0x0000ECF4
	public bool supportEncoding
	{
		get
		{
			return this.mEncoding;
		}
		set
		{
			if (this.mEncoding != value)
			{
				this.mEncoding = value;
				this.hasChanged = true;
				if (value)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x060011F0 RID: 4592 RVA: 0x00010B1D File Offset: 0x0000ED1D
	// (set) Token: 0x060011F1 RID: 4593 RVA: 0x00010B25 File Offset: 0x0000ED25
	public UIFontBase.SymbolStyle symbolStyle
	{
		get
		{
			return this.mSymbols;
		}
		set
		{
			if (this.mSymbols != value)
			{
				this.mSymbols = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x060011F2 RID: 4594 RVA: 0x00010B41 File Offset: 0x0000ED41
	// (set) Token: 0x060011F3 RID: 4595 RVA: 0x00010B49 File Offset: 0x0000ED49
	public int lineWidth
	{
		get
		{
			return this.mMaxLineWidth;
		}
		set
		{
			if (this.mMaxLineWidth != value)
			{
				this.mMaxLineWidth = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x060011F4 RID: 4596 RVA: 0x00010B65 File Offset: 0x0000ED65
	// (set) Token: 0x060011F5 RID: 4597 RVA: 0x00010B73 File Offset: 0x0000ED73
	public bool multiLine
	{
		get
		{
			return this.mMaxLineCount != 1;
		}
		set
		{
			if (this.mMaxLineCount != 1 != value)
			{
				this.mMaxLineCount = ((!value) ? 1 : 0);
				this.hasChanged = true;
				if (value)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x060011F6 RID: 4598 RVA: 0x00010BAE File Offset: 0x0000EDAE
	// (set) Token: 0x060011F7 RID: 4599 RVA: 0x00010BB6 File Offset: 0x0000EDB6
	public int maxLineCount
	{
		get
		{
			return this.mMaxLineCount;
		}
		set
		{
			if (this.mMaxLineCount != value)
			{
				this.mMaxLineCount = Mathf.Max(value, 0);
				this.hasChanged = true;
				if (value == 1)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x060011F8 RID: 4600 RVA: 0x00010BE6 File Offset: 0x0000EDE6
	// (set) Token: 0x060011F9 RID: 4601 RVA: 0x00010BEE File Offset: 0x0000EDEE
	public bool password
	{
		get
		{
			return this.mPassword;
		}
		set
		{
			if (this.mPassword != value)
			{
				if (value)
				{
					this.mMaxLineCount = 1;
					this.mEncoding = false;
				}
				this.mPassword = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x060011FA RID: 4602 RVA: 0x00010C1E File Offset: 0x0000EE1E
	// (set) Token: 0x060011FB RID: 4603 RVA: 0x00010C26 File Offset: 0x0000EE26
	public bool showLastPasswordChar
	{
		get
		{
			return this.mShowLastChar;
		}
		set
		{
			if (this.mShowLastChar != value)
			{
				this.mShowLastChar = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x060011FC RID: 4604 RVA: 0x00010C42 File Offset: 0x0000EE42
	// (set) Token: 0x060011FD RID: 4605 RVA: 0x00010C4A File Offset: 0x0000EE4A
	public UILabel.Effect effectStyle
	{
		get
		{
			return this.mEffectStyle;
		}
		set
		{
			if (this.mEffectStyle != value)
			{
				this.mEffectStyle = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x060011FE RID: 4606 RVA: 0x00010C66 File Offset: 0x0000EE66
	// (set) Token: 0x060011FF RID: 4607 RVA: 0x00010C6E File Offset: 0x0000EE6E
	public Color effectColor
	{
		get
		{
			return this.mEffectColor;
		}
		set
		{
			if (!this.mEffectColor.Equals(value))
			{
				this.mEffectColor = value;
				if (this.mEffectStyle != UILabel.Effect.None)
				{
					this.hasChanged = true;
				}
			}
		}
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06001200 RID: 4608 RVA: 0x00010C9F File Offset: 0x0000EE9F
	// (set) Token: 0x06001201 RID: 4609 RVA: 0x00010CA7 File Offset: 0x0000EEA7
	public Vector2 effectDistance
	{
		get
		{
			return this.mEffectDistance;
		}
		set
		{
			if (this.mEffectDistance != value)
			{
				this.mEffectDistance = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06001202 RID: 4610 RVA: 0x00054E80 File Offset: 0x00053080
	public string processedText
	{
		get
		{
			if (this.mLastScale != base.cachedTransform.localScale)
			{
				this.mLastScale = base.cachedTransform.localScale;
				this.mShouldBeProcessed = true;
			}
			if (this.hasChanged)
			{
				this.ProcessText();
			}
			return this.mProcessedText;
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06001203 RID: 4611 RVA: 0x00054ED8 File Offset: 0x000530D8
	public override Material material
	{
		get
		{
			Material material = base.material;
			if (material == null)
			{
				material = ((!(this.mFont != null)) ? null : this.mFont.material);
				this.material = material;
			}
			return material;
		}
	}

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06001204 RID: 4612 RVA: 0x00010CC8 File Offset: 0x0000EEC8
	public override Vector2 relativeSize
	{
		get
		{
			if (this.mFont == null)
			{
				return Vector3.one;
			}
			if (this.hasChanged)
			{
				this.ProcessText();
			}
			return this.mSize;
		}
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00054F24 File Offset: 0x00053124
	protected override void OnStart()
	{
		if (this.mLineWidth > 0f)
		{
			this.mMaxLineWidth = Mathf.RoundToInt(this.mLineWidth);
			this.mLineWidth = 0f;
		}
		if (!this.mMultiline)
		{
			this.mMaxLineCount = 1;
			this.mMultiline = true;
		}
		if (Application.isPlaying && this.text.StartsWith("ID_"))
		{
			this.text = this.text;
		}
		this.mPremultiply = this.font != null && this.font.material != null && this.font.material.shader.name.Contains("Premultiplied");
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x00010D02 File Offset: 0x0000EF02
	public override void MarkAsChanged()
	{
		this.hasChanged = true;
		base.MarkAsChanged();
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00054FF0 File Offset: 0x000531F0
	private void ProcessText()
	{
		this.mChanged = true;
		this.hasChanged = false;
		this.mLastText = this.mText;
		this.mProcessedText = this.mText.Replace("\\n", "\n");
		if (this.mPassword)
		{
			string text = string.Empty;
			if (this.mShowLastChar)
			{
				int i = 0;
				int num = this.mProcessedText.Length - 1;
				while (i < num)
				{
					text += "*";
					i++;
				}
				if (this.mProcessedText.Length > 0)
				{
					text += this.mProcessedText[this.mProcessedText.Length - 1];
				}
			}
			else
			{
				int j = 0;
				int length = this.mProcessedText.Length;
				while (j < length)
				{
					text += "*";
					j++;
				}
			}
			this.mProcessedText = this.mFont.WrapText(text, (float)this.mMaxLineWidth / base.cachedTransform.localScale.x, this.mMaxLineCount, false, UIFontBase.SymbolStyle.None);
		}
		else if (this.mMaxLineWidth > 0)
		{
			this.mProcessedText = this.mFont.WrapText(this.mProcessedText, (float)this.mMaxLineWidth / base.cachedTransform.localScale.x, this.mMaxLineCount, this.mEncoding, this.mSymbols);
		}
		else if (this.mMaxLineCount > 0)
		{
			this.mProcessedText = this.mFont.WrapText(this.mProcessedText, 100000f, this.mMaxLineCount, this.mEncoding, this.mSymbols);
		}
		this.mSize = (string.IsNullOrEmpty(this.mProcessedText) ? Vector2.one : this.mFont.CalculatePrintedSize(this.mProcessedText, this.mEncoding, this.mSymbols));
		float x = base.cachedTransform.localScale.x;
		this.mSize.x = Mathf.Max(this.mSize.x, (!(this.mFont != null) || x <= 1f) ? 1f : ((float)this.lineWidth / x));
		this.mSize.y = Mathf.Max(this.mSize.y, 1f);
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00055270 File Offset: 0x00053470
	public void MakePositionPerfect()
	{
		float pixelSize = this.font.pixelSize;
		Vector3 localScale = base.cachedTransform.localScale;
		if (this.mFont.size == Mathf.RoundToInt(localScale.x / pixelSize) && this.mFont.size == Mathf.RoundToInt(localScale.y / pixelSize) && base.cachedTransform.localRotation == Quaternion.identity)
		{
			Vector2 vector = this.relativeSize * localScale.x;
			int num = Mathf.RoundToInt(vector.x / pixelSize);
			int num2 = Mathf.RoundToInt(vector.y / pixelSize);
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)Mathf.FloorToInt(localPosition.x / pixelSize);
			localPosition.y = (float)Mathf.CeilToInt(localPosition.y / pixelSize);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
			{
				localPosition.x += 0.5f;
			}
			if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
			{
				localPosition.y -= 0.5f;
			}
			localPosition.x *= pixelSize;
			localPosition.y *= pixelSize;
			if (base.cachedTransform.localPosition != localPosition)
			{
				base.cachedTransform.localPosition = localPosition;
			}
		}
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x00055430 File Offset: 0x00053630
	public override void MakePixelPerfect()
	{
		if (this.mFont != null)
		{
			float pixelSize = this.font.pixelSize;
			Vector3 localScale = base.cachedTransform.localScale;
			localScale.x = (float)this.mFont.size * pixelSize;
			localScale.y = localScale.x;
			localScale.z = 1f;
			Vector2 vector = this.relativeSize * localScale.x;
			int num = Mathf.RoundToInt(vector.x / pixelSize);
			int num2 = Mathf.RoundToInt(vector.y / pixelSize);
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)(Mathf.CeilToInt(localPosition.x / pixelSize * 4f) >> 2);
			localPosition.y = (float)(Mathf.CeilToInt(localPosition.y / pixelSize * 4f) >> 2);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			if (base.cachedTransform.localRotation == Quaternion.identity)
			{
				if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
				{
					localPosition.x += 0.5f;
				}
				if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
				{
					localPosition.y -= 0.5f;
				}
			}
			localPosition.x *= pixelSize;
			localPosition.y *= pixelSize;
			base.cachedTransform.localPosition = localPosition;
			base.cachedTransform.localScale = localScale;
		}
		else
		{
			base.MakePixelPerfect();
		}
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x00055604 File Offset: 0x00053804
	private void ApplyShadow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, int start, int end, float x, float y)
	{
		Color color = this.mEffectColor;
		color.a *= base.alpha * this.mPanel.alpha;
		Color32 color2 = ((!this.font.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		for (int i = start; i < end; i++)
		{
			verts.Add(verts.buffer[i]);
			uvs.Add(uvs.buffer[i]);
			cols.Add(cols.buffer[i]);
			Vector3 vector = verts.buffer[i];
			vector.x += x;
			vector.y += y;
			verts.buffer[i] = vector;
			cols.buffer[i] = color2;
		}
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x0005570C File Offset: 0x0005390C
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		if (this.mFont == null)
		{
			return;
		}
		this.MakePositionPerfect();
		UIWidget.Pivot pivot = base.pivot;
		int num = verts.size;
		Color color = base.color;
		if (Localizer.ShowStatuses && !string.IsNullOrEmpty(this._id))
		{
			Color color2 = color;
			color = Localizer.GetColor(this._id);
			color.a = color2.a;
		}
		color.a *= this.mPanel.alpha;
		if (this.font.premultipliedAlpha)
		{
			color = NGUITools.ApplyPMA(color);
		}
		if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.TopLeft || pivot == UIWidget.Pivot.BottomLeft)
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Left, 0, this.mPremultiply);
		}
		else if (pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.BottomRight)
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Right, Mathf.RoundToInt(this.relativeSize.x * (float)this.mFont.size), this.mPremultiply);
		}
		else
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Center, Mathf.RoundToInt(this.relativeSize.x * (float)this.mFont.size), this.mPremultiply);
		}
		if (this.effectStyle != UILabel.Effect.None)
		{
			Vector3 localScale = base.cachedTransform.localScale;
			if (localScale.x == 0f || localScale.y == 0f)
			{
				return;
			}
			int num2 = verts.size;
			float num3 = 1f / (float)this.mFont.size;
			float num4 = num3 * this.mEffectDistance.x;
			float num5 = num3 * this.mEffectDistance.y;
			this.ApplyShadow(verts, uvs, cols, num, num2, num4, -num5);
			if (this.effectStyle == UILabel.Effect.Outline)
			{
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, -num4, num5);
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, num4, num5);
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, -num4, -num5);
			}
		}
	}

	// Token: 0x04000CCF RID: 3279
	[SerializeField]
	[HideInInspector]
	private UIFontBase mFont;

	// Token: 0x04000CD0 RID: 3280
	[SerializeField]
	[HideInInspector]
	private string mText = string.Empty;

	// Token: 0x04000CD1 RID: 3281
	[SerializeField]
	[HideInInspector]
	private int mMaxLineWidth;

	// Token: 0x04000CD2 RID: 3282
	[SerializeField]
	[HideInInspector]
	private bool mEncoding = true;

	// Token: 0x04000CD3 RID: 3283
	[SerializeField]
	[HideInInspector]
	private int mMaxLineCount;

	// Token: 0x04000CD4 RID: 3284
	[SerializeField]
	[HideInInspector]
	private bool mPassword;

	// Token: 0x04000CD5 RID: 3285
	[HideInInspector]
	[SerializeField]
	private bool mShowLastChar;

	// Token: 0x04000CD6 RID: 3286
	[HideInInspector]
	[SerializeField]
	private UILabel.Effect mEffectStyle;

	// Token: 0x04000CD7 RID: 3287
	[SerializeField]
	[HideInInspector]
	private Color mEffectColor = Color.black;

	// Token: 0x04000CD8 RID: 3288
	[HideInInspector]
	[SerializeField]
	private UIFontBase.SymbolStyle mSymbols = UIFontBase.SymbolStyle.Uncolored;

	// Token: 0x04000CD9 RID: 3289
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance = Vector2.one;

	// Token: 0x04000CDA RID: 3290
	[SerializeField]
	[HideInInspector]
	private float mLineWidth;

	// Token: 0x04000CDB RID: 3291
	[SerializeField]
	[HideInInspector]
	private bool mMultiline = true;

	// Token: 0x04000CDC RID: 3292
	private bool mShouldBeProcessed = true;

	// Token: 0x04000CDD RID: 3293
	private string mProcessedText;

	// Token: 0x04000CDE RID: 3294
	private Vector3 mLastScale = Vector3.one;

	// Token: 0x04000CDF RID: 3295
	private string mLastText = string.Empty;

	// Token: 0x04000CE0 RID: 3296
	private int mLastWidth;

	// Token: 0x04000CE1 RID: 3297
	private bool mLastEncoding = true;

	// Token: 0x04000CE2 RID: 3298
	private int mLastCount;

	// Token: 0x04000CE3 RID: 3299
	private bool mLastPass;

	// Token: 0x04000CE4 RID: 3300
	private bool mLastShow;

	// Token: 0x04000CE5 RID: 3301
	private UILabel.Effect mLastEffect;

	// Token: 0x04000CE6 RID: 3302
	private Vector3 mSize = Vector3.zero;

	// Token: 0x04000CE7 RID: 3303
	private bool mPremultiply;

	// Token: 0x04000CE8 RID: 3304
	private string _id = string.Empty;

	// Token: 0x020002BD RID: 701
	public enum Effect
	{
		// Token: 0x04000CEA RID: 3306
		None,
		// Token: 0x04000CEB RID: 3307
		Shadow,
		// Token: 0x04000CEC RID: 3308
		Outline
	}
}
