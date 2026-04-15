using System;
using UnityEngine;

// Token: 0x02000254 RID: 596
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
public class UIDraggableCamera : IgnoreTimeScale
{
	// Token: 0x170001FB RID: 507
	// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0000EB49 File Offset: 0x0000CD49
	// (set) Token: 0x06000F23 RID: 3875 RVA: 0x0000EB51 File Offset: 0x0000CD51
	public Vector2 currentMomentum
	{
		get
		{
			return this.mMomentum;
		}
		set
		{
			this.mMomentum = value;
		}
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x00045424 File Offset: 0x00043624
	private void Awake()
	{
		this.mCam = base.camera;
		this.mTrans = base.transform;
		if (this.rootForBounds == null)
		{
			Debug.LogError(NGUITools.GetHierarchy(base.gameObject) + " needs the 'Root For Bounds' parameter to be set", this);
			base.enabled = false;
		}
	}

	// Token: 0x06000F25 RID: 3877 RVA: 0x0000EB5A File Offset: 0x0000CD5A
	private void Start()
	{
		this.mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x0004547C File Offset: 0x0004367C
	private Vector3 CalculateConstrainOffset()
	{
		if (this.rootForBounds == null || this.rootForBounds.childCount == 0)
		{
			return Vector3.zero;
		}
		Vector3 vector = new Vector3(this.mCam.rect.xMin * (float)Screen.width, this.mCam.rect.yMin * (float)Screen.height, 0f);
		Vector3 vector2 = new Vector3(this.mCam.rect.xMax * (float)Screen.width, this.mCam.rect.yMax * (float)Screen.height, 0f);
		vector = this.mCam.ScreenToWorldPoint(vector);
		vector2 = this.mCam.ScreenToWorldPoint(vector2);
		Vector2 vector3 = new Vector2(this.mBounds.min.x, this.mBounds.min.y);
		Vector2 vector4 = new Vector2(this.mBounds.max.x, this.mBounds.max.y);
		return NGUIMath.ConstrainRect(vector3, vector4, vector, vector2);
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x000455C4 File Offset: 0x000437C4
	public bool ConstrainToBounds(bool immediate)
	{
		if (this.mTrans != null && this.rootForBounds != null)
		{
			Vector3 vector = this.CalculateConstrainOffset();
			if (vector.magnitude > 0f)
			{
				if (immediate)
				{
					this.mTrans.position -= vector;
				}
				else
				{
					SpringPosition springPosition = SpringPosition.Begin(base.gameObject, this.mTrans.position - vector, 13f);
					springPosition.ignoreTimeScale = true;
					springPosition.worldSpace = true;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x00045660 File Offset: 0x00043860
	public void Press(bool isPressed)
	{
		if (isPressed)
		{
			this.mDragStarted = false;
		}
		if (this.rootForBounds != null)
		{
			this.mPressed = isPressed;
			if (isPressed)
			{
				this.mBounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.rootForBounds);
				this.mMomentum = Vector2.zero;
				this.mScroll = 0f;
				SpringPosition component = base.GetComponent<SpringPosition>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
			else if (this.dragEffect == UIDragObject.DragEffect.MomentumAndSpring)
			{
				this.ConstrainToBounds(false);
			}
		}
	}

	// Token: 0x06000F29 RID: 3881 RVA: 0x000456F4 File Offset: 0x000438F4
	public void Drag(Vector2 delta)
	{
		if (this.smoothDragStart && !this.mDragStarted)
		{
			this.mDragStarted = true;
			return;
		}
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
		if (this.mRoot != null)
		{
			delta *= this.mRoot.pixelSizeAdjustment;
		}
		Vector2 vector = Vector2.Scale(delta, -this.scale);
		this.mTrans.localPosition += vector;
		this.mMomentum = Vector2.Lerp(this.mMomentum, this.mMomentum + vector * (0.01f * this.momentumAmount), 0.67f);
		if (this.dragEffect != UIDragObject.DragEffect.MomentumAndSpring && this.ConstrainToBounds(true))
		{
			this.mMomentum = Vector2.zero;
			this.mScroll = 0f;
		}
	}

	// Token: 0x06000F2A RID: 3882 RVA: 0x000457E0 File Offset: 0x000439E0
	public void Scroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (Mathf.Sign(this.mScroll) != Mathf.Sign(delta))
			{
				this.mScroll = 0f;
			}
			this.mScroll += delta * this.scrollWheelFactor;
		}
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x00045840 File Offset: 0x00043A40
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		if (this.mPressed)
		{
			SpringPosition component = base.GetComponent<SpringPosition>();
			if (component != null)
			{
				component.enabled = false;
			}
			this.mScroll = 0f;
		}
		else
		{
			this.mMomentum += this.scale * (this.mScroll * 20f);
			this.mScroll = NGUIMath.SpringLerp(this.mScroll, 0f, 20f, num);
			if (this.mMomentum.magnitude > 0.01f)
			{
				this.mTrans.localPosition += NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
				this.mBounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.rootForBounds);
				if (!this.ConstrainToBounds(this.dragEffect == UIDragObject.DragEffect.None))
				{
					SpringPosition component2 = base.GetComponent<SpringPosition>();
					if (component2 != null)
					{
						component2.enabled = false;
					}
				}
				return;
			}
			this.mScroll = 0f;
		}
		NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
	}

	// Token: 0x04000A72 RID: 2674
	public Transform rootForBounds;

	// Token: 0x04000A73 RID: 2675
	public Vector2 scale = Vector2.one;

	// Token: 0x04000A74 RID: 2676
	public float scrollWheelFactor;

	// Token: 0x04000A75 RID: 2677
	public UIDragObject.DragEffect dragEffect = UIDragObject.DragEffect.MomentumAndSpring;

	// Token: 0x04000A76 RID: 2678
	public bool smoothDragStart = true;

	// Token: 0x04000A77 RID: 2679
	public float momentumAmount = 35f;

	// Token: 0x04000A78 RID: 2680
	private Camera mCam;

	// Token: 0x04000A79 RID: 2681
	private Transform mTrans;

	// Token: 0x04000A7A RID: 2682
	private bool mPressed;

	// Token: 0x04000A7B RID: 2683
	private Vector2 mMomentum = Vector2.zero;

	// Token: 0x04000A7C RID: 2684
	private Bounds mBounds;

	// Token: 0x04000A7D RID: 2685
	private float mScroll;

	// Token: 0x04000A7E RID: 2686
	private UIRoot mRoot;

	// Token: 0x04000A7F RID: 2687
	private bool mDragStarted;
}
