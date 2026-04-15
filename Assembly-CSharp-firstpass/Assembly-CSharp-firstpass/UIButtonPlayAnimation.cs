using System;
using AnimationOrTween;
using UnityEngine;

// Token: 0x02000245 RID: 581
[AddComponentMenu("NGUI/Interaction/Button Play Animation")]
public class UIButtonPlayAnimation : MonoBehaviour
{
	// Token: 0x06000ED3 RID: 3795 RVA: 0x0000E613 File Offset: 0x0000C813
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x0000E61C File Offset: 0x0000C81C
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000ED5 RID: 3797 RVA: 0x00043E24 File Offset: 0x00042024
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (this.trigger == Trigger.OnHover || (this.trigger == Trigger.OnHoverTrue && isOver) || (this.trigger == Trigger.OnHoverFalse && !isOver))
			{
				this.Play(isOver);
			}
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x00043E7C File Offset: 0x0004207C
	private void OnPress(bool isPressed)
	{
		if (base.enabled && (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed)))
		{
			this.Play(isPressed);
		}
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x0000E645 File Offset: 0x0000C845
	private void OnClick()
	{
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x0000E664 File Offset: 0x0000C864
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x00043ECC File Offset: 0x000420CC
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected)))
		{
			this.Play(true);
		}
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x00043F20 File Offset: 0x00042120
	private void OnActivate(bool isActive)
	{
		if (base.enabled && (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && isActive) || (this.trigger == Trigger.OnActivateFalse && !isActive)))
		{
			this.Play(isActive);
		}
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x00043F70 File Offset: 0x00042170
	private void Play(bool forward)
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<Animation>();
		}
		if (this.target != null)
		{
			if (this.clearSelection && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			int num = (int)(-(int)this.playDirection);
			Direction direction = (Direction)((!forward) ? num : ((int)this.playDirection));
			ActiveAnimation activeAnimation = ActiveAnimation.Play(this.target, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished);
			if (activeAnimation == null)
			{
				return;
			}
			if (this.resetOnPlay)
			{
				activeAnimation.Reset();
			}
			activeAnimation.onFinished = this.onFinished;
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				activeAnimation.eventReceiver = this.eventReceiver;
				activeAnimation.callWhenFinished = this.callWhenFinished;
			}
			else
			{
				activeAnimation.eventReceiver = null;
			}
		}
	}

	// Token: 0x04000A15 RID: 2581
	public Animation target;

	// Token: 0x04000A16 RID: 2582
	public string clipName;

	// Token: 0x04000A17 RID: 2583
	public Trigger trigger;

	// Token: 0x04000A18 RID: 2584
	public Direction playDirection = Direction.Forward;

	// Token: 0x04000A19 RID: 2585
	public bool resetOnPlay;

	// Token: 0x04000A1A RID: 2586
	public bool clearSelection;

	// Token: 0x04000A1B RID: 2587
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x04000A1C RID: 2588
	public DisableCondition disableWhenFinished;

	// Token: 0x04000A1D RID: 2589
	public GameObject eventReceiver;

	// Token: 0x04000A1E RID: 2590
	public string callWhenFinished;

	// Token: 0x04000A1F RID: 2591
	public ActiveAnimation.OnFinished onFinished;

	// Token: 0x04000A20 RID: 2592
	private bool mStarted;

	// Token: 0x04000A21 RID: 2593
	private bool mHighlighted;
}
