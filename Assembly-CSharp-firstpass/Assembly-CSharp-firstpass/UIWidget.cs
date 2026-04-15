using System;
using UnityEngine;

// Token: 0x0200028F RID: 655
public abstract class UIWidget : MonoBehaviour
{
	// Token: 0x1700022E RID: 558
	// (get) Token: 0x060010B8 RID: 4280 RVA: 0x0000FC24 File Offset: 0x0000DE24
	public bool isVisible
	{
		get
		{
			return this.finalAlpha > 0.001f;
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0000FC33 File Offset: 0x0000DE33
	// (set) Token: 0x060010BA RID: 4282 RVA: 0x0000FC3B File Offset: 0x0000DE3B
	public Color color
	{
		get
		{
			return this.mColor;
		}
		set
		{
			if (!this.mColor.Equals(value))
			{
				this.mColor = value;
				this.mChanged = true;
			}
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x060010BB RID: 4283 RVA: 0x0000FC61 File Offset: 0x0000DE61
	// (set) Token: 0x060010BC RID: 4284 RVA: 0x0004D4F8 File Offset: 0x0004B6F8
	public float alpha
	{
		get
		{
			return this.mColor.a;
		}
		set
		{
			Color color = this.mColor;
			color.a = value;
			this.color = color;
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x060010BD RID: 4285 RVA: 0x0004D51C File Offset: 0x0004B71C
	public float finalAlpha
	{
		get
		{
			if (this.mPanel == null)
			{
				this.CreatePanel();
			}
			return (!(this.mPanel != null)) ? this.mColor.a : (this.mColor.a * this.mPanel.alpha);
		}
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x060010BE RID: 4286 RVA: 0x0000FC6E File Offset: 0x0000DE6E
	// (set) Token: 0x060010BF RID: 4287 RVA: 0x0000FC76 File Offset: 0x0000DE76
	public UIWidget.Pivot pivot
	{
		get
		{
			return this.mPivot;
		}
		set
		{
			if (this.mPivot != value)
			{
				this.mPivot = value;
				this.mChanged = true;
			}
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0000FC92 File Offset: 0x0000DE92
	// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0000FC9A File Offset: 0x0000DE9A
	public int depth
	{
		get
		{
			return this.mDepth;
		}
		set
		{
			if (this.mDepth != value)
			{
				this.mDepth = value;
				if (this.mPanel != null)
				{
					this.mPanel.MarkMaterialAsChanged(this.material, true);
				}
			}
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0000FCD2 File Offset: 0x0000DED2
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0000FCF7 File Offset: 0x0000DEF7
	// (set) Token: 0x060010C4 RID: 4292 RVA: 0x0004D578 File Offset: 0x0004B778
	public virtual Material material
	{
		get
		{
			return this.mMat;
		}
		set
		{
			if (this.mMat != value)
			{
				if (this.mMat != null && this.mPanel != null)
				{
					this.mPanel.RemoveWidget(this);
				}
				this.mPanel = null;
				this.mMat = value;
				this.mTex = null;
				if (this.mMat != null)
				{
					this.CreatePanel();
				}
			}
		}
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0004D5F0 File Offset: 0x0004B7F0
	// (set) Token: 0x060010C6 RID: 4294 RVA: 0x0004D690 File Offset: 0x0004B890
	public virtual Texture mainTexture
	{
		get
		{
			Material material = this.material;
			if (material != null)
			{
				if (material.mainTexture != null)
				{
					this.mTex = material.mainTexture;
				}
				else if (this.mTex != null)
				{
					if (this.mPanel != null)
					{
						this.mPanel.RemoveWidget(this);
					}
					this.mPanel = null;
					this.mMat.mainTexture = this.mTex;
					if (base.enabled)
					{
						this.CreatePanel();
					}
				}
			}
			return this.mTex;
		}
		set
		{
			Material material = this.material;
			if (material == null || material.mainTexture != value)
			{
				if (this.mPanel != null)
				{
					this.mPanel.RemoveWidget(this);
				}
				this.mPanel = null;
				this.mTex = value;
				material = this.material;
				if (material != null)
				{
					material.mainTexture = value;
					if (base.enabled)
					{
						this.CreatePanel();
					}
				}
			}
		}
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0000FCFF File Offset: 0x0000DEFF
	public bool HasChanged()
	{
		return this.mChanged;
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0000FD07 File Offset: 0x0000DF07
	// (set) Token: 0x060010C9 RID: 4297 RVA: 0x0000FD26 File Offset: 0x0000DF26
	public UIPanel panel
	{
		get
		{
			if (this.mPanel == null)
			{
				this.CreatePanel();
			}
			return this.mPanel;
		}
		set
		{
			this.mPanel = value;
		}
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x060010CA RID: 4298 RVA: 0x0000FD2F File Offset: 0x0000DF2F
	// (set) Token: 0x060010CB RID: 4299 RVA: 0x0000FD37 File Offset: 0x0000DF37
	public int visibleFlag
	{
		get
		{
			return this.mVisibleFlag;
		}
		set
		{
			this.mVisibleFlag = value;
		}
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x0000FD40 File Offset: 0x0000DF40
	public static int CompareFunc(UIWidget left, UIWidget right)
	{
		if (left.mDepth > right.mDepth)
		{
			return 1;
		}
		if (left.mDepth < right.mDepth)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x0000FD69 File Offset: 0x0000DF69
	public void MarkAsChangedLite()
	{
		this.mChanged = true;
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x0004D718 File Offset: 0x0004B918
	public virtual void MarkAsChanged()
	{
		this.mChanged = true;
		if (this.mPanel != null && base.enabled && NGUITools.GetActive(base.gameObject) && !Application.isPlaying && this.material != null)
		{
			this.mPanel.AddWidget(this);
			this.CheckLayer();
		}
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x0004D788 File Offset: 0x0004B988
	public void CreatePanel()
	{
		if (this.mPanel == null && base.enabled && NGUITools.GetActive(base.gameObject) && this.material != null)
		{
			this.mPanel = UIPanel.Find(this.cachedTransform);
			if (this.mPanel != null)
			{
				this.CheckLayer();
				this.mPanel.AddWidget(this);
				this.mChanged = true;
			}
		}
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x0004D810 File Offset: 0x0004BA10
	public void CheckLayer()
	{
		if (this.mPanel != null && this.mPanel.gameObject.layer != base.gameObject.layer)
		{
			Debug.LogWarning("You can't place widgets on a layer different than the UIPanel that manages them.\nIf you want to move widgets to a different layer, parent them to a new panel instead.", this);
			base.gameObject.layer = this.mPanel.gameObject.layer;
		}
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x0004D874 File Offset: 0x0004BA74
	public void CheckParent()
	{
		if (this.mPanel != null)
		{
			bool flag = true;
			Transform transform = this.cachedTransform.parent;
			while (transform != null)
			{
				if (transform == this.mPanel.cachedTransform)
				{
					break;
				}
				if (!this.mPanel.WatchesTransform(transform))
				{
					flag = false;
					break;
				}
				transform = transform.parent;
			}
			if (!flag)
			{
				if (!this.keepMaterial || Application.isPlaying)
				{
					this.material = null;
				}
				this.mPanel = null;
				this.CreatePanel();
			}
		}
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0000FD72 File Offset: 0x0000DF72
	protected virtual void Awake()
	{
		this.mPlayMode = Application.isPlaying;
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x0000FD7F File Offset: 0x0000DF7F
	private void OnEnable()
	{
		this.mChanged = true;
		if (!this.keepMaterial)
		{
			this.mMat = null;
			this.mTex = null;
		}
		this.mPanel = null;
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x0000FDA8 File Offset: 0x0000DFA8
	private void Start()
	{
		this.OnStart();
		this.CreatePanel();
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x0004D91C File Offset: 0x0004BB1C
	public void Update()
	{
		this.CheckLayer();
		if (this.mPanel == null)
		{
			this.CreatePanel();
		}
		Vector3 localScale = this.cachedTransform.localScale;
		if (localScale.z != 1f)
		{
			localScale.z = 1f;
			this.mTrans.localScale = localScale;
		}
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x0000FDB6 File Offset: 0x0000DFB6
	private void OnDisable()
	{
		if (!this.keepMaterial)
		{
			this.material = null;
		}
		else if (this.mPanel != null)
		{
			this.mPanel.RemoveWidget(this);
		}
		this.mPanel = null;
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x0000FDF3 File Offset: 0x0000DFF3
	private void OnDestroy()
	{
		if (this.mPanel != null)
		{
			this.mPanel.RemoveWidget(this);
			this.mPanel = null;
		}
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x0004D97C File Offset: 0x0004BB7C
	public bool UpdateGeometry(ref Matrix4x4 worldToPanel, bool parentMoved, bool generateNormals)
	{
		if (this.material == null)
		{
			return false;
		}
		if (this.OnUpdate() || this.mChanged)
		{
			this.mChanged = false;
			this.mGeom.Clear();
			this.OnFill(this.mGeom.verts, this.mGeom.uvs, this.mGeom.cols);
			if (this.mGeom.hasVertices)
			{
				Vector3 vector = this.pivotOffset;
				Vector2 relativeSize = this.relativeSize;
				vector.x *= relativeSize.x;
				vector.y *= relativeSize.y;
				this.mGeom.ApplyOffset(vector);
				this.mGeom.ApplyTransform(worldToPanel * this.cachedTransform.localToWorldMatrix, generateNormals);
			}
			return true;
		}
		if (this.mGeom.hasVertices && parentMoved)
		{
			this.mGeom.ApplyTransform(worldToPanel * this.cachedTransform.localToWorldMatrix, generateNormals);
		}
		return false;
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x0000FE19 File Offset: 0x0000E019
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		this.mGeom.WriteToBuffers(v, u, c, n, t);
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x0004DAA4 File Offset: 0x0004BCA4
	public virtual void MakePixelPerfect()
	{
		Vector3 localScale = this.cachedTransform.localScale;
		int num = Mathf.RoundToInt(localScale.x);
		int num2 = Mathf.RoundToInt(localScale.y);
		localScale.x = (float)num;
		localScale.y = (float)num2;
		localScale.z = 1f;
		Vector3 localPosition = this.cachedTransform.localPosition;
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		if (num % 2 == 1 && (this.pivot == UIWidget.Pivot.Top || this.pivot == UIWidget.Pivot.Center || this.pivot == UIWidget.Pivot.Bottom))
		{
			localPosition.x = Mathf.Floor(localPosition.x) + 0.5f;
		}
		else
		{
			localPosition.x = Mathf.Round(localPosition.x);
		}
		if (num2 % 2 == 1 && (this.pivot == UIWidget.Pivot.Left || this.pivot == UIWidget.Pivot.Center || this.pivot == UIWidget.Pivot.Right))
		{
			localPosition.y = Mathf.Ceil(localPosition.y) - 0.5f;
		}
		else
		{
			localPosition.y = Mathf.Round(localPosition.y);
		}
		this.cachedTransform.localPosition = localPosition;
		this.cachedTransform.localScale = localScale;
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x060010DB RID: 4315 RVA: 0x0004DBEC File Offset: 0x0004BDEC
	public virtual Vector2 pivotOffset
	{
		get
		{
			Vector2 zero = Vector2.zero;
			if (this.mPivot == UIWidget.Pivot.Top || this.mPivot == UIWidget.Pivot.Center || this.mPivot == UIWidget.Pivot.Bottom)
			{
				zero.x = -0.5f;
			}
			else if (this.mPivot == UIWidget.Pivot.TopRight || this.mPivot == UIWidget.Pivot.Right || this.mPivot == UIWidget.Pivot.BottomRight)
			{
				zero.x = -1f;
			}
			if (this.mPivot == UIWidget.Pivot.Left || this.mPivot == UIWidget.Pivot.Center || this.mPivot == UIWidget.Pivot.Right)
			{
				zero.y = 0.5f;
			}
			else if (this.mPivot == UIWidget.Pivot.BottomLeft || this.mPivot == UIWidget.Pivot.Bottom || this.mPivot == UIWidget.Pivot.BottomRight)
			{
				zero.y = 1f;
			}
			return zero;
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x060010DC RID: 4316 RVA: 0x0000FE2D File Offset: 0x0000E02D
	public virtual Vector2 relativeSize
	{
		get
		{
			return Vector2.one;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x060010DD RID: 4317 RVA: 0x00008FA5 File Offset: 0x000071A5
	public virtual bool keepMaterial
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x000055D5 File Offset: 0x000037D5
	protected virtual void OnStart()
	{
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x00008FA5 File Offset: 0x000071A5
	public virtual bool OnUpdate()
	{
		return false;
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x000055D5 File Offset: 0x000037D5
	public virtual void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
	}

	// Token: 0x04000BAC RID: 2988
	[HideInInspector]
	[SerializeField]
	protected Material mMat;

	// Token: 0x04000BAD RID: 2989
	[HideInInspector]
	[SerializeField]
	protected Texture mTex;

	// Token: 0x04000BAE RID: 2990
	[HideInInspector]
	[SerializeField]
	private Color mColor = Color.white;

	// Token: 0x04000BAF RID: 2991
	[SerializeField]
	[HideInInspector]
	private UIWidget.Pivot mPivot = UIWidget.Pivot.Center;

	// Token: 0x04000BB0 RID: 2992
	[HideInInspector]
	[SerializeField]
	private int mDepth;

	// Token: 0x04000BB1 RID: 2993
	protected Transform mTrans;

	// Token: 0x04000BB2 RID: 2994
	protected UIPanel mPanel;

	// Token: 0x04000BB3 RID: 2995
	protected bool mChanged = true;

	// Token: 0x04000BB4 RID: 2996
	protected bool mPlayMode = true;

	// Token: 0x04000BB5 RID: 2997
	private Vector3 mDiffPos;

	// Token: 0x04000BB6 RID: 2998
	private Quaternion mDiffRot;

	// Token: 0x04000BB7 RID: 2999
	private Vector3 mDiffScale;

	// Token: 0x04000BB8 RID: 3000
	private int mVisibleFlag = -1;

	// Token: 0x04000BB9 RID: 3001
	private UIGeometry mGeom = new UIGeometry();

	// Token: 0x02000290 RID: 656
	public enum Pivot
	{
		// Token: 0x04000BBB RID: 3003
		TopLeft,
		// Token: 0x04000BBC RID: 3004
		Top,
		// Token: 0x04000BBD RID: 3005
		TopRight,
		// Token: 0x04000BBE RID: 3006
		Left,
		// Token: 0x04000BBF RID: 3007
		Center,
		// Token: 0x04000BC0 RID: 3008
		Right,
		// Token: 0x04000BC1 RID: 3009
		BottomLeft,
		// Token: 0x04000BC2 RID: 3010
		Bottom,
		// Token: 0x04000BC3 RID: 3011
		BottomRight
	}
}
