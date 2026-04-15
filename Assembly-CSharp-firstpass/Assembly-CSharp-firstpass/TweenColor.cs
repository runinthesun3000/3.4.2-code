using System;
using UnityEngine;

// Token: 0x0200029B RID: 667
[AddComponentMenu("NGUI/Tween/Color")]
public class TweenColor : UITweener
{
	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06001111 RID: 4369 RVA: 0x0004E554 File Offset: 0x0004C754
	// (set) Token: 0x06001112 RID: 4370 RVA: 0x0004E5C0 File Offset: 0x0004C7C0
	public Color color
	{
		get
		{
			if (this.mWidget != null)
			{
				return this.mWidget.color;
			}
			if (this.mLight != null)
			{
				return this.mLight.color;
			}
			if (this.mMat != null)
			{
				return this.mMat.color;
			}
			return Color.black;
		}
		set
		{
			if (this.mWidget != null)
			{
				this.mWidget.color = value;
			}
			if (this.mMat != null)
			{
				this.mMat.color = value;
			}
			if (this.mLight != null)
			{
				this.mLight.color = value;
				this.mLight.enabled = value.r + value.g + value.b > 0.01f;
			}
		}
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0004E650 File Offset: 0x0004C850
	private void Awake()
	{
		this.mWidget = base.GetComponentInChildren<UIWidget>();
		Renderer renderer = base.renderer;
		if (renderer != null)
		{
			this.mMat = renderer.material;
		}
		this.mLight = base.light;
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x00010095 File Offset: 0x0000E295
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.color = Color.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x0004E694 File Offset: 0x0004C894
	public static TweenColor Begin(GameObject go, float duration, Color color)
	{
		TweenColor tweenColor = UITweener.Begin<TweenColor>(go, duration);
		tweenColor.from = tweenColor.color;
		tweenColor.to = color;
		if (duration <= 0f)
		{
			tweenColor.Sample(1f, true);
			tweenColor.enabled = false;
		}
		return tweenColor;
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x0004E6DC File Offset: 0x0004C8DC
	public static void End(GameObject go)
	{
		TweenColor component = go.GetComponent<TweenColor>();
		if (component != null)
		{
			component.color = component.to;
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x04000BEE RID: 3054
	public Color from = Color.white;

	// Token: 0x04000BEF RID: 3055
	public Color to = Color.white;

	// Token: 0x04000BF0 RID: 3056
	private Transform mTrans;

	// Token: 0x04000BF1 RID: 3057
	private UIWidget mWidget;

	// Token: 0x04000BF2 RID: 3058
	private Material mMat;

	// Token: 0x04000BF3 RID: 3059
	private Light mLight;
}
