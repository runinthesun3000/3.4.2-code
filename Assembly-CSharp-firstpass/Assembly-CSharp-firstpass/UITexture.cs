using System;
using UnityEngine;

// Token: 0x020002CC RID: 716
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Texture")]
public class UITexture : UIWidget
{
	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06001282 RID: 4738 RVA: 0x0001118C File Offset: 0x0000F38C
	// (set) Token: 0x06001283 RID: 4739 RVA: 0x00011194 File Offset: 0x0000F394
	public Rect uvRect
	{
		get
		{
			return this.mRect;
		}
		set
		{
			if (this.mRect != value)
			{
				this.mRect = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06001284 RID: 4740 RVA: 0x00059194 File Offset: 0x00057394
	// (set) Token: 0x06001285 RID: 4741 RVA: 0x000591F8 File Offset: 0x000573F8
	public Shader shader
	{
		get
		{
			if (this.mShader == null)
			{
				Material material = this.material;
				if (material != null)
				{
					this.mShader = material.shader;
				}
				if (this.mShader == null)
				{
					this.mShader = Shader.Find("Unlit/Texture");
				}
			}
			return this.mShader;
		}
		set
		{
			if (this.mShader != value)
			{
				this.mShader = value;
				Material material = this.material;
				if (material != null)
				{
					material.shader = value;
				}
				this.mPMA = -1;
			}
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06001286 RID: 4742 RVA: 0x000111B4 File Offset: 0x0000F3B4
	public bool hasDynamicMaterial
	{
		get
		{
			return this.mDynamicMat != null;
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06001287 RID: 4743 RVA: 0x000071A6 File Offset: 0x000053A6
	public override bool keepMaterial
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06001288 RID: 4744 RVA: 0x00059240 File Offset: 0x00057440
	// (set) Token: 0x06001289 RID: 4745 RVA: 0x000592F0 File Offset: 0x000574F0
	public override Material material
	{
		get
		{
			if (!this.mCreatingMat && this.mMat == null)
			{
				this.mCreatingMat = true;
				if (this.mainTexture != null)
				{
					if (this.mShader == null)
					{
						this.mShader = Shader.Find("Unlit/Texture");
					}
					this.mDynamicMat = new Material(this.mShader);
					this.mDynamicMat.hideFlags = HideFlags.DontSave;
					this.mDynamicMat.mainTexture = this.mainTexture;
					base.material = this.mDynamicMat;
					this.mPMA = 0;
				}
				this.mCreatingMat = false;
			}
			return this.mMat;
		}
		set
		{
			if (this.mDynamicMat != value && this.mDynamicMat != null)
			{
				NGUITools.Destroy(this.mDynamicMat);
				this.mDynamicMat = null;
			}
			base.material = value;
			this.mPMA = -1;
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x0600128A RID: 4746 RVA: 0x00059340 File Offset: 0x00057540
	public bool premultipliedAlpha
	{
		get
		{
			if (this.mPMA == -1)
			{
				Material material = this.material;
				this.mPMA = ((!(material != null) || !(material.shader != null) || !material.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x0600128B RID: 4747 RVA: 0x000111C2 File Offset: 0x0000F3C2
	// (set) Token: 0x0600128C RID: 4748 RVA: 0x000593B0 File Offset: 0x000575B0
	public override Texture mainTexture
	{
		get
		{
			return (!(this.mTexture != null)) ? base.mainTexture : this.mTexture;
		}
		set
		{
			if (this.mPanel != null && this.mMat != null)
			{
				this.mPanel.RemoveWidget(this);
			}
			if (this.mMat == null)
			{
				this.mDynamicMat = new Material(this.shader);
				this.mDynamicMat.hideFlags = HideFlags.DontSave;
				this.mMat = this.mDynamicMat;
			}
			this.mPanel = null;
			this.mTex = value;
			this.mTexture = value;
			this.mMat.mainTexture = value;
			if (base.enabled)
			{
				base.CreatePanel();
			}
		}
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x000111E6 File Offset: 0x0000F3E6
	private void OnDestroy()
	{
		NGUITools.Destroy(this.mDynamicMat);
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x00059458 File Offset: 0x00057658
	public override void MakePixelPerfect()
	{
		Texture mainTexture = this.mainTexture;
		if (mainTexture != null)
		{
			Vector3 localScale = base.cachedTransform.localScale;
			localScale.x = (float)mainTexture.width * this.uvRect.width;
			localScale.y = (float)mainTexture.height * this.uvRect.height;
			localScale.z = 1f;
			base.cachedTransform.localScale = localScale;
		}
		base.MakePixelPerfect();
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x000594DC File Offset: 0x000576DC
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!this.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		verts.Add(new Vector3(1f, 0f, 0f));
		verts.Add(new Vector3(1f, -1f, 0f));
		verts.Add(new Vector3(0f, -1f, 0f));
		verts.Add(new Vector3(0f, 0f, 0f));
		uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMax));
		uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMin));
		uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMin));
		uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMax));
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
	}

	// Token: 0x04000D55 RID: 3413
	[SerializeField]
	[HideInInspector]
	private Rect mRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04000D56 RID: 3414
	[SerializeField]
	[HideInInspector]
	private Shader mShader;

	// Token: 0x04000D57 RID: 3415
	[SerializeField]
	[HideInInspector]
	private Texture mTexture;

	// Token: 0x04000D58 RID: 3416
	private Material mDynamicMat;

	// Token: 0x04000D59 RID: 3417
	private bool mCreatingMat;

	// Token: 0x04000D5A RID: 3418
	private int mPMA = -1;
}
