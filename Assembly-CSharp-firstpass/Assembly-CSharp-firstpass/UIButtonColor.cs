using System;
using UnityEngine;

// Token: 0x0200023F RID: 575
[AddComponentMenu("NGUI/Interaction/Button Color")]
public class UIButtonColor : MonoBehaviour
{
	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0000E394 File Offset: 0x0000C594
	// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x0000E39C File Offset: 0x0000C59C
	public Color defaultColor
	{
		get
		{
			return this.mColor;
		}
		set
		{
			this.mColor = value;
		}
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0000E3A5 File Offset: 0x0000C5A5
	private void Start()
	{
		this.Init();
		this.mStarted = true;
		this.OnEnable();
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x0000E3BA File Offset: 0x0000C5BA
	protected virtual void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000EB9 RID: 3769 RVA: 0x00043834 File Offset: 0x00041A34
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenColor component = this.tweenTarget.GetComponent<TweenColor>();
			if (component != null)
			{
				component.color = this.mColor;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x00043880 File Offset: 0x00041A80
	protected void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
		UIWidget component = this.tweenTarget.GetComponent<UIWidget>();
		if (component != null)
		{
			this.mColor = component.color;
		}
		else
		{
			Renderer renderer = this.tweenTarget.renderer;
			if (renderer != null)
			{
				this.mColor = renderer.material.color;
			}
			else
			{
				Light light = this.tweenTarget.light;
				if (light != null)
				{
					this.mColor = light.color;
				}
				else
				{
					Debug.LogWarning(NGUITools.GetHierarchy(base.gameObject) + " has nothing for UIButtonColor to color", this);
					base.enabled = false;
				}
			}
		}
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0004394C File Offset: 0x00041B4C
	protected virtual void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenColor.Begin(this.tweenTarget, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mColor : this.hover) : this.pressed);
		}
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x0000E3E3 File Offset: 0x0000C5E3
	protected virtual void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenColor.Begin(this.tweenTarget, this.duration, (!isOver) ? this.mColor : this.hover);
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x040009F3 RID: 2547
	public GameObject tweenTarget;

	// Token: 0x040009F4 RID: 2548
	public Color hover = new Color(0.6f, 1f, 0.2f, 1f);

	// Token: 0x040009F5 RID: 2549
	public Color pressed = Color.grey;

	// Token: 0x040009F6 RID: 2550
	public float duration = 0.2f;

	// Token: 0x040009F7 RID: 2551
	protected Color mColor;

	// Token: 0x040009F8 RID: 2552
	protected bool mStarted;

	// Token: 0x040009F9 RID: 2553
	protected bool mHighlighted;
}
