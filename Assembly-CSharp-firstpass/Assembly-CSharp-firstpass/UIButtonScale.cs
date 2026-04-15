using System;
using UnityEngine;

// Token: 0x02000247 RID: 583
[AddComponentMenu("NGUI/Interaction/Button Scale")]
public class UIButtonScale : MonoBehaviour
{
	// Token: 0x06000EE4 RID: 3812 RVA: 0x0000E716 File Offset: 0x0000C916
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x0000E725 File Offset: 0x0000C925
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x00044208 File Offset: 0x00042408
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenScale component = this.tweenTarget.GetComponent<TweenScale>();
			if (component != null)
			{
				component.scale = this.mScale;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x0000E74E File Offset: 0x0000C94E
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mScale = this.tweenTarget.localScale;
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x00044254 File Offset: 0x00042454
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mScale : Vector3.Scale(this.mScale, this.hover)) : Vector3.Scale(this.mScale, this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x000442D0 File Offset: 0x000424D0
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mScale : Vector3.Scale(this.mScale, this.hover)).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x04000A29 RID: 2601
	public Transform tweenTarget;

	// Token: 0x04000A2A RID: 2602
	public Vector3 hover = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x04000A2B RID: 2603
	public Vector3 pressed = new Vector3(1.05f, 1.05f, 1.05f);

	// Token: 0x04000A2C RID: 2604
	public float duration = 0.2f;

	// Token: 0x04000A2D RID: 2605
	private Vector3 mScale;

	// Token: 0x04000A2E RID: 2606
	private bool mStarted;

	// Token: 0x04000A2F RID: 2607
	private bool mHighlighted;
}
