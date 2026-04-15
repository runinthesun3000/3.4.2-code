using System;
using UnityEngine;

// Token: 0x02000244 RID: 580
[AddComponentMenu("NGUI/Interaction/Button Offset")]
public class UIButtonOffset : MonoBehaviour
{
	// Token: 0x06000ECC RID: 3788 RVA: 0x0000E59C File Offset: 0x0000C79C
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x0000E5AB File Offset: 0x0000C7AB
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x00043CFC File Offset: 0x00041EFC
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenPosition component = this.tweenTarget.GetComponent<TweenPosition>();
			if (component != null)
			{
				component.position = this.mPos;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x0000E5D4 File Offset: 0x0000C7D4
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mPos = this.tweenTarget.localPosition;
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x00043D48 File Offset: 0x00041F48
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mPos : (this.mPos + this.hover)) : (this.mPos + this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x00043DC4 File Offset: 0x00041FC4
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mPos : (this.mPos + this.hover)).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x04000A0E RID: 2574
	public Transform tweenTarget;

	// Token: 0x04000A0F RID: 2575
	public Vector3 hover = Vector3.zero;

	// Token: 0x04000A10 RID: 2576
	public Vector3 pressed = new Vector3(2f, -2f);

	// Token: 0x04000A11 RID: 2577
	public float duration = 0.2f;

	// Token: 0x04000A12 RID: 2578
	private Vector3 mPos;

	// Token: 0x04000A13 RID: 2579
	private bool mStarted;

	// Token: 0x04000A14 RID: 2580
	private bool mHighlighted;
}
