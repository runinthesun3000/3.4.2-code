using System;
using UnityEngine;

// Token: 0x020002C5 RID: 709
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Sprite (Basic)")]
public class UISprite : UIWidget
{
	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06001257 RID: 4695 RVA: 0x00010FB1 File Offset: 0x0000F1B1
	public Rect outerUV
	{
		get
		{
			this.UpdateUVs(false);
			return this.mOuterUV;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06001258 RID: 4696 RVA: 0x00010FC0 File Offset: 0x0000F1C0
	// (set) Token: 0x06001259 RID: 4697 RVA: 0x00057F4C File Offset: 0x0005614C
	public UIAtlas atlas
	{
		get
		{
			return this.mAtlas;
		}
		set
		{
			if (this.mAtlas != value)
			{
				this.mAtlas = value;
				this.mSpriteSet = false;
				this.mSprite = null;
				this.material = ((!(this.mAtlas != null)) ? null : this.mAtlas.spriteMaterial);
				if (string.IsNullOrEmpty(this.mSpriteName) && this.mAtlas != null && this.mAtlas.spriteList.Count > 0)
				{
					this.SetAtlasSprite(this.mAtlas.spriteList[0]);
					this.mSpriteName = this.mSprite.name;
				}
				if (!string.IsNullOrEmpty(this.mSpriteName))
				{
					string text = this.mSpriteName;
					this.mSpriteName = string.Empty;
					this.spriteName = text;
					this.mChanged = true;
					this.UpdateUVs(true);
				}
			}
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x0600125A RID: 4698 RVA: 0x00010FC8 File Offset: 0x0000F1C8
	// (set) Token: 0x0600125B RID: 4699 RVA: 0x00058040 File Offset: 0x00056240
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(this.mSpriteName))
				{
					return;
				}
				this.mSpriteName = string.Empty;
				this.mSprite = null;
				this.mChanged = true;
			}
			else if (this.mSpriteName != value)
			{
				this.mSpriteName = value;
				this.mSprite = null;
				this.mChanged = true;
				if (this.isValid)
				{
					this.UpdateUVs(true);
				}
			}
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x0600125C RID: 4700 RVA: 0x00010FD0 File Offset: 0x0000F1D0
	public bool isValid
	{
		get
		{
			return this.GetAtlasSprite() != null;
		}
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x000580C0 File Offset: 0x000562C0
	public UIAtlas.Sprite GetAtlasSprite()
	{
		if (!this.mSpriteSet)
		{
			this.mSprite = null;
		}
		if (this.mSprite == null && this.mAtlas != null)
		{
			if (!string.IsNullOrEmpty(this.mSpriteName))
			{
				UIAtlas.Sprite sprite = this.mAtlas.GetSprite(this.mSpriteName);
				if (sprite == null)
				{
					return null;
				}
				this.SetAtlasSprite(sprite);
			}
			if (this.mSprite == null && this.mAtlas.spriteList.Count > 0)
			{
				UIAtlas.Sprite sprite2 = this.mAtlas.spriteList[0];
				if (sprite2 == null)
				{
					return null;
				}
				this.SetAtlasSprite(sprite2);
				if (this.mSprite == null)
				{
					Debug.LogError(this.mAtlas.name + " seems to have a null sprite!");
					return null;
				}
				this.mSpriteName = this.mSprite.name;
			}
			if (this.mSprite != null)
			{
				this.material = this.mAtlas.spriteMaterial;
			}
		}
		return this.mSprite;
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x000581C8 File Offset: 0x000563C8
	protected void SetAtlasSprite(UIAtlas.Sprite sp)
	{
		this.mChanged = true;
		this.mSpriteSet = true;
		if (sp != null)
		{
			this.mSprite = sp;
			this.mSpriteName = this.mSprite.name;
		}
		else
		{
			this.mSpriteName = ((this.mSprite == null) ? string.Empty : this.mSprite.name);
			this.mSprite = sp;
		}
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x0600125F RID: 4703 RVA: 0x00058234 File Offset: 0x00056434
	public override Vector2 pivotOffset
	{
		get
		{
			Vector2 zero = Vector2.zero;
			if (this.isValid)
			{
				UIWidget.Pivot pivot = base.pivot;
				if (pivot == UIWidget.Pivot.Top || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Bottom)
				{
					zero.x = (-1f - this.mSprite.paddingRight + this.mSprite.paddingLeft) * 0.5f;
				}
				else if (pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.BottomRight)
				{
					zero.x = -1f - this.mSprite.paddingRight;
				}
				else
				{
					zero.x = this.mSprite.paddingLeft;
				}
				if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Right)
				{
					zero.y = (1f + this.mSprite.paddingBottom - this.mSprite.paddingTop) * 0.5f;
				}
				else if (pivot == UIWidget.Pivot.BottomLeft || pivot == UIWidget.Pivot.Bottom || pivot == UIWidget.Pivot.BottomRight)
				{
					zero.y = 1f + this.mSprite.paddingBottom;
				}
				else
				{
					zero.y = -this.mSprite.paddingTop;
				}
			}
			return zero;
		}
	}

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x06001260 RID: 4704 RVA: 0x0005836C File Offset: 0x0005656C
	public override Material material
	{
		get
		{
			Material material = base.material;
			if (material == null)
			{
				material = ((!(this.mAtlas != null)) ? null : this.mAtlas.spriteMaterial);
				this.mSprite = null;
				this.material = material;
				if (material != null)
				{
					this.UpdateUVs(true);
				}
			}
			return material;
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x06001261 RID: 4705 RVA: 0x00010FDE File Offset: 0x0000F1DE
	public virtual Vector4 border
	{
		get
		{
			return Vector4.zero;
		}
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x000583D4 File Offset: 0x000565D4
	public virtual void UpdateUVs(bool force)
	{
		if (this.isValid && (force || this.mOuter != this.mSprite.outer))
		{
			Texture mainTexture = this.mainTexture;
			if (mainTexture != null)
			{
				this.mOuter = this.mSprite.outer;
				this.mOuterUV = this.mOuter;
				if (this.mAtlas.coordinates == UIAtlas.Coordinates.Pixels)
				{
					this.mOuterUV = NGUIMath.ConvertToTexCoords(this.mOuterUV, mainTexture.width, mainTexture.height);
				}
				this.mChanged = true;
			}
		}
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x00058474 File Offset: 0x00056674
	public override void MakePixelPerfect()
	{
		if (!this.isValid)
		{
			return;
		}
		Texture mainTexture = this.mainTexture;
		Vector3 localScale = base.cachedTransform.localScale;
		if (mainTexture != null)
		{
			Rect rect = NGUIMath.ConvertToPixels(this.outerUV, mainTexture.width, mainTexture.height, true);
			float pixelSize = this.atlas.pixelSize;
			localScale.x = (float)Mathf.RoundToInt(rect.width * pixelSize) * Mathf.Sign(localScale.x);
			localScale.y = (float)Mathf.RoundToInt(rect.height * pixelSize) * Mathf.Sign(localScale.y);
			localScale.z = 1f;
			base.cachedTransform.localScale = localScale;
		}
		int num = Mathf.RoundToInt(Mathf.Abs(localScale.x) * (1f + this.mSprite.paddingLeft + this.mSprite.paddingRight));
		int num2 = Mathf.RoundToInt(Mathf.Abs(localScale.y) * (1f + this.mSprite.paddingTop + this.mSprite.paddingBottom));
		Vector3 localPosition = base.cachedTransform.localPosition;
		localPosition.x = (float)(Mathf.CeilToInt(localPosition.x * 4f) >> 2);
		localPosition.y = (float)(Mathf.CeilToInt(localPosition.y * 4f) >> 2);
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
		{
			localPosition.x += 0.5f;
		}
		if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
		{
			localPosition.y += 0.5f;
		}
		base.cachedTransform.localPosition = localPosition;
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x00010FE5 File Offset: 0x0000F1E5
	protected override void OnStart()
	{
		if (this.mAtlas != null)
		{
			this.UpdateUVs(true);
		}
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x0005867C File Offset: 0x0005687C
	public override bool OnUpdate()
	{
		if (this.mLastName != this.mSpriteName)
		{
			this.mSprite = null;
			this.mChanged = true;
			this.mLastName = this.mSpriteName;
			this.UpdateUVs(false);
			return true;
		}
		this.UpdateUVs(false);
		return false;
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x000586CC File Offset: 0x000568CC
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Vector2 vector = new Vector2(this.mOuterUV.xMin, this.mOuterUV.yMin);
		Vector2 vector2 = new Vector2(this.mOuterUV.xMax, this.mOuterUV.yMax);
		verts.Add(new Vector3(1f, 0f, 0f));
		verts.Add(new Vector3(1f, -1f, 0f));
		verts.Add(new Vector3(0f, -1f, 0f));
		verts.Add(new Vector3(0f, 0f, 0f));
		uvs.Add(vector2);
		uvs.Add(new Vector2(vector2.x, vector.y));
		uvs.Add(vector);
		uvs.Add(new Vector2(vector.x, vector2.y));
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!this.atlas.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
	}

	// Token: 0x04000D28 RID: 3368
	[SerializeField]
	[HideInInspector]
	private UIAtlas mAtlas;

	// Token: 0x04000D29 RID: 3369
	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	// Token: 0x04000D2A RID: 3370
	protected UIAtlas.Sprite mSprite;

	// Token: 0x04000D2B RID: 3371
	protected Rect mOuter;

	// Token: 0x04000D2C RID: 3372
	protected Rect mOuterUV;

	// Token: 0x04000D2D RID: 3373
	private bool mSpriteSet;

	// Token: 0x04000D2E RID: 3374
	private string mLastName = string.Empty;
}
