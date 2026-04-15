using System;
using UnityEngine;

// Token: 0x02000255 RID: 597
[ExecuteInEditMode]
[RequireComponent(typeof(UIPanel))]
[AddComponentMenu("NGUI/Interaction/Draggable Panel")]
public class UIDraggablePanel : IgnoreTimeScale
{
	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0000EB6D File Offset: 0x0000CD6D
	public UIPanel panel
	{
		get
		{
			return this.mPanel;
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000F2E RID: 3886 RVA: 0x0000EB75 File Offset: 0x0000CD75
	public Bounds bounds
	{
		get
		{
			if (!this.mCalculatedBounds)
			{
				this.mCalculatedBounds = true;
				this.mBounds = NGUIMath.CalculateRelativeWidgetBounds(this.mTrans, this.mTrans);
			}
			return this.mBounds;
		}
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06000F2F RID: 3887 RVA: 0x000459DC File Offset: 0x00043BDC
	public bool shouldMoveHorizontally
	{
		get
		{
			float num = this.bounds.size.x;
			if (this.mPanel.clipping == UIDrawCall.Clipping.SoftClip)
			{
				num += this.mPanel.clipSoftness.x * 2f;
			}
			return num > this.mPanel.clipRange.z;
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06000F30 RID: 3888 RVA: 0x00045A44 File Offset: 0x00043C44
	public bool shouldMoveVertically
	{
		get
		{
			float num = this.bounds.size.y;
			if (this.mPanel.clipping == UIDrawCall.Clipping.SoftClip)
			{
				num += this.mPanel.clipSoftness.y * 2f;
			}
			return num > this.mPanel.clipRange.w;
		}
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00045AAC File Offset: 0x00043CAC
	private bool shouldMove
	{
		get
		{
			if (!this.disableDragIfFits)
			{
				return true;
			}
			if (this.mPanel == null)
			{
				this.mPanel = base.GetComponent<UIPanel>();
			}
			Vector4 clipRange = this.mPanel.clipRange;
			Bounds bounds = this.bounds;
			float num = ((clipRange.z != 0f) ? (clipRange.z * 0.5f) : ((float)Screen.width));
			float num2 = ((clipRange.w != 0f) ? (clipRange.w * 0.5f) : ((float)Screen.height));
			if (!Mathf.Approximately(this.scale.x, 0f))
			{
				if (bounds.min.x < clipRange.x - num)
				{
					return true;
				}
				if (bounds.max.x > clipRange.x + num)
				{
					return true;
				}
			}
			if (!Mathf.Approximately(this.scale.y, 0f))
			{
				if (bounds.min.y < clipRange.y - num2)
				{
					return true;
				}
				if (bounds.max.y > clipRange.y + num2)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0000EBA6 File Offset: 0x0000CDA6
	// (set) Token: 0x06000F33 RID: 3891 RVA: 0x0000EBAE File Offset: 0x0000CDAE
	public Vector3 currentMomentum
	{
		get
		{
			return this.mMomentum;
		}
		set
		{
			this.mMomentum = value;
			this.mShouldMove = true;
		}
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x0000EBBE File Offset: 0x0000CDBE
	private void Awake()
	{
		this.mTrans = base.transform;
		this.mPanel = base.GetComponent<UIPanel>();
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x00045C00 File Offset: 0x00043E00
	private void Start()
	{
		this.UpdateScrollbars(true);
		if (this.horizontalScrollBar != null)
		{
			UIScrollBar uiscrollBar = this.horizontalScrollBar;
			uiscrollBar.onChange = (UIScrollBar.OnScrollBarChange)Delegate.Combine(uiscrollBar.onChange, new UIScrollBar.OnScrollBarChange(this.OnHorizontalBar));
			this.horizontalScrollBar.alpha = ((this.showScrollBars != UIDraggablePanel.ShowCondition.Always && !this.shouldMoveHorizontally) ? 0f : 1f);
		}
		if (this.verticalScrollBar != null)
		{
			UIScrollBar uiscrollBar2 = this.verticalScrollBar;
			uiscrollBar2.onChange = (UIScrollBar.OnScrollBarChange)Delegate.Combine(uiscrollBar2.onChange, new UIScrollBar.OnScrollBarChange(this.OnVerticalBar));
			this.verticalScrollBar.alpha = ((this.showScrollBars != UIDraggablePanel.ShowCondition.Always && !this.shouldMoveVertically) ? 0f : 1f);
		}
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x00045CE4 File Offset: 0x00043EE4
	public bool RestrictWithinBounds(bool instant)
	{
		Vector3 vector = this.mPanel.CalculateConstrainOffset(this.bounds.min, this.bounds.max);
		if (vector.magnitude > 0.001f)
		{
			if (!instant && this.dragEffect == UIDraggablePanel.DragEffect.MomentumAndSpring)
			{
				SpringPanel.Begin(this.mPanel.gameObject, this.mTrans.localPosition + vector, 13f, false);
			}
			else
			{
				this.MoveRelative(vector);
				this.mMomentum = Vector3.zero;
				this.mScroll = 0f;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000F37 RID: 3895 RVA: 0x00045D94 File Offset: 0x00043F94
	public void DisableSpring()
	{
		SpringPanel component = base.GetComponent<SpringPanel>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x00045DBC File Offset: 0x00043FBC
	public void UpdateScrollbars(bool recalculateBounds)
	{
		if (this.mPanel == null)
		{
			return;
		}
		if (this.horizontalScrollBar != null || this.verticalScrollBar != null)
		{
			if (recalculateBounds)
			{
				this.mCalculatedBounds = false;
				this.mShouldMove = this.shouldMove;
			}
			Bounds bounds = this.bounds;
			Vector2 vector = bounds.min;
			Vector2 vector2 = bounds.max;
			if (this.mPanel.clipping == UIDrawCall.Clipping.SoftClip)
			{
				Vector2 clipSoftness = this.mPanel.clipSoftness;
				vector -= clipSoftness;
				vector2 += clipSoftness;
			}
			if (this.horizontalScrollBar != null && vector2.x > vector.x)
			{
				Vector4 clipRange = this.mPanel.clipRange;
				float num = clipRange.z * 0.5f;
				float num2 = clipRange.x - num - bounds.min.x;
				float num3 = bounds.max.x - num - clipRange.x;
				float num4 = vector2.x - vector.x;
				num2 = Mathf.Clamp01(num2 / num4);
				num3 = Mathf.Clamp01(num3 / num4);
				float num5 = num2 + num3;
				this.mIgnoreCallbacks = true;
				this.horizontalScrollBar.barSize = 1f - num5;
				this.horizontalScrollBar.scrollValue = ((num5 <= 0.001f) ? 0f : (num2 / num5));
				this.mIgnoreCallbacks = false;
			}
			if (this.verticalScrollBar != null && vector2.y > vector.y)
			{
				Vector4 clipRange2 = this.mPanel.clipRange;
				float num6 = clipRange2.w * 0.5f;
				float num7 = clipRange2.y - num6 - vector.y;
				float num8 = vector2.y - num6 - clipRange2.y;
				float num9 = vector2.y - vector.y;
				num7 = Mathf.Clamp01(num7 / num9);
				num8 = Mathf.Clamp01(num8 / num9);
				float num10 = num7 + num8;
				this.mIgnoreCallbacks = true;
				this.verticalScrollBar.barSize = 1f - num10;
				this.verticalScrollBar.scrollValue = ((num10 <= 0.001f) ? 0f : (1f - num7 / num10));
				this.mIgnoreCallbacks = false;
			}
		}
		else if (recalculateBounds)
		{
			this.mCalculatedBounds = false;
		}
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x0004604C File Offset: 0x0004424C
	public void SetDragAmount(float x, float y, bool updateScrollbars)
	{
		this.DisableSpring();
		Bounds bounds = this.bounds;
		if (bounds.min.x == bounds.max.x || bounds.min.y == bounds.max.x)
		{
			return;
		}
		Vector4 clipRange = this.mPanel.clipRange;
		float num = clipRange.z * 0.5f;
		float num2 = clipRange.w * 0.5f;
		float num3 = bounds.min.x + num;
		float num4 = bounds.max.x - num;
		float num5 = bounds.min.y + num2;
		float num6 = bounds.max.y - num2;
		if (this.mPanel.clipping == UIDrawCall.Clipping.SoftClip)
		{
			num3 -= this.mPanel.clipSoftness.x;
			num4 += this.mPanel.clipSoftness.x;
			num5 -= this.mPanel.clipSoftness.y;
			num6 += this.mPanel.clipSoftness.y;
		}
		float num7 = Mathf.Lerp(num3, num4, x);
		float num8 = Mathf.Lerp(num6, num5, y);
		if (!updateScrollbars)
		{
			Vector3 localPosition = this.mTrans.localPosition;
			if (this.scale.x != 0f)
			{
				localPosition.x += clipRange.x - num7;
			}
			if (this.scale.y != 0f)
			{
				localPosition.y += clipRange.y - num8;
			}
			this.mTrans.localPosition = localPosition;
		}
		clipRange.x = num7;
		clipRange.y = num8;
		this.mPanel.clipRange = clipRange;
		if (updateScrollbars)
		{
			this.UpdateScrollbars(false);
		}
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x0004625C File Offset: 0x0004445C
	public void ResetPosition()
	{
		this.mCalculatedBounds = false;
		this.SetDragAmount(this.relativePositionOnReset.x, this.relativePositionOnReset.y, false);
		this.SetDragAmount(this.relativePositionOnReset.x, this.relativePositionOnReset.y, true);
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x000462AC File Offset: 0x000444AC
	private void OnHorizontalBar(UIScrollBar sb)
	{
		if (!this.mIgnoreCallbacks)
		{
			float num = ((!(this.horizontalScrollBar != null)) ? 0f : this.horizontalScrollBar.scrollValue);
			float num2 = ((!(this.verticalScrollBar != null)) ? 0f : this.verticalScrollBar.scrollValue);
			this.SetDragAmount(num, num2, false);
		}
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x000462AC File Offset: 0x000444AC
	private void OnVerticalBar(UIScrollBar sb)
	{
		if (!this.mIgnoreCallbacks)
		{
			float num = ((!(this.horizontalScrollBar != null)) ? 0f : this.horizontalScrollBar.scrollValue);
			float num2 = ((!(this.verticalScrollBar != null)) ? 0f : this.verticalScrollBar.scrollValue);
			this.SetDragAmount(num, num2, false);
		}
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x0004631C File Offset: 0x0004451C
	public void MoveRelative(Vector3 relative)
	{
		this.mTrans.localPosition += relative;
		Vector4 clipRange = this.mPanel.clipRange;
		clipRange.x -= relative.x;
		clipRange.y -= relative.y;
		this.mPanel.clipRange = clipRange;
		this.UpdateScrollbars(false);
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x0004638C File Offset: 0x0004458C
	public void MoveAbsolute(Vector3 absolute)
	{
		Vector3 vector = this.mTrans.InverseTransformPoint(absolute);
		Vector3 vector2 = this.mTrans.InverseTransformPoint(Vector3.zero);
		this.MoveRelative(vector - vector2);
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x000463C4 File Offset: 0x000445C4
	public void Press(bool pressed)
	{
		if (this.smoothDragStart && pressed)
		{
			this.mDragStarted = false;
			this.mDragStartOffset = Vector2.zero;
		}
		if (base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (!pressed && this.mDragID == UICamera.currentTouchID)
			{
				this.mDragID = -10;
			}
			this.mCalculatedBounds = false;
			this.mShouldMove = this.shouldMove;
			if (!this.mShouldMove)
			{
				return;
			}
			this.mPressed = pressed;
			if (pressed)
			{
				this.mMomentum = Vector3.zero;
				this.mScroll = 0f;
				this.DisableSpring();
				this.mLastPos = UICamera.lastHit.point;
				this.mPlane = new Plane(this.mTrans.rotation * Vector3.back, this.mLastPos);
			}
			else
			{
				if (this.restrictWithinPanel && this.mPanel.clipping != UIDrawCall.Clipping.None && this.dragEffect == UIDraggablePanel.DragEffect.MomentumAndSpring)
				{
					this.RestrictWithinBounds(false);
				}
				if (this.onDragFinished != null)
				{
					this.onDragFinished();
				}
			}
		}
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x000464F8 File Offset: 0x000446F8
	public void Drag(Vector2 delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.mShouldMove)
		{
			if (this.mDragID == -10)
			{
				this.mDragID = UICamera.currentTouchID;
			}
			UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
			if (this.smoothDragStart && !this.mDragStarted)
			{
				this.mDragStarted = true;
				this.mDragStartOffset = UICamera.currentTouch.totalDelta;
			}
			Ray ray = ((!this.smoothDragStart) ? UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos) : UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos - this.mDragStartOffset));
			float num = 0f;
			if (this.mPlane.Raycast(ray, out num))
			{
				Vector3 point = ray.GetPoint(num);
				Vector3 vector = point - this.mLastPos;
				this.mLastPos = point;
				if (vector.x != 0f || vector.y != 0f)
				{
					vector = this.mTrans.InverseTransformDirection(vector);
					vector.Scale(this.scale);
					vector = this.mTrans.TransformDirection(vector);
				}
				this.mMomentum = Vector3.Lerp(this.mMomentum, this.mMomentum + vector * (0.01f * this.momentumAmount), 0.67f);
				if (this.mPanel.CalculateConstrainOffset(this.bounds.min, this.bounds.max).magnitude > 0.001f)
				{
					this.MoveAbsolute(vector * 0.5f);
					this.mMomentum *= 0.5f;
				}
				else
				{
					this.MoveAbsolute(vector);
				}
				if (this.restrictWithinPanel && this.mPanel.clipping != UIDrawCall.Clipping.None && this.dragEffect != UIDraggablePanel.DragEffect.MomentumAndSpring)
				{
					this.RestrictWithinBounds(true);
				}
			}
		}
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00046724 File Offset: 0x00044924
	public void Scroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.scrollWheelFactor != 0f)
		{
			this.DisableSpring();
			this.mShouldMove = this.shouldMove;
			if (Mathf.Sign(this.mScroll) != Mathf.Sign(delta))
			{
				this.mScroll = 0f;
			}
			this.mScroll += delta * this.scrollWheelFactor;
		}
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x000467A4 File Offset: 0x000449A4
	private void LateUpdate()
	{
		if (this.mPanel.changedLastFrame)
		{
			this.UpdateScrollbars(true);
		}
		if (this.repositionClipping)
		{
			this.repositionClipping = false;
			this.mCalculatedBounds = false;
			this.SetDragAmount(this.relativePositionOnReset.x, this.relativePositionOnReset.y, true);
		}
		if (!Application.isPlaying)
		{
			return;
		}
		float num = base.UpdateRealTimeDelta();
		if (this.showScrollBars != UIDraggablePanel.ShowCondition.Always)
		{
			bool flag = false;
			bool flag2 = false;
			if (this.showScrollBars != UIDraggablePanel.ShowCondition.WhenDragging || this.mDragID != -10 || this.mMomentum.magnitude > 0.01f)
			{
				flag = this.shouldMoveVertically;
				flag2 = this.shouldMoveHorizontally;
			}
			if (this.verticalScrollBar)
			{
				float num2 = this.verticalScrollBar.alpha;
				num2 += ((!flag) ? (-num * 3f) : (num * 6f));
				num2 = Mathf.Clamp01(num2);
				if (this.verticalScrollBar.alpha != num2)
				{
					this.verticalScrollBar.alpha = num2;
				}
			}
			if (this.horizontalScrollBar)
			{
				float num3 = this.horizontalScrollBar.alpha;
				num3 += ((!flag2) ? (-num * 3f) : (num * 6f));
				num3 = Mathf.Clamp01(num3);
				if (this.horizontalScrollBar.alpha != num3)
				{
					this.horizontalScrollBar.alpha = num3;
				}
			}
		}
		if (this.mShouldMove && !this.mPressed)
		{
			this.mMomentum -= this.scale * (this.mScroll * 0.05f);
			if (this.mMomentum.magnitude > 0.0001f)
			{
				this.mScroll = NGUIMath.SpringLerp(this.mScroll, 0f, 20f, num);
				Vector3 vector = NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
				this.MoveAbsolute(vector);
				if (this.restrictWithinPanel && this.mPanel.clipping != UIDrawCall.Clipping.None)
				{
					this.RestrictWithinBounds(false);
				}
				return;
			}
			this.mScroll = 0f;
			this.mMomentum = Vector3.zero;
		}
		else
		{
			this.mScroll = 0f;
		}
		NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
	}

	// Token: 0x04000A80 RID: 2688
	public bool restrictWithinPanel = true;

	// Token: 0x04000A81 RID: 2689
	public bool disableDragIfFits;

	// Token: 0x04000A82 RID: 2690
	public UIDraggablePanel.DragEffect dragEffect = UIDraggablePanel.DragEffect.MomentumAndSpring;

	// Token: 0x04000A83 RID: 2691
	public bool smoothDragStart = true;

	// Token: 0x04000A84 RID: 2692
	public Vector3 scale = Vector3.one;

	// Token: 0x04000A85 RID: 2693
	public float scrollWheelFactor;

	// Token: 0x04000A86 RID: 2694
	public float momentumAmount = 35f;

	// Token: 0x04000A87 RID: 2695
	public Vector2 relativePositionOnReset = Vector2.zero;

	// Token: 0x04000A88 RID: 2696
	public bool repositionClipping;

	// Token: 0x04000A89 RID: 2697
	public UIScrollBar horizontalScrollBar;

	// Token: 0x04000A8A RID: 2698
	public UIScrollBar verticalScrollBar;

	// Token: 0x04000A8B RID: 2699
	public UIDraggablePanel.ShowCondition showScrollBars = UIDraggablePanel.ShowCondition.OnlyIfNeeded;

	// Token: 0x04000A8C RID: 2700
	public UIDraggablePanel.OnDragFinished onDragFinished;

	// Token: 0x04000A8D RID: 2701
	private Transform mTrans;

	// Token: 0x04000A8E RID: 2702
	private UIPanel mPanel;

	// Token: 0x04000A8F RID: 2703
	private Plane mPlane;

	// Token: 0x04000A90 RID: 2704
	private Vector3 mLastPos;

	// Token: 0x04000A91 RID: 2705
	private bool mPressed;

	// Token: 0x04000A92 RID: 2706
	private Vector3 mMomentum = Vector3.zero;

	// Token: 0x04000A93 RID: 2707
	private float mScroll;

	// Token: 0x04000A94 RID: 2708
	private Bounds mBounds;

	// Token: 0x04000A95 RID: 2709
	private bool mCalculatedBounds;

	// Token: 0x04000A96 RID: 2710
	private bool mShouldMove;

	// Token: 0x04000A97 RID: 2711
	private bool mIgnoreCallbacks;

	// Token: 0x04000A98 RID: 2712
	private int mDragID = -10;

	// Token: 0x04000A99 RID: 2713
	private Vector2 mDragStartOffset = Vector2.zero;

	// Token: 0x04000A9A RID: 2714
	private bool mDragStarted;

	// Token: 0x02000256 RID: 598
	public enum DragEffect
	{
		// Token: 0x04000A9C RID: 2716
		None,
		// Token: 0x04000A9D RID: 2717
		Momentum,
		// Token: 0x04000A9E RID: 2718
		MomentumAndSpring
	}

	// Token: 0x02000257 RID: 599
	public enum ShowCondition
	{
		// Token: 0x04000AA0 RID: 2720
		Always,
		// Token: 0x04000AA1 RID: 2721
		OnlyIfNeeded,
		// Token: 0x04000AA2 RID: 2722
		WhenDragging
	}

	// Token: 0x02000258 RID: 600
	// (Invoke) Token: 0x06000F44 RID: 3908
	public delegate void OnDragFinished();
}
