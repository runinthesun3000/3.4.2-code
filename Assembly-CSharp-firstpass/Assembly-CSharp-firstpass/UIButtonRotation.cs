using System;
using UnityEngine;

// Token: 0x02000246 RID: 582
[AddComponentMenu("NGUI/Interaction/Button Rotation")]
public class UIButtonRotation : MonoBehaviour
{
	// Token: 0x06000EDD RID: 3805 RVA: 0x0000E6AE File Offset: 0x0000C8AE
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x0000E6BD File Offset: 0x0000C8BD
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x0004407C File Offset: 0x0004227C
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenRotation component = this.tweenTarget.GetComponent<TweenRotation>();
			if (component != null)
			{
				component.rotation = this.mRot;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x0000E6E6 File Offset: 0x0000C8E6
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mRot = this.tweenTarget.localRotation;
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x000440C8 File Offset: 0x000422C8
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))) : (this.mRot * Quaternion.Euler(this.pressed))).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x00044150 File Offset: 0x00042350
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x04000A22 RID: 2594
	public Transform tweenTarget;

	// Token: 0x04000A23 RID: 2595
	public Vector3 hover = Vector3.zero;

	// Token: 0x04000A24 RID: 2596
	public Vector3 pressed = Vector3.zero;

	// Token: 0x04000A25 RID: 2597
	public float duration = 0.2f;

	// Token: 0x04000A26 RID: 2598
	private Quaternion mRot;

	// Token: 0x04000A27 RID: 2599
	private bool mStarted;

	// Token: 0x04000A28 RID: 2600
	private bool mHighlighted;
}
