using System;
using UnityEngine;

// Token: 0x020002C7 RID: 711
[AddComponentMenu("NGUI/UI/Stretch")]
[ExecuteInEditMode]
public class UIStretch : MonoBehaviour
{
	// Token: 0x06001275 RID: 4725 RVA: 0x000110BD File Offset: 0x0000F2BD
	private void Awake()
	{
		this.mAnim = base.animation;
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x000110CB File Offset: 0x0000F2CB
	private void Start()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x000589E8 File Offset: 0x00056BE8
	private void Update()
	{
		if (this.mAnim != null && this.mAnim.isPlaying)
		{
			return;
		}
		if (this.style != UIStretch.Style.None)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			Rect rect = default(Rect);
			if (this.panelContainer != null)
			{
				if (this.panelContainer.clipping == UIDrawCall.Clipping.None)
				{
					rect.xMin = (float)(-(float)Screen.width) * 0.5f;
					rect.yMin = (float)(-(float)Screen.height) * 0.5f;
					rect.xMax = -rect.xMin;
					rect.yMax = -rect.yMin;
				}
				else
				{
					Vector4 clipRange = this.panelContainer.clipRange;
					rect.x = clipRange.x - clipRange.z * 0.5f;
					rect.y = clipRange.y - clipRange.w * 0.5f;
					rect.width = clipRange.z;
					rect.height = clipRange.w;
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
				rect.x = localPosition.x + vector2.x;
				rect.y = localPosition.y + vector2.y;
				rect.width = vector.x * localScale.x;
				rect.height = vector.y * localScale.y;
			}
			else
			{
				if (!(this.uiCamera != null))
				{
					return;
				}
				rect = this.uiCamera.pixelRect;
			}
			float num = rect.width;
			float num2 = rect.height;
			float num3 = ((!(this.mRoot != null)) ? 1f : this.mRoot.pixelSizeAdjustment);
			if (num3 != 1f && num2 > 1f)
			{
				float num4 = (float)this.mRoot.activeHeight / num2;
				num *= num4;
				num2 *= num4;
			}
			Vector3 localScale2 = this.mTrans.localScale;
			if (this.style == UIStretch.Style.BasedOnHeight)
			{
				localScale2.x = this.relativeSize.x * num2;
				localScale2.y = this.relativeSize.y * num2;
			}
			else
			{
				if (this.style == UIStretch.Style.Both || this.style == UIStretch.Style.Horizontal)
				{
					localScale2.x = this.relativeSize.x * num;
				}
				if (this.style == UIStretch.Style.Both || this.style == UIStretch.Style.Vertical)
				{
					localScale2.y = this.relativeSize.y * num2;
				}
			}
			if (this.mTrans.localScale != localScale2)
			{
				this.mTrans.localScale = localScale2;
			}
		}
	}

	// Token: 0x04000D37 RID: 3383
	public Camera uiCamera;

	// Token: 0x04000D38 RID: 3384
	public UIWidget widgetContainer;

	// Token: 0x04000D39 RID: 3385
	public UIPanel panelContainer;

	// Token: 0x04000D3A RID: 3386
	public UIStretch.Style style;

	// Token: 0x04000D3B RID: 3387
	public Vector2 relativeSize = Vector2.one;

	// Token: 0x04000D3C RID: 3388
	private Transform mTrans;

	// Token: 0x04000D3D RID: 3389
	private UIRoot mRoot;

	// Token: 0x04000D3E RID: 3390
	private Animation mAnim;

	// Token: 0x020002C8 RID: 712
	public enum Style
	{
		// Token: 0x04000D40 RID: 3392
		None,
		// Token: 0x04000D41 RID: 3393
		Horizontal,
		// Token: 0x04000D42 RID: 3394
		Vertical,
		// Token: 0x04000D43 RID: 3395
		Both,
		// Token: 0x04000D44 RID: 3396
		BasedOnHeight
	}
}
