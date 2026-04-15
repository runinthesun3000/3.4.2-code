using System;
using UnityEngine;

// Token: 0x0200023D RID: 573
[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	// Token: 0x06000EAC RID: 3756 RVA: 0x0000E2DC File Offset: 0x0000C4DC
	protected override void OnEnable()
	{
		if (this.isEnabled)
		{
			base.OnEnable();
		}
		else
		{
			this.UpdateColor(false, true);
		}
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0000E2FC File Offset: 0x0000C4FC
	protected override void OnHover(bool isOver)
	{
		if (this.isEnabled)
		{
			base.OnHover(isOver);
		}
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0000E310 File Offset: 0x0000C510
	protected override void OnPress(bool isPressed)
	{
		if (this.isEnabled)
		{
			base.OnPress(isPressed);
		}
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00043774 File Offset: 0x00041974
	// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x0004379C File Offset: 0x0004199C
	public bool isEnabled
	{
		get
		{
			Collider collider = base.collider;
			return collider && collider.enabled;
		}
		set
		{
			Collider collider = base.collider;
			if (!collider)
			{
				return;
			}
			if (collider.enabled != value)
			{
				collider.enabled = value;
				this.UpdateColor(value, false);
			}
		}
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x000437D8 File Offset: 0x000419D8
	public void UpdateColor(bool shouldBeEnabled, bool immediate)
	{
		if (this.tweenTarget)
		{
			Color color = ((!shouldBeEnabled) ? this.disabledColor : base.defaultColor);
			TweenColor tweenColor = TweenColor.Begin(this.tweenTarget, 0.15f, color);
			if (immediate)
			{
				tweenColor.color = color;
				tweenColor.enabled = false;
			}
		}
	}

	// Token: 0x040009F0 RID: 2544
	public Color disabledColor = Color.grey;
}
