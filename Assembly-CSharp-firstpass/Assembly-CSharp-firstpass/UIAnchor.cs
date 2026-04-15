using System;
using UnityEngine;

// Token: 0x020002A6 RID: 678
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Anchor")]
public class UIAnchor : MonoBehaviour
{
	// Token: 0x0600114E RID: 4430 RVA: 0x0004F1C0 File Offset: 0x0004D3C0
	private void Awake()
	{
		this.mTrans = base.transform;
		this.mAnim = base.animation;
		this.mRect = default(Rect);
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0004F1F4 File Offset: 0x0004D3F4
	private void Start()
	{
		this.mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		this.mNeedsHalfPixelOffset = Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsWebPlayer || Application.platform == RuntimePlatform.WindowsEditor;
		if (this.mNeedsHalfPixelOffset)
		{
			this.mNeedsHalfPixelOffset = SystemInfo.graphicsShaderLevel < 40;
		}
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.Update();
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0004F280 File Offset: 0x0004D480
	private void Update()
	{
		if (this.mAnim != null && this.mAnim.enabled && this.mAnim.isPlaying)
		{
			return;
		}
		bool flag = false;
		if (this.panelContainer != null)
		{
			if (this.panelContainer.clipping == UIDrawCall.Clipping.None)
			{
				float num = ((!(this.mRoot != null)) ? 0.5f : ((float)this.mRoot.activeHeight / (float)Screen.height * 0.5f));
				this.mRect.xMin = (float)(-(float)Screen.width) * num;
				this.mRect.yMin = (float)(-(float)Screen.height) * num;
				this.mRect.xMax = -this.mRect.xMin;
				this.mRect.yMax = -this.mRect.yMin;
			}
			else
			{
				Vector4 clipRange = this.panelContainer.clipRange;
				this.mRect.x = clipRange.x - clipRange.z * 0.5f;
				this.mRect.y = clipRange.y - clipRange.w * 0.5f;
				this.mRect.width = clipRange.z;
				this.mRect.height = clipRange.w;
			}
		}
		else if (this.widgetContainer != null)
		{
			Transform cachedTransform = this.widgetContainer.cachedTransform;
			Vector3 localScale = cachedTransform.localScale;
			Vector3 localPosition = cachedTransform.localPosition;
			Vector3 vector = this.widgetContainer.relativeSize;
			Vector3 vector2 = this.widgetContainer.pivotOffset;
			vector2.y -= 1f;
			vector2.x *= this.widgetContainer.relativeSize.x * localScale.x;
			vector2.y *= this.widgetContainer.relativeSize.y * localScale.y;
			this.mRect.x = localPosition.x + vector2.x;
			this.mRect.y = localPosition.y + vector2.y;
			this.mRect.width = vector.x * localScale.x;
			this.mRect.height = vector.y * localScale.y;
		}
		else
		{
			if (!(this.uiCamera != null))
			{
				return;
			}
			flag = true;
			this.mRect = this.uiCamera.pixelRect;
		}
		float num2 = (this.mRect.xMin + this.mRect.xMax) * 0.5f;
		float num3 = (this.mRect.yMin + this.mRect.yMax) * 0.5f;
		Vector3 vector3 = new Vector3(num2, num3, 0f);
		if (this.side != UIAnchor.Side.Center)
		{
			if (this.side == UIAnchor.Side.Right || this.side == UIAnchor.Side.TopRight || this.side == UIAnchor.Side.BottomRight)
			{
				vector3.x = this.mRect.xMax;
			}
			else if (this.side == UIAnchor.Side.Top || this.side == UIAnchor.Side.Center || this.side == UIAnchor.Side.Bottom)
			{
				vector3.x = num2;
			}
			else
			{
				vector3.x = this.mRect.xMin;
			}
			if (this.side == UIAnchor.Side.Top || this.side == UIAnchor.Side.TopRight || this.side == UIAnchor.Side.TopLeft)
			{
				vector3.y = this.mRect.yMax;
			}
			else if (this.side == UIAnchor.Side.Left || this.side == UIAnchor.Side.Center || this.side == UIAnchor.Side.Right)
			{
				vector3.y = num3;
			}
			else
			{
				vector3.y = this.mRect.yMin;
			}
		}
		float width = this.mRect.width;
		float height = this.mRect.height;
		if (this._usePixelOffset)
		{
			vector3.x += this.relativeOffset.x * ((float)Screen.width / 1024f);
			vector3.y += this.relativeOffset.y * ((float)Screen.height / 768f);
		}
		else
		{
			vector3.x += this.relativeOffset.x * width;
			vector3.y += this.relativeOffset.y * height;
		}
		if (flag)
		{
			if (this.uiCamera.orthographic)
			{
				vector3.x = Mathf.Round(vector3.x);
				vector3.y = Mathf.Round(vector3.y);
				if (this.halfPixelOffset && this.mNeedsHalfPixelOffset)
				{
					vector3.x -= 0.5f;
					vector3.y += 0.5f;
				}
			}
			vector3.z = this.uiCamera.WorldToScreenPoint(this.mTrans.position).z;
			vector3 = this.uiCamera.ScreenToWorldPoint(vector3);
		}
		else
		{
			vector3.x = Mathf.Round(vector3.x);
			vector3.y = Mathf.Round(vector3.y);
			if (this.panelContainer != null)
			{
				vector3 = this.panelContainer.cachedTransform.TransformPoint(vector3);
			}
			else if (this.widgetContainer != null)
			{
				Transform parent = this.widgetContainer.cachedTransform.parent;
				if (parent != null)
				{
					vector3 = parent.TransformPoint(vector3);
				}
			}
			vector3.z = this.mTrans.position.z;
		}
		if (this.mTrans.position != vector3)
		{
			this.mTrans.position = vector3;
		}
	}

	// Token: 0x04000C29 RID: 3113
	public bool _usePixelOffset;

	// Token: 0x04000C2A RID: 3114
	private bool mNeedsHalfPixelOffset;

	// Token: 0x04000C2B RID: 3115
	public Camera uiCamera;

	// Token: 0x04000C2C RID: 3116
	public UIWidget widgetContainer;

	// Token: 0x04000C2D RID: 3117
	public UIPanel panelContainer;

	// Token: 0x04000C2E RID: 3118
	public UIAnchor.Side side = UIAnchor.Side.Center;

	// Token: 0x04000C2F RID: 3119
	public bool halfPixelOffset = true;

	// Token: 0x04000C30 RID: 3120
	public Vector2 relativeOffset = Vector2.zero;

	// Token: 0x04000C31 RID: 3121
	private Transform mTrans;

	// Token: 0x04000C32 RID: 3122
	private Animation mAnim;

	// Token: 0x04000C33 RID: 3123
	private Rect mRect;

	// Token: 0x04000C34 RID: 3124
	private UIRoot mRoot;

	// Token: 0x020002A7 RID: 679
	public enum Side
	{
		// Token: 0x04000C36 RID: 3126
		BottomLeft,
		// Token: 0x04000C37 RID: 3127
		Left,
		// Token: 0x04000C38 RID: 3128
		TopLeft,
		// Token: 0x04000C39 RID: 3129
		Top,
		// Token: 0x04000C3A RID: 3130
		TopRight,
		// Token: 0x04000C3B RID: 3131
		Right,
		// Token: 0x04000C3C RID: 3132
		BottomRight,
		// Token: 0x04000C3D RID: 3133
		Bottom,
		// Token: 0x04000C3E RID: 3134
		Center
	}
}
