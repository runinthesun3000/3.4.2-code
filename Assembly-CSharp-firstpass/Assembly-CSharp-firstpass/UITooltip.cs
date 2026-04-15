using System;
using UnityEngine;

// Token: 0x020002CE RID: 718
[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour
{
	// Token: 0x06001295 RID: 4757 RVA: 0x00011215 File Offset: 0x0000F415
	private void Awake()
	{
		UITooltip.mInstance = this;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x0001121D File Offset: 0x0000F41D
	private void OnDestroy()
	{
		UITooltip.mInstance = null;
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x00059A24 File Offset: 0x00057C24
	private void Start()
	{
		this.mTrans = base.transform;
		this.mWidgets = base.GetComponentsInChildren<UIWidget>();
		this.mPos = this.mTrans.localPosition;
		this.mSize = this.mTrans.localScale;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.SetAlpha(0f);
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x00059AA0 File Offset: 0x00057CA0
	private void Update()
	{
		if (this.mCurrent != this.mTarget)
		{
			this.mCurrent = Mathf.Lerp(this.mCurrent, this.mTarget, Time.deltaTime * this.appearSpeed);
			if (Mathf.Abs(this.mCurrent - this.mTarget) < 0.001f)
			{
				this.mCurrent = this.mTarget;
			}
			this.SetAlpha(this.mCurrent * this.mCurrent);
			if (this.scalingTransitions)
			{
				Vector3 vector = this.mSize * 0.25f;
				vector.y = -vector.y;
				Vector3 vector2 = Vector3.one * (1.5f - this.mCurrent * 0.5f);
				Vector3 vector3 = Vector3.Lerp(this.mPos - vector, this.mPos, this.mCurrent);
				this.mTrans.localPosition = vector3;
				this.mTrans.localScale = vector2;
			}
		}
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x00059B9C File Offset: 0x00057D9C
	private void SetAlpha(float val)
	{
		int i = 0;
		int num = this.mWidgets.Length;
		while (i < num)
		{
			UIWidget uiwidget = this.mWidgets[i];
			Color color = uiwidget.color;
			color.a = val;
			uiwidget.color = color;
			i++;
		}
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x00059BE4 File Offset: 0x00057DE4
	private void SetText(string tooltipText)
	{
		if (this.text != null && !string.IsNullOrEmpty(tooltipText))
		{
			this.mTarget = 1f;
			if (this.text != null)
			{
				this.text.text = tooltipText;
			}
			this.mPos = Input.mousePosition;
			if (this.background != null)
			{
				Transform transform = this.background.transform;
				Transform transform2 = this.text.transform;
				Vector3 localPosition = transform2.localPosition;
				Vector3 localScale = transform2.localScale;
				this.mSize = this.text.relativeSize;
				this.mSize.x = this.mSize.x * localScale.x;
				this.mSize.y = this.mSize.y * localScale.y;
				this.mSize.x = this.mSize.x + (this.background.border.x + this.background.border.z + (localPosition.x - this.background.border.x) * 2f);
				this.mSize.y = this.mSize.y + (this.background.border.y + this.background.border.w + (-localPosition.y - this.background.border.y) * 2f);
				this.mSize.z = 1f;
				transform.localScale = this.mSize;
			}
			if (this.uiCamera != null)
			{
				this.mPos.x = Mathf.Clamp01(this.mPos.x / (float)Screen.width);
				this.mPos.y = Mathf.Clamp01(this.mPos.y / (float)Screen.height);
				float num = this.uiCamera.orthographicSize / this.mTrans.parent.lossyScale.y;
				float num2 = (float)Screen.height * 0.5f / num;
				Vector2 vector = new Vector2(num2 * this.mSize.x / (float)Screen.width, num2 * this.mSize.y / (float)Screen.height);
				this.mPos.x = Mathf.Min(this.mPos.x, 1f - vector.x);
				this.mPos.y = Mathf.Max(this.mPos.y, vector.y);
				this.mTrans.position = this.uiCamera.ViewportToWorldPoint(this.mPos);
				this.mPos = this.mTrans.localPosition;
				this.mPos.x = Mathf.Round(this.mPos.x);
				this.mPos.y = Mathf.Round(this.mPos.y);
				this.mTrans.localPosition = this.mPos;
			}
			else
			{
				if (this.mPos.x + this.mSize.x > (float)Screen.width)
				{
					this.mPos.x = (float)Screen.width - this.mSize.x;
				}
				if (this.mPos.y - this.mSize.y < 0f)
				{
					this.mPos.y = this.mSize.y;
				}
				this.mPos.x = this.mPos.x - (float)Screen.width * 0.5f;
				this.mPos.y = this.mPos.y - (float)Screen.height * 0.5f;
			}
		}
		else
		{
			this.mTarget = 0f;
		}
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x00011225 File Offset: 0x0000F425
	public static void ShowText(string tooltipText)
	{
		if (UITooltip.mInstance != null)
		{
			UITooltip.mInstance.SetText(tooltipText);
		}
	}

	// Token: 0x04000D5B RID: 3419
	private static UITooltip mInstance;

	// Token: 0x04000D5C RID: 3420
	public Camera uiCamera;

	// Token: 0x04000D5D RID: 3421
	public UILabel text;

	// Token: 0x04000D5E RID: 3422
	public UISlicedSprite background;

	// Token: 0x04000D5F RID: 3423
	public float appearSpeed = 10f;

	// Token: 0x04000D60 RID: 3424
	public bool scalingTransitions = true;

	// Token: 0x04000D61 RID: 3425
	private Transform mTrans;

	// Token: 0x04000D62 RID: 3426
	private float mTarget;

	// Token: 0x04000D63 RID: 3427
	private float mCurrent;

	// Token: 0x04000D64 RID: 3428
	private Vector3 mPos;

	// Token: 0x04000D65 RID: 3429
	private Vector3 mSize;

	// Token: 0x04000D66 RID: 3430
	private UIWidget[] mWidgets;
}
