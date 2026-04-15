using System;
using AnimationOrTween;
using EB;
using UnityEngine;

// Token: 0x0200024A RID: 586
[AddComponentMenu("NGUI/Interaction/Button Tween")]
public class UIButtonTween : MonoBehaviour
{
	// Token: 0x06000EEF RID: 3823 RVA: 0x0000E7DB File Offset: 0x0000C9DB
	private void Start()
	{
		this.mStarted = true;
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x0000E801 File Offset: 0x0000CA01
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x000443D8 File Offset: 0x000425D8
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

	// Token: 0x06000EF2 RID: 3826 RVA: 0x00044430 File Offset: 0x00042630
	private void OnPress(bool isPressed)
	{
		if (base.enabled && (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed)))
		{
			this.Play(isPressed);
		}
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x0000E82A File Offset: 0x0000CA2A
	private void OnClick()
	{
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x0000E849 File Offset: 0x0000CA49
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true);
		}
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x00044480 File Offset: 0x00042680
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected)))
		{
			this.Play(true);
		}
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x000444D4 File Offset: 0x000426D4
	private void OnActivate(bool isActive)
	{
		if (base.enabled && (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && isActive) || (this.trigger == Trigger.OnActivateFalse && !isActive)))
		{
			this.Play(isActive);
		}
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x00044524 File Offset: 0x00042724
	private void Update()
	{
		if (this.disableWhenFinished != DisableCondition.DoNotDisable && this.mTweens != null)
		{
			bool flag = true;
			bool flag2 = true;
			int i = 0;
			int num = this.mTweens.Length;
			while (i < num)
			{
				UITweener uitweener = this.mTweens[i];
				if (uitweener.enabled)
				{
					flag = false;
					break;
				}
				if (uitweener.direction != (Direction)this.disableWhenFinished)
				{
					flag2 = false;
				}
				i++;
			}
			if (flag)
			{
				if (flag2)
				{
					NGUITools.SetActive(this.tweenTarget, false);
				}
				this.mTweens = null;
			}
		}
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x000445B8 File Offset: 0x000427B8
	public void Play(bool forward)
	{
		GameObject gameObject = ((!(this.tweenTarget == null)) ? this.tweenTarget : base.gameObject);
		if (!NGUITools.GetActive(gameObject))
		{
			if (this.ifDisabledOnPlay != EnableCondition.EnableThenPlay)
			{
				return;
			}
			NGUITools.SetActive(gameObject, true);
		}
		this.mTweens = ((!this.includeChildren) ? gameObject.GetComponents<UITweener>() : gameObject.GetComponentsInChildren<UITweener>());
		if (this.mTweens.Length == 0)
		{
			if (this.disableWhenFinished != DisableCondition.DoNotDisable)
			{
				NGUITools.SetActive(this.tweenTarget, false);
			}
		}
		else
		{
			bool flag = false;
			if (this.playDirection == Direction.Reverse)
			{
				forward = !forward;
			}
			int i = 0;
			int num = this.mTweens.Length;
			while (i < num)
			{
				UITweener uitweener = this.mTweens[i];
				if (uitweener.tweenGroup == this.tweenGroup)
				{
					if (!flag && !NGUITools.GetActive(gameObject))
					{
						flag = true;
						NGUITools.SetActive(gameObject, true);
					}
					if (this.playDirection == Direction.Toggle)
					{
						uitweener.Toggle();
					}
					else
					{
						uitweener.Play(forward);
					}
					if (this.resetOnPlay)
					{
						uitweener.Reset();
					}
					uitweener.onFinished = this.onFinished;
					if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
					{
						uitweener.eventReceiver = this.eventReceiver;
						uitweener.callWhenFinished = this.callWhenFinished;
					}
				}
				i++;
			}
		}
	}

	// Token: 0x04000A3A RID: 2618
	public GameObject tweenTarget;

	// Token: 0x04000A3B RID: 2619
	public int tweenGroup;

	// Token: 0x04000A3C RID: 2620
	public Trigger trigger;

	// Token: 0x04000A3D RID: 2621
	public Direction playDirection = Direction.Forward;

	// Token: 0x04000A3E RID: 2622
	public bool resetOnPlay;

	// Token: 0x04000A3F RID: 2623
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x04000A40 RID: 2624
	public DisableCondition disableWhenFinished;

	// Token: 0x04000A41 RID: 2625
	public bool includeChildren;

	// Token: 0x04000A42 RID: 2626
	public GameObject eventReceiver;

	// Token: 0x04000A43 RID: 2627
	public string callWhenFinished;

	// Token: 0x04000A44 RID: 2628
	public global::EB.Action<UITweener> onFinished;

	// Token: 0x04000A45 RID: 2629
	private UITweener[] mTweens;

	// Token: 0x04000A46 RID: 2630
	private bool mStarted;

	// Token: 0x04000A47 RID: 2631
	private bool mHighlighted;
}
