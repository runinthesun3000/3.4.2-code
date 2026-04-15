using System;
using UnityEngine;

// Token: 0x02000264 RID: 612
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Scroll Bar")]
public class UIScrollBar : MonoBehaviour
{
	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0000EFE6 File Offset: 0x0000D1E6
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

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0000F00B File Offset: 0x0000D20B
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = NGUITools.FindCameraForLayer(base.gameObject.layer);
			}
			return this.mCam;
		}
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000F85 RID: 3973 RVA: 0x0000F03A File Offset: 0x0000D23A
	// (set) Token: 0x06000F86 RID: 3974 RVA: 0x0000F042 File Offset: 0x0000D242
	public UISprite background
	{
		get
		{
			return this.mBG;
		}
		set
		{
			if (this.mBG != value)
			{
				this.mBG = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0000F063 File Offset: 0x0000D263
	// (set) Token: 0x06000F88 RID: 3976 RVA: 0x0000F06B File Offset: 0x0000D26B
	public UISprite foreground
	{
		get
		{
			return this.mFG;
		}
		set
		{
			if (this.mFG != value)
			{
				this.mFG = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0000F08C File Offset: 0x0000D28C
	// (set) Token: 0x06000F8A RID: 3978 RVA: 0x00048188 File Offset: 0x00046388
	public UIScrollBar.Direction direction
	{
		get
		{
			return this.mDir;
		}
		set
		{
			if (this.mDir != value)
			{
				this.mDir = value;
				this.mIsDirty = true;
				if (this.mBG != null)
				{
					Transform cachedTransform = this.mBG.cachedTransform;
					Vector3 localScale = cachedTransform.localScale;
					if ((this.mDir == UIScrollBar.Direction.Vertical && localScale.x > localScale.y) || (this.mDir == UIScrollBar.Direction.Horizontal && localScale.x < localScale.y))
					{
						float x = localScale.x;
						localScale.x = localScale.y;
						localScale.y = x;
						cachedTransform.localScale = localScale;
						this.ForceUpdate();
						if (this.mBG.collider != null)
						{
							NGUITools.AddWidgetCollider(this.mBG.gameObject);
						}
						if (this.mFG.collider != null)
						{
							NGUITools.AddWidgetCollider(this.mFG.gameObject);
						}
					}
				}
			}
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06000F8B RID: 3979 RVA: 0x0000F094 File Offset: 0x0000D294
	// (set) Token: 0x06000F8C RID: 3980 RVA: 0x0000F09C File Offset: 0x0000D29C
	public bool inverted
	{
		get
		{
			return this.mInverted;
		}
		set
		{
			if (this.mInverted != value)
			{
				this.mInverted = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06000F8D RID: 3981 RVA: 0x0000F0B8 File Offset: 0x0000D2B8
	// (set) Token: 0x06000F8E RID: 3982 RVA: 0x0004828C File Offset: 0x0004648C
	public float scrollValue
	{
		get
		{
			return this.mScroll;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mScroll != num)
			{
				this.mScroll = num;
				this.mIsDirty = true;
				if (this.onChange != null)
				{
					this.onChange(this);
				}
			}
		}
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x06000F8F RID: 3983 RVA: 0x0000F0C0 File Offset: 0x0000D2C0
	// (set) Token: 0x06000F90 RID: 3984 RVA: 0x000482D4 File Offset: 0x000464D4
	public float barSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mSize != num)
			{
				this.mSize = num;
				this.mIsDirty = true;
				if (this.onChange != null)
				{
					this.onChange(this);
				}
			}
		}
	}

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x06000F91 RID: 3985 RVA: 0x0004831C File Offset: 0x0004651C
	// (set) Token: 0x06000F92 RID: 3986 RVA: 0x00048368 File Offset: 0x00046568
	public float alpha
	{
		get
		{
			if (this.mFG != null)
			{
				return this.mFG.alpha;
			}
			if (this.mBG != null)
			{
				return this.mBG.alpha;
			}
			return 0f;
		}
		set
		{
			if (this.mFG != null)
			{
				this.mFG.alpha = value;
				NGUITools.SetActiveSelf(this.mFG.gameObject, this.mFG.alpha > 0.001f);
			}
			if (this.mBG != null)
			{
				this.mBG.alpha = value;
				NGUITools.SetActiveSelf(this.mBG.gameObject, this.mBG.alpha > 0.001f);
			}
		}
	}

	// Token: 0x06000F93 RID: 3987 RVA: 0x000483F4 File Offset: 0x000465F4
	private void CenterOnPos(Vector2 localPos)
	{
		if (this.mBG == null || this.mFG == null)
		{
			return;
		}
		Bounds bounds = NGUIMath.CalculateRelativeInnerBounds(this.cachedTransform, this.mBG);
		Bounds bounds2 = NGUIMath.CalculateRelativeInnerBounds(this.cachedTransform, this.mFG);
		if (this.mDir == UIScrollBar.Direction.Horizontal)
		{
			float num = bounds.size.x - bounds2.size.x;
			float num2 = num * 0.5f;
			float num3 = bounds.center.x - num2;
			float num4 = ((num <= 0f) ? 0f : ((localPos.x - num3) / num));
			this.scrollValue = ((!this.mInverted) ? num4 : (1f - num4));
		}
		else
		{
			float num5 = bounds.size.y - bounds2.size.y;
			float num6 = num5 * 0.5f;
			float num7 = bounds.center.y - num6;
			float num8 = ((num5 <= 0f) ? 0f : (1f - (localPos.y - num7) / num5));
			this.scrollValue = ((!this.mInverted) ? num8 : (1f - num8));
		}
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x00048568 File Offset: 0x00046768
	private void Reposition(Vector2 screenPos)
	{
		Transform cachedTransform = this.cachedTransform;
		Plane plane = new Plane(cachedTransform.rotation * Vector3.back, cachedTransform.position);
		Ray ray = this.cachedCamera.ScreenPointToRay(screenPos);
		float num;
		if (!plane.Raycast(ray, out num))
		{
			return;
		}
		this.CenterOnPos(cachedTransform.InverseTransformPoint(ray.GetPoint(num)));
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x0000F0C8 File Offset: 0x0000D2C8
	private void OnPressBackground(GameObject go, bool isPressed)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(UICamera.lastTouchPosition);
		if (!isPressed && this.onDragFinished != null)
		{
			this.onDragFinished();
		}
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x0000F0FC File Offset: 0x0000D2FC
	private void OnDragBackground(GameObject go, Vector2 delta)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(UICamera.lastTouchPosition);
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x000485D4 File Offset: 0x000467D4
	private void OnPressForeground(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			this.mCam = UICamera.currentCamera;
			Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.mFG.cachedTransform);
			this.mScreenPos = this.mCam.WorldToScreenPoint(bounds.center);
		}
		else if (this.onDragFinished != null)
		{
			this.onDragFinished();
		}
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x0000F114 File Offset: 0x0000D314
	private void OnDragForeground(GameObject go, Vector2 delta)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(this.mScreenPos + UICamera.currentTouch.totalDelta);
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x0004863C File Offset: 0x0004683C
	private void Start()
	{
		if (this.background != null && this.background.collider != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.background.gameObject);
			UIEventListener uieventListener2 = uieventListener;
			uieventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onPress, new UIEventListener.BoolDelegate(this.OnPressBackground));
			UIEventListener uieventListener3 = uieventListener;
			uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDragBackground));
		}
		if (this.foreground != null && this.foreground.collider != null)
		{
			UIEventListener uieventListener4 = UIEventListener.Get(this.foreground.gameObject);
			UIEventListener uieventListener5 = uieventListener4;
			uieventListener5.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener5.onPress, new UIEventListener.BoolDelegate(this.OnPressForeground));
			UIEventListener uieventListener6 = uieventListener4;
			uieventListener6.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener6.onDrag, new UIEventListener.VectorDelegate(this.OnDragForeground));
		}
		this.ForceUpdate();
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x0000F13C File Offset: 0x0000D33C
	private void Update()
	{
		if (this.mIsDirty)
		{
			this.ForceUpdate();
		}
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00048748 File Offset: 0x00046948
	public void ForceUpdate()
	{
		this.mIsDirty = false;
		if (this.mBG != null && this.mFG != null)
		{
			this.mSize = Mathf.Clamp01(this.mSize);
			this.mScroll = Mathf.Clamp01(this.mScroll);
			Vector4 border = this.mBG.border;
			Vector4 border2 = this.mFG.border;
			Vector2 vector = new Vector2(Mathf.Max(0f, this.mBG.cachedTransform.localScale.x - border.x - border.z), Mathf.Max(0f, this.mBG.cachedTransform.localScale.y - border.y - border.w));
			float num = ((!this.mInverted) ? this.mScroll : (1f - this.mScroll));
			if (this.mDir == UIScrollBar.Direction.Horizontal)
			{
				Vector2 vector2 = new Vector2(vector.x * this.mSize, vector.y);
				this.mFG.pivot = UIWidget.Pivot.Left;
				this.mBG.pivot = UIWidget.Pivot.Left;
				this.mBG.cachedTransform.localPosition = Vector3.zero;
				this.mFG.cachedTransform.localPosition = new Vector3(border.x - border2.x + (vector.x - vector2.x) * num, 0f, 0f);
				this.mFG.cachedTransform.localScale = new Vector3(vector2.x + border2.x + border2.z, vector2.y + border2.y + border2.w, 1f);
				if (num < 0.999f && num > 0.001f)
				{
					this.mFG.MakePixelPerfect();
				}
			}
			else
			{
				Vector2 vector3 = new Vector2(vector.x, vector.y * this.mSize);
				this.mFG.pivot = UIWidget.Pivot.Top;
				this.mBG.pivot = UIWidget.Pivot.Top;
				this.mBG.cachedTransform.localPosition = Vector3.zero;
				this.mFG.cachedTransform.localPosition = new Vector3(0f, -border.y + border2.y - (vector.y - vector3.y) * num, 0f);
				this.mFG.cachedTransform.localScale = new Vector3(vector3.x + border2.x + border2.z, vector3.y + border2.y + border2.w, 1f);
				if (num < 0.999f && num > 0.001f)
				{
					this.mFG.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x04000AED RID: 2797
	[SerializeField]
	[HideInInspector]
	private UISprite mBG;

	// Token: 0x04000AEE RID: 2798
	[HideInInspector]
	[SerializeField]
	private UISprite mFG;

	// Token: 0x04000AEF RID: 2799
	[HideInInspector]
	[SerializeField]
	private UIScrollBar.Direction mDir;

	// Token: 0x04000AF0 RID: 2800
	[HideInInspector]
	[SerializeField]
	private bool mInverted;

	// Token: 0x04000AF1 RID: 2801
	[HideInInspector]
	[SerializeField]
	private float mScroll;

	// Token: 0x04000AF2 RID: 2802
	[SerializeField]
	[HideInInspector]
	private float mSize = 1f;

	// Token: 0x04000AF3 RID: 2803
	private Transform mTrans;

	// Token: 0x04000AF4 RID: 2804
	private bool mIsDirty;

	// Token: 0x04000AF5 RID: 2805
	private Camera mCam;

	// Token: 0x04000AF6 RID: 2806
	private Vector2 mScreenPos = Vector2.zero;

	// Token: 0x04000AF7 RID: 2807
	public UIScrollBar.OnScrollBarChange onChange;

	// Token: 0x04000AF8 RID: 2808
	public UIScrollBar.OnDragFinished onDragFinished;

	// Token: 0x02000265 RID: 613
	public enum Direction
	{
		// Token: 0x04000AFA RID: 2810
		Horizontal,
		// Token: 0x04000AFB RID: 2811
		Vertical
	}

	// Token: 0x02000266 RID: 614
	// (Invoke) Token: 0x06000F9D RID: 3997
	public delegate void OnScrollBarChange(UIScrollBar sb);

	// Token: 0x02000267 RID: 615
	// (Invoke) Token: 0x06000FA1 RID: 4001
	public delegate void OnDragFinished();
}
